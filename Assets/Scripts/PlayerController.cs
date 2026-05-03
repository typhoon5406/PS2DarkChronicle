using UnityEngine;

namespace PS2DC
{
    /// <summary>
    /// 三人称視点のプレイヤー操作。CharacterControllerを動的に追加し、
    /// Bootstrapから生成されるためアセット不要。WASD/矢印キーで移動・Spaceでジャンプ。
    /// </summary>
    [DisallowMultipleComponent]
    public class PlayerController : MonoBehaviour
    {
        [Header("Move")]
        public float moveSpeed = 4.2f;
        public float runSpeed = 7.0f;
        public float rotationSpeed = 12f;
        public float jumpHeight = 1.4f;
        public float gravity = -22f;

        private CharacterController _cc;
        private Vector3 _velocity;
        private Transform _visual;
        private Animator _animator;

        private void Awake()
        {
            _cc = gameObject.GetComponent<CharacterController>();
            if (_cc == null) _cc = gameObject.AddComponent<CharacterController>();
            _cc.height = 1.7f;
            _cc.radius = 0.32f;
            _cc.center = new Vector3(0, 0.85f, 0);
            _cc.slopeLimit = 50f;
            _cc.stepOffset = 0.35f;

            BuildVisual();
        }

        private void BuildVisual()
        {
            _visual = new GameObject("Visual").transform;
            _visual.SetParent(transform, false);

            var bodyMat = MaterialFactory.GetPS2Toon(new Color(0.42f, 0.30f, 0.58f), 0.35f);
            var skinMat = MaterialFactory.GetPS2Toon(new Color(0.95f, 0.78f, 0.62f), 0.40f);
            var hairMat = MaterialFactory.GetPS2Toon(new Color(0.30f, 0.18f, 0.10f), 0.25f);
            var pantsMat = MaterialFactory.GetPS2Toon(new Color(0.18f, 0.20f, 0.30f), 0.35f);
            var bootMat = MaterialFactory.GetPS2Toon(new Color(0.20f, 0.12f, 0.06f), 0.20f);

            // Torso
            var torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            torso.name = "Torso";
            DestroyCollider(torso);
            torso.transform.SetParent(_visual, false);
            torso.transform.localPosition = new Vector3(0, 1.10f, 0);
            torso.transform.localScale = new Vector3(0.55f, 0.65f, 0.32f);
            torso.GetComponent<MeshRenderer>().sharedMaterial = bodyMat;

            // Head
            var head = GameObject.CreatePrimitive(PrimitiveType.Cube);
            head.name = "Head";
            DestroyCollider(head);
            head.transform.SetParent(_visual, false);
            head.transform.localPosition = new Vector3(0, 1.62f, 0);
            head.transform.localScale = new Vector3(0.36f, 0.36f, 0.36f);
            head.GetComponent<MeshRenderer>().sharedMaterial = skinMat;

            // Hair (smaller cube on top)
            var hair = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hair.name = "Hair";
            DestroyCollider(hair);
            hair.transform.SetParent(_visual, false);
            hair.transform.localPosition = new Vector3(0, 1.78f, -0.02f);
            hair.transform.localScale = new Vector3(0.40f, 0.18f, 0.40f);
            hair.GetComponent<MeshRenderer>().sharedMaterial = hairMat;

            // Arms
            CreateLimb("ArmL",  new Vector3(-0.40f, 1.18f, 0), new Vector3(0.18f, 0.55f, 0.18f), bodyMat);
            CreateLimb("ArmR",  new Vector3( 0.40f, 1.18f, 0), new Vector3(0.18f, 0.55f, 0.18f), bodyMat);
            CreateLimb("LegL",  new Vector3(-0.16f, 0.45f, 0), new Vector3(0.20f, 0.45f, 0.22f), pantsMat);
            CreateLimb("LegR",  new Vector3( 0.16f, 0.45f, 0), new Vector3(0.20f, 0.45f, 0.22f), pantsMat);
            CreateLimb("BootL", new Vector3(-0.16f, 0.10f, 0.05f), new Vector3(0.22f, 0.18f, 0.30f), bootMat);
            CreateLimb("BootR", new Vector3( 0.16f, 0.10f, 0.05f), new Vector3(0.22f, 0.18f, 0.30f), bootMat);
        }

        private void CreateLimb(string n, Vector3 pos, Vector3 scl, Material m)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = n;
            DestroyCollider(go);
            go.transform.SetParent(_visual, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scl;
            go.GetComponent<MeshRenderer>().sharedMaterial = m;
        }

        private static void DestroyCollider(GameObject go)
        {
            var c = go.GetComponent<Collider>();
            if (c != null) Object.Destroy(c);
        }

        private void Update()
        {
            // 入力（旧Input互換 — InputSystemパッケージ未設定でも動作）
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            bool running = Input.GetKey(KeyCode.LeftShift);

            // カメラ基準で移動方向を作る
            var cam = Camera.main;
            Vector3 fwd = cam ? cam.transform.forward : Vector3.forward;
            Vector3 right = cam ? cam.transform.right : Vector3.right;
            fwd.y = 0; right.y = 0;
            fwd.Normalize(); right.Normalize();

            Vector3 input = (fwd * v + right * h);
            if (input.sqrMagnitude > 1f) input.Normalize();

            float speed = running ? runSpeed : moveSpeed;
            Vector3 horizontalMove = input * speed;

            // 重力・ジャンプ
            if (_cc.isGrounded)
            {
                if (_velocity.y < 0) _velocity.y = -1f;
                if (Input.GetKeyDown(KeyCode.Space))
                    _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            _velocity.y += gravity * Time.deltaTime;

            Vector3 motion = horizontalMove + Vector3.up * _velocity.y;
            _cc.Move(motion * Time.deltaTime);

            // 進行方向に体を回す
            if (input.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(input, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
            }

            // 簡易歩行アニメ（脚を振る）
            AnimateWalk(input.sqrMagnitude > 0.001f, running);
        }

        private float _walkPhase;
        private void AnimateWalk(bool walking, bool running)
        {
            if (_visual == null) return;
            float legSwing = 0f;
            if (walking)
            {
                _walkPhase += Time.deltaTime * (running ? 12f : 7f);
                legSwing = Mathf.Sin(_walkPhase) * (running ? 35f : 22f);
            }
            else
            {
                _walkPhase = 0f;
            }
            var legL = _visual.Find("LegL");
            var legR = _visual.Find("LegR");
            var armL = _visual.Find("ArmL");
            var armR = _visual.Find("ArmR");
            if (legL) legL.localRotation = Quaternion.Euler(legSwing, 0, 0);
            if (legR) legR.localRotation = Quaternion.Euler(-legSwing, 0, 0);
            if (armL) armL.localRotation = Quaternion.Euler(-legSwing * 0.6f, 0, 0);
            if (armR) armR.localRotation = Quaternion.Euler(legSwing * 0.6f, 0, 0);
        }
    }
}
