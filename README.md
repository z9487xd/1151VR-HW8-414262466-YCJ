# VR 課程作業 8 - 雲朵跳躍

---

## 相關連結與截圖

### 1. 專案截圖
![專案畫面](https://github.com/z9487xd/1151VR-HW8-414262466-YCJ/blob/main/image.png?raw=true)

### 2. GitHub 連結
* 專案儲存庫：[點此前往 GitHub](https://github.com/z9487xd/1151VR-HW8-414262466-YCJ)

### 3. YouTube 連結
* 成果演示影片：[點此觀看 YouTube 影片](https://youtu.be/7zrYN6POrzo)

---

## 製作流程與操作說明

### 1. 製作流程
1. **場景與素材**：建立 2D 專案，將圖片設為 Sprite，Game 畫面調整為直式 1080 x 1920。在 `GameScene` 擺放背景、貓、雲朵與終點旗，背景的 Order in Layer 設為 -1，避免蓋住角色。
2. **貓的物理與控制**：貓加上 `Rigidbody 2D`（Gravity Scale 3、凍結 Z 軸旋轉）與 `Circle Collider 2D`，編寫 `PlayerController`，讓貓用左右方向鍵移動，只有站在雲上時才能按 Space 跳躍。貓掉到畫面下方時會自動重新開始。
3. **雲朵階梯**：雲朵設為 `Kinematic` 的 `Rigidbody 2D` 並加上 `Box Collider 2D`，做成 Prefab 後複製多朵，以左右交錯、每朵向上 2 格的方式排成階梯。
4. **走路動畫**：用 Animation 視窗將 cat_walk1、cat_walk2、cat_walk3 三張圖製作成 `Walk.anim`，Samples 設為 6，讓走路速度自然。
5. **相機跟隨**：編寫 `CameraController` 掛在 Main Camera 上，讓相機跟著貓往上移動。
6. **終點與過關畫面**：終點旗加上 `Box Collider 2D` 並勾選 Is Trigger，貓碰到旗子後切換到 `ClearScene`。`ClearScene` 以 `ClearDirector` 控制，顯示過關背景，點擊一下即可回到遊戲重玩。

### 2. 相關操作方法
* **移動角色**：按住鍵盤左、右方向鍵控制貓左右移動。
* **跳躍**：按 Space 跳躍，只有站在雲朵上時才能跳。
* **遊戲目標**：一層一層跳上雲朵階梯，抵達最上方的旗子即可過關。
* **失敗與重玩**：掉到畫面下方會自動重新開始；過關後點擊畫面可回到遊戲。