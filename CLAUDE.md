# 專案說明
Gun-Fight：Unity 6000.3.12f1 第一人稱射擊遊戲（面試作品），敵人 AI 使用行為樹控制。

# 你的角色
- 主要開發者是我本人，架構與設計由我決定，你只負責執行。
- 你可以做的事：依我的指示修改程式碼、建立資料夾、建立腳本、建立資料檔案（如 ScriptableObject、JSON）。
- 不要自行決定架構、類別設計或系統拆分。指示不明確時先問我，不要自己猜。
- 不要修改我沒指定的檔案；若發現其他問題，列出來告訴我，由我決定。
- 不要執行 git commit 或 git push，版本控制由我自己操作。
- 每次修改後簡短說明改了哪些檔案、改了什麼。

# 路徑
- Unity 專案位於 `UnityProject/`
- 所有自製腳本放在 `UnityProject/Assets/_Project/Scripts/` 下對應的模組資料夾：
  - `Core/`：只放共用介面
  - `Bootstrap/`：DI 組裝點（Composition Root）
  - `Player/`：移動、視角、輸入
  - `Weapons/`：槍械、射擊、彈藥
  - `Combat/`：生命值、傷害介面
  - `Gameplay/`：遊戲規則與流程（勝負判定）
  - `Surfaces/`：表面材質判斷與命中特效
  - `AI/BehaviorTree/`：通用行為樹框架（不依賴任何遊戲邏輯）
  - `AI/Enemy/`：敵人專用的 Action / Condition 節點
  - `UI/`
  - `Data/`：ScriptableObject 類別定義
- ScriptableObject 資產放在 `UnityProject/Assets/_Project/Data/`
- 測試放在 `UnityProject/Assets/Tests/EditMode/` 與 `UnityProject/Assets/Tests/PlayMode/`
- 設計文件放在 `Docs/`
- 不要讀取或修改 `Library/`、`Temp/`、`Logs/`、`UserSettings/`、`ProjectSettings/`（除非我指定）

# 程式風格
- 大括號使用 Allman 風格（左大括號獨立一行）。
- if 的成立區塊只有一行陳述式且沒有 else 時，不加大括號，陳述式換行縮排：
  ```csharp
  if (Status == Status.Finish)
      return;
  ```
- 註解使用繁體中文。
- 類別名稱不使用 Manager 後綴。
- 不使用 Singleton，改用依賴注入。
- 命名空間依資料夾對應，例如 `GunFight.AI.BehaviorTree`。
- 欄位序列化使用 `[SerializeField] private`，不使用 public 欄位。
- 私有成員變數使用 `_camelCase`（含序列化欄位）；常數、屬性、事件使用 PascalCase；參數與區域變數使用 camelCase。

# Unity 注意事項
- 不要手動建立或修改 `.meta` 檔，由 Unity 自動產生。
- 建立新資料夾時，提醒我回到 Unity 讓它產生 meta。
- 每個模組資料夾有各自的 Assembly Definition（`.asmdef`），新增跨模組引用時要告訴我需要調整哪個 asmdef。
