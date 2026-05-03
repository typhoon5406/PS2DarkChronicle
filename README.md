# PS2 Dark Chronicle - 最初の街

PlayStation 2世代のグラフィック表現を再現した、ダーククロニクル風の3Dアクションゲームのプロトタイプ。
Unity 6 LTS + URP で動作します。

## 特徴

- **PS2画質の再現**: 640×448の低解像度レンダリング → ポイントフィルタでアップスケール
- **頂点ジッター**: PS2の固定小数点座標精度を模倣したカスタムシェーダー
- **トゥーンライティング**: ダーククロニクル風のセル調陰影＋暖色リムライト
- **手続き生成の街**: 中央広場・噴水・教会・ヨーロッパ風の家屋・川・石橋・街灯・木々・外壁
- **昼夜サイクル**: 太陽の位置と色温度がゆっくり変化（朝・昼・夕・夜）
- **三人称プレイヤー**: WASD で歩行、Shift でダッシュ、Space でジャンプ、右マウスドラッグで視点回転、ホイールでズーム

## 動作環境

- Unity 6000.0.x (Unity 6 LTS) 以降
- Windows / macOS / Linux

## セットアップ手順

### 1. Unity Hubでプロジェクトを開く

1. [Unity Hub](https://unity.com/download) を開く
2. **インストール** タブで Unity **6000.0.x (LTS)** をインストール（未インストールの場合）
3. **プロジェクト** タブ → **追加** → **ディスクから追加**
4. このフォルダ (`PS2DarkChronicle`) を選択

### 2. URPアセットの確認・生成

初回起動時、`Console` に "No Render Pipeline Asset" と出る場合は `Assets/Settings/README.txt` の手順でURPアセットを作成してください（数クリックで完了）。

### 3. シーンを開いて再生

1. `Project` ウィンドウから `Assets/Scenes/MainTown.unity` をダブルクリック
2. もしくは新規シーンを作成（`Bootstrap.cs` が起動時に自動で街・プレイヤー・カメラを生成するためどちらでもOK）
3. **▶ Play** を押すと、ダクロ風の街がそのまま現れます

## 操作

| キー | 動作 |
|------|------|
| **W / A / S / D** | 移動 |
| **↑ / ↓ / ← / →** | 移動 |
| **Shift** | ダッシュ |
| **Space** | ジャンプ |
| **マウス右ドラッグ** | カメラ回転 |
| **Q / E** | カメラ左右回転 |
| **マウスホイール** | ズーム |

## ファイル構成

```
PS2DarkChronicle/
├── Assets/
│   ├── Scenes/
│   │   └── MainTown.unity       # メインシーン（中身は最小、Bootstrapが構築）
│   ├── Scripts/
│   │   ├── Bootstrap.cs         # 起動時に自動セットアップ
│   │   ├── TownGenerator.cs     # 街を手続き的に生成
│   │   ├── PlayerController.cs  # プレイヤー操作・歩行アニメ
│   │   ├── ThirdPersonCamera.cs # 三人称追従カメラ
│   │   ├── DayNightCycle.cs     # 昼夜サイクル
│   │   ├── PS2RetroEffect.cs    # 低解像度レンダリング
│   │   └── MaterialFactory.cs   # マテリアル生成キャッシュ
│   ├── Shaders/
│   │   └── PS2Toon.shader       # 頂点ジッター + トゥーン + リム
│   └── Settings/
│       └── README.txt           # URP設定の手引き
├── Packages/
│   └── manifest.json
├── ProjectSettings/
│   └── ProjectVersion.txt
├── .gitignore                   # Unity標準
├── .gitattributes               # Git LFS設定
└── README.md
```

## GitHubへの公開手順

このフォルダで:

```bash
git init
git add .
git commit -m "Initial commit: PS2 Dark Chronicle - 最初の街"
git branch -M main
# 事前にGitHubでリポジトリを作成しておく
git remote add origin https://github.com/<あなたのユーザー名>/PS2DarkChronicle.git
git push -u origin main
```

`.gitignore` で `Library/`・`Temp/`・`Logs/` などUnityが生成するキャッシュは除外済み。
バイナリアセット（fbx/png/wav 等）は `.gitattributes` で Git LFS に乗ります（`git lfs install` 推奨）。

## カスタマイズの起点

| やりたいこと | 編集ファイル |
|------|------|
| 街のレイアウト変更 | `TownGenerator.cs` の `BuildHouses()` 等 |
| 色合いを変える | `TownGenerator.cs` 上部の `C_Wall1` などの定数 |
| 解像度を上下する | `PS2RetroEffect.cs` の `retroWidth/retroHeight` |
| 頂点ジッターを強める | `PS2Toon.shader` の `_VertexJitter` のデフォルト値、または `MaterialFactory.GetPS2Toon` 呼び出し時の `jitter` 引数 |
| 昼夜サイクルの速度 | `DayNightCycle.cs` の `secondsPerDay` |

## 次のステップ（拡張アイデア）

- NPCの配置と簡易AI（広場をうろつく町人）
- ダンジョン入口と戦闘システム
- インベントリ・武器
- 自作モデル（Blenderでローポリ）への差し替え
- BGM・SE（ロイヤリティフリー素材を Assets/Audio/ に追加）
- ダーククロニクルらしい「ジョージタルク（武器強化）」風のメニュー

---

ライセンス: MIT
