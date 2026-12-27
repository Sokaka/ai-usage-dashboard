# CLI 相容性

本文件列出 AI Usage `1.0.33` 的 CLI 版本要求及實測狀態，並保留歷史版本紀錄。Copilot 使用本機官方 CLI，主包不隨附第三方 CLI。本版完整登入與逐平台真人用量尚待驗證，不沿用前版實測結果。一般安裝與帳號設定請見[使用說明](../使用說明.md)。

本版支援 Claude Code 回報的跨年重置日期，CLI 版本要求維持不變。逐平台狀態見 [1.0.33](#1033)，發布狀態見 [README](../README.md#current-release)。

## 版本要求

版本符合要求後，仍須通過官方來源、簽章與通訊檢查。**排錯基準只供比較，不是唯一支援版本，也不是實測通過的證明。**

| 平台 | 可嘗試的版本 | 排錯基準／SDK 版本 |
| --- | --- | --- |
| Claude | 可辨識的三段式正式版，`>=2.1.169` | 基準 `2.1.169` |
| Codex | 可辨識為官方 `codex-cli x.y.z` 的正式版，排除 `0.0.0` | 基準 `0.144.1` |
| GitHub Copilot | 本機官方 CLI 的三段式正式版，`>=1.0.79` 且 `<2.0.0` | CLI 基準 `1.0.79`／App 固定 SDK `1.0.11` |
| Grok | 通過官方來源檢查後，依實際通訊判斷；版號不同或無法解析不會單獨阻擋 | 基準 `1.0.3` |
| Antigravity | 三段式正式版，`>=1.1.11` 且 `<2.0.0` | 基準 `1.1.11` |

- **Copilot**：`1.0.79` 是 SDK `1.0.11` 的既有配對與起始支援基準；其他 `1.x` 未宣稱實測通過，仍須通過實際 RPC 與帳號驗證。來源限目前 Windows 使用者的 WinGet 標準套件、標準 npm 安裝或 `PATH` 可解析的真正官方 `copilot.exe`；不執行 `.cmd`／`.ps1` wrapper，也不退回舊 App 隨附的 CLI。來源檢查與受保護副本見[技術總覽](TECHNICAL_OVERVIEW.md#github-copilot-串接)。
- **預覽版**：Claude、Codex、Copilot 與 Antigravity 不接受預覽或非標準版號。Grok 的來源、執行與通訊檢查仍須通過。
- **既有 Antigravity 連接**：卡片設定會保留，但正式版不執行 `1.1.7`／`1.1.9` 的舊流程；仍使用這些 CLI 版本時無法取得新用量。請依[使用說明](../使用說明.md#支援平台)更新 CLI，再重新連接。
- **更新影響**：CLI、登入流程、用量格式或官方簽章變更都可能影響相容性。版本範圍不表示未來版本已完成測試。

## 實測紀錄

`未驗證` 或 `待驗證` 表示尚無可追溯的同版成品官方 CLI 登入與用量實測紀錄，不代表已知不相容。安裝測試、離線授權匯出及模擬回應不能代填真人實測結果。

### 1.0.33

App `1.0.33 / sequence 1047`，[source `7df87ca4eea98596893e07dc05c5688c264d8bcf`](https://github.com/Sokaka/ai-usage-dashboard/commit/7df87ca4eea98596893e07dc05c5688c264d8bcf)。Updater 沿用 `1.0.29` 原始成品，來源 `55a09e21f3912c06e7f454958c1cf6e568410606`。SDK `10.0.405`，runtime `10.0.16`。成品與驗證範圍見 [1.0.33 版本說明](releases/1.0.33.md)。

發布前以 Claude Code `2.1.358` 查詢一次，用同一份回應比對 1.0.32 與本機修正版。舊版無法解析兩列週用量的重置時間，修正版兩列均與預期相符，用量百分比一致。 此次僅比對解析器。凍結成品的真人登入與用量尚待驗證。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | `2.1.358`（本機解析比對） | 未重驗 | 發布前比對一次，成品待驗證 |
| Codex | 未以本版成品實測 | 未重驗 | 待驗證 |
| GitHub Copilot | 未以本版成品實測，SDK `1.0.11` | 未重驗 | 待驗證 |
| Grok | 未以本版成品實測 | 未重驗 | 待驗證 |
| Antigravity | 未以本版成品實測 | 未重驗 | 待驗證 |

### 1.0.32

App `1.0.32 / sequence 1046`，[source `e446f371acbf20e954e1fcbe42a69d0da4d743a5`](https://github.com/Sokaka/ai-usage-dashboard/commit/e446f371acbf20e954e1fcbe42a69d0da4d743a5)；Updater 沿用 `1.0.29` 原始 bytes，來源 `55a09e21f3912c06e7f454958c1cf6e568410606`。SDK `10.0.405`、runtime `10.0.16`。新版已安裝，真人刷新失敗分類未驗；未主動重新登入或額外執行 CLI。 成品與安裝驗證見 [1.0.32 版本說明](releases/1.0.32.md)。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 失敗分類未實測 | 未重驗 | 真人失敗分類未驗 |
| Codex | 未以本版成品實測 | 未重驗 | 待驗證 |
| GitHub Copilot | 未實測；SDK `1.0.11` | 未重驗 | 待驗證 |
| Grok | 未以本版成品實測 | 未重驗 | 待驗證 |
| Antigravity | 未以本版成品實測 | 未重驗 | 待驗證 |

### 1.0.31

App `1.0.31 / sequence 1045`，[source `e4934a388f7d7d65c80767943ffab427d36fe223`](https://github.com/Sokaka/ai-usage-dashboard/commit/e4934a388f7d7d65c80767943ffab427d36fe223)；Updater 沿用 `1.0.29` 原始 bytes，來源 `55a09e21f3912c06e7f454958c1cf6e568410606`。SDK `10.0.405`、runtime `10.0.16`。原需重新連接的 Claude 卡片在同一綁定下保留原 email，標示「上次確認」；卡片仍要求連接，未重新登入。新版 App 的既有背景查詢已產生該卡片的登入診斷，格式 allowlist 及 email／私人路徑缺席檢查通過；token 值未另行讀取，未新增查詢。 成品與安裝驗證見 [1.0.31 版本說明](releases/1.0.31.md)。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | `2.1.351`（診斷） | 未重驗；原卡待連接 | 僅驗顯示／診斷；未成功查詢 |
| Codex | 未以本版成品實測 | 未重驗 | 待驗證 |
| GitHub Copilot | 未實測；SDK `1.0.11` | 未重驗 | 待驗證 |
| Grok | 未以本版成品實測 | 未重驗 | 待驗證 |
| Antigravity | 未以本版成品實測 | 未重驗 | 待驗證 |

### 1.0.30

App `1.0.30 / sequence 1044`，[source `7d2be15ebbc637f38bd2883fa2ffbcefeef590c4`](https://github.com/Sokaka/ai-usage-dashboard/commit/7d2be15ebbc637f38bd2883fa2ffbcefeef590c4)；Updater 沿用 `1.0.29` 原始 bytes，來源 `55a09e21f3912c06e7f454958c1cf6e568410606`。SDK `10.0.405`、runtime `10.0.16`。其他四個平台的真人用量與完整登入流程尚待驗證；成品與安裝驗證見 [1.0.30 版本說明](releases/1.0.30.md)。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版成品實測 | 未重驗 | 待驗證 |
| Codex | `0.167.1` | 沿用登入；流程未重驗 | 五卡自然刷新；UI 可用 |
| GitHub Copilot | 未實測；SDK `1.0.11` | 未重驗 | 待驗證 |
| Grok | 未以本版成品實測 | 未重驗 | 待驗證 |
| Antigravity | 未以本版成品實測 | 未重驗 | 待驗證 |

### 1.0.29

`1.0.29 / sequence 1043` 已正式公開為 stable／latest；App 與 Updater 由同一 [source `55a09e21f3912c06e7f454958c1cf6e568410606`](https://github.com/Sokaka/ai-usage-dashboard/commit/55a09e21f3912c06e7f454958c1cf6e568410606) 建置，SDK `10.0.405`、runtime `10.0.16`。2026-12-09 於既有 Windows x64 標準安裝，從 `1.0.28` 的 App 更新按鈕完成線上更新；舊 `1.0.23` Updater 成功交接新版。兩張原本受附加說明格式影響的 Claude 卡片在新 App 自動取得新資料，metrics 與 safety 驗證通過，未重新登入。其他平台及完整登入流程未重驗；見 [1.0.29 版本說明](releases/1.0.29.md)。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | `2.1.337` | 沿用既有登入；登入流程未重驗 | 兩張既有卡片及自動刷新已驗證 |
| Codex | 未以本版成品實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版成品實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版成品實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版成品實測 | 未驗證 | 未驗證 |

### 1.0.28

本表對應 `1.0.28 / sequence 1042`；已正式公開為 stable／latest，沿用同一組凍結成品。[App source `206d48cd2b095ee3ce0a636e561cb321efca56a1`](https://github.com/Sokaka/ai-usage-dashboard/commit/206d48cd2b095ee3ce0a636e561cb321efca56a1)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/42770678796/attempts/1) run `42770678796` attempt `1`，Release ID `440031730`。Updater 沿用前版 `1.0.27` 交付的 `1.0.23` Updater 原始 bytes，未重新建置、重簽或替換；[Updater source `9316a9aa47e05795bc15d81bc257644a9f627089`](https://github.com/Sokaka/ai-usage-dashboard/commit/9316a9aa47e05795bc15d81bc257644a9f627089)。SDK 固定為 `8.0.427`、內附 runtime 為 `8.0.33`。CLI 版本要求維持不變；完整結果見 [1.0.28 版本說明](releases/1.0.28.md)。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版成品實測 | 未驗證 | 未驗證 |
| Codex | 未以本版成品實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版成品實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版成品實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版成品實測 | 未驗證 | 未驗證 |

修正新版 Grok CLI 使用 `X Corp.` 簽章者後，被誤判為需要安裝或更新的問題。同時接受 `X Corp.` 與原有 `X.AI LLC` 的精確 CN，仍要求有效 Authenticode 簽章，並保留官方來源、路徑、ACL、檔案鎖定及帳號綁定檢查。

合成回歸涵蓋新舊簽章者、CN 大小寫與引號格式，以及相似名稱、組織欄位假冒、缺少 CN、複合 CN 與無效簽章的拒絕；這些案例不代表新舊 Grok CLI 均已完成真人登入或用量查詢驗收。

本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、實際 UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

### 1.0.27

本表對應 `1.0.27 / sequence 1041`；已正式公開為 stable／latest，沿用同一組凍結成品。[App source `e927c6992baf5599b91256d8dceb79750e0d4ed3`](https://github.com/Sokaka/ai-usage-dashboard/commit/e927c6992baf5599b91256d8dceb79750e0d4ed3)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41820057716/attempts/1) run `41820057716` attempt `1`，Release ID `433825923`。Updater 沿用前版 `1.0.26` 交付的 `1.0.23` Updater 原始 bytes，未重新建置、重簽或替換；[Updater source `9316a9aa47e05795bc15d81bc257644a9f627089`](https://github.com/Sokaka/ai-usage-dashboard/commit/9316a9aa47e05795bc15d81bc257644a9f627089)。SDK 固定為 `8.0.427`、內附 runtime 為 `8.0.33`。CLI 版本要求維持不變；完整結果見 [1.0.27 版本說明](releases/1.0.27.md)。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版成品實測 | 未驗證 | 未驗證 |
| Codex | 未以本版成品實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版成品實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版成品實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版成品實測 | 未驗證 | 未驗證 |

合成回歸涵蓋 `credential_expires_at` 缺省、合法時區時間、過去日期、錯誤型別與日期、重複欄位，以及加入 metadata 後仍拒絕非零用量及不安全欄位。保留 `safety_stops`、`fallback_credit: null` 與舊版回應格式；這些合成案例不表示 Claude Code `2.1.318` 已完成真人驗收。

本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、實際 UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

### 1.0.26

本表對應 `1.0.26 / sequence 1040`，發布狀態：已正式公開為 stable／latest，沿用同一組凍結成品。[App source `204526e868acf85b9018e2991e95a16f0ab88705`](https://github.com/Sokaka/ai-usage-dashboard/commit/204526e868acf85b9018e2991e95a16f0ab88705)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41376341387/attempts/1) run `41376341387` attempt `1`，Release ID `431005985`。App 為 `1.0.26`；Updater 沿用前版 `1.0.25` 交付、最初由 `v1.0.23` 發布的 `1.0.23` Updater 原始 bytes，未重新建置、重簽或替換，[Updater source `9316a9aa47e05795bc15d81bc257644a9f627089`](https://github.com/Sokaka/ai-usage-dashboard/commit/9316a9aa47e05795bc15d81bc257644a9f627089)。SDK `8.0.427`、內附 runtime `8.0.33`。 CLI 版本要求維持不變；完整結果見 [1.0.26 版本說明](releases/1.0.26.md)。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版成品實測 | 未驗證 | 未驗證 |
| Codex | 未以本版成品實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版成品實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版成品實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版成品實測 | 未驗證 | 未驗證 |

- Claude 卡片已有用量資料時，非 Ultra 方案均保留 5 小時用量列：缺值顯示「未提供／Not provided」，來源回傳 0% 時保留，缺少重置資訊時顯示「未提供重置時間／Reset time not provided」。
- Ultra 維持原顯示條件；完全沒有用量資料時不補列。週用量、原始 snapshot／快取、帳號綁定與安全檢查維持；不增加 CLI／API 查詢。
- 合成回歸涵蓋非 Ultra 方案（Team／Max／Pro／未知）缺少或回傳 0% 的 5 小時用量、Ultra 原顯示規則、只有一般用量資料、完全無用量資料、Ready／Stale、中英往返切換、已使用／剩餘切換，以及原始 snapshot／metric 保留與其他 provider 不受影響。 本機結果：首次完整測試 4,828 passed／1 failed／0 skipped；多卡刷新測試仍用摘要百分比等待實際 metric，新增缺值提示列後造成逾時。修正為按 metric 核對後，Release 建置 0 warnings／errors，完整測試 4,829 passed／0 failed／0 skipped；同 source CI：Release 建置 0 warnings／errors，完整測試 4,829 passed／0 failed／0 skipped；正式匿名下載驗簽：六件原凍結成品及 latest feed 已透過無 token／cookie 的 client 匿名下載並核對通過。

本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、實際 UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

### 1.0.25

本表對應已公開的 `1.0.25 / sequence 1039`；[App source `0adbde0bc32d1bc1e56c3a60e5eb401fe548cdee`](https://github.com/Sokaka/ai-usage-dashboard/commit/0adbde0bc32d1bc1e56c3a60e5eb401fe548cdee)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41181464205/attempts/1) run `41181464205` attempt `1`，Release ID `429793009`。App 為 `1.0.25`；Updater 沿用前版 `1.0.24` 交付、最初由 [v1.0.23](releases/1.0.23.md) 發布的 `1.0.23` 原始 bytes，[Updater source `9316a9aa47e05795bc15d81bc257644a9f627089`](https://github.com/Sokaka/ai-usage-dashboard/commit/9316a9aa47e05795bc15d81bc257644a9f627089)。SDK `8.0.427`、內附 runtime `8.0.33`。 原始訂閱分類、綁定與 CLI 版本要求不變；完整結果見 [1.0.25 版本說明](releases/1.0.25.md)。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版成品實測 | 未驗證 | 未驗證 |
| Codex | 未以本版成品實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版成品實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版成品實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版成品實測 | 未驗證 | 未驗證 |

- 修正 Claude `/usage` 合法回應只有週用量時，卡片被判定為版本不相容的問題；仍須有全模型週用量，格式或安全檢查失敗時繼續拒絕。
- Ultra 沒有回傳 5 小時用量時隱藏該列；其他或未知方案顯示「未提供／Not provided」，不補成 0%。週用量正常顯示。
- 已有 5 小時用量的顯示規則維持；卡片摘要、用量列與中英文切換採相同規則。缺值提示只供顯示，不寫入原始 snapshot 或快取，也不參與額度排序。
- 沿用既有 Max 5x／Ultra 20x 辨識、原始訂閱分類、帳號／組織綁定與安全檢查；不增加 CLI 或 API 查詢。

本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、實際 UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

### 1.0.24

本表對應已公開的 `1.0.24 / sequence 1038`；[App source `0668f8a65cb4ac2464947ebe354a34c90792112f`](https://github.com/Sokaka/ai-usage-dashboard/commit/0668f8a65cb4ac2464947ebe354a34c90792112f)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41152381531/attempts/1) run `41152381531` attempt `1`，Release ID `429628482`。App 為 `1.0.24`；Updater 沿用 [v1.0.23](releases/1.0.23.md) 的 `1.0.23` 原始 bytes，[Updater source `9316a9aa47e05795bc15d81bc257644a9f627089`](https://github.com/Sokaka/ai-usage-dashboard/commit/9316a9aa47e05795bc15d81bc257644a9f627089)。SDK `8.0.427`、內附 runtime `8.0.33`。 原始訂閱分類、綁定及 CLI 版本要求不變。完整建置、沿用與下載驗簽結果見 [1.0.24 版本說明](releases/1.0.24.md)。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版成品實測 | 未驗證 | 未驗證 |
| Codex | 未以本版成品實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版成品實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版成品實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版成品實測 | 未驗證 | 未驗證 |

本輪驗證未執行真人登入或用量查詢。App 一般使用、背景刷新、乾淨 Windows 初裝、前一正式版一鍵更新、維護副本核對及 UI／無障礙仍待驗；合成回歸與公開下載驗簽不代替真人驗收。

### 1.0.23

本表對應已公開的 `1.0.23 / sequence 1037`；[source `9316a9aa47e05795bc15d81bc257644a9f627089`](https://github.com/Sokaka/ai-usage-dashboard/commit/9316a9aa47e05795bc15d81bc257644a9f627089)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41140484403) run `41140484403` attempt `1`，Release ID `429564376`。App 與 Updater 均為 `1.0.23`，由同一 source 重新建置；SDK `8.0.427`、內附 runtime `8.0.33`，沒有沿用舊 Updater。 CLI 版本要求維持不變。完整建置、凍結與下載驗簽結果見 [1.0.23 版本說明](releases/1.0.23.md)。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版成品實測 | 未驗證 | 未驗證 |
| Codex | 未以本版成品實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版成品實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版成品實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版成品實測 | 未驗證 | 未驗證 |

本輪驗證未執行真人登入或用量查詢。App 一般使用、背景刷新、乾淨 Windows 初裝、既有標準安裝一鍵更新、維護副本交接與 UI／無障礙仍待驗；合成回歸與公開下載驗簽不代替真人驗收。

### 1.0.22

本表對應已公開的 `1.0.22 / sequence 1036`；[source `5d2051a52c84eefe631ad025fb4bc0028e02cb30`](https://github.com/Sokaka/ai-usage-dashboard/commit/5d2051a52c84eefe631ad025fb4bc0028e02cb30)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/39900394124/attempts/1) run `39900394124` attempt `1`，Release ID `421452495`。App 與 Updater 均為 `1.0.22`，由同一 source 重新建置；SDK `8.0.426`、內附 runtime `8.0.32`，沒有沿用舊 Updater。CLI 版本要求維持不變。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版成品實測 | 未驗證 | 未驗證 |
| Codex | 未以本版成品實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版成品實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版成品實測 | 未驗證 | 未驗證 |
| Antigravity | 凍結 production DLL＋CLI `1.4.6` | 未重驗登入 | 單次受控查詢通過；此用量驗證未啟動 App executable |

本版明確支援可選的 `gemini-argon-wtu-weekly` 群組，保留原有兩組格式、四個顯示項目與全部安全檢查。候選前的修正版 DLL 已完成一次 `1.4.5` 查詢與零活動驗證；不將這項 source probe 沿用為本版成品結果。

[同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/39899773462/attempts/1) 與[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/39900394124/attempts/1)已通過建置與完整合成回歸；六件原凍結成品已透過無 token／cookie 的 client 匿名下載；Release／latest／tag source、asset ID／名稱／大小／SHA256、三份 canonical sidecar、production public trust feed 簽章及 latest feed bytes 均核對通過。六件合計 `107015000` bytes；沒有重建、重簽或替換資產。

凍結 production DLL 搭配真實 AGY CLI `1.4.6` 的單次受控用量查詢通過；版本探查與用量查詢各一次，取得原有四個用量項目，程序正常結束、stderr 為空，conversation／turn／所有 token 零值檢查通過。凍結 DLL SHA256 為 `49b99d605d4cf597b5bb6d2043aad48a6f734f8fb2f80f0e668be7660322182c`。此用量驗證未啟動 App executable，未重驗登入；此 DLL＋CLI smoke 不代表 App 端到端驗收。

self-contained App 的一般啟動與使用流程、AGY 真人登入與背景刷新、UI／無障礙、乾淨 Windows 初裝及既有標準安裝的一鍵線上更新仍待驗。其他四個 provider 的正式成品真人登入／用量與背景刷新亦待驗。DLL＋CLI smoke、合成回歸、建置與下載驗證不代替 App 端到端及實機安裝驗收。

內容與成品資料見 [1.0.22 版本說明](releases/1.0.22.md)。

### 1.0.21

本表對應已公開的 `1.0.21 / sequence 1035`；[source `959b12a3513296ba6e6817e09303ad80cf829622`](https://github.com/Sokaka/ai-usage-dashboard/commit/959b12a3513296ba6e6817e09303ad80cf829622)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/38373002648/attempts/1) run `38373002648` attempt `1`，Release ID `411485065`。Updater 沿用前一正式版 `v1.0.20` 交付的 `1.0.18` 原始 bytes，CLI 版本要求維持不變。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 問題診斷觀察 `2.1.296`；未以本版成品實測 | 未以本版成品驗證 | 未以本版成品驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

本次修正保留來源 ACL 安全時直接執行原始 Claude EXE；只有來源 ACL 不符合規則時，才改用 system-volume root 下目前使用者專用的受保護副本。合成 ACL 回歸涵蓋來源與舊 profile 副本上層有額外修改權限、新位置的副本及 cache 重用、原檔內容與 ACL 保留，以及新副本上層不安全時拒絕。

[同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/38372264365/attempts/1) 與[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/38373002648/attempts/1)各自通過 Release 建置，均為 0 warnings／errors、完整測試 4,634 passed／0 failed／0 skipped，production line coverage 74.93%（50,216／67,015，門檻 70%）。六件凍結成品的公開匿名下載、sidecar、stable feed 簽章與 latest feed bytes 核對通過。這些結果不代表官方 CLI 登入或用量查詢通過。

回報問題的成員電腦、Claude Code `2.1.296` 的真人登入／用量／背景更新，以及其他四個 provider 的真人登入／用量，都尚未以本版成品驗證。乾淨 Windows 安裝、既有標準安裝的一鍵線上更新與安裝後 UI／無障礙亦待驗。內容及發布狀態見 [1.0.21 版本說明](releases/1.0.21.md)。

### 1.0.20

本表對應已公開的 `1.0.20 / sequence 1034`；[source `d618a2680a6d0be6afcc7b25b231bcd768c0b030`](https://github.com/Sokaka/ai-usage-dashboard/commit/d618a2680a6d0be6afcc7b25b231bcd768c0b030)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/37557317791/attempts/1) run `37557317791` attempt `1`，Release ID `405283920`。 同 source Windows CI、候選完整測試與凍結成品均已驗證；Claude 最低版本仍為 `2.1.169`，其他 CLI 要求沿用上表。Updater 沿用 `v1.0.19` 交付的 `1.0.18` 原始 bytes。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | source probe 使用 `2.1.292`；尚未以正式成品實測 | 未以本版成品驗證 | source probe 讀取三個額度項目；正式成品待驗 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

2026-10-07 候選前依 App 參數受控執行 Claude Code `2.1.292` `/usage`；修正後讀取三個額度項目，回應宣告 model turn、input／output token 與 cost 均為零，root `safety_stops` 為零、`usage.fallback_credit` 為 `null`。這是 source probe，未使用本版正式成品，也未重驗登入、背景更新或舊版 CLI 的真人查詢。

合成回歸保留 `2.1.285`、`2.1.185`、`2.1.169` 的舊格式，並涵蓋 root `safety_stops` 缺省、精確零值與不安全值拒絕；不表示這些 CLI 版本均完成真人驗收。

本版成品的 Claude Code `2.1.292` 真人登入、額度顯示、背景更新及舊版 CLI 的真人查詢仍待驗。乾淨 Windows 安裝、既有標準安裝的一鍵線上更新、安裝後 UI／無障礙，以及其他四個 provider 的真人登入／用量亦未以本版成品完成。匿名下載、簽章與合成回歸不代替這些實機驗收。 內容與六件正式成品資料見 [1.0.20 版本說明](releases/1.0.20.md)。

### 1.0.19

本表對應已公開的 `1.0.19 / sequence 1033`；[source `c562db0db0965a1e040eb8f0d82610e5f7e9b43e`](https://github.com/Sokaka/ai-usage-dashboard/commit/c562db0db0965a1e040eb8f0d82610e5f7e9b43e)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36639029950/attempts/1) run `36639029950` attempt `1`，Release ID `399573497`。同 source Windows CI、候選完整測試及凍結成品均已驗證；Claude 最低版本仍為 `2.1.169`，其餘 CLI 版本要求沿用上表。Updater 沿用已簽署的 `v1.0.18` 原始 bytes。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版成品實測；候選前觀察 `2.1.285` | 未以本版成品驗證 | 未以本版成品驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

2026-09-30 曾以已登入且通過簽章檢查的 Claude Code `2.1.285`，依 App 參數受控執行一次 `/usage`。回應宣告 model turn、token 與 cost 均為零，`usage.fallback_credit` 為 `null`；可見文字只有訂閱提示，沒有額度數字。這是候選成品之前的回應格式觀察，不是本版 App 的登入、額度顯示或背景更新驗收。合成回歸已加入 `2.1.285` 新欄位與 `2.1.185`、`2.1.169` 舊格式；不表示這些 CLI 版本都已完成真人實測。正式成品的六件匿名下載、sidecar 與 feed 簽章核對通過，亦不代替真人 CLI 或安裝驗收。內容與待驗範圍見 [1.0.19 版本說明](releases/1.0.19.md)。

### 1.0.18

本表對應已公開的 `1.0.18 / sequence 1032`；[source `137f8718e9efdfaa46b3d20b53984fc1a8c667ff`](https://github.com/Sokaka/ai-usage-dashboard/commit/137f8718e9efdfaa46b3d20b53984fc1a8c667ff)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36516000991/attempts/1) run `36516000991` attempt `1`，Release ID `398796172`。App 與新版 Updater 均為 `1.0.18`，由同一 source 建置；沒有沿用舊 Updater。 CLI 版本要求沿用上表，App 固定 Copilot SDK `1.0.11`。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 未驗證 | 未驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

本版的同 source Windows CI、正式候選、六件公開下載、App 資源與正式 Updater 合成語系檢查已完成。乾淨安裝、App 按鈕更新、維護 Updater／Windows 登錄交接、安裝後 UI 及五平台真人 CLI 仍待驗；隔離程序 fixture 不代替官方舊 Updater 的線上更新 E2E。

本版修正 Updater 的語系提示，保留既有 provider 協定與 CLI 要求。舊 Updater 首次交接的中文完成提示限制及本版驗證範圍見 [1.0.18 版本說明](releases/1.0.18.md)。

### 1.0.17

本表對應已公開的 `1.0.17 / sequence 1031`；[source `8b45ee81b16bea6e387489e576323cfeb8bd32e6`](https://github.com/Sokaka/ai-usage-dashboard/commit/8b45ee81b16bea6e387489e576323cfeb8bd32e6)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36508603265/attempts/1) run `36508603265` attempt `1`，Release ID `398757069`。App 來自本次 source，Updater 沿用 `v1.0.16` 已簽署的 `1.0.16` 原始 bytes，source [`ec810d852b5ff93adfd2cc039008e0d1ba3c4771`](https://github.com/Sokaka/ai-usage-dashboard/commit/ec810d852b5ff93adfd2cc039008e0d1ba3c4771)。CLI 版本要求沿用上表，App 固定 Copilot SDK `1.0.11`。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 未驗證 | 未驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

本版修正卡片警示的英文翻譯及重複自動重試提示，保留未知診斷與 CLI 版本資訊。完整 SHA 的 CI、正式候選、公開下載及同包合成警示檢查已完成，安裝與真人實測仍待驗；一般合成回歸不代替真人登入、用量、背景更新、App 線上更新或完整 UI／無障礙驗收。內容見 [1.0.17 版本說明](releases/1.0.17.md)。

### 1.0.16

本表對應已公開的 `1.0.16 / sequence 1030`；[source `ec810d852b5ff93adfd2cc039008e0d1ba3c4771`](https://github.com/Sokaka/ai-usage-dashboard/commit/ec810d852b5ff93adfd2cc039008e0d1ba3c4771)，Release ID `398675153`。[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36491733896/attempts/1) run `36491733896` attempt `1` 建置並凍結 App 與新版 Updater；六件原凍結 bytes、sidecars、公開匿名下載與 production public trust feed 簽章已核對。CLI 版本要求沿用上表，App 固定 Copilot SDK `1.0.11`。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 未驗證 | 未驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

本版增加 English／繁體中文介面與語系設定匯入匯出，保留既有 provider 協定、帳號隔離及原始用量。完整 SHA 的 CI、正式候選與公開下載已驗證；安裝與真人實測仍待完成。一般合成回歸不代替真人登入、用量、背景更新、App 線上更新或完整 UI／無障礙驗收。內容及回退限制見 [1.0.16 版本說明](releases/1.0.16.md)。

### 1.0.15

本表只對應 `1.0.15 / sequence 1029`（[source `605e765d16e75bb37afd15843ea8349cc1187fb0`](https://github.com/Sokaka/ai-usage-dashboard/commit/605e765d16e75bb37afd15843ea8349cc1187fb0)）的同一組正式公開凍結成品。原始建置為 [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36415082312/attempts/1) attempt 1；Release ID `398185364`。本版沿用 `v1.0.14` 正式版中的 `1.0.12` Updater 原始 bytes，source [`1f7dfa10c606e500096f7af3472ee3277a94615a`](https://github.com/Sokaka/ai-usage-dashboard/commit/1f7dfa10c606e500096f7af3472ee3277a94615a)。CLI 版本要求沿用上表，App 固定 Copilot SDK `1.0.11`。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 未驗證 | 未驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

本版改善展開浮窗的排版與操作回饋；`1.0.14` 已發布的每卡背景週期、已綁定卡片提早顯示與服務內排隊仍沿用。五個平台的真人登入、用量查詢、背景更新、取消與失敗處理，以及基準與最新正式 CLI 的逐版實測，均尚未以本版完成。

[同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36414232487)：Release 建置與完整測試（4,393 passed／0 failed／0 skipped）通過，production line coverage 74.36%（48,895／65,755，門檻 70%）。[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36415082312/attempts/1) attempt 1：Release 建置與完整測試（4,393 passed／0 failed／0 skipped）通過，production line coverage 74.36%（48,895／65,755，門檻 70%），並在同一 attempt 簽署及凍結六件成品。

正式公開後已匿名下載六件原凍結成品，前後核對同一 Release／latest／tag target、asset ID／名稱／大小／SHA256、三份 sidecar 與 latest stable feed `1963` bytes／SHA256 `ef339f3e8a9a6dc9412e84366cc89b23b1c226e16989228b16a387f4458ba09b`；production public trust 對 RSA-PSS-SHA256 驗簽通過，六件合計 `106808780` bytes。

一般 CI、合成回歸、WPF 布局、匿名下載與驗簽，以及歷史真人結果，不代替本表的真人登入、用量、乾淨 Windows 安裝、App 一鍵線上更新或完整 UI／無障礙驗收。功能與驗證範圍見 [1.0.15 版本說明](releases/1.0.15.md)。

### 1.0.14

本表只對應 `1.0.14 / sequence 1028`（[source `15cf33aa20c029003e9fa43f282e63d34d71cb3b`](https://github.com/Sokaka/ai-usage-dashboard/commit/15cf33aa20c029003e9fa43f282e63d34d71cb3b)）的同一組正式公開成品。原始建置為 [run `36388741696` attempt 1](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36388741696/attempts/1)，Release ID `398013563`；本版沿用 `v1.0.13` 的 `1.0.12` Updater 原始 bytes。CLI 版本要求沿用上表，App 固定 Copilot SDK `1.0.11`。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 未驗證 | 未驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測 | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

本版調整背景排程，以及 Claude、Codex、Copilot 查詢期限的起算位置；受影響的真人背景更新、排隊、取消與失敗處理仍待驗證。[同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36387172532)及[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36388741696/attempts/1) attempt 1 均通過 Release 建置（0 warnings／0 errors）、完整測試（4,368 passed／0 failed／0 skipped）與 production line coverage 74.35%（48,810／65,645）；候選由同一 attempt 簽署、驗證及凍結六件成品。

正式公開後已匿名下載六件原凍結成品，核對 Release／asset 身分、大小、SHA256、三份 sidecar 與 latest stable feed bytes，production public trust 驗簽通過。

一般 CI、合成回歸、安裝測試、匿名下載與驗簽以及歷史真人結果，不代替本表的真人登入、用量或 App 一鍵線上更新實測。功能與驗證範圍見 [1.0.14 版本說明](releases/1.0.14.md)。

### 1.0.13

本表只對應 `1.0.13 / sequence 1027`（[source `f98b36cc9efd78b6ae2a7cf38956241f1690aef8`](https://github.com/Sokaka/ai-usage-dashboard/commit/f98b36cc9efd78b6ae2a7cf38956241f1690aef8)）的同一組正式公開成品。本版沿用前一正式版已簽署的 `1.0.12` Updater 原始 bytes；上列 CLI 版本要求仍適用。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 未驗證 | 未驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

[同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36232019499) 已通過 Release 建置（0 warnings／0 errors）、完整測試（4,320 passed／0 failed／0 skipped）與 production line coverage 74.27%（48,540／65,360）。[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36232360073/attempts/1) attempt 1 亦通過相同測試數與覆蓋率，並簽署凍結六件成品；公開後匿名下載六件原成品，sidecar 與 latest stable feed 的 production public trust 簽章驗證通過。這些結果不代替乾淨 Windows 初裝、真人 CLI 登入與用量查詢、舊 Updater 交接或 App 一鍵線上更新；先前版本的實測不沿用為本版結果。成品與發布驗證範圍見 [1.0.13 版本說明](releases/1.0.13.md)。

### 1.0.12

本表只對應 `1.0.12 / sequence 1026`（[source `1f7dfa10c606e500096f7af3472ee3277a94615a`](https://github.com/Sokaka/ai-usage-dashboard/commit/1f7dfa10c606e500096f7af3472ee3277a94615a)）的同一組正式公開成品。本版建置新的 `1.0.12` Updater；上列 CLI 版本要求仍適用。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 未驗證 | 未驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

[同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36222460207) 與[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36222763387/attempts/1) 均通過。候選 Release 建置 0 warnings／0 errors、完整自動測試 4,320 passed／0 failed／0 skipped，production line coverage 74.27%（48,540／65,360）；同一個 attempt 簽署、驗證並凍結六件成品。正式公開後已匿名下載六件原凍結成品，核對 Release 與 asset 身分、大小、SHA256、三份 sidecar、stable feed 簽章及 latest feed bytes。這些結果不代替乾淨 Windows 的首次安裝條款接受／拒絕、真實 CLI 登入與用量查詢或 App 一鍵線上更新；先前版本的實測不沿用為本版結果。成品與發布驗證範圍見 [1.0.12 版本說明](releases/1.0.12.md)。

### 1.0.11

本表只對應 `1.0.11 / sequence 1025`（[source `ce5ad8512a364b676e169eb61de508bd90d5b747`](https://github.com/Sokaka/ai-usage-dashboard/commit/ce5ad8512a364b676e169eb61de508bd90d5b747)）的同一組正式公開成品。本版沿用已簽署的 `1.0.8` Updater 原始 bytes；上列 CLI 版本要求仍適用。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 未驗證 | 未驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

[同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36217678379) 與[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36218285497) attempt 1 已通過。候選 Release 建置 0 warnings／0 errors、完整自動測試 4,320 passed／0 failed／0 skipped，production line coverage 74.26%（48,540／65,361）；同一個 attempt 簽署、驗證並凍結六件成品。正式公開後已匿名下載六件原凍結成品，核對 Release 與 asset 身分、大小、SHA256、三份 sidecar、stable feed 簽章及 latest feed bytes。這些結果不代替實際 CLI 登入、用量查詢、安裝或 App 按鈕的 signed online update；先前版本的實測不沿用為本版結果。成品與發布驗證範圍見 [1.0.11 版本說明](releases/1.0.11.md)。

### 1.0.10

本表只對應 `1.0.10 / sequence 1024`（[source `79c0cae673078d74f92ef84f82f6ea316f707363`](https://github.com/Sokaka/ai-usage-dashboard/commit/79c0cae673078d74f92ef84f82f6ea316f707363)）的同一組正式公開成品。本版沿用已簽署的 `1.0.8` Updater 原始 bytes；上列 CLI 版本要求仍適用。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 未驗證 | 未驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

[同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36104797457) 與[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36105323919) attempt 1 已通過。候選 Release 建置 0 warnings／0 errors、完整自動測試 4,286 passed／0 failed／0 skipped，production line coverage 74.49%（48,346／64,901）；同一個 attempt 簽署、驗證並凍結六件成品。正式公開後已匿名下載六件原凍結成品，核對 Release 與 asset 身分、大小、SHA256、三份 sidecar、stable feed 簽章及 latest feed bytes。這些結果不代替實際 CLI 登入、用量查詢、安裝或 App 按鈕的 signed online update；先前版本的實測不沿用為本版結果。成品與發布驗證範圍見 [1.0.10 版本說明](releases/1.0.10.md)。

### 1.0.9 歷史正式版

本表只對應 `1.0.9 / sequence 1023`（[source `51d7cfd5d6ef31775b862967afc95a20223a5774`](https://github.com/Sokaka/ai-usage-dashboard/commit/51d7cfd5d6ef31775b862967afc95a20223a5774)）的同一組凍結成品。本版 App 的 `src/` 與 `1.0.8` 相同，沿用 `1.0.8` 的 Updater 原始 bytes；這不代表舊版與最新版官方 CLI 已經以本版實測。上列 CLI 版本要求仍適用。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 未驗證 | 未驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

[同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36022467564) 與[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36023166191) attempt 1 已通過。候選 Release 建置 0 warnings／0 errors、完整自動測試 4,262 passed／0 failed／0 skipped，production line coverage 74.46%（48,278／64,841）；同一個 attempt 簽署、驗證並凍結六件成品。正式公開後已匿名下載六件原凍結成品，核對 asset identity、大小、SHA256、sidecar、stable feed 簽章及 latest feed bytes。這些結果不代替實際 CLI 登入、用量查詢、安裝或 signed online update；先前版本的實測不沿用為本版結果。成品與發布驗證範圍見 [1.0.9 版本說明](releases/1.0.9.md)。

### 1.0.8 歷史正式版

本表對應 `1.0.8 / sequence 1022`（[source `2241852d355767f2922a0e933b7c29d294e3ef00`](https://github.com/Sokaka/ai-usage-dashboard/commit/2241852d355767f2922a0e933b7c29d294e3ef00)）。上列 CLI 版本要求仍適用。Codex 舊版僅回傳可用次數、較新版回傳逐券狀態與到期時間，以及 Claude 新舊格式已有合成回歸測試；舊 Codex 回應仍顯示次數，不推測逐券資料或到期時間。這些測試不等於以舊版或最新版官方 CLI 對本版完成實測。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 未驗證 | 未驗證 |
| Codex | 未以本版實測 | 未驗證 | 未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 未驗證 | 未驗證 |
| Grok | 未以本版實測 | 未驗證 | 未驗證 |
| Antigravity | 未以本版實測 | 未驗證 | 未驗證 |

[同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/35980432912) 與[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/35981500721) attempt 1 已通過。候選 Release 建置 0 warnings／0 errors、完整自動測試 4,257 passed／0 failed／0 skipped，production line coverage 74.47%（48,286／64,841）；同一個 attempt 簽署、驗證並凍結六件成品。正式公開後已匿名下載六件原凍結成品，核對 asset identity、大小、SHA256、sidecar 與 stable feed 簽章。這些結果不代替實際 CLI 登入、用量查詢、安裝或 signed online update；先前 `1.0.7` 的 AGY runtime 結果也不沿用為本版結果。成品與發布驗證範圍見 [1.0.8 版本說明](releases/1.0.8.md)。

### 1.0.7

本表對應 `1.0.7 / sequence 1021`（[source `c4ad25f41e973b508583252945aafa05572a4299`](https://github.com/Sokaka/ai-usage-dashboard/commit/c4ad25f41e973b508583252945aafa05572a4299)）。五個平台的串接與上列 CLI 版本要求仍在；只有 AGY 在既有登入下完成同一組 exact frozen candidate 的實際 `/usage` runtime smoke，登入流程與其他平台仍未驗證。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| Codex | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 暫緩，未驗證 | 暫緩，未驗證 |
| Grok | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| Antigravity | 已核准且具有效簽章的官方 `agy.exe`；版號未另記錄 | 沿用既有登入，未驗證登入流程 | Portable 與 canonical 啟動均取得新的 4-metric snapshot |

[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/35857959043) attempt 1 的 Release 建置為 0 warnings／0 errors、完整自動測試 4,208 項通過，production line coverage 74.39%；同一個 attempt 簽署、驗證並凍結六件成品。同一 exact candidate 已完成 WithSecure 掃描、portable／canonical 啟動與既有標準安裝的 `apply-local`；AGY runtime 只觀察到官方 `agy.exe` 直接 child，沒有 shell、standalone Setup／Capture helper 或舊 status line。正式公開後另以匿名 client 下載六件原凍結成品，核對 tag target、asset identity、大小、SHA256、sidecar 與 stable feed 簽章。這些結果不代替 AGY 登入流程、其他 provider 真人驗收、signed online update、乾淨 Windows 安裝或完整 UI／無障礙驗收。成品與發布驗證範圍見 [1.0.7 版本說明](releases/1.0.7.md)。

### 1.0.6 歷史正式版

本表對應 `1.0.6 / sequence 1020`（[source `abbcb67bebdd5e97e4414e66ed5329518b0a15b3`](https://github.com/Sokaka/ai-usage-dashboard/commit/abbcb67bebdd5e97e4414e66ed5329518b0a15b3)）。五個平台的串接與上列 CLI 版本要求仍在，但沒有這六件正式成品的真人登入或用量查詢實測紀錄。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| Codex | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 暫緩，未驗證 | 暫緩，未驗證 |
| Grok | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| Antigravity | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |

[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/35752107845) attempt 2 的 Release 建置為 0 warnings／0 errors、完整自動測試 4,307 項通過，production line coverage 75.09%；同一個 attempt 簽署、驗證並凍結六件成品。2026-09-23 已將 exact candidate 以 `apply-local` 套用至既有標準安裝，核對完整 payload、維護 Updater、交易、登錄與捷徑，並完成四個停靠角的展開首幀取樣及四個一般主題的收合按鈕／捲動條檢查。正式公開後另以匿名 client 下載六件原凍結成品，核對 tag target、asset identity、大小、SHA256、sidecar 與 stable feed 簽章。這些結果不代替 signed online update、乾淨 Windows 安裝、High Contrast／多螢幕／完整無障礙或真人 provider 驗收。成品與發布驗證範圍見 [1.0.6 版本說明](releases/1.0.6.md)。

### 1.0.5 正式版

本表對應 `1.0.5 / sequence 1019`（[source `9f3a77a6cb340eb7ea5a89398bb8f774fce8a2dc`](https://github.com/Sokaka/ai-usage-dashboard/commit/9f3a77a6cb340eb7ea5a89398bb8f774fce8a2dc)）。五個平台的串接與上列 CLI 版本要求仍在，但沒有這六件正式成品的真人登入或用量查詢實測紀錄。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| Codex | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 暫緩，未驗證 | 暫緩，未驗證 |
| Grok | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| Antigravity | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |

[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/35698661125) 的 Release 建置為 0 warnings／0 errors、完整自動測試 4,305 項通過；這些結果不代替真人 CLI 或 provider 驗收。正式 `1.0.5` Updater 已在既有標準安裝上，將本機預覽版更新為正式版並重新啟動 App；這項安裝結果也不代替真人 provider 驗收。先前版本的受控 Claude 查詢、Copilot 診斷及合成版本的 App 更新 E2E，均不改列為本版結果。成品與發布驗證範圍見[實作與驗證清單](../IMPLEMENTATION_CHECKLIST.md#105-歷史正式版)。

### 1.0.4 正式版

本表對應 `1.0.4 / sequence 1018`（[source `4fa5b3c578c2e9a8bd22f53ff72a8ef8b91d200b`](https://github.com/Sokaka/ai-usage-dashboard/commit/4fa5b3c578c2e9a8bd22f53ff72a8ef8b91d200b)）。五個平台的串接與上列 CLI 版本要求仍在，但沒有這六件正式成品的真人登入或用量查詢實測紀錄。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| Codex | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| GitHub Copilot | 未以本版實測；App 固定 SDK `1.0.11` | 暫緩，未驗證 | 暫緩，未驗證 |
| Grok | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| Antigravity | 未以本版實測 | 暫緩，未驗證 | 暫緩，未驗證 |

[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/35682687386) 的 Release 建置為 0 warnings／0 errors、完整自動測試 4,304 項通過；這些結果不代替真人 CLI 或 provider 驗收。先前 `1.0.3` 的受控 Claude 查詢與 Copilot 診斷，以及合成版本的 App 更新 E2E，均不改列為本版結果。成品與發布驗證範圍見[實作與驗證清單](../IMPLEMENTATION_CHECKLIST.md#104-歷史正式版)。

### 1.0.3 正式版

本表對應 `1.0.3 / sequence 1017`（[source `0b7a5d922e56b9590370d776a99642d5dd671b2c`](https://github.com/Sokaka/ai-usage-dashboard/commit/0b7a5d922e56b9590370d776a99642d5dd671b2c)），保留該版候選的逐平台實測紀錄。五個平台均已實作串接，所依賴的上游介面成熟度各異；一般真人驗收仍暫緩，Claude／Copilot 的受控查證不列為整項通過。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | CLI `2.1.270`；2026-09-14 受控查詢 | 沿用既有登入，未驗證登入流程 | 3 次 `/usage` 成功；未隔離背景更新，未列為完整驗收 |
| Codex | 未實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| GitHub Copilot | CLI `1.0.82`／SDK `1.0.11`；2026-09-14 受控診斷與先前修正版觀察 | 暫緩，未驗證 | 先前修正版畫面觀察正常；exact candidate 未逐欄核對或執行真人驗收 |
| Grok | 未實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| Antigravity | 未實測 | 暫緩，未驗證 | 暫緩，未驗證 |

`1.0.3` 改以不讀取回應 token 的 reader 處理新舊訂閱格式，SDK 仍固定 `1.0.11`，host／login／billing 驗證與 CLI 支援範圍維持不變；設計見[技術總覽](TECHNICAL_OVERVIEW.md#額度匯入與清理)。候選 workflow 的 Release 建置為 0 warnings／0 errors，完整自動測試 4,115 項全部通過，包含 SDK 記憶體 RPC、新舊合成回應及帳號／快取相容性；這些測試不代替真實 CLI 或 provider 驗收。

2026-09-14 使用已登入的 Claude Code `2.1.270`，依 App 的安全參數執行 3 次 `/usage`。三次 result envelope 均回報 0 turns、0 cost、0 token 與 0 model usage；10.5 秒後的可見用量百分比未變，52.3 秒後兩個額度視窗各增加 1 個百分點。當時 App 仍在背景更新，也無法排除帳號的其他活動，因此不能將增幅歸因於特定一次查詢，也不能宣稱查詢保證不影響用量。這項受控查證沒有重新登入或透過候選 App 完成真人驗收。

先前相同 Copilot 功能的 `1.0.3-local.20260914.1` 已完成本機封裝、安裝內容核對及重新啟動；2026-09-14 使用者回報更新後「看起來有正常了」。該版 exact frozen candidate 也已完成本機離線換版、內容核對及重新啟動。這些結果沒有逐項核對訂閱方案或 AI Credits，也不列為真人 provider 驗收；該版成品的驗證範圍見[實作與驗證清單](../IMPLEMENTATION_CHECKLIST.md#103-歷史正式版)。

後續真人實測仍依[受控驗收規範](../INTERNAL_DISTRIBUTION.md#cli-相容性維護)確認平台、操作與次數。Claude 狀態查詢可能消耗少量 token；啟用 usage credits 時也可能產生額外費用，執行前須先接受這項風險。

### 1.0.2 候選版

本表對應 `1.0.2 / sequence 1016`（[source `ea92eda861a80894b1d8c4d12d0cffd655ff92a7`](https://github.com/Sokaka/ai-usage-dashboard/commit/ea92eda861a80894b1d8c4d12d0cffd655ff92a7)），保留該歷史候選當時的逐平台實測狀態。五個平台皆維持實驗性串接；一般真人驗收暫緩，Copilot 的部分診斷結果不列為整項通過。

| 平台 | CLI 版本紀錄 | 真人登入 | 用量查詢 |
| --- | --- | --- | --- |
| Claude | 未實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| Codex | 未實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| GitHub Copilot | CLI `1.0.82`／SDK `1.0.11`；2026-09-14 受控診斷 | 暫緩，未驗證 | 部分診斷：quota 成功，訂閱解析失敗；完整驗收暫緩 |
| Grok | 未實測 | 暫緩，未驗證 | 暫緩，未驗證 |
| Antigravity | 未實測 | 暫緩，未驗證 | 暫緩，未驗證 |

2026-09-14 的 Copilot 診斷沿用既有憑證，未執行登入。已核對凍結 `1.0.2` App／SDK 與本機 CLI `1.0.82`，GitHub `GET /user` 與 `account.getQuota` 成功；`account.getCurrentAuth` 回應具有訂閱欄位，但省略 token，SDK `1.0.11` 因 `AuthInfoToken` model 的必填 token 而發生 `JsonException`。這會讓原候選顯示 `Premium usage` 並缺少方案。紀錄只保留安全欄位形狀與結果，不包含原始回應或私人帳號資訊。

這個訂閱相容性問題由 `1.0.3` 修正；`1.0.2` 凍結成品保持原件。修正的實作與驗證範圍見 [1.0.3 正式版](#103-正式版)及[實作檢查清單](../IMPLEMENTATION_CHECKLIST.md#copilot-訂閱資訊相容性修正)。

此歷史候選的 CI、安裝與封裝驗證範圍見[實作與驗證清單](../IMPLEMENTATION_CHECKLIST.md#102-歷史候選)，不代填本表；`1.0.0`／`1.0.1` 的歷史結果也不列為 `1.0.2` 通過。

### 1.0.1 候選版

本表對應 `1.0.1 / sequence 1015`（[source `d639a8ad7cc1956c7628ae07037051859e25fe53`](https://github.com/Sokaka/ai-usage-dashboard/commit/d639a8ad7cc1956c7628ae07037051859e25fe53)）。此候選仍使用原隨附 CLI，尚無真人登入／用量實測；已完成的離線安裝與授權匯出不涵蓋 provider 功能，也不適用於改用本機 CLI 的後續候選版。

| 平台 | CLI 版本紀錄 | 登入／用量結果 |
| --- | --- | --- |
| Claude | 未實測 | 未驗證 |
| Codex | 未實測 | 未驗證 |
| GitHub Copilot | 隨附 CLI `1.0.79`／SDK `1.0.11` | 未驗證 |
| Grok | 未實測 | 未驗證 |
| Antigravity | 未實測 | 未驗證 |

`1.0.0` 的 Copilot 部分實測僅供歷史參考，不列為 `1.0.1` 通過。此候選未正式公開，其實測範圍與限制保留於本節。

### 1.0.0 歷史候選

下表對應 `1.0.0` 候選版（[source `8eb14fe`](https://github.com/Sokaka/ai-usage-dashboard/commit/8eb14fe90dc9a1efe520812d45c2dfe513db063c)），僅供歷史參考。

| 平台 | 實測 CLI 版本 | 驗證日期 | 登入／用量結果 |
| --- | --- | --- | --- |
| Claude | 尚未登錄 | — | 待驗證 |
| Codex | 尚未登錄 | — | 待驗證 |
| GitHub Copilot | CLI `1.0.79`／SDK `1.0.11` | 2026-09-12 | 已有手動實測；8 項測試者回報符合、3 項部分證據，範圍與限制見下文 |
| Grok | 尚未登錄 | — | 待驗證 |
| Antigravity | 尚未登錄 | — | 待驗證 |

本表只適用於 `1.0.0` 及所列 CLI 版本；其他四個平台及其他 CLI 版本未有同候選實測，舊版結果不會自動套用到新版 App。

### GitHub Copilot 手動實測範圍

2026-09-12 由測試者操作 `1.0.0` 候選，完成一組 CLI／SDK 的 11 項案例。以下「測試者回報符合」依據測試者操作後的回報；退出程序與離線／復網另有工具查核，不能視為全部細項均由工具驗證通過。

| 結果 | 涵蓋範圍 |
| --- | --- |
| 8 項測試者回報符合 | 首次連接、背景更新、正常重啟保留狀態、取消連接、第二帳號隔離、移除一張後另一張仍可更新、離線保留資料與復網後更新，以及最後清空卡片並退出。 |
| 3 項部分證據 | 來源／環境盤點、單卡手動更新的完整資料，以及重複帳號拒絕。 |

仍須保留以下限制：

- **來源／環境**：候選 EXE hash 已核對；手動測試前沒有重新完整盤點 CLI／SDK 的來源、版本與固定檔案，沿用既有 Windows 使用者資料。
- **單卡手動更新**：測試者回報更新正常，但當次用量區間、重置資訊與新資料時間未逐項確認。
- **重複帳號**：再次以既有帳號授權後未連接；未直接確認重複提示及最後確認步驟，無法判定當次是否確實走到重複帳號拒絕。
- **資料清理與用量**：卡片移除由測試者確認，底層登入資料及私有目錄清理未獨立查核。CLI／HTTP 次數、prompt／turn、模型活動及費用未量測，不能宣稱零呼叫或零費用。

## CLI 更新後遇到問題

- **讀取仍正常**：可以繼續使用；未列在實測表不代表不支援。
- **來源或版本檢查失敗**：依畫面提示確認官方工具與版本，保留錯誤訊息；請勿繞過安全檢查。
- **讀取失敗**：記下 App／CLI 版本及錯誤，確認是否有對應的 App 相容性修正。依畫面提示處理，不要只因版號不同就降版。
- **明確要求重新連接**：重新連接該張卡片；登入失效或網路問題不應直接判定為版本衝突。

維護者的檢查頻率、實測範圍與紀錄方式見[CLI 相容性維護](../INTERNAL_DISTRIBUTION.md#cli-相容性維護)。
