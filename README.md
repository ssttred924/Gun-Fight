# Gun Fight

Unity 6 第一人稱射擊作品。敵人 AI 由**以優先度驅動的行為樹**控制，程式以**模組化架構**與**依賴注入**組成，全專案不使用 Singleton。

[![Demo 影片](https://img.youtube.com/vi/dbE6Xb8lgNU/hqdefault.jpg)](https://youtu.be/dbE6Xb8lgNU)

▶ **[觀看 Demo 影片](https://youtu.be/dbE6Xb8lgNU)**（建議開啟聲音）

---

## 目錄

- [快速開始](#快速開始)
- [操作方式](#操作方式)
- [功能](#功能)
- [架構](#架構)
- [敵人 AI 與行為樹](#敵人-ai-與行為樹)
- [設計重點](#設計重點)
- [資料夾結構](#資料夾結構)
- [開發方式與 AI 工具](#開發方式與-ai-工具)
- [使用技術](#使用技術)

---

## 快速開始

### 直接遊玩

到 [Releases](../../releases) 下載 Windows 版本，解壓縮後執行 `GunFight.exe`。

### 在 Unity 中開啟

1. 使用 **Unity 6000.3.12f1** 開啟 `UnityProject/` 資料夾
2. 開啟主場景 `Assets/_Project/Scenes/Main.unity`
3. 按下 Play

> 本專案使用 Git LFS 管理模型、貼圖與音效，clone 前請先安裝 [Git LFS](https://git-lfs.com/)。

---

## 操作方式

| 按鍵 | 動作 |
|---|---|
| `W` `A` `S` `D` | 移動 |
| 滑鼠 | 視角 |
| `Shift` | 跑步 |
| `Space` | 跳躍 |
| 滑鼠左鍵 | 開火 |
| `R` | 換彈 |

**目標**：消滅場景中所有敵人。

---

## 功能

### 敵人 AI

- **巡邏 / 遊走**：依配置沿巡邏點移動，或在周圍隨機挑選 NavMesh 上的點走動
- **視覺感知**：依視野距離、視野角度與視線遮蔽判斷是否看見玩家
- **聽覺感知**：玩家在聽力範圍內開槍、走路、跑步會吸引敵人
- **追擊**：看見玩家後追擊
- **攻擊**：進入射程後以「瞄準 → 點放 → 停頓」的節奏射擊，有反應時間與子彈擴散
- **搜索**：失去玩家蹤跡、被聲音吸引或遭受攻擊時，前往該位置並環顧四周
- **動畫**：移動動畫依 NavMeshAgent 實際速度驅動，腳步聲由動畫事件觸發，死亡動畫隨機播放

### 武器

- Hitscan 射擊，可設定射速、擴散、射程、全自動 / 半自動
- 彈夾與備用彈藥分開管理，換彈完成後有短暫的準備時間
- 子彈軌跡、槍口火光、命中特效，以物件池管理
- 開火、換彈、空槍音效，連射時隨機音高避免聲音重複
- 敵人死亡掉落彈藥，玩家拾取後補充備彈

### 表面系統

- 依物件材質播放對應的命中特效與音效
- 腳步聲同樣透過表面系統，走在不同材質上發出不同聲音

### 回饋與介面

- HUD：血條、彈夾 / 備彈數量、換彈提示、命中提示
- 受傷時畫面邊緣閃紅，低血量時持續顯示
- 玩家受傷與死亡音效
- 勝利 / 失敗畫面與重新開始

---

## 架構

程式依職責拆分為多個模組，每個模組有獨立的 Assembly Definition（`.asmdef`）。**依賴只能單向往下**，違反時編譯器會直接報錯，模組邊界由編譯器保證，而非僅靠約定。

![模組架構圖](Docs/Images/architecture.svg)

| 模組 | 職責 |
|---|---|
| `AI.BehaviorTree` | 通用行為樹框架，純 C#，不依賴 UnityEngine |
| `Core` | 共用介面與基礎型別（輸入、噪音頻道、Animator 參數） |
| `Data` | ScriptableObject 資料定義（武器、敵人） |
| `Combat` | 生命值與傷害介面 |
| `Surfaces` | 表面材質判斷、命中特效、腳步聲 |
| `Weapons` | 射擊、彈藥、槍枝特效與音效、彈藥拾取 |
| `Player` | 移動、視角、輸入處理、玩家噪音與音效 |
| `AI.Enemy` | 敵人感知、行為、行為樹組裝 |
| `Gameplay` | 勝負判定、死亡掉落、屍體移除 |
| `UI` | HUD 與畫面回饋 |
| `Bootstrap` | 場景唯一的組裝點（Composition Root） |

### 依賴注入

所有物件之間的依賴由 `GameInstaller` 統一建立與注入，各模組不主動尋找其他物件：

```
GameInstaller
├── 建立服務：NoiseBus、SurfaceImpactService
├── 建立輸入與備用彈藥 → 注入玩家
├── 注入表面服務 → 玩家與敵人的槍枝特效、腳步聲
├── 注入目標與噪音頻道 → 每個敵人
├── 建立 MatchFlow（勝負判定）
└── 綁定 UI → 訂閱 Health、Gun、MatchFlow 的事件
```

使用端只依賴介面（如 `IPlayerInput`、`ISurfaceImpactService`、`INoiseBus`），服務的生命週期只由組裝點管理。

---

## 敵人 AI 與行為樹

### 以優先度驅動的行為樹

`BTSelect` 每次依各子節點的 priority 選出最高者執行。條件判斷整合在 priority 中：條件不成立時回傳 -1，該分支不會被選擇。節點可宣告是否可被中斷，執行中的不可中斷節點會持續到完成。

```
BTSelect（根）
├── 攻擊   看得到玩家且在射程內                 → 100
├── 追擊   看得到玩家                           → 80
├── 搜索   失去蹤跡、被吸引或遭受攻擊（BTSequence） → 50
│   ├── 前往目標位置
│   └── 環顧四周
├── 巡邏   有巡邏點                             → 10
└── 遊走   沒有巡邏點                           → 10
```

### 設計細節

- **純 C# 框架**：`AI.BehaviorTree` 啟用 `noEngineReferences`，`deltaTime` 由外部傳入，框架可重用於其他專案或引擎
- **生命週期保證**：`OnEnter` 與 `OnExit` 保證成對且各只觸發一次，節點被中斷時也會正確收尾
- **巢狀組合**：Composite 完成後回報完成狀態，Reset 統一由上層負責，任何節點都能放進任何 Composite
- **感知與行為分離**：`EnemySensor` 計算視線，priority 只讀取結果，不自行計算
- **遲滯避免抖動**：攻擊距離與視線使用不同的進入 / 離開門檻，避免在邊界來回切換
- **共享資料**：節點透過強型別的 `EnemyContext` 共享目標、感知結果與最後目擊位置
- **聽覺與視覺共用搜索**：聽到噪音或遭受攻擊時，將刺激來源寫入最後目擊位置，直接沿用搜索行為，不需另外的節點

---

## 設計重點

| 設計 | 應用 |
|---|---|
| 依賴注入 | `GameInstaller` 作為組裝點，全專案不使用 Singleton |
| 介面隔離 | `ISurfaceImpactService` 只公開使用端需要的方法，`Dispose` 僅組裝點可呼叫 |
| 觀察者模式 | UI、特效、音效訂閱 `Health`、`Gun` 的事件，邏輯層不知道表現層存在 |
| Composite 模式 | 行為樹節點的組合結構 |
| 資料驅動 | 武器、敵人、表面設定皆為 ScriptableObject，調整數值不需修改程式 |
| 物件池 | 子彈軌跡、命中特效、音效使用 `UnityEngine.Pool.ObjectPool` |
| 邏輯與表現分離 | 傷害於開槍當下計算，軌跡與特效純粹為視覺，不影響遊戲邏輯 |
| 輸入抽象 | 玩家只依賴 `IPlayerInput`，可替換為其他輸入裝置 |

---

## 資料夾結構

```
Gun-Fight/
├── CLAUDE.md                  Claude Code 的工作規範
├── Docs/                      設計文件
└── UnityProject/
    └── Assets/
        ├── _Project/
        │   ├── Scripts/       依模組分資料夾，每個模組一個 .asmdef
        │   ├── Data/          ScriptableObject 資產
        │   ├── Prefabs/
        │   ├── Scenes/
        │   └── ...
        └── ThirdParty/        外部素材
```

---

## 開發方式與 AI 工具

本專案使用 **Claude Code** 輔助開發，分工如下：

- **由我負責**：系統架構、模組切分與依賴方向、類別設計、行為樹設計、各功能的行為規格與取捨、程式審查與測試
- **由 Claude Code 執行**：依我撰寫的規格產生程式碼、建立資料夾與檔案

專案根目錄的 [`CLAUDE.md`](CLAUDE.md) 定義了 Claude Code 的工作範圍與程式風格，例如：不得自行決定架構、不得修改未指定的檔案、不得 commit、統一使用 Allman 風格與繁體中文註解。版本控制與每次的 commit 皆由我自行操作。

---

## 使用技術

- Unity 6000.3.12f1
- Universal Render Pipeline
- Input System
- AI Navigation（NavMesh）
- TextMeshPro
- Git LFS

<!-- 若使用了外部素材，在此列出來源與授權 -->
