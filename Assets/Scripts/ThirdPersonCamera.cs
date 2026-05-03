using UnityEngine;

namespace PS2DC
{
    /// <summary>
    /// ダーククロニクル風の三人称追従カメラ。
    /// マウス右ドラッグ または マウス移動で水平回転、ホイールでズーム。
    /// </summary>
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;
        public float distance = 6.0f;
        public float minDistance = 3.0f;
        public float maxDistance = 10.0f;
        public float height = 2.4f;
        public float yaw;
        public float pitch = 18f;
        public float minPitch = 5f;
        public float maxPitch = 55f;
        public float rotateSpeed = 180f;
        public float followSmooth = 6f;
        public float zoomSpeed = 4f;

        private Vector3 _currentPos;

        private void LateUpdate()
        {
            if (target == null) return;

            // 回転入力
            if (Input.GetMouseButton(1))
            {
                yaw   += Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
                pitch -= Input.GetAxis("Mouse Y") * rotateSpeed * Time.deltaTime;
            }
            // 矢印キーでも回転（ゲームパッド代替）
            if (Input.GetKey(KeyCode.Q)) yaw -= rotateSpeed * 0.5f * Time.deltaTime;
            if (Input.GetKey(KeyCode.E)) yaw += rotateSpeed * 0.5f * Time.deltaTime;

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            // ズーム
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f)
                distance = Mathf.Clamp(distance - scroll * zoomSpeed, minDistance, maxDistance);

            // カメラ位置計算
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
            Vector3 offset = rot * new Vector3(0, 0, -distance);
            Vector3 desired = target.position + Vector3.up * height + offset;

            _currentPos = Vector3.Lerp(_currentPos == Vector3.zero ? desired : _currentPos, desired, followSmooth * Time.deltaTime);
            transform.position = _currentPos;
            transform.LookAt(target.position + Vector3.up * 1.4f);
        }
    }
}
