URP（Universal Render Pipeline）の設定について
====================================================

このプロジェクトは Unity 6 (6000.0 LTS) + URP 17.x を前提に作っています。
URPアセットはUnityで初回起動時に自動生成されるか、以下の手順で作成してください。

1. Unityでプロジェクトを開く（Unity Hubから「ディスクから追加」）
2. メニュー: Edit > Project Settings > Graphics
3. "Pipeline Asset" 欄が空なら、Assets/Settings 上で右クリック →
   Create > Rendering > URP Asset (with Universal Renderer)
   生成された URP-HighFidelity.asset を Graphics Settings の Pipeline Asset に割り当てる
4. メニュー: Edit > Project Settings > Quality
   - 各 Quality Level の "Render Pipeline Asset" にも同じURPアセットを割り当てる
5. URPアセット側の設定推奨値（PS2感を強める）:
   - Rendering > MSAA = Disabled
   - Quality > HDR = Off  (PS2はLDR)
   - Lighting > Main Light Shadows = Soft / Resolution = 1024
   - Lighting > Additional Lights = Per Pixel  (街灯のため)
   - Post-processing = Off  (ブルームを効かせたい時のみOn)

PS2感の強化Tips
- Camera の Anti-Aliasing は None
- Texture Import 時は Filter Mode = Point、Max Size = 256 程度に
- カメラFOVは50〜60が雰囲気に近い

トラブルシューティング
- マテリアルがピンクになる：URPアセットが未割当。手順1〜4を実行
- シェーダー "PS2DC/PS2Toon" が見つからない：
  Assets/Shaders/PS2Toon.shader が正しい位置にあるか確認
  → MaterialFactory.cs が自動的にURP/Litにフォールバックします
