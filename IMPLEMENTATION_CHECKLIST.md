# 實作與驗證清單

更新日期：2026-12-27

讀者：負責 AI Usage Dashboard 開發、測試與交付的人員。本文只列現況、驗證界線與尚待工作。

一般操作見 [使用說明](使用說明.md)；架構、資料格式與各服務的實作見 [技術總覽](docs/TECHNICAL_OVERVIEW.md)；候選驗收與公開規則見 [RELEASING.md](RELEASING.md)。

## 目前 source

標準安裝提供開始選單捷徑；浮窗與系統匣提供「關於 AI Usage」，可查看及複製完整版本、開啟使用說明與 Releases／問題回報入口。README 包含合成畫面預覽與安裝方式對照，並提供支援、安全回報文件及 Issue 表單。這些公開入口與首輪 Copilot 訂閱解析修正始於正式版本 `1.0.3 / sequence 1017`。目前正式版 `1.0.33 / sequence 1047` 修正 Claude 週用量跨年時未顯示重置時間的問題，沿用 Updater `1.0.29`。

### Claude 週用量跨年重置時間（1.0.33 已發布）

- [x] 支援明列四位年份和省略年份的日期。時區未知或時間超出額度週期的允許範圍時保留百分比，不推測重置時間。
- [x] 本機 328 項相關測試全數通過，包含 6 項新增的跨年日期與範圍檢查。
- [x] 發布前以 Claude Code `2.1.358` 查詢一次，用同一份回應比對 1.0.32 與本機修正版。舊版無法解析兩列週用量的重置時間，修正版兩列均與預期相符，用量百分比一致。

### Claude 登入錯誤固定分類（1.0.32 已發布）

- [x] 只把 CLI 錯誤中的既定訊號轉成 `InvalidGrantReported`、`RefreshFailedReported`、`RefreshIncompleteReported`；未知訊號不推論原因。
- [x] `stderr_present` 與 `auth_signals` 只保存固定狀態；原始 stdout／stderr、token、email 與私人路徑不落盤，不增加 CLI 呼叫。診斷檢查工具相容舊格式及新欄位。
- [x] 本機定向回歸 380／380，新增 36 案；同 source Windows CI 通過 5,006 項測試，0 failed／skipped、0 warnings／errors；production coverage 75.08%（50,668／67,481；門檻 70%）。
- [x] 候選、原 Updater bytes、離線授權及正式匿名下載驗簽；見 [1.0.32 版本說明](docs/releases/1.0.32.md)。
- [x] 2026-12-20 於既有 Windows x64 標準安裝完成更新並重啟 App，核對 337 個安裝檔案；App 版本、source、sequence、原 Updater bytes 與 Windows 登錄一致。帳號設定與 11 份綁定保持 byte-identical，偏好保留。
- [ ] 新版已安裝，真人刷新失敗分類未驗；未主動重新登入或額外執行 CLI。

### Claude 重新連接時的帳號顯示與診斷（1.0.31 已發布）

- [x] 僅在同一綁定下保留上次確認的 email，標示「上次確認」；不同綁定不沿用舊識別。
- [x] 比較既有 auth status／usage 前後的憑證狀態，異常或狀態改變才記錄並去重；不記錄 token、email、私人路徑或原始 CLI 輸出，也不增加 CLI 呼叫。
- [x] 本機定向回歸 529／529 通過；同 source Windows CI 通過 4,970 項測試，0 failed／skipped、0 warnings／errors；production coverage 75.07%（50,602／67,405；門檻 70%）。
- [x] 候選、原 Updater bytes、離線授權及正式匿名下載驗簽；見 [1.0.31 版本說明](docs/releases/1.0.31.md)。
- [x] 2026-12-18 於既有 Windows x64 標準安裝完成更新並重啟 App，核對 337 個安裝檔案；App 版本、source、sequence、原 Updater bytes 與 Windows 登錄一致。帳號設定與 11 份綁定保持 byte-identical，偏好保留。
- [x] 原需重新連接的 Claude 卡片在同一綁定下保留原 email，標示「上次確認」；卡片仍要求連接，未重新登入。新版 App 的既有背景查詢已產生該卡片的登入診斷，格式 allowlist 及 email／私人路徑缺席檢查通過；token 值未另行讀取，未新增查詢。

### Codex 暫時異常自動恢復（1.0.30 已發布）

- [x] 單純清理逾時保留作業與執行檔鎖，沿用背景清理；真正無法安全隔離仍停止至重啟。
- [x] 已回報 ChatGPT 登入但暫缺帳號識別時，拒絕該次資料、保留連接並沿用既有重試；真正登入失效或帳號不符仍要求處理。
- [x] 定向回歸 192／192 通過；同 source Windows CI 通過 4,952 項測試，0 warnings／errors，production coverage 75.02%。
- [x] 候選、原 Updater bytes 沿用、離線授權匯出與正式匿名下載驗簽；見 [1.0.30 版本說明](docs/releases/1.0.30.md)。
- [x] 既有標準安裝更新、維護 Updater、登錄及資料保留。完整登入與逐平台真人驗收仍分別記錄。
- [x] 正式 `1.0.30` App 搭配 Codex CLI `0.167.1`，五張既有卡片均在更新後自然取得新用量；UI 皆可用、有 metrics，沒有重啟或重新連接提示。沿用既有登入，未重驗登入流程。

### .NET 10 LTS 與 Claude 用量附加說明（1.0.29 已發布）

- [x] Claude 用量文字採分段解析，保留新舊格式、optional session、必要週額度與核心欄位拒絕規則；去識別回歸已移入。
- [x] SDK、14 個 project、runtime、PowerShell 封裝與實際元件授權完成本機同步驗證；Release build 無警告，4,947 項測試通過，production line coverage 74.93%。
- [x] 同 source Windows CI 與候選各通過 4,947 項測試，production coverage 75.02%；封裝與授權匯出通過。
- [x] 新 App 與新 Updater 的六件原凍結成品已正式公開；匿名下載、原 asset identities 與 feed 驗簽通過。
- [x] 從 `1.0.28` 的 App 按鈕完成線上更新，舊 Updater 交接、新 App 重啟、維護 Updater／登錄、帳號／綁定／偏好保留及兩張 Claude 卡片自動刷新均已核實；未驗範圍見 [1.0.29 版本說明](docs/releases/1.0.29.md)。

### Grok CLI 新舊簽章者相容性（1.0.28）

- [x] 修正新版 Grok CLI 使用 `X Corp.` 簽章者後，被誤判為需要安裝或更新的問題。同時接受 `X Corp.` 與原有 `X.AI LLC` 的精確 CN，仍要求有效 Authenticode 簽章，並保留官方來源、路徑、ACL、檔案鎖定及帳號綁定檢查。
- [x] 合成回歸涵蓋新舊簽章者、CN 大小寫與引號格式，以及相似名稱、組織欄位假冒、缺少 CN、複合 CN 與無效簽章的拒絕；這些案例不代表新舊 Grok CLI 均已完成真人登入或用量查詢驗收。
- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/42769875105/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,913 passed／0 failed／0 skipped；production line coverage 75.01%（50,394／67,181，門檻 70%）。
- [x] 候選、Updater 沿用檢查、授權匯出與正式匿名下載驗簽均通過；見 [1.0.28 版本說明](docs/releases/1.0.28.md)。
- [ ] 本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、實際 UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

### Claude Code 2.1.318 登入到期 metadata 相容性（1.0.27）

- [x] 接受可省略、可解析且帶時區的 `credential_expires_at`，不以此欄決定登入有效性、額度或重置時間；原有用量安全檢查與 snapshot／快取格式維持。
- [x] 合成回歸涵蓋合法／非法 metadata、過去日期、UTC／offset／小數秒格式、缺省、重複欄位、非零活動及新舊回應；候選前本機定向合成回歸 114 passed／0 failed／0 skipped；此紀錄不表示本機完整測試、coverage 或成品實機驗收通過。
- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41819614241/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,869 passed／0 failed／0 skipped；production line coverage 75.01%（50,388／67,175，門檻 70%）。
- [x] 候選、Updater 沿用檢查、授權匯出與正式匿名下載驗簽均通過；見 [1.0.27 版本說明](docs/releases/1.0.27.md)。
- [ ] 本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、實際 UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

### Claude 非 Ultra 5 小時用量列（1.0.26）

- [x] Claude 卡片已有用量資料時，非 Ultra 方案均保留 5 小時用量列；缺值顯示「未提供」，來源回傳 0% 時保留 0%，缺少重置資訊時顯示「未提供重置時間」。
- [x] Ultra 維持原顯示條件；完全沒有用量資料時不補列。提示不寫入原始 snapshot／快取，不參與原始額度排序，不增加 CLI／API 查詢。
- [x] 合成回歸涵蓋非 Ultra 方案（Team／Max／Pro／未知）缺少或回傳 0% 的 5 小時用量、Ultra 原顯示規則、只有一般用量資料、完全無用量資料、Ready／Stale、中英往返切換、已使用／剩餘切換，以及原始 snapshot／metric 保留與其他 provider 不受影響。
- [x] 本機 Release 建置與合成回歸：首次完整測試 4,828 passed／1 failed／0 skipped；多卡刷新測試仍用摘要百分比等待實際 metric，新增缺值提示列後造成逾時。修正為按 metric 核對後，Release 建置 0 warnings／errors，完整測試 4,829 passed／0 failed／0 skipped。修正後 production line coverage 74.90%（50,306／67,162，門檻 70%）。
- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41375840810/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,829 passed／0 failed／0 skipped；production line coverage 75.01%（50,375／67,162）（門檻 70%）。
- [x] 候選、Updater 原 bytes 沿用、授權匯出與正式匿名下載驗簽：同 source Windows CI、候選建置／簽署／凍結、前版 Updater 沿用、三個正式 EXE 的離線授權匯出，以及正式端點匿名下載驗簽均通過；六件成品 identity 與凍結紀錄一致；見 [1.0.26 版本說明](docs/releases/1.0.26.md)。
- [ ] 本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、實際 UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

### Claude 只有週用量與缺少 5 小時用量（1.0.25 已發布）

- [x] 修正 Claude `/usage` 合法回應只有週用量時，卡片被判定為版本不相容的問題；仍須有全模型週用量，格式或安全檢查失敗時繼續拒絕。
- [x] Ultra 沒有回傳 5 小時用量時隱藏該列；其他或未知方案顯示「未提供／Not provided」，不補成 0%。週用量正常顯示。
- [x] 已有 5 小時用量的顯示規則維持；卡片摘要、用量列與中英文切換採相同規則。缺值提示只供顯示，不寫入原始 snapshot 或快取，也不參與額度排序。
- [x] 沿用既有 Max 5x／Ultra 20x 辨識、原始訂閱分類、帳號／組織綁定與安全檢查；不增加 CLI 或 API 查詢。
- [x] 新增 43 個合成回歸案例，涵蓋只有週用量、缺少 5 小時用量、Ultra／其他／未知方案、語系切換、Ready／Stale、快取重載、原始 snapshot 保留，以及其他 provider 不受影響；錯誤格式與安全檢查維持拒絕。
- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41181075151/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,783 passed／0 failed／0 skipped；production line coverage 75.01%（50,376／67,163，門檻 70%）。
- [x] 候選、原 Updater bytes 沿用、授權匯出及正式匿名下載驗簽已完成；實際結果見 [1.0.25 版本說明](docs/releases/1.0.25.md)。
- [ ] 本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、實際 UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

### Claude Max／Ultra 方案名稱（1.0.24 已發布）

- [x] 原始方案為 `max`，且同卡本機 metadata 明確標示 20x 時顯示 `ultra`；5x、缺失、未知或無法讀取時維持 `max`。原始訂閱分類、帳號綁定與快取 schema 不變。
- [x] Release 建置 0 warnings／errors；定向測試 483／483、完整測試 4,740／4,740 通過，0 failed／skipped。Production line coverage 74.90%（50,292／67,148，門檻 70%）。合成回歸涵蓋方案映射、逐次重讀、卡片隔離、秘密欄位跳過、安全回退與快取重載後的卡片顯示。
- [x] 本版同 source Windows CI、候選建置／簽署／凍結、前版 Updater 沿用檢查與正式匿名下載驗簽完成；實際結果見 [1.0.24 版本說明](docs/releases/1.0.24.md)。
- [ ] 新成品的真人 CLI、安裝／更新與實際 UI 驗收仍待執行。

### Claude 空白 5 小時用量顯示（1.0.23 已發布）

- [x] Claude 5 小時用量為 0%，且沒有重置時間或重置說明時，隱藏該列；摘要採相同規則，保留週額度、原始 snapshot、快取與排序資料。
- [x] 新增 16 個合成回歸案例；App 與 Updater 內附 runtime 固定為 `8.0.33`、SDK `8.0.427`，元件原約及來源同步核對。
- [x] 本版同 source Windows CI、完整測試、候選封裝／簽署／凍結及正式匿名下載驗簽完成；實際結果見 [1.0.23 版本說明](docs/releases/1.0.23.md)。
- [ ] 本版正式成品的五平台真人 CLI、安裝／一鍵更新、維護副本交接與 UI／無障礙驗收；不沿用前版結果。

### AGY Argon 群組相容性（1.0.22 已發布）

- [x] 原有兩組、四個額度區間繼續支援；另接受可選的 `gemini-argon-wtu-weekly` 群組，完整驗證所有區間並比較兩份 command，卡片維持四個原有用量項目。
- [x] 新增 43 個合成回歸案例，涵蓋新舊格式、非法欄位與分組、回應一致性、安全計數，以及升級後自動清除既有格式錯誤標記。
- [x] 候選前的修正版 production DLL 在 AGY CLI `1.4.5` 完成一次受控用量查詢，回傳四個原有用量項目且 conversation／turn／所有 token 零值檢查通過；未保存原始用量輸出。此 source probe 不代替本候選成品驗收。
- [x] 同 source Windows CI、候選封裝／簽署／凍結及正式匿名下載驗證完成，見[目前正式版本](#目前正式版本)。
- [ ] self-contained App 的一般啟動與使用流程、AGY 真人登入與背景刷新、UI／無障礙、乾淨 Windows 初裝及既有標準安裝的一鍵線上更新仍待驗。其他四個 provider 的正式成品真人登入／用量與背景刷新亦待驗。DLL＋CLI smoke、合成回歸、建置與下載驗證不代替 App 端到端及實機安裝驗收。

### Claude 受保護副本目錄權限修正（1.0.21 已發布）

- [x] 保留來源 ACL 安全時直接執行官方原始 EXE；只有來源 ACL 不符合直接執行規則時，才使用 Windows system-volume root 下目前使用者 SID 專用的副本目錄。新位置與全部上層的 ACL、固定磁碟、無 reparse point、檔案鎖定、SHA-256、官方簽章及帳號隔離要求維持。
- [x] 合成 ACL 回歸涵蓋來源與舊 profile 副本上層同時有額外修改權限、新位置的副本及 cache 重用、原檔內容與 ACL 保留，以及新副本上層不安全時拒絕。舊 profile 副本不自動刪除或修改權限。
- [x] 本機完整測試 4,634 passed／0 failed／0 skipped，production line coverage 74.82%（50,140／67,015，門檻 70%）。本機結果與下方同 source Windows CI、候選成品結果分開記錄。
- [x] 同 source Windows CI、候選封裝／簽署／凍結及公開後匿名下載驗簽完成，見[1.0.21 歷史正式版](#1021-歷史正式版)。
- [ ] 回報問題的成員電腦、真人 CLI 登入／用量／背景更新、乾淨 Windows 安裝、既有標準安裝一鍵更新及安裝後 UI／無障礙，均尚未以本版成品驗證。

### 官方 EXE 保護與 Claude Code 2.1.292 相容性（1.0.20 已發布）

- [x] Claude、Codex、Grok 使用已驗證且鎖定的官方原始 EXE；Claude 來源 ACL 不符時才使用已核對 SHA-256、ACL 與簽章的受保護副本。Copilot 保留既有副本路徑；程序結束確認、quarantine 與帳號隔離要求維持。
- [x] Claude `/usage` 接受缺省或精確為零的 `safety_stops`，保留 `fallback_credit: null` 與舊回應格式。非零 safety stop 仍停止自動查詢，其他未知安全欄位仍拒絕採用。
- [x] 候選前以 Claude Code `2.1.292` 依 App 參數受控查詢；修正後讀取三個額度項目，turn／token／cost 均為零。這次是 source probe，未使用本版正式成品，也未重驗登入流程。
- [x] 整合版本機 Release 建置 0 warnings／0 errors；完整測試 4,631 passed／0 failed／0 skipped，production line coverage 74.84%（50,144／67,002，門檻 70%）。本機驗證包通過成品 EXE allowlist、dependency/license profiles 與離線 license exports；這是 source／封裝驗證，不是正式候選或真人安裝驗收。
- [x] 同 SHA Windows CI、正式候選及匿名下載驗簽完成，見 [1.0.20 歷史正式版](#1020-歷史正式版)；真人登入、舊 CLI 實機查詢與標準安裝一鍵更新仍待驗。

### Claude Code `/usage` 相容性修正（1.0.19 已發布）

- [x] 候選前依 App 參數受控查詢已登入的 Claude Code `2.1.285` 一次。回應的 `usage.fallback_credit` 為 `null`，宣告 model turn、token、cost 均為零；可見文字只有訂閱提示，沒有額度數字。這次查詢不算本版成品驗收。
- [x] 解析器只新增接受 `fallback_credit: null`；其他值與未知欄位仍拒絕，零 turn／token／cost 及來源安全檢查維持。CLI 最低版本仍為 `2.1.169`。
- [x] 已加入 `2.1.285` 新欄位、`2.1.185`／`2.1.169` 舊格式、非 `null` 值與缺少額度數字的合成回歸案例。
- [x] 同 source Windows CI 與候選 workflow 均通過完整測試 4,604／4,604、Release 建置 0 warnings／errors；production line coverage 分別為 75.01%（49,975／66,621）與 75.02%（49,976／66,621），高於 70% 門檻。候選封裝、簽署、驗簽及六件成品凍結已完成。
- [x] 本機先前的完整測試為 4,602 passed／2 failed；兩案在清理 Updater fixture EXE 時遭 WithSecure 防毒暫時鎖檔，不能記為本機全套通過。相同測試在上述乾淨 Windows CI 與候選 runner 均全數通過，未關閉防護或調降門檻。
- [x] 正式公開後匿名下載六件原凍結成品，asset ID、大小、SHA256、三份 sidecar、latest feed 與簽章核對通過；六件合計 `106959894` bytes。
- [ ] 本版成品的真人登入、額度顯示、背景更新、舊 CLI 查詢及既有安裝升級驗收；逐平台狀態見 [1.0.19 CLI 實測表](docs/CLI_COMPATIBILITY.md#1019)。

本版功能、升級範圍、成品資料與尚未執行的驗證見 [1.0.19 版本說明](docs/releases/1.0.19.md)。

### 英文與繁體中文語系

`1.0.16 / sequence 1030` 已正式公開，App 與 Updater 均由同一完整 source SHA 重新建置；正式 source、CI、凍結成品與匿名下載結果見 [1.0.16 版本說明](docs/releases/1.0.16.md)。

- [x] Repository 預設 README 使用英文；繁中內容保留於 `README.zh-TW.md`，兩份正文可互相切換，`README.en.md` 保留舊英文入口。
- [x] 2026-09-29 README 入口調整：Release 建置 0 warnings／errors，相關既有測試 44／44 通過，0 failed／skipped。三份 README 的 62 筆本機連結、13 份文件的 20 筆既有章節引用，以及 UTF-8、正文保留與 diff 檢查通過；GitHub 線上呈現尚未驗證。
- [x] 2026-09-29 首次 [PR Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36488902386) 為 4,483 passed／20 failed／0 skipped：CI checkout 的 CRLF 資源使 16 個登入提示比對失敗，4 個更新提示保留中文尾句。已在資源讀取及 legacy catalog 邊界統一為 LF，保留未知診斷內的 CRLF。以全部 10 份 CRLF 資源重建後，96／96 定向測試通過，含四個新增資源一致性及原文保留案例；修正後完整 SHA 的 CI／候選結果另列正式發布紀錄，不覆寫首輪失敗。
- [x] App 預設使用英文；浮窗與系統匣選單提供 English／繁體中文切換，既有視窗、帳號狀態與更新提示會立即更新。
- [x] 語系寫入本機 preferences schema `8`，並納入 portable settings schema `7` 的匯出、匯入、復原與復原點；舊版本機設定缺少語系時使用英文，舊版匯入檔缺少語系時保留目前選擇。
- [x] 帳號名稱、原始用量及無法辨識的來源訊息保持原樣；條款只翻譯介面標示，原文、catalog hash 與接受紀錄不變。畫面使用各語系的格式，不改動 process `CurrentCulture` 或持久化格式。
- [x] 目前 source 的五組資源共 1,851 對 English／繁體中文文字；已檢查 key、format placeholders、UTF-8、XAML 引用及缺少資源時的明確錯誤。
- [x] 合成資料回歸涵蓋即時切換、顯示狀態保留、設定跨版本相容性、匯入復原，以及 400 × 400 工作區下兩種語系與三種 DPI 的排序視窗布局。
- [x] 修正長來源診斷的語系比對逾時、匯入／還原狀態混語、登入失敗理由與手動更新失敗理由未翻譯。新增 39 個合成資料回歸案例；修正後 Release 建置 0 warnings／errors，定向測試 604／604 通過，0 failed／skipped。
- [x] 2026-09-29 語系修正後、README 入口調整前的完整測試 4,503／4,503 通過，0 failed／skipped，測試執行 4 分 49 秒。Production line coverage 74.83%（49,701／66,421，門檻 70%）；39 個新增回歸案例均包含於完整測試。
- [x] README 入口調整前的語系修正驗證包 `0.0.0-verify-language.20260929.2` 通過封裝、授權匯出、update configuration 與 package stager gates。直接讀取成品確認預設 English，兩種語系各 1,849 筆資源均與 source 相符（XML 換行正規化後），process `CurrentCulture` 不變，繁中 satellite resource 已包含於 ZIP；324 個 payload files、ZIP 71,657,735 bytes，逐檔 bytes 與 checksum sidecar 核對通過。先前 `.1` 驗證包的 bytes 保持原樣；本次 `.2` 未安裝、簽署、上傳或發布。
- [x] 2026-09-29 修正前的本機 Release 建置通過，0 warnings／errors；完整測試 4,464／4,464 通過，0 failed／skipped，耗時 3 分 53 秒。Production line coverage 74.74%（49,626／66,400，門檻 70%）。
- [x] 修正前的本機驗證包 `0.0.0-verify-language.20260929.1` 通過封裝、授權匯出、update configuration 與 package stager gates。直接讀取成品確認預設 English，兩種語系各 1,847 筆資源均與當時 source 相符（XML 換行正規化後），繁中 satellite resource 已包含於 ZIP；324 個 payload files、ZIP 71,657,321 bytes，逐檔 bytes 與 checksum sidecar 核對通過。此包未安裝、簽署、上傳或發布。

首輪完整測試為 4,442 passed／19 failed；其中 17 項為原繁中文案、選單數量或布局測試缺少新文字資源的預期，已修正並通過定向回歸。另外兩項 native 子程序測試曾在清理 fixture 或 parent exit code 檢查失敗；獨立重跑結果不一致，修正前最後一次完整含 coverage 重跑均通過，原失敗仍保留，根因尚未定位。

本輪未執行真實 CLI 登入／用量、安裝升級、真人多螢幕或螢幕閱讀器驗收。語系功能已隨 `1.0.16` 正式發布；成品與待驗證範圍見下方紀錄及 [版本說明](docs/releases/1.0.16.md)。

### 卡片警示翻譯修正（1.0.17 已發布）

- [x] 舊用量的自動重試警示先翻譯完整原因，再移除重複提示，修正 Claude、Codex、Grok、Antigravity 的原因混語。
- [x] CLI 診斷可翻譯已組合的已知原因；CLI 名稱、版號與相容性基準保留原值。部分翻譯不會隱藏原因或後續診斷，未知原文內的英文重試字句與 CRLF 保持原樣。
- [x] 新增 31 個合成資料回歸案例，涵蓋整張卡片的警示、英／繁中切換、snapshot 與原始用量保留，以及 CLI 診斷的已知／未知版本。2026-09-29 Release 建置 0 warnings／errors；定向測試 210／210、完整測試 4,538／4,538 通過，0 failed／skipped，完整測試執行 245.44 秒。Production line coverage 74.84%（49,734／66,458，門檻 70%）。
- [x] 53 個合成警示原因的雙語 helper 檢查共 106 次呼叫，全部通過；兩種語系各 1,851 筆 compiled 資源與 source 一致。此檢查未執行 provider 或真人 UI。
- [x] `1.0.17` 正式候選封裝、同包資源與合成警示檢查通過。
- [ ] 安裝後的卡片警示驗收。

`1.0.17 / sequence 1031` 已沿用同一組凍結候選正式公開。[v1.0.17 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.17) 公開時為 stable／latest；六件成品資料見 [1.0.17 版本說明](docs/releases/1.0.17.md)。本次未執行真實 CLI 登入／用量或安裝升級。

### Updater 語系提示修正（1.0.18 已發布）

- [x] 更新程式的完成、重新啟動、已是最新版及已知附加警告提供 English／繁體中文。
- [x] App 傳遞目前語系；獨立 Updater 只讀既有語系設定，缺少設定時使用英文，不變更 process `CurrentCulture` 或設定格式。
- [x] 雙語文案、語系優先順序、損壞設定保留與隔離程序交接回歸。
- [x] `1.0.18` 同 source 的 CI、App／新版 Updater 封裝、正式成品語系檢查與公開下載通過；見下方 1.0.18 歷史正式版。
- [ ] 官方舊 Updater → 本版 App 按鈕更新、維護副本提升及安裝後提示驗收。

2026-09-29 修正後 Release 建置 0 warnings／errors；定向測試 111／111、完整測試 4,593／4,593 通過，0 failed／skipped，TRX 執行時間 251.29 秒。Production line coverage 74.91%（49,902／66,620，門檻 70%）。

首次建置發現新增測試的三處 `UpdaterCommandLine.Parse` 參數順序錯誤，已修正。首輪完整測試為 4,592 passed／1 failed／0 skipped：使用說明新增的相對版本說明連結無法在隨包 README 使用，已改成完整 GitHub URL，該項重測 1／1 通過；上述完整結果來自修正後重跑，原失敗紀錄保留。

舊 `1.0.16` Updater 第一次交接新版後仍由舊 parent 顯示中文尾訊；新版無法改動已在執行的舊程式。這項限制與驗證範圍見 [1.0.18 版本說明](docs/releases/1.0.18.md)。

### 使用者體驗一致性與操作回饋

- [x] Claude 帳號編輯畫面明確說明「儲存並連接」即接受用量風險，「儲存」可留待稍後決定。
- [x] 匯入預告與完成提示共用重新連接說明，涵蓋五個 provider、Codex workspace ID，以及現有 Copilot 憑證清理。
- [x] 既有 Codex workspace 卡片優先提供 workspace 連接；一般帳號按鈕明示會解除限定，workspace ID 不會被猜測或預填。
- [x] 有可用用量的卡片在狀態 tooltip 與 automation help 顯示資料時間；未知觀測時間與本機讀取時間分開表達。
- [x] Copilot 用量 tooltip 保留額外用量等完整 provider 狀態，卡面仍使用精簡數字。
- [x] AGY 提交連接後關閉視窗時，提示等待完成；提交前仍提示取消與清理。
- [x] 四個一般主題的三種捲軸狀態對四種背景共 48 組對比全部達到 3:1，最低為 3.07:1。
- [x] 同帳號重複檢查依實際排隊／開始狀態回報；已加入的 caller 會收到後續開始通知，不受第一 caller 無 callback 或取消等待影響。
- [x] 排序規則視窗依工作區與 DPI 限制寬高，保留內容捲動與關閉按鈕；返回較大工作區時恢復最小寬度。
- [x] 2026-09-28 本機 restore、Release 建置通過，0 warnings／errors；刷新定向測試 6／6、完整測試 4,354／4,354 通過，0 failed／skipped，耗時 3 分 35 秒。Production line coverage 74.18%（48,618／65,537，門檻 70%）。

完整測試首輪為 4,353 passed／1 failed；Copilot 整合測試仍預期 tooltip 省略額外用量狀態。更新該斷言、保留卡面數字檢查後，定向測試與上述完整重跑均通過。

本輪使用合成資料與 WPF 布局驗證；未執行真實 CLI 登入／用量、安裝或真人高 DPI／多螢幕／螢幕閱讀器驗收，不代替正式候選的驗收。

### AGY official-only 與封裝縮減

- [x] Production AGY 連接與背景更新只使用 user-installed、unmodified 官方 CLI 的 `agy -p /usage --output-format stream-json`；ConPTY、R0／R1 profile、private key、reviewed manifest 與 status-line capture 只保留在開發用 Spike，不會編入 production 路徑。
- [x] AGY 設定畫面改由 `AiUsageDashboard.Antigravity.Setup.dll` 在 App process 內顯示。正式套件不再包含 `AiUsageDashboard.Antigravity.Setup.exe` 或 `AiUsageDashboard.AntigravityCapture.exe`；App 仍保存可中斷續做的 setup attempt 與 approval receipt。
- [x] 核准來源保存於 `%LOCALAPPDATA%\AiUsageDashboard\antigravity\approved-source-v1.json`。舊 `AI_USAGE_DASHBOARD_ANTIGRAVITY_EXECUTABLE` 只在新檔缺少時一次性遷移；production 不讀取 `AI_USAGE_DASHBOARD_ANTIGRAVITY_PROFILE`。
- [x] Version probe 與 `/usage` 都直接執行完整核准路徑、不經 shell；環境採固定 allowlist，不含 `PATH`／`COMSPEC`，Windows Job Object 的 active-process limit 為 `1`。
- [x] 新版不安裝或讀取 AGY status line，也不要求 `/statusline off`。升級清理只接受精確 AI Usage ownership marker、預期私人路徑與 hash-named helper，並在 ACL、內容與並行變更檢查通過後移除；自訂或無法驗證的 status line 保持不變。
- [x] `1.0.7` exact frozen candidate 已完成 Release 建置、4,208 項完整測試、74.39% production line coverage、封裝 invariant、WithSecure 掃描，以及 portable／canonical 的實際官方 AGY `/usage` runtime 驗收。這是一台受管機器的 exact-bytes 結果，不代表其他端點政策或 AGY 登入流程已驗證。

### App 更新偵測與提示（`1.0.4` 起）

- [x] Production App 與 Updater 共用解析後的 stable feed URL、channel 與 public trust keys。`Publish-Internal.ps1` 要求明確提供三項；`Publish-UpdateBundle.ps1` 預設 `stable` channel 與該 channel 的 GitHub latest download feed URL，但仍要求外部 trust file。正式 publish 會在缺少必要輸入或 URL／trust 格式無效時 fail fast，並從發布後的 App DLL 讀回 feed／channel metadata 與 embedded trust bytes 逐值核對。App 的 feed client 只讀取、限制大小、核對最終 HTTPS URI 並驗簽，不下載 artifact；Updater 安裝時仍獨立重新驗證。
- [x] Source 以 exact executable layout 與 adjacent installed manifest 分成 canonical managed、custom managed、unmanaged／portable。只有 canonical、固定 maintenance Updater 存在且 shutdown listener 已 ready 時提供 **更新並重新啟動**；其餘只開固定 Releases，portable 無法解析 `ProductVersion` 時明確顯示無法判斷。
- [x] 新增首次 non-modal 網路說明、30 秒初次 delay、24 小時成功節流、`15m → 1h → 4h → 24h` 失敗退避、manual join、resume／clock anomaly、auto-check 開關、24 小時 version＋sequence snooze 與每 release 一次的 balloon attempt。狀態使用獨立 strict JSON cache，不保存 URL、Updater path 或 install decision。
- [x] 展開浮窗有獨立 update banner；收合狀態有 high-contrast-aware `↑` badge 與同一 tooltip／automation composer；tray 永久保留手動檢查與 auto-check 開關，About 顯示更新狀態。背景失敗不開 modal；手動檢查在可見介面內顯示結果，從 tray 發起且浮窗隱藏／收合時，失敗會顯示結果 dialog，UpToDate 也會顯示完成提示。
- [x] 2026-09-15 本機 CI 等價驗證：restore 與 Release 建置成功，0 warnings／0 errors；完整測試 4,243／4,243 通過，0 failed／skipped；production line coverage 75.38%（53,119／70,465，門檻 70%）。另以合成 HTTPS feed URL 與臨時 3072-bit public trust 完成 production publish contract；成品共 328 files、ZIP 77,796,534 bytes，直接讀回的 feed／channel metadata 與 embedded trust resource 相符。此驗證包未安裝、簽署、上傳或發布。
- [x] 2026-09-15 唯讀 live probe 使用 production public trust 與產品 checker，以五次 logical feed request 經 GitHub HTTPS redirect 至 `release-assets.githubusercontent.com`，下載並驗證正式 stable feed `1.0.3 / sequence 1017`；較舊 portable 版本判為可更新、同版判為已最新，較高已見 sequence 會拒絕 replay。實際既有 canonical 安裝與暫存 custom／portable layout 的分類正確，且 capability probe 只有 canonical 可使用 maintenance Updater。此 probe 未啟動 App／Updater、未下載 artifact，也未改動既有安裝。
- [x] 另保留較低版 `1.0.2-verify.update-notification.20260915.1` 的 production-config 驗證包供隔離 VM 使用；328 files、ZIP 77,796,874 bytes、SHA-256 `a2e7c0b16b0de881c2d8517a2ae592c0f5489eddefb4228c6a952222856a4e2a`。已從 finalized package 核對 ProductVersion、正式 feed、`stable` channel、production public trust、sidecar、allowlist、dependency/license profiles 與四組 offline license exports。2026-09-15 在 `.57` 以 non-admin interactive token 受控啟動一次；14 項前置與正常關閉 assertion 通過，但該使用者尚未接受 candidate `2026-09-06.1` catalog，App 在任何更新 UI observation 前退出。原 portable、preferences 與 update state 已核對恢復，Task 與遠端專用目錄已刪除；這不是 portable UI E2E 通過。此包未安裝、簽署、上傳或發布。
- [x] 2026-09-16 在 `.57` 以當時 source 的 production-config 驗證包重跑更新提示觀察 `20260916-82b1fec6`；Portable 與 CanonicalManaged 共 130 項 assertion 通過、0 errors，環境安全還原，10 份受控 evidence 已收集後清除遠端專用目錄。使用者已確認最終珊瑚紅 badge 的人眼外觀；此結果只涵蓋提示 UI 與 badge，未按下真正更新，也不代表後續 source、自訂安裝、一鍵 Updater、自我更新、實際 balloon 或無障礙 E2E 通過。
- [x] 2026-09-16 目前 source 修正 auto-check 偏好儲存失敗提示、延後的無障礙更新公告，以及 maintenance Updater 被鎖定時的 generation promotion／重試。delegated child 會驗證 signed cache、direct parent 與 exact process identity 後接手 promotion；receipt lease 與 snapshot compare/rebind 會排除過期 promoter，registration repair 成功後才清除舊 generation，解除安裝也能辨識硬中止留下的自有 promotion temporary file。Release 建置成功，0 warnings／0 errors；完整測試 4,300／4,300 通過，0 failed／skipped，耗時 34 秒。這是 source 驗證，不代替正式候選的一鍵更新、自我更新或無障礙 E2E。
- [x] 2026-09-21 舊 source 候選 `1.0.5-verify.rc.20260921.1` 已完成 canonical managed 一鍵更新與 Updater 自我更新 E2E。候選集合 SHA-256 為 `c87d5d75a7679a76eca326c0097fd59148c335b37e475d718997b27d64a0ed56`，run `acceptance-20260921-2fab1524-canonical` 為 `passed`：17 項 assertion 通過、0 errors、scenario completed、環境還原成功；UI Automation 實際按下 `UpdatePrimaryAction`，核對精確 feed request、App／Updater 各下載一次、promoter 等待超過舊 2 分鐘界線仍存活、parent 結束後 canonical Updater 提升為 signed target，以及 already-current recovery。finalize 為 `finalized`，後續 cleanup verification 為 `verified-clean`。此結果只適用於該候選，不代表之後變更的目前 source 已驗收。
- [x] **前一版 source 候選的完整 E2E 未通過，失敗紀錄與復原證據已保存**：候選 `1.0.6-verify.rc.20260921.1` 的 source identity SHA-256 為 `6d6292c5395d54ea099852fc34487d417662a7c657ec56f93f8ffe8c6e41e640`、artifact set SHA-256 為 `48a9c4f846a643619290e9874cfccd33c0f005b5af8744f608e9d6e22e23e581`。run `acceptance-20260921-6ab1a070-canonical` 的一鍵更新與 Updater 自我更新 scenarioStatus 為 `passed`、16 項 assertion 通過；但原 terminal 為 `failed`（exitCode 1、2 errors、environmentRestored=false），憑證清理證明失敗。後續 recovery 遇 certutil observer race；原 failed result 已保留，經獨立復原後 finalize 為 `finalized`、environmentSafe=true，收集 main 69 份、當次 recovery 13 份、前兩次失敗 recovery 各 6 份 evidence；main cleanup 為 `cleaned`，postcleanup 為 `postcleanup-probed`，所有自有 root／task／process 已清除且 Root／My 回到 baseline。這些是失敗後的安全復原，不能當作修正後 source 的 E2E 結果；原失敗紀錄保持原樣，修正後驗證見下方 2026-09-22 新候選紀錄。
- [x] 2026-09-22 目前 source 會持續觀察更新安全關閉 listener；啟動後若意外停止，App 會清除 ready 狀態並記錄原始錯誤，畫面更新失敗則獨立記錄。新增真實 named pipe 故障回歸測試。Release 建置 0 warnings／0 errors，定點測試 17／17、完整測試 4,315／4,315 通過，0 failed／skipped；production line coverage 75.18%（54,125／71,995，門檻 70%）。這是修正後 source 的本機驗證；新候選的遠端結果另列於下一項。
- [x] 2026-09-22 修正後 source snapshot SHA-256 `fa9d7a09d3facb4d5a0a78007533a5cfffb0b250b7cb0b79771b3331e5cd1527` 的獨立 canonical managed 一鍵更新／Updater 自我更新 E2E 已通過。以 `1.0.6-verify.rc.20260922.1` 更新至 `1.0.7-verify.rc.20260922.1`；候選 target artifacts seal `fedfa4a87e550e01bfd74eb754e4823c8cb04081e013cf0c5c236fe74563a089`，harness seal `6ed1c1e1352a1e0f4e0e75b182015fcb5823d4fe385003abf6098fb75a110e9b`。`.57` run `acceptance-20260922-be0f804c-canonical` 有 17 項 assertion、0 errors，scenarioStatus／terminal 均為 `passed`、exitCode 0、environmentRestored=true；實際透過 UI Automation 按下 `UpdatePrimaryAction`，核對 App／Updater 各下載一次、delegated promotion 等待超過舊兩分鐘界線與 already-current recovery。獨立 finalize 為 `finalized`、environmentSafe=true、taskRemoved=true；69 份 evidence 已收集，cleanup 為 `cleaned`，其後唯讀探測確認遠端專用 root、task、測試憑證與產品程序均不存在。此驗證只涵蓋該隔離候選與 canonical managed 流程，未簽署、上傳或發布正式版本。
- [ ] custom managed／portable、實際 Windows balloon、200% text、High Contrast 與螢幕閱讀器 E2E 尚未完成；source build／單元測試不得改列為這些人工驗收通過。

### Copilot 訂閱資訊相容性修正

- [x] 已定位 `1.0.2` 搭配 CLI `1.0.82` 的訂閱解析失敗：受控診斷的 `GET /user` 與 quota 成功，訂閱回應因缺少 SDK `1.0.11` 要求的 token 而解析失敗。範圍見 [1.0.2 歷史實測表](docs/CLI_COMPATIBILITY.md#102-候選版)，不列為完整 provider 驗收通過。
- [x] Source 新增不讀取回應 token 的訂閱 reader，支援舊格式含 token 與新格式省略 token，保留 host／login 核對、billing 三態與 quota 欄位優先權；未知 auth type、錯誤型別與重複關鍵欄位會拒絕採用。
- [x] Source 以固定 SDK 契約的 reflection adapter 讀取 `account.getCurrentAuth`，沿用既有 transport／lifecycle；訂閱失敗保留已驗證 quota，顯示安全警告並寫入不含原始回應或 exception message 的診斷。SDK 相依版本、CLI 支援範圍與帳號／憑證／快取格式未變更。
- [x] 2026-09-14 修正版 restore／Release 建置成功，0 warnings／errors；Copilot 相關測試 102/102、完整測試 4,115/4,115 通過，0 skipped，production line coverage 75.79%（51,100／67,421，門檻 70%）。涵蓋新舊合成回應、SDK 記憶體 RPC、既有 schema 7 帳號及 schema 3 用量快取、憑證沿用與失敗提示；不包含真實 CLI 或安裝升級驗收。
- [x] 修正版 `1.0.3-local.20260914.1`（source `88a3b8dfd7dc188392ad078b83e33184199459b3`）已由乾淨 source 完成封裝、四組實際離線授權匯出及本機 `1.0.2` → 新版 `apply-local` 更新；328 個 payload、完整 App 版本、Windows 登錄、開始選單與 previous 備份核對通過，安全退出及重新啟動成功，無更新警告。沿用原 maintenance Updater；更新工具未讀取帳號設定或 credentials，未另驗收卡片內容及有效登入狀態。
- [x] Source `88a3b8dfd7dc188392ad078b83e33184199459b3` 的首個 [Windows CI attempt 1](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/34819937211) 為 4,114 passed／1 failed；既有 Claude 登入逾時測試等待模擬 runner 啟動時逾時，後續 coverage／package gates 未執行。修正測試時序後，exact candidate source `0b7a5d922e56b9590370d776a99642d5dd671b2c` 的 [Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/34822636429) 完成 4,115 passed／0 failed／0 skipped，production line coverage 75.78%（51,094／67,423），並通過後續 package gates；原失敗紀錄仍保留。
- [x] 2026-09-14 使用者回報 `1.0.3-local.20260914.1` 更新後「看起來有正常了」；記為本機畫面觀察，尚未逐項核對訂閱欄位或完成受控 provider 驗收。
- [ ] `1.0.3` 尚未另做受控真實 CLI／訂閱顯示驗收；本機更新成功不代表 provider 功能已驗收。維護者已決定在保留這項未驗證界線的前提下公開；`1.0.2` 歷史凍結成品保持原件。

### Claude 登入逾時測試穩定性

- [x] 測試改以非同步訊號等待模擬 runner 進入，再明確觸發登入及帳號鎖等待的 deadline，排除固定計時先取消尚未啟動工作的競態。計時控制沿用既有 Grok 測試做法；`ClaudeAccountLogin` 的內部建構子可注入 `TimeProvider`，正式入口仍預設系統計時與原有逾時設定。
- [x] 2026-09-14 Release 建置通過，0 warnings／errors；Claude 登入測試 18/18、完整測試 4,115/4,115 通過，0 failed／skipped，production line coverage 75.78%（51,092／67,423，門檻 70%）。
- [x] 獨立副本在 `DOTNET_PROCESSOR_COUNT=1` 下的原版測試通過；分別忽略 deadline token、移除 runner 的 `Task.Run`、移除 cleanup tracking 的三個故障版本均被測試抓出，且完成清理後自行退出，未觸發外層 watchdog。驗證涵蓋逾時返回、同步阻塞及清理前保留帳號鎖。
- [x] `0.0.0-verify-claude-timeout.20260914.1` 通過封裝 gate、三組 dependency profiles 與四組實際離線授權匯出。這是帶未提交 source 標記的驗證包，未安裝或發布。
- [x] Exact candidate source 的 [Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/34822636429) 與[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/34839329802) 均包含此修正並通過完整測試；上述結果不改寫先前失敗的 CI 紀錄。

### 候選建置前的 source 驗證

以下保留各階段當時的結果及限制；`1.0.2` 的成品與安裝驗證另列於 [1.0.2 歷史候選](#102-歷史候選)，目前成品狀態列於[目前正式版本](#目前正式版本)。

2026-09-14 開始選單路徑修正驗證：

- Programs 路徑改在捷徑操作時才解析；空路徑、無效路徑與存取失敗會回報警告，自訂安裝解除安裝不查詢 Programs。新增 10 案回歸，117 案定向測試通過；Release 建置為 0 warnings／0 errors，完整回歸為 4,027 passed／0 failed／0 skipped，production line coverage 75.75%（51,002／67,332），門檻維持 70%。
- 修正後的相同捷徑 source 再次通過獨立 trimmed、single-file EXE 的 20 項檢查。空路徑與例外使用合成注入，未改動 Windows 的實際 Programs 目錄，也未重跑正式 Updater 安裝／升級；原本機驗證包保持原件。

2026-09-14 公開入口初版驗證（上述路徑修正前）：

- Release 建置通過，0 warnings／0 errors；修正測試後的完整回歸為 4,017 passed／0 failed／0 skipped，production line coverage 75.73%（50,980／67,318），門檻維持 70%。
- 首輪為 4,012 passed／5 failed／0 skipped：4 案是新增 About 後的測試預期或 Dispose 觀測方式錯誤，已修正並通過 61 案定向回歸；另 1 案為下述 Codex fixture 清理失敗再次發生，第二輪通過仍不代表根因已修復。清理例外可能覆蓋測試 body 的原始結果，不能宣稱首輪 body 已通過。
- About 以合成資料完成 5 組 palette × 2 種寬度的 10 張離線預覽，包含窄視窗與長版號。High Contrast 只套用 palette，未切換 Windows 模式；未實際操作剪貼簿、瀏覽器或檢查多螢幕焦點。
- 捷徑原始碼在獨立的 .NET 8.0.31／win-x64 trimmed、single-file EXE 中通過 20 項檢查，包含建立、欄位回讀、重入保留、衝突保留、舊安裝補建與匹配移除。這是相同 source 的隔離驗證，未執行正式 Updater 安裝或操作使用者開始選單。
- 本機驗證包 `0.0.0-verify-publication.20260914.1` 封裝、四組實際授權匯出及 ZIP 內容檢查通過；共 328 files、77,738,999 bytes，checksum sidecar 與實際 SHA256 相符。版本 metadata 保留 dirty source 標記；未安裝、簽署、上傳或建立正式候選。

Copilot 改為使用本機安裝的官方 CLI，主包不再隨附第三方 CLI；`GitHub.Copilot.SDK` 保持 `1.0.11`，CLI `1.0.79` 保留為相容性基準，接受正式版 `>=1.0.79` 且 `<2.0.0`。帳號綁定、Credential Manager 與程序隔離要求維持不變。

CLI 來源須通過官方身分及受保護副本檢查，缺少或不符時保留既有卡片與 token，安裝／更新後重試。其他 `1.x` 尚未宣稱真人實測通過，精確來源規則見 [CLI 相容性](docs/CLI_COMPATIBILITY.md)。

連接與用量查詢的 CLI 搜尋、驗簽及副本準備已移到背景；取消後晚到的執行檔鎖會清理。這項程式修正完成時，Release 建置通過（0 warnings／0 errors），404／404 項相關回歸測試通過，0 failed／0 skipped，包含阻塞解析器時呼叫先返回、取消、晚到檔案鎖釋放及未啟動 CLI／SDK 的測試。

2026-09-13 當時的封裝只保留繁中、簡中、英文及日文的執行環境資源，App 自身介面當時仍為繁中。封裝語系篩選設定後 Release 建置通過（0 warnings／0 errors），62／62 項封裝、授權及隱私相關測試通過；該次調整未重跑完整套件、coverage 或真人 UI／CLI 驗收。

語系調整時的驗證包 `0.0.0-verify-locales.20260913.1` 封裝及四組實際授權匯出通過。ZIP 從前一驗證包的 82,248,336 bytes 降到 77,735,352 bytes，減少 5.49%；完整列舉共 328 files，只移除其他 10 種語系的 170 個資源檔。保留的 294 個相依元件 binary 與 15 個授權／manifest 檔案均與前包 bytes 相同；繁中、簡中及日文各保留 17 個資源檔，英文內建資源亦保留。主包維持不含第三方 CLI。

背景準備修正前的完整測試首輪為 3,982／3,983 通過、1 failed、0 skipped，production line coverage 為 75.79%（50,754／66,966）。唯一失敗為既有 `CodexVersionProbe_WhenRootSpawnsChild_ConfirmsTreeEmptyBeforeGateRelease` 在清理合成 fixture DLL 時遭遇存取拒絕；該案例單獨重跑（未收集 coverage）通過，但首輪失敗原因尚未確定。背景準備修正後只重跑上述相關測試，未重跑完整套件或 coverage，不宣稱完整測試一輪全過。

後續捲動條提交 `8a564747` 的 [Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/34764614043) 完整測試為 3,985 passed／0 failed／0 skipped，production line coverage 75.77%；這是另一份遠端驗證，沒有改寫上述本機失敗或其未知原因。對應本機 `0.0.0-verify-scrollbar.20260913.4` 已完成 90 案定向回歸、封裝與安裝，尚非正式凍結候選；這些結果也不代替本次新增功能的驗證。

上述公開入口及 Copilot 相容性修正已在 `1.0.3` 凍結，真人 CLI 登入／用量驗收仍暫緩；歷史候選的成品與驗收只適用於各自 source，不代替目前正式版本的結果。

## 目前正式版本

`1.0.33 / sequence 1047` 已發布為 stable／latest。App [source `7df87ca4eea98596893e07dc05c5688c264d8bcf`](https://github.com/Sokaka/ai-usage-dashboard/commit/7df87ca4eea98596893e07dc05c5688c264d8bcf)，沿用 Updater `1.0.29`，來源 `55a09e21f3912c06e7f454958c1cf6e568410606`。成品與驗收見 [1.0.33 版本說明](docs/releases/1.0.33.md)。

- [x] [Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/52130720784) 通過 5,012 項測試，無失敗、略過、建置警告或錯誤。正式程式碼的行覆蓋率為 75.09%（50,674／67,486，門檻 70%）。
- [x] 候選建置、六件成品凍結、原 Updater 檔案、離線授權匯出及正式端點匿名下載驗簽均已核對。
- [ ] 從 1.0.32 透過 App 按鈕更新、重啟及核對帳號與偏好的實機驗證仍待完成。
- [ ] 本版凍結成品的五個平台登入與真人用量均待驗證。乾淨 Windows 初裝、sequence 為 null 的實機升級、故障與斷電復原、完整無障礙驗收亦待完成。 逐平台狀態見 [1.0.33 CLI 表](docs/CLI_COMPATIBILITY.md#1033)。

### 1.0.32 歷史正式版

`1.0.32 / sequence 1046` 已正式公開為 stable／latest，沿用同一組凍結成品。 App [source `e446f371acbf20e954e1fcbe42a69d0da4d743a5`](https://github.com/Sokaka/ai-usage-dashboard/commit/e446f371acbf20e954e1fcbe42a69d0da4d743a5)；Updater 沿用 `1.0.29`，來源 `55a09e21f3912c06e7f454958c1cf6e568410606`。成品與驗收見 [1.0.32 版本說明](docs/releases/1.0.32.md)。

- [x] 同 source Windows CI 通過 5,006 項測試，0 failed／skipped、0 warnings／errors；production coverage 75.08%（50,668／67,481；門檻 70%）。
- [x] 候選建置、六件凍結、原 Updater bytes、離線授權與正式匿名下載驗簽核對。
- [x] 2026-12-20 於既有 Windows x64 標準安裝完成更新並重啟 App，核對 337 個安裝檔案；App 版本、source、sequence、原 Updater bytes 與 Windows 登錄一致。帳號設定與 11 份綁定保持 byte-identical，偏好保留。
- [ ] 新版已安裝，真人刷新失敗分類未驗；未主動重新登入或額外執行 CLI。
- [ ] 完整登入與逐平台真人用量、乾淨 Windows 初裝、sequence 為 null 的實機升級、故障／斷電復原與完整無障礙未重驗；逐平台狀態見 [1.0.32 CLI 表](docs/CLI_COMPATIBILITY.md#1032)。

### 1.0.31 歷史正式版

`1.0.31 / sequence 1045` 已正式公開為 stable／latest，沿用同一組凍結成品。 App [source `e4934a388f7d7d65c80767943ffab427d36fe223`](https://github.com/Sokaka/ai-usage-dashboard/commit/e4934a388f7d7d65c80767943ffab427d36fe223)；Updater 沿用 `1.0.29`，來源 `55a09e21f3912c06e7f454958c1cf6e568410606`。成品與驗收見 [1.0.31 版本說明](docs/releases/1.0.31.md)。

- [x] 同 source Windows CI 通過 4,970 項測試，0 failed／skipped、0 warnings／errors；production coverage 75.07%（50,602／67,405；門檻 70%）。
- [x] 候選建置、六件凍結、原 Updater bytes、離線授權與正式匿名下載驗簽核對。
- [x] 2026-12-18 於既有 Windows x64 標準安裝完成更新並重啟 App，核對 337 個安裝檔案；App 版本、source、sequence、原 Updater bytes 與 Windows 登錄一致。帳號設定與 11 份綁定保持 byte-identical，偏好保留。
- [x] 原需重新連接的 Claude 卡片在同一綁定下保留原 email，標示「上次確認」；卡片仍要求連接，未重新登入。新版 App 的既有背景查詢已產生該卡片的登入診斷，格式 allowlist 及 email／私人路徑缺席檢查通過；token 值未另行讀取，未新增查詢。
- [ ] 完整登入與逐平台真人用量、乾淨 Windows 初裝、sequence 為 null 的實機升級、故障／斷電復原與完整無障礙未重驗；逐平台狀態見 [1.0.31 CLI 表](docs/CLI_COMPATIBILITY.md#1031)。

### 1.0.30 歷史正式版

`1.0.30 / sequence 1044` 已正式公開為 stable／latest，沿用同一組凍結成品。 App [source `7d2be15ebbc637f38bd2883fa2ffbcefeef590c4`](https://github.com/Sokaka/ai-usage-dashboard/commit/7d2be15ebbc637f38bd2883fa2ffbcefeef590c4)；Updater 沿用 `1.0.29`，來源 `55a09e21f3912c06e7f454958c1cf6e568410606`。SDK `10.0.405`、runtime `10.0.16`；成品與驗收見 [1.0.30 版本說明](docs/releases/1.0.30.md)。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/49479749608)通過 4,952 項測試，0 failed／skipped、0 warnings／errors；coverage 75.02%（50,429／67,225；門檻 70%）。
- [x] 候選建置、六件凍結、原 Updater bytes、離線授權與正式匿名下載驗簽核對通過。
- [x] 2026-12-15 於既有 Windows x64 標準安裝完成更新並核對 337 個安裝檔案；App 版本、source、sequence、原 Updater bytes 與 Windows 登錄一致。帳號設定與 11 份綁定保持 byte-identical，偏好保留。
- [x] 正式 `1.0.30` App 搭配 Codex CLI `0.167.1`，五張既有卡片均在更新後自然取得新用量；UI 皆可用、有 metrics，沒有重啟或重新連接提示。沿用既有登入，未重驗登入流程。
- [ ] 其他四個平台的真人用量與完整登入流程、乾淨 Windows 初裝、sequence 為 null 的實機升級、故障／斷電復原與完整無障礙未重驗；逐平台狀態見 [1.0.30 CLI 表](docs/CLI_COMPATIBILITY.md#1030)。

### 1.0.29 歷史正式版

`1.0.29 / sequence 1043` 已正式公開為 stable／latest；App 與 Updater 均由同一 [source `55a09e21f3912c06e7f454958c1cf6e568410606`](https://github.com/Sokaka/ai-usage-dashboard/commit/55a09e21f3912c06e7f454958c1cf6e568410606) 建置，SDK `10.0.405`、runtime `10.0.16`。[v1.0.29 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.29)，六件成品與驗收見 [1.0.29 版本說明](docs/releases/1.0.29.md)。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/48204517106/attempts/1)及[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/48205489714/attempts/1)各通過 4,947 項測試、0 failed／skipped、0 warnings／errors；coverage 75.02%（50,430／67,226；門檻 70%）。
- [x] 六件凍結成品、19／7／19 份離線原約、正式匿名下載、production 簽章與 source／sequence／原 asset identity 核對通過。
- [x] 既有 Windows 安裝透過 App 按鈕由 `1.0.28` 更新、舊 `1.0.23` Updater 交接本版、App 重啟、maintenance bytes、登錄版本與資料保留核對通過；兩張既有 Claude 卡片自動取得有效新資料。
- [ ] 完整登入流程、其他四個 provider 真人用量、乾淨 Windows 初裝、sequence 為 null 的實機升級、真實故障／斷電復原與完整無障礙驗收仍待驗，不能以本次既有安裝成功代替。

逐平台狀態見 [1.0.29 CLI 表](docs/CLI_COMPATIBILITY.md#1029)。

### 1.0.28 歷史正式版

`1.0.28 / sequence 1042` 已沿用同一組凍結成品正式公開為 stable／latest。[v1.0.28 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.28)；六件成品資料見 [1.0.28 版本說明](docs/releases/1.0.28.md)。

[App source `206d48cd2b095ee3ce0a636e561cb321efca56a1`](https://github.com/Sokaka/ai-usage-dashboard/commit/206d48cd2b095ee3ce0a636e561cb321efca56a1)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/42770678796/attempts/1) run `42770678796` attempt `1`，Release ID `440031730`。Updater 沿用前版 `1.0.27` 交付的 `1.0.23` Updater 原始 bytes，未重新建置、重簽或替換；[Updater source `9316a9aa47e05795bc15d81bc257644a9f627089`](https://github.com/Sokaka/ai-usage-dashboard/commit/9316a9aa47e05795bc15d81bc257644a9f627089)。SDK 固定為 `8.0.427`、內附 runtime 為 `8.0.33`。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/42769875105/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,913 passed／0 failed／0 skipped；production line coverage 75.01%（50,394／67,181，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/42770678796/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,913 passed／0 failed／0 skipped；production line coverage 75.02%（50,401／67,181，門檻 70%）；同一 run／attempt 完成建置、Updater 原 bytes 沿用檢查、簽署、六件凍結與 draft 匿名不可讀核對。
- [x] 六件原凍結成品及 latest feed 已由無 token／cookie 的 client 匿名下載；Release／latest／tag source、六件 asset ID／名稱／大小／SHA256、三份 canonical sidecar、production public trust feed 簽章及 latest feed bytes 均核對通過；六件合計 `107019101` bytes。
- [x] 凍結 App／ClaudeCapture／沿用 Updater 的離線 `--export-licenses`，元件版本、原文 SHA256、各自 source manifest 與 acceptance digest 格式核對通過。App 的 .NETCore 與 WindowsDesktop 均為 `8.0.33`；App／ClaudeCapture ProductVersion 為 `1.0.28+206d48cd2b095ee3ce0a636e561cb321efca56a1`，Updater 為 `1.0.23+9316a9aa47e05795bc15d81bc257644a9f627089`。離線匯出不包含條款接受／拒絕及安裝驗收。
- [ ] 本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、實際 UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

逐平台狀態見 [1.0.28 CLI 表](docs/CLI_COMPATIBILITY.md#1028)。

### 1.0.27 歷史正式版

`1.0.27 / sequence 1041` 已沿用同一組凍結成品正式公開為 stable／latest。[v1.0.27 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.27)；六件成品資料見 [1.0.27 版本說明](docs/releases/1.0.27.md)。

[App source `e927c6992baf5599b91256d8dceb79750e0d4ed3`](https://github.com/Sokaka/ai-usage-dashboard/commit/e927c6992baf5599b91256d8dceb79750e0d4ed3)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41820057716/attempts/1) run `41820057716` attempt `1`，Release ID `433825923`。Updater 沿用前版 `1.0.26` 交付的 `1.0.23` Updater 原始 bytes，未重新建置、重簽或替換；[Updater source `9316a9aa47e05795bc15d81bc257644a9f627089`](https://github.com/Sokaka/ai-usage-dashboard/commit/9316a9aa47e05795bc15d81bc257644a9f627089)。SDK 固定為 `8.0.427`、內附 runtime 為 `8.0.33`。

- [x] 候選前本機定向合成回歸 114 passed／0 failed／0 skipped；此紀錄不表示本機完整測試、coverage 或成品實機驗收通過。
- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41819614241/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,869 passed／0 failed／0 skipped；production line coverage 75.01%（50,388／67,175，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41820057716/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,869 passed／0 failed／0 skipped；production line coverage 75.01%（50,388／67,175，門檻 70%）；同一 run／attempt 完成建置、Updater 原 bytes 沿用檢查、簽署、六件凍結與 draft 匿名不可讀核對。
- [x] 六件原凍結成品及 latest feed 已由無 token／cookie 的 client 匿名下載；Release／latest／tag source、六件 asset ID／名稱／大小／SHA256、三份 canonical sidecar、production public trust feed 簽章及 latest feed bytes 均核對通過；六件合計 `107018781` bytes。
- [x] 凍結 App／ClaudeCapture／沿用 Updater 的離線 `--export-licenses`，元件版本、原文 SHA256、各自 source manifest 與 acceptance digest 格式核對通過。App 的 .NETCore 與 WindowsDesktop 均為 `8.0.33`；App／ClaudeCapture ProductVersion 為 `1.0.27+e927c6992baf5599b91256d8dceb79750e0d4ed3`，Updater 為 `1.0.23+9316a9aa47e05795bc15d81bc257644a9f627089`。離線匯出不包含條款接受／拒絕及安裝驗收。
- [ ] 本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、實際 UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

逐平台狀態見 [1.0.27 CLI 表](docs/CLI_COMPATIBILITY.md#1027)。

### 1.0.26 歷史正式版

`1.0.26 / sequence 1040` 發布狀態：已正式公開為 stable／latest，沿用同一組凍結成品。[v1.0.26 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.26)；六件成品資料見 [1.0.26 版本說明](docs/releases/1.0.26.md)。

[App source `204526e868acf85b9018e2991e95a16f0ab88705`](https://github.com/Sokaka/ai-usage-dashboard/commit/204526e868acf85b9018e2991e95a16f0ab88705)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41376341387/attempts/1) run `41376341387` attempt `1`，Release ID `431005985`。App 為 `1.0.26`；Updater 沿用前版 `1.0.25` 交付、最初由 `v1.0.23` 發布的 `1.0.23` Updater 原始 bytes，未重新建置、重簽或替換，[Updater source `9316a9aa47e05795bc15d81bc257644a9f627089`](https://github.com/Sokaka/ai-usage-dashboard/commit/9316a9aa47e05795bc15d81bc257644a9f627089)。SDK `8.0.427`、內附 runtime `8.0.33`。

- [x] 本機 Release 建置與合成回歸：首次完整測試 4,828 passed／1 failed／0 skipped；多卡刷新測試仍用摘要百分比等待實際 metric，新增缺值提示列後造成逾時。修正為按 metric 核對後，Release 建置 0 warnings／errors，完整測試 4,829 passed／0 failed／0 skipped。修正後 production line coverage 74.90%（50,306／67,162，門檻 70%）。
- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41375840810/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,829 passed／0 failed／0 skipped；production line coverage 75.01%（50,375／67,162）（門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41376341387/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,829 passed／0 failed／0 skipped；production line coverage 75.02%（50,382／67,162）（門檻 70%）。候選建置／簽署／凍結結果：同一 run／attempt 完成 App 建置、前版 Updater 沿用檢查、feed 簽署、六件成品凍結，以及 draft 匿名不可讀檢查；公開時沿用同一 Release 與六件原始 bytes。
- [x] 正式端點與六件凍結成品：六件原凍結成品及 latest feed 已透過無 token／cookie 的 client 匿名下載並核對通過。須以無 token／cookie 的 client 核對 Release／latest／tag source、六件 asset ID／名稱／大小／SHA256、三份 canonical sidecar、production public trust feed 簽章及 latest feed bytes；六件合計 `107018833` bytes。
- [x] 凍結 App／ClaudeCapture／沿用 Updater 的離線 `--export-licenses` 結果：分別通過 14、7、14 份文件核對；元件版本、原文 SHA256、各自 source manifest 與 acceptance digest 格式均相符。成品 runtime configuration 讀回結果：App 的 .NETCore 與 WindowsDesktop 均為 `8.0.33`；App／ClaudeCapture 的 ProductVersion 為 `1.0.26+204526e868acf85b9018e2991e95a16f0ab88705`，Updater 為 `1.0.23+9316a9aa47e05795bc15d81bc257644a9f627089`。離線匯出不包含條款接受／拒絕及安裝驗收。
- [ ] 本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、實際 UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

逐平台狀態見 [1.0.26 CLI 表](docs/CLI_COMPATIBILITY.md#1026)。

### 1.0.25 歷史正式版

`1.0.25 / sequence 1039` 已沿用同一組凍結候選正式公開。[v1.0.25 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.25) 公開時為 stable／latest；六件成品資料見 [1.0.25 版本說明](docs/releases/1.0.25.md)。

[App source `0adbde0bc32d1bc1e56c3a60e5eb401fe548cdee`](https://github.com/Sokaka/ai-usage-dashboard/commit/0adbde0bc32d1bc1e56c3a60e5eb401fe548cdee)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41181464205/attempts/1) run `41181464205` attempt `1`，Release ID `429793009`。App 為 `1.0.25`；Updater 沿用前版 `1.0.24` 交付、最初由 [v1.0.23](docs/releases/1.0.23.md) 發布的 `1.0.23` 原始 bytes，[Updater source `9316a9aa47e05795bc15d81bc257644a9f627089`](https://github.com/Sokaka/ai-usage-dashboard/commit/9316a9aa47e05795bc15d81bc257644a9f627089)。SDK `8.0.427`、內附 runtime `8.0.33`。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41181075151/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,783 passed／0 failed／0 skipped；production line coverage 75.01%（50,376／67,163，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41181464205/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,783 passed／0 failed／0 skipped；production line coverage 75.02%（50,383／67,163，門檻 70%）。
- [x] 六件原凍結成品已透過無 token／cookie 的 client 匿名下載；Release／latest／tag source、asset ID／名稱／大小／SHA256、三份 canonical sidecar、production public trust feed 簽章及 latest feed bytes 均核對通過。六件合計 `107018703` bytes；Updater 的 SHA256 仍為 `2b0e8c0658e6c01f63d2e5c9c6f6e891da8b1fa81b4f0d2bddb21bd09ac00797`，沒有重建、重簽或替換已凍結資產。
- [x] 凍結 App、ClaudeCapture 與沿用 Updater 的實際 `--export-licenses` 分別通過 14、7、14 份文件核對；元件版本、原文 SHA256、各自 source manifest 與 acceptance digest 格式均相符。App runtime configuration 直接讀回的 .NETCore 與 WindowsDesktop 均為 `8.0.33`。此離線匯出不包含條款接受／拒絕及安裝驗收。
- [ ] 本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、實際 UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

逐平台狀態見 [1.0.25 CLI 表](docs/CLI_COMPATIBILITY.md#1025)。

### 1.0.24 歷史正式版

`1.0.24 / sequence 1038` 已沿用同一組凍結候選正式公開。[v1.0.24 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.24) 公開時為 stable／latest；六件成品資料見 [1.0.24 版本說明](docs/releases/1.0.24.md)。

[App source `0668f8a65cb4ac2464947ebe354a34c90792112f`](https://github.com/Sokaka/ai-usage-dashboard/commit/0668f8a65cb4ac2464947ebe354a34c90792112f)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41152381531/attempts/1) run `41152381531` attempt `1`，Release ID `429628482`。App 為 `1.0.24`；Updater 沿用 [v1.0.23](docs/releases/1.0.23.md) 的 `1.0.23` 原始 bytes，[Updater source `9316a9aa47e05795bc15d81bc257644a9f627089`](https://github.com/Sokaka/ai-usage-dashboard/commit/9316a9aa47e05795bc15d81bc257644a9f627089)。SDK `8.0.427`、內附 runtime `8.0.33`。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41151740058/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,740 passed／0 failed／0 skipped；production line coverage 74.99%（50,354／67,148，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41152381531/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,740 passed／0 failed／0 skipped；production line coverage 74.99%（50,354／67,148，門檻 70%）。
- [x] 六件原凍結成品已透過無 token／cookie 的 client 匿名下載；Release／latest／tag source、asset ID／名稱／大小／SHA256、三份 canonical sidecar、production public trust feed 簽章及 latest feed bytes 均核對通過。六件合計 `107018277` bytes；Updater 的 SHA256 仍為 `2b0e8c0658e6c01f63d2e5c9c6f6e891da8b1fa81b4f0d2bddb21bd09ac00797`，沒有重建、重簽或替換已凍結資產。
- [x] 凍結 App、ClaudeCapture 與沿用 Updater 的實際 `--export-licenses` 分別通過 14、7、14 份文件核對；元件版本、原文 SHA256、各自 source manifest 與 acceptance digest 格式均相符。App runtime configuration 直接讀回的 .NETCore 與 WindowsDesktop 均為 `8.0.33`。此離線匯出不包含條款接受／拒絕及安裝驗收。
- [ ] 本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、前一正式版一鍵線上更新、維護副本核對、UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

逐平台狀態見 [1.0.24 CLI 表](docs/CLI_COMPATIBILITY.md#1024)。

### 1.0.23 歷史正式版

`1.0.23 / sequence 1037` 已沿用同一組凍結候選正式公開。[v1.0.23 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.23) 公開時為 stable／latest；六件成品資料見 [1.0.23 版本說明](docs/releases/1.0.23.md)。

[source `9316a9aa47e05795bc15d81bc257644a9f627089`](https://github.com/Sokaka/ai-usage-dashboard/commit/9316a9aa47e05795bc15d81bc257644a9f627089)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41140484403) run `41140484403` attempt `1`，Release ID `429564376`。App 與 Updater 均為 `1.0.23`，由同一 source 重新建置；SDK `8.0.427`、內附 runtime `8.0.33`，沒有沿用舊 Updater。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41139739515)：Release 建置 0 warnings／errors，完整測試 4,693 passed／0 failed／0 skipped；production line coverage 74.97%（50,262／67,046，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/41140484403)：Release 建置 0 warnings／errors，完整測試 4,693 passed／0 failed／0 skipped；production line coverage 74.97%（50,262／67,046，門檻 70%）。
- [x] 六件原凍結成品已透過無 token／cookie 的 client 匿名下載；Release／latest／tag source、asset ID／名稱／大小／SHA256、三份 canonical sidecar、production public trust feed 簽章及 latest feed bytes 均核對通過。六件合計 `107016159` bytes；沒有重建、重簽或替換資產。
- [x] 凍結 App、ClaudeCapture 與 Updater 的實際 `--export-licenses` 分別通過 14、7、14 份文件核對；元件版本、原文 SHA256、manifest 與 acceptance digest 格式均相符。App runtime configuration 直接讀回的 .NETCore 與 WindowsDesktop 均為 `8.0.33`。此離線匯出不包含條款接受／拒絕及安裝驗收。
- [ ] 本版尚未執行五個 provider 的真人登入、用量查詢與背景刷新；乾淨 Windows 初裝、既有標準安裝的一鍵線上更新、維護副本交接、UI／無障礙亦待驗。合成回歸、建置、授權匯出與下載驗簽不代替這些實機驗收。

逐平台狀態見 [1.0.23 CLI 表](docs/CLI_COMPATIBILITY.md#1023)。

### 1.0.22 歷史正式版

`1.0.22 / sequence 1036` 已沿用同一組凍結候選正式公開。[v1.0.22 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.22) 公開時為 stable／latest；六件成品資料見 [1.0.22 版本說明](docs/releases/1.0.22.md)。

[source `5d2051a52c84eefe631ad025fb4bc0028e02cb30`](https://github.com/Sokaka/ai-usage-dashboard/commit/5d2051a52c84eefe631ad025fb4bc0028e02cb30)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/39900394124/attempts/1) run `39900394124` attempt `1`，Release ID `421452495`。App 與 Updater 均為 `1.0.22`，由同一 source 重新建置；SDK `8.0.426`、內附 runtime `8.0.32`，沒有沿用舊 Updater。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/39899773462/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,677 passed／0 failed／0 skipped；production line coverage 74.94%（50,234／67,030，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/39900394124/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,677 passed／0 failed／0 skipped；production line coverage 74.94%（50,234／67,030，門檻 70%）；同一 run／attempt 完成建置、簽署、驗簽與六件成品凍結。
- [x] 六件原凍結成品已透過無 token／cookie 的 client 匿名下載；Release／latest／tag source、asset ID／名稱／大小／SHA256、三份 canonical sidecar、production public trust feed 簽章及 latest feed bytes 均核對通過。六件合計 `107015000` bytes；沒有重建、重簽或替換資產。
- [x] 凍結 production DLL 搭配真實 AGY CLI `1.4.6` 的單次受控用量查詢通過；版本探查與用量查詢各一次，取得原有四個用量項目，程序正常結束、stderr 為空，conversation／turn／所有 token 零值檢查通過。凍結 DLL SHA256 為 `49b99d605d4cf597b5bb6d2043aad48a6f734f8fb2f80f0e668be7660322182c`。此用量驗證未啟動 App executable，未重驗登入；此 DLL＋CLI smoke 不代表 App 端到端驗收。
- [x] 凍結 App、ClaudeCapture 與 Updater 的實際 `--export-licenses` 分別通過 14、7、14 份文件核對；元件版本、原文 SHA256、manifest 與 acceptance digest 格式均相符。App runtime configuration 直接讀回的 .NETCore 與 WindowsDesktop 均為 `8.0.32`。此離線匯出不包含條款接受／拒絕及安裝驗收。
- [ ] self-contained App 的一般啟動與使用流程、AGY 真人登入與背景刷新、UI／無障礙、乾淨 Windows 初裝及既有標準安裝的一鍵線上更新仍待驗。其他四個 provider 的正式成品真人登入／用量與背景刷新亦待驗。DLL＋CLI smoke、合成回歸、建置與下載驗證不代替 App 端到端及實機安裝驗收。

逐平台狀態見 [1.0.22 CLI 表](docs/CLI_COMPATIBILITY.md#1022)。

### 1.0.21 歷史正式版

`1.0.21 / sequence 1035` 已沿用同一組凍結候選正式公開。[v1.0.21 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.21) 公開時為 stable／latest；六件成品資料見 [1.0.21 版本說明](docs/releases/1.0.21.md)。

[source `959b12a3513296ba6e6817e09303ad80cf829622`](https://github.com/Sokaka/ai-usage-dashboard/commit/959b12a3513296ba6e6817e09303ad80cf829622)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/38373002648/attempts/1) run `38373002648` attempt `1`，Release ID `411485065`。App 為 `1.0.21`，Updater 沿用 [v1.0.20](docs/releases/1.0.20.md) 交付的已簽署 `1.0.18` 原始 bytes，來源 [source `137f8718e9efdfaa46b3d20b53984fc1a8c667ff`](https://github.com/Sokaka/ai-usage-dashboard/commit/137f8718e9efdfaa46b3d20b53984fc1a8c667ff)。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/38372264365/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,634 passed／0 failed／0 skipped；production line coverage 74.93%（50,216／67,015，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/38373002648/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,634 passed／0 failed／0 skipped；production line coverage 74.93%（50,216／67,015，門檻 70%）；同一 run／attempt 完成建置、簽署、驗簽與六件成品凍結。
- [x] 六件成品的 Release／asset ID、大小與 SHA256、三份 canonical sidecar、production public trust feed 簽章及 draft 匿名存取拒絕已核對。正式公開後，以無 token／cookie 的 client 匿名下載六件原凍結成品，latest feed 的 source、version、sequence 與簽章相符；下載 bytes 與原凍結候選一致。六件合計 `106963768` bytes。
- [ ] 乾淨 Windows 安裝、既有標準安裝的一鍵線上更新、安裝後 UI／無障礙。
- [ ] 回報問題的成員電腦、Claude Code `2.1.296` 的真人登入、額度顯示、背景更新及舊版 CLI 真人查詢；其他四個 provider 的真人登入／用量亦待驗，見 [1.0.21 CLI 表](docs/CLI_COMPATIBILITY.md#1021)。

本次使用合成 ACL 回歸確認副本路徑與安全檢查；問題診斷的簽章及內容核對不代替本版正式成品的真人驗收。

### 1.0.20 歷史正式版

`1.0.20 / sequence 1034` 已沿用同一組凍結候選正式公開。[v1.0.20 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.20) 公開時為 stable／latest；六件成品資料見 [1.0.20 版本說明](docs/releases/1.0.20.md)。

[source `d618a2680a6d0be6afcc7b25b231bcd768c0b030`](https://github.com/Sokaka/ai-usage-dashboard/commit/d618a2680a6d0be6afcc7b25b231bcd768c0b030)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/37557317791/attempts/1) run `37557317791` attempt `1`，Release ID `405283920`。 App 為 `1.0.20`，Updater 沿用 [v1.0.19](docs/releases/1.0.19.md) 交付的已簽署 `1.0.18` 原始 bytes，來源 [source `137f8718e9efdfaa46b3d20b53984fc1a8c667ff`](https://github.com/Sokaka/ai-usage-dashboard/commit/137f8718e9efdfaa46b3d20b53984fc1a8c667ff)。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/37556717057/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,631 passed／0 failed／0 skipped；production line coverage 74.95%（50,218／67,002，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/37557317791/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,631 passed／0 failed／0 skipped；production line coverage 74.95%（50,218／67,002，門檻 70%）；同一 run／attempt 完成建置、簽署、驗簽與六件成品凍結。
- [x] 六件成品的 Release／asset ID、大小與 SHA256、三份 canonical sidecar、production public trust feed 簽章及 draft 匿名存取拒絕已核對。正式公開後，以無 token／cookie 的 client 匿名下載六件原凍結成品，latest feed 的 source、version、sequence 與簽章相符；下載 bytes 與原凍結候選一致。 六件合計 `106963725` bytes。
- [ ] 乾淨 Windows 安裝、既有標準安裝的一鍵線上更新、安裝後 UI／無障礙。
- [ ] 本版成品的 Claude Code `2.1.292` 真人登入、額度顯示、背景更新及舊版 CLI 真人查詢；其他四個 provider 的真人登入／用量亦待驗，見 [1.0.20 CLI 表](docs/CLI_COMPATIBILITY.md#1020)。

候選前的 source probe 讀取三個額度項目且回應宣告零活動；不代替正式成品的真人額度顯示驗收。

發布前的 [PR CI attempt 1](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/37555581438/attempts/1) 有一個既有 WPF 測試超過 10 秒 deadline，結果為 4,630 passed／1 failed；[同一 PR head 的完整重跑](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/37555581438/attempts/2) 為 4,631 passed／0 failed／0 skipped。該案例本機定向測試通過，執行 371 ms；本次正式 source 的 main CI 亦通過。逾時根因仍未定位，未修改該案例的 harness 或延長 timeout；重跑通過不代表根因已修復。

### 1.0.19 歷史正式版

`1.0.19 / sequence 1033` 已沿用同一組凍結候選正式公開。[v1.0.19 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.19) 公開時為 stable／latest；六件成品資料見 [1.0.19 版本說明](docs/releases/1.0.19.md)。

[source `c562db0db0965a1e040eb8f0d82610e5f7e9b43e`](https://github.com/Sokaka/ai-usage-dashboard/commit/c562db0db0965a1e040eb8f0d82610e5f7e9b43e)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36639029950/attempts/1) run `36639029950` attempt `1`，Release ID `399573497`。App 為 `1.0.19`，Updater 沿用 `v1.0.18` 已簽署的原始 bytes，來源 [source `137f8718e9efdfaa46b3d20b53984fc1a8c667ff`](https://github.com/Sokaka/ai-usage-dashboard/commit/137f8718e9efdfaa46b3d20b53984fc1a8c667ff)。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36638254002)：Release 建置 0 warnings／errors，完整測試 4,604 passed／0 failed／0 skipped；production line coverage 75.01%（49,975／66,621，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36639029950/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,604 passed／0 failed／0 skipped；production line coverage 75.02%（49,976／66,621，門檻 70%）；同一 attempt 完成建置、簽署、驗簽與六件成品凍結。
- [x] 六件 Release asset ID、大小、SHA256、三份 canonical sidecar、stable feed 簽章及 draft 匿名存取拒絕已核對。正式公開後，以無 token／cookie 的 client 匿名下載六件原凍結成品，latest feed 的 source、version、sequence 與簽章相符；六件合計 `106959894` bytes。
- [ ] 乾淨 Windows 安裝、既有標準安裝的一鍵線上更新、安裝後 UI／無障礙。
- [ ] 本版成品的 Claude Code `2.1.285` 真人登入、額度顯示、背景更新及舊版 CLI 真人查詢；其他四個 provider 的真人登入／用量亦待驗，見 [1.0.19 CLI 表](docs/CLI_COMPATIBILITY.md#1019)。

候選前的一次受控 Claude 查詢只證實 `fallback_credit: null` 的回應格式，沒有額度數字；不能代替正式成品的真人額度顯示驗收。

### 1.0.18 歷史正式版

`1.0.18 / sequence 1032` 已沿用同一組凍結候選正式公開。[v1.0.18 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.18) 公開時為 stable／latest；六件成品資料見 [1.0.18 版本說明](docs/releases/1.0.18.md)。

[source `137f8718e9efdfaa46b3d20b53984fc1a8c667ff`](https://github.com/Sokaka/ai-usage-dashboard/commit/137f8718e9efdfaa46b3d20b53984fc1a8c667ff)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36516000991/attempts/1) run `36516000991` attempt `1`，Release ID `398796172`。App 與新版 Updater 均為 `1.0.18`，由同一 source 建置；沒有沿用舊 Updater。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36515493836/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,593 passed／0 failed／0 skipped；production line coverage 75.03%（49,982／66,620，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36516000991/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,593 passed／0 failed／0 skipped；production line coverage 75.02%（49,975／66,620，門檻 70%）；同一 attempt 建置、簽署、驗簽與凍結。
- [x] 六件 Release／asset ID、大小、SHA256、三份 canonical sidecar、production public trust `aud-prod-20260907-a` 的 feed 簽章與 draft 匿名拒絕均通過。正式公開後以無 token／cookie 的 client 匿名下載六件原凍結成品，latest／tag source 與 signed latest feed 相符；前後 bytes 不變，六件合計 `106959938` bytes。
- [x] 正式 App ZIP 預設 English，English 1,851 筆／繁體中文 1,851 筆資源均與本次 source 相符，process `CurrentCulture` 不變。直接讀取正式 Updater single-file 內的 main／Core assemblies，423 項雙語文案、合成 preferences／舊參數 fallback 與明確語系優先檢查通過；embedded stable feed／channel／production trust bytes 及 EXE 版本、source、大小與 SHA256 均相符。這是正式成品的合成檢查，未執行安裝、真人 UI 或 provider。
- [ ] 乾淨 Windows 安裝、官方舊 Updater → `1.0.18` App 按鈕更新、維護副本與 Windows 登錄交接、安裝後 UI／無障礙。
- [ ] 五平台真人登入、手動／背景用量及失敗處理；見 [1.0.18 CLI 表](docs/CLI_COMPATIBILITY.md#1018)。

首次透過舊 `1.0.16` Updater 升級時，舊 parent 完成尾訊仍可能是中文；新 `1.0.18` 維護 Updater 接手後跟隨所選語系。正式成品的合成檢查不代替上述實機驗收。

### 1.0.17 歷史正式版

`1.0.17 / sequence 1031` 已沿用同一組凍結候選正式公開。[v1.0.17 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.17) 公開時為 stable／latest；六件成品資料見 [1.0.17 版本說明](docs/releases/1.0.17.md)。

[source `8b45ee81b16bea6e387489e576323cfeb8bd32e6`](https://github.com/Sokaka/ai-usage-dashboard/commit/8b45ee81b16bea6e387489e576323cfeb8bd32e6)；[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36508603265/attempts/1) run `36508603265` attempt `1`，Release ID `398757069`。App 來自本次 source，Updater 沿用 `v1.0.16` 已簽署的 `1.0.16` 原始 bytes，source [`ec810d852b5ff93adfd2cc039008e0d1ba3c4771`](https://github.com/Sokaka/ai-usage-dashboard/commit/ec810d852b5ff93adfd2cc039008e0d1ba3c4771)。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36508046906/attempts/1)：Release 建置 0 warnings／errors，完整測試 4,538 passed／0 failed／0 skipped；production line coverage 74.96%（49,814／66,458，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36508603265/attempts/1) attempt `1`：Release 建置 0 warnings／errors，完整測試 4,538 passed／0 failed／0 skipped；production line coverage 74.96%（49,814／66,458，門檻 70%）；同一 attempt 完成建置、簽署、驗簽與六件成品凍結。
- [x] 已核對六件 asset ID／size／SHA256、三份 sidecar、production public trust feed 簽章及 draft 匿名存取拒絕。正式公開後匿名下載六件原凍結成品，latest feed 與凍結 feed 相同；六件合計 `106956341` bytes。
- [x] 正式 App ZIP 預設 English；English／繁體中文各 1,851 筆資源與 source 相符，process `CurrentCulture` 不變。直接載入同包 App／Core 的 53 組 helper 檢查共 159 次呼叫、8 組卡片共 24 次語系呈現檢查通過，驗證已知原因翻譯、未知診斷及 CLI 資訊保留、語系切換；此檢查沒有執行真人 UI 或 provider。
- [ ] 乾淨 Windows 初裝、`1.0.16` → `1.0.17` App 一鍵更新、安裝後卡片警示與完整 UI／無障礙驗收。
- [ ] 五平台真人登入、手動／背景用量及失敗處理；見 [1.0.17 CLI 表](docs/CLI_COMPATIBILITY.md#1017)。

### 1.0.16 歷史正式版

`1.0.16 / sequence 1030` 已沿用同一組凍結候選正式公開（[source `ec810d852b5ff93adfd2cc039008e0d1ba3c4771`](https://github.com/Sokaka/ai-usage-dashboard/commit/ec810d852b5ff93adfd2cc039008e0d1ba3c4771)）。[v1.0.16 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.16) 公開時為 stable／latest；Release ID `398675153`，六件成品資料見 [1.0.16 版本說明](docs/releases/1.0.16.md)。App 與新版 Updater 均來自同一 source；本版提供 English／繁體中文介面與語系設定匯入匯出。

- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36491036747/attempts/1)：Release 建置（0 warnings／0 errors）與完整測試（4,507 passed／0 failed／0 skipped）通過，production line coverage 74.94%（49,778／66,425，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36491733896/attempts/1) attempt 1：Release 建置（0 warnings／0 errors）與完整測試（4,507 passed／0 failed／0 skipped）通過，production line coverage 74.93%（49,771／66,425，門檻 70%），同一 attempt 建置、簽署、驗簽及凍結六件成品。
- [x] 已核對 freeze receipt、Release ID `398675153`、source、sequence `1030`、六件 asset ID／size／SHA256 與三份 sidecar；production public trust `aud-prod-20260907-a` 的 feed 驗簽通過。
- [x] 正式公開後已匿名下載六件原凍結成品，核對 Release／latest／tag target、資產身分與 bytes；latest stable feed 與凍結 feed 相同，六件合計 `106955747` bytes。
- [x] 已從本次 App ZIP 讀回預設 English、English／繁體中文各 1,849 筆資源；全部值與 source 相符（XML 換行正規化後），process `CurrentCulture` 不變。
- [x] 開發階段以合成資料完成 7 項舊版 preferences／portable settings reader／writer probe及 1 項新版寫入 round-trip（共 8 項）：舊版讀取 fallback、5 個舊版寫入入口阻擋新版格式，以及舊版匯入拒絕。舊 reader／writer source 已與 `c990862cd10fbb929201f4780ee0482131fa4884` 核對；這是資料讀寫驗證，不是安裝或更新驗收。
- [ ] 乾淨 Windows 初裝與條款接受／拒絕、`1.0.15` → `1.0.16` App 一鍵更新及新版 Updater 交接。
- [ ] 五平台真人登入、手動／背景用量、基準與最新正式 CLI、帳號隔離、取消與失敗處理；見 [1.0.16 CLI 表](docs/CLI_COMPATIBILITY.md#1016)。
- [ ] 完整 UI／無障礙驗收。

匿名下載與驗簽、合成 reader／writer probe 不代替安裝或 App 更新按鈕驗收；歷史版本與其他 source 的實機結果不改列為本版通過。

### 1.0.15 歷史正式版

`1.0.15 / sequence 1029` 已沿用同一組凍結候選正式公開（[source `605e765d16e75bb37afd15843ea8349cc1187fb0`](https://github.com/Sokaka/ai-usage-dashboard/commit/605e765d16e75bb37afd15843ea8349cc1187fb0)）。[v1.0.15 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.15) 公開時為 stable／latest；Release ID `398185364`，六件成品資料見 [1.0.15 版本說明](docs/releases/1.0.15.md)。本版沿用 `v1.0.14` 正式版中的 `1.0.12` Updater 原始 bytes，source [`1f7dfa10c606e500096f7af3472ee3277a94615a`](https://github.com/Sokaka/ai-usage-dashboard/commit/1f7dfa10c606e500096f7af3472ee3277a94615a)。

- [x] 本版減少展開浮窗的重複排版，交付上述九項使用者體驗與操作回饋修正；沿用 `1.0.14` 的背景週期與服務排隊。
- [x] [同 source Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36414232487)：Release 建置與完整測試（4,393 passed／0 failed／0 skipped）通過，production line coverage 74.36%（48,895／65,755，門檻 70%）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36415082312/attempts/1) attempt 1：Release 建置與完整測試（4,393 passed／0 failed／0 skipped）通過，production line coverage 74.36%（48,895／65,755，門檻 70%），同一 attempt 建置、簽署、驗簽並凍結六件成品。
- [x] 原始 freeze receipt、Release ID `398185364`、run `36415082312` attempt `1`、source、sequence `1029`、六件 asset ID／大小／SHA256 與三份 sidecar 已獨立核對。
- [x] 正式公開後已匿名下載六件原凍結成品，前後核對同一 Release／latest／tag target、asset ID／名稱／大小／SHA256、三份 sidecar 與 latest stable feed `1963` bytes／SHA256 `ef339f3e8a9a6dc9412e84366cc89b23b1c226e16989228b16a387f4458ba09b`；production public trust 對 RSA-PSS-SHA256 驗簽通過，六件合計 `106808780` bytes。
- [ ] 乾淨 Windows 初裝與條款接受／拒絕、`1.0.14` → `1.0.15` App 一鍵更新及適用的 Updater 交接。
- [ ] 五平台真人登入、手動／背景用量、基準與最新正式 CLI、帳號隔離、取消與失敗處理；見 [1.0.15 CLI 表](docs/CLI_COMPATIBILITY.md#1015)。
- [ ] 完整 UI／無障礙驗收。

匿名下載與驗簽不代替安裝或 App 更新按鈕驗收；歷史版本與其他 source 的實機結果不改列為本版通過。

### 1.0.14 歷史正式版

`1.0.14 / sequence 1028` 已沿用原凍結候選正式公開（[source `15cf33aa20c029003e9fa43f282e63d34d71cb3b`](https://github.com/Sokaka/ai-usage-dashboard/commit/15cf33aa20c029003e9fa43f282e63d34d71cb3b)）。[v1.0.14 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.14) 公開時為 stable／latest；Release ID `398013563`，六件成品資料見 [1.0.14 版本說明](docs/releases/1.0.14.md)。本版調整各卡片背景刷新與服務排隊，沿用 `v1.0.13` 正式版中的 `1.0.12` Updater 原始 bytes。

- [x] Source 已實作每 10 秒檢查卡片是否到期、最多四張卡片並行、同卡片工作合併，以及停止與關機時的工作追蹤。
- [x] Source 已調整服務排隊及查詢期限起算，保留身分、帳號隔離與用量安全檢查；較舊結果、帳號異動、晚到快取寫入及 reset／stale 邊界已有回歸案例。
- [x] 同 source 的 [Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36387172532) 通過 history privacy、restore、Release 建置（0 warnings／0 errors）、完整測試（4,368 passed／0 failed／0 skipped）、production line coverage 74.35%（48,810／65,645，門檻 70%）與封裝 gates。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36388741696/attempts/1) attempt 1 通過相同測試數與覆蓋率，並在同一 attempt 建置、簽署、驗簽及凍結六件成品；SDK `8.0.425`、runtime `8.0.31`。
- [x] 原始 freeze receipt、Release ID `398013563`、run `36388741696` attempt 1、source、sequence `1028`、六件 asset ID／大小／SHA256、三份 sidecar 與 production key feed 簽章已獨立核對；沿用 Updater 與 `v1.0.13` 的 `1.0.12` 原 bytes 相同。

- [x] 正式公開後以無 token／cookie 的 client 匿名下載六件原凍結成品，前後核對同一 Release／latest／tag target、asset ID／名稱／大小／SHA256、三份 sidecar 與 latest stable feed `1928` bytes／SHA256 `83ce24d92c9f39ab0f418235d6d7e38a73364c5319e474fc89fdc744609024a0`；production public trust 驗簽通過，六件合計 `106806192` bytes。
- [ ] 乾淨 Windows 初裝與條款接受／拒絕、`1.0.13` → `1.0.14` App 一鍵更新及適用的 Updater 交接。
- [ ] 五平台真人登入、手動／背景用量、基準與最新正式 CLI、帳號隔離、取消與失敗處理；見 [1.0.14 CLI 表](docs/CLI_COMPATIBILITY.md#1014)。
- [ ] 完整 UI／無障礙驗收。

匿名下載與驗簽不代替安裝或 App 更新按鈕驗收；歷史版本與其他 source 的實機結果不改列為本版通過。

### 1.0.13 歷史正式版

`1.0.13 / sequence 1027` 已沿用原凍結候選正式公開（[source `f98b36cc9efd78b6ae2a7cf38956241f1690aef8`](https://github.com/Sokaka/ai-usage-dashboard/commit/f98b36cc9efd78b6ae2a7cf38956241f1690aef8)）。[v1.0.13 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.13) 公開時為 stable／latest；Release ID `397172037`，六件成品資料見 [1.0.13 版本說明](docs/releases/1.0.13.md)。本版只調整浮窗選單的「自動排序規則」標示，沿用前一正式版已簽署的 `1.0.12` Updater 原始 bytes。

- [x] 同 source 的 [Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36232019499) 通過 Release 建置（0 warnings／0 errors）、完整測試（4,320 passed／0 failed／0 skipped）與 production line coverage 74.27%（48,540／65,360）。
- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36232360073/attempts/1) attempt 1 通過 Release 建置（0 warnings／0 errors）、完整測試（4,320 passed／0 failed／0 skipped）與 production line coverage 74.27%（48,540／65,360），並簽署、驗證及凍結六件成品。
- [x] Draft 候選的 freeze receipt、Release ID `397172037`、run `36232360073` attempt 1、source、sequence `1027`、六件 asset ID／大小／SHA256 與三份 sidecar 已獨立核對；production public trust 對 stable feed 的簽章驗證通過，沿用 Updater 與 v1.0.12 原 bytes 相同。
- [x] 正式公開後以無 token／cookie 的 client 匿名下載六件原凍結成品，核對 tag target、資產 ID／大小／SHA256、三份 sidecar 與最新 stable feed 1,923 bytes／SHA256 `b5d09bddf71f3a10d1924b1305d55e7da5e30d689010e6604bcc9dea03d75ca2`；production public trust 驗簽通過，六件合計 106,800,906 bytes。

`1.0.13` 尚未完成乾淨 Windows 初裝與條款視窗接受／拒絕、舊版 Updater 自我交接、既有標準安裝從 `1.0.12` 的 App 一鍵線上更新、五個平台官方 CLI 的真人登入／用量、舊版與最新版 CLI 逐版實測及完整 UI／無障礙驗收。匿名下載與驗簽不代替安裝或 App 更新按鈕驗收；歷史版本的實機結果不沿用為本版結果。逐平台狀態見 [1.0.13 CLI 實測表](docs/CLI_COMPATIBILITY.md#1013)。

### 1.0.12 歷史正式版

`1.0.12 / sequence 1026` 已沿用原凍結候選正式公開（[source `1f7dfa10c606e500096f7af3472ee3277a94615a`](https://github.com/Sokaka/ai-usage-dashboard/commit/1f7dfa10c606e500096f7af3472ee3277a94615a)）。[v1.0.12 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.12) 公開時為 stable／latest；Release ID `397119353`，六件成品資料見 [1.0.12 版本說明](docs/releases/1.0.12.md)。本版重新建置 Updater，App 與 Updater 版本皆為 `1.0.12`。

- [x] 同 source 的 [Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36222460207) 通過。[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36222763387/attempts/1) 通過 Release 建置（0 warnings／0 errors）、完整測試（4,320 passed／0 failed／0 skipped）與 production line coverage 74.27%（48,540／65,360）。
- [x] 已從 draft 候選獨立核對 freeze receipt、Release ID、run／attempt、source、sequence，以及六件成品的 asset ID、大小、SHA256 與三份 sidecar；production public trust 對 stable feed 的 RSA-PSS-SHA256 驗簽通過。
- [x] 正式公開後，以無 GitHub token 或 cookie 的 client 匿名下載六件原凍結成品。Release ID、tag target、六件 asset ID／名稱／大小／SHA256、三份 sidecar、stable feed `1.0.12 / sequence 1026`／App 與 Updater source／正式 URL、RSA-PSS-SHA256 簽章及 latest feed bytes 均與原凍結候選一致；六件合計 106,800,947 bytes。

`1.0.12` 尚未完成乾淨 Windows 使用者的首次安裝條款視窗接受／拒絕、舊版 Updater 自我交接、既有標準安裝的一鍵線上更新、五個平台官方 CLI 的真人登入／用量、舊版與最新版 CLI 逐版實測及完整 UI／無障礙驗收。匿名下載與驗簽不代替安裝或 App 更新按鈕驗收；歷史版本的實機結果不沿用為本版結果。逐平台狀態見 [1.0.12 CLI 實測表](docs/CLI_COMPATIBILITY.md#1012)。

### 1.0.11 歷史正式版

`1.0.11 / sequence 1025` 已沿用原凍結候選正式公開（[source `ce5ad8512a364b676e169eb61de508bd90d5b747`](https://github.com/Sokaka/ai-usage-dashboard/commit/ce5ad8512a364b676e169eb61de508bd90d5b747)）。[v1.0.11 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.11) 當時為 stable／latest；Release ID `397087021`，六件成品資料見 [1.0.11 版本說明](docs/releases/1.0.11.md)。本版沿用前一正式版已簽署的 Updater 原始 bytes，維護 Updater 版本仍為 `1.0.8`。

- [x] 同 source 的 [Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36217678379) 通過。[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36218285497) attempt 1 通過 Release 建置（0 warnings／0 errors）、完整測試（4,320 passed／0 failed／0 skipped）與 production line coverage 74.26%（48,540／65,361）。
- [x] 已從 draft 候選獨立核對 freeze receipt、Release ID、run／attempt、source、sequence，以及六件成品的 asset ID、大小、SHA256 與三份 sidecar；production public trust 對 stable feed 的 RSA-PSS-SHA256 驗簽通過。
- [x] ZIP 有 323 個項目，App ProductVersion 為 `1.0.11+ce5ad8512a364b676e169eb61de508bd90d5b747`，沿用的 Updater ProductVersion 為 `1.0.8+2241852d355767f2922a0e933b7c29d294e3ef00`。
- [x] 正式公開後，以無 GitHub token 或 cookie 的 client 匿名下載六件原凍結成品。Release ID、tag target、六件 asset ID／名稱／大小／SHA256、三份 sidecar、stable feed `1.0.11 / sequence 1025`／source／正式 URL、RSA-PSS-SHA256 簽章及 latest feed bytes 均與原凍結候選一致；六件合計 106,800,768 bytes。

`1.0.11` 尚未完成實際官方 CLI 登入／用量、舊版與最新版 CLI 逐版實測、既有標準安裝的一鍵線上更新、舊版 Updater 自我交接、乾淨 Windows 初裝及完整 UI／無障礙驗收。匿名下載與驗簽不代替安裝或 App 更新按鈕驗收；歷史版本的實機結果不沿用為本版結果。逐平台狀態見 [1.0.11 CLI 實測表](docs/CLI_COMPATIBILITY.md#1011)。

### 1.0.10 歷史正式版

`1.0.10 / sequence 1024` 已沿用原凍結候選正式公開（[source `79c0cae673078d74f92ef84f82f6ea316f707363`](https://github.com/Sokaka/ai-usage-dashboard/commit/79c0cae673078d74f92ef84f82f6ea316f707363)）。[v1.0.10 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.10) 當時為 stable／latest；Release ID `396383087`，tag target、source 與六件 asset identity 均與凍結候選一致。Grok 與 Copilot 的訂閱方案顯示變更，以及六件成品資料見 [1.0.10 版本說明](docs/releases/1.0.10.md)。本版沿用前一正式版已簽署的 Updater 原始 bytes，維護 Updater 版本仍為 `1.0.8`。

- [x] 同 source 的 [Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36104797457) 通過。[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36105323919) attempt 1 通過 Release 建置（0 warnings／0 errors）、完整測試（4,286 passed／0 failed／0 skipped）與 production line coverage 74.49%（48,346／64,901）。
- [x] 已從 draft 候選獨立核對 freeze receipt、Release ID、run／attempt、source、sequence，以及六件成品的 asset ID、大小、SHA256 與三份 sidecar；production public trust 對 stable feed 的 RSA-PSS-SHA256 驗簽通過。
- [x] ZIP 有 323 個項目，App ProductVersion 為 `1.0.10+79c0cae673078d74f92ef84f82f6ea316f707363`，沿用的 Updater ProductVersion 為 `1.0.8+2241852d355767f2922a0e933b7c29d294e3ef00`。正式公開後，latest Release metadata 的 tag、source、Release ID 與六件 asset identity 已回讀確認。
- [x] 正式公開後，以無 GitHub token 或 cookie 的 client 匿名下載六件原凍結成品。Release ID、tag target、六件 asset ID／名稱／大小／SHA256、三份 sidecar、stable feed `1.0.10 / sequence 1024`／source／正式 URL、RSA-PSS-SHA256 簽章及 latest feed bytes 均與原凍結候選一致；六件合計 106,792,015 bytes。

`1.0.10` 尚未完成實際官方 CLI 登入／用量、舊版與最新版 CLI 逐版實測、既有標準安裝的一鍵線上更新、舊版 Updater 自我交接、乾淨 Windows 初裝及完整 UI／無障礙驗收。匿名下載與驗簽不代替安裝或 App 更新按鈕驗收；歷史版本的實機結果不沿用為本版結果。逐平台狀態見 [1.0.10 CLI 實測表](docs/CLI_COMPATIBILITY.md#1010)。

### 1.0.9 歷史正式版

`1.0.9 / sequence 1023` 已沿用原凍結候選正式公開（[source `51d7cfd5d6ef31775b862967afc95a20223a5774`](https://github.com/Sokaka/ai-usage-dashboard/commit/51d7cfd5d6ef31775b862967afc95a20223a5774)）。[v1.0.9 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.9) 當時為 immutable stable／latest；Release ID `395846934`，tag target、source 與六件 asset identity 均與凍結候選一致。變更與六件成品資料見 [1.0.9 版本說明](docs/releases/1.0.9.md)。本版 App 的 `src/` 與 `1.0.8` 相同；沿用前版已簽署的 Updater 原始 bytes，維護 Updater 版本仍為 `1.0.8`。

- [x] 同 source 的 [Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36022467564) 通過。[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/36023166191) attempt 1 通過 Release 建置（0 warnings／0 errors）、完整測試（4,262 passed／0 failed／0 skipped）與 production line coverage 74.46%（48,278／64,841）。
- [x] 已從 draft 候選獨立核對 freeze receipt、Release ID、run／attempt、source、sequence，以及六件成品的 asset ID、大小、SHA256 與三份 sidecar；production public trust 對 stable feed 的 RSA-PSS-SHA256 驗簽通過。
- [x] ZIP 有 323 個項目，隨包指南與候選 source 相符。正式公開後，latest Release metadata 的 tag、source、Release ID 與六件 asset identity 已回讀確認。
- [x] 正式公開後，以無 GitHub token 或 cookie 的 client 從 latest 端點匿名下載六件原成品。Release ID、tag target、六件 asset ID／名稱／大小／SHA256、三份 sidecar、stable feed `1.0.9 / sequence 1023`／source／正式 URL、RSA-PSS-SHA256 簽章及 latest feed bytes 均與原凍結候選一致；六件合計 106,791,195 bytes。
- [x] 以 Updater `CreateHttpClient()` 設定對正式 latest feed 執行唯讀 GET，取得 HTTP 200、1,916 bytes，SHA256 與凍結 feed 相同。這沒有啟動 `1.0.8` App 按鈕或安裝流程。
- [x] 2026-09-25 使用者回報從既有 `1.0.8` App 執行更新成功；本機核對交易 `Committed`、App 重啟、Windows 安裝紀錄，以及 323 個安裝檔案與公開 ZIP 相符。詳見 [1.0.9 版本說明](docs/releases/1.0.9.md#已完成的檢查)。

`1.0.9` 尚未完成實際官方 CLI 登入／用量、舊版與最新版 CLI 逐版實測、舊版 Updater 自我交接、乾淨 Windows 初裝及完整 UI／無障礙驗收。本次安裝結果只涵蓋這台既有標準安裝；歷史版本的實機結果不沿用為本版結果。逐平台狀態見 [1.0.9 CLI 實測表](docs/CLI_COMPATIBILITY.md#109-歷史正式版)。

### 1.0.8 歷史正式版

`1.0.8 / sequence 1022` 已沿用原凍結候選正式公開（[source `2241852d355767f2922a0e933b7c29d294e3ef00`](https://github.com/Sokaka/ai-usage-dashboard/commit/2241852d355767f2922a0e933b7c29d294e3ef00)）。[v1.0.8 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.8) 當時為 immutable stable／latest；Release ID `395529211`，tag target、source 與六件 asset identity 均與凍結候選一致。變更與六件成品資料見 [1.0.8 版本說明](docs/releases/1.0.8.md)。

- [x] 同 source 的 [Windows CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/35980432912) 通過。[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/35981500721) attempt 1 通過 Release 建置（0 warnings／0 errors）、完整測試（4,257 passed／0 failed／0 skipped）與 production line coverage 74.47%（48,286／64,841）。
- [x] 已從 draft 候選獨立核對 freeze receipt、Release ID、run／attempt、source、sequence，以及六件成品的 asset ID、大小、SHA256 與三份 sidecar；production public trust 對 stable feed 的 RSA-PSS-SHA256 驗簽通過。
- [x] ZIP 有 323 個項目，隨包指南與候選 source 相符。正式公開後，latest Release metadata 的 tag、source、Release ID 與六件 asset identity 已回讀確認。
- [x] 正式公開後，以無 GitHub token 或 cookie 的 client 從 latest 端點匿名下載六件成品。Release ID、tag target、六件 asset ID／名稱／大小／SHA256、三份 sidecar、stable feed `1.0.8 / sequence 1022`／source／正式 URL、RSA-PSS-SHA256 簽章及 latest feed bytes 均與原凍結候選一致；六件合計 106,791,242 bytes。

`1.0.8` 的 Codex 舊版 count-only、逐券狀態／到期時間及 Claude 新舊格式已有合成回歸測試；本版仍未完成實際官方 CLI 登入／用量、安裝、signed online update、舊版 Updater 自我交接、完整 UI／無障礙驗收。歷史版本的實機結果不沿用為本版結果。逐平台狀態見 [1.0.8 CLI 實測表](docs/CLI_COMPATIBILITY.md#108-歷史正式版)。

### 1.0.7 歷史正式版

`1.0.7 / sequence 1021` 已沿用原凍結候選正式公開（[source `c4ad25f41e973b508583252945aafa05572a4299`](https://github.com/Sokaka/ai-usage-dashboard/commit/c4ad25f41e973b508583252945aafa05572a4299)）。同一筆 [v1.0.7 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.7) 當時為 immutable stable／latest；Release ID `394622165`、tag target 與六件成品的 asset ID、大小及 SHA256 均維持凍結值。變更與下載檔案資訊見 [1.0.7 版本說明](docs/releases/1.0.7.md)。

- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/35857959043) attempt 1 通過 Release 建置與完整測試：0 warnings／0 errors，4,208 passed／0 failed／0 skipped，production line coverage 74.39%（47,907／64,400）。同一個 attempt 完成更新清單簽署、驗簽與六件成品凍結。
- [x] 發布前已核對 freeze receipt、Release ID、run／attempt、source、sequence、六件 asset identity／大小／SHA256 與三份 sidecar；production public trust 對 stable feed 的 RSA-PSS-SHA256 驗簽通過。
- [x] 正式 ZIP 展開為 323 個檔案，App 目錄只有 App 與 ClaudeCapture 兩個 EXE；Setup DLL 存在，standalone Setup／AGY Capture、Spike、provider CLI、`createdump` 與 Setup runtime/deps 檔均不存在。
- [x] WithSecure Client Security `26.2.158` 對正式 ZIP 掃描 306 項、對展開內容掃描 305 項，harmful 0、skipped 0。Exact candidate 啟動與兩次 AGY refresh 期間沒有新的 DeepGuard／infection event；此結果只涵蓋本次一台受管機器與 exact bytes。
- [x] 同一 exact candidate 以 portable 路徑啟動，並以 `apply-local --no-restart` 套用至既有標準安裝。交易為 `Committed`、沒有 staging；323 個 ZIP payload 逐檔相符，previous 舊版完整保留。App、維護 Updater、Windows 安裝紀錄與開始選單均已核對，canonical App 重新啟動且正常回應。
- [x] Portable 與 canonical 啟動都取得新的 AGY 用量 snapshot；直接 child 只有已核准且具有效簽章的官方 `agy.exe`，沒有 `cmd.exe`、PowerShell、standalone Setup 或 AGY Capture helper，也沒有重新建立舊 status line/helper。
- [x] 2026-09-23 正式公開後，以不帶 GitHub token 或 cookie 的 client 經 latest Release API 核對並下載六件 Release assets；tag target、Release／asset identity、大小、SHA256、三份 sidecar，以及 latest stable feed 的 version、sequence、source、正式網址與 RSA-PSS-SHA256 簽章均與原凍結候選一致。六件共 106,781,209 bytes。

`1.0.7` 的 exact frozen 成品已完成上述本機封裝、安全掃描、AGY runtime、離線安裝與公開端點 smoke，但仍未完成乾淨 Windows 初裝、App 內一鍵 signed online update、舊版 Updater 自我交接、custom install root、High Contrast、多螢幕／混合 DPI、完整 UI／無障礙，以及 Claude、Codex、GitHub Copilot、Grok 的真人登入與五個 provider 的完整帳號流程驗收。離線 `apply-local` 不等於 signed online update；既有 AGY 登入下的 `/usage` 成功也不等於登入流程已驗證。逐平台狀態見 [1.0.7 CLI 實測表](docs/CLI_COMPATIBILITY.md#107)。

### 1.0.6 歷史正式版

`1.0.6 / sequence 1020` 已沿用原凍結候選正式公開（[source `abbcb67bebdd5e97e4414e66ed5329518b0a15b3`](https://github.com/Sokaka/ai-usage-dashboard/commit/abbcb67bebdd5e97e4414e66ed5329518b0a15b3)）。[v1.0.6 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.6) 是歷史 immutable stable 版本；Release ID `393937190`、tag target 與六件成品的 asset ID、大小及 SHA256 均維持凍結值。變更與下載檔案資訊見 [1.0.6 版本說明](docs/releases/1.0.6.md)。

- [x] 原始[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/35752107845) attempt 2 通過 Release 建置與完整測試：0 warnings／0 errors，4,307 passed／0 failed／0 skipped，production line coverage 75.09%（54,119／72,071）。同一個 attempt 完成更新清單簽署、驗簽與六件成品凍結。attempt 1 在簽署與上傳前停止，未建立 Release 或候選成品。
- [x] 發布前已下載 freeze receipt 與六件 draft assets，逐一核對 Release／asset identity、大小、SHA256、run／attempt、source、sequence 與三份 sidecar；以 production public trust 驗證 feed 簽章與正式網址。Release API 與 asset URL 在 draft 狀態下均對匿名請求回傳 404。
- [x] 2026-09-23 正式公開後，以未帶 GitHub Authorization、cookie 或 proxy 的 client，透過 latest Release API 核對六件 Release assets，再從正式 asset URL 匿名下載；stable feed 另由 latest URL 取得。完整 assets 清單、tag target、Release／asset identity、大小、SHA256、三份 sidecar，以及 feed 中的 version、sequence、source、正式網址與 RSA-PSS-SHA256 簽章均與原凍結候選一致；六件共 113,100,482 bytes。
- [x] 2026-09-23 以 exact candidate Updater 的 `apply-local --no-restart` 套用至既有標準安裝。Updater 自然關閉 App，transaction `Committed`、無 staging；新 current 的 328 個 ZIP payload 逐檔相符，previous 完整保留。App 與維護 Updater 的 ProductVersion、Windows 安裝紀錄及開始選單 target／working directory 均已核對，App 從 canonical 路徑重新啟動且正常回應。離線 installed manifest 的 source／release sequence 依設計為 null，不列為 signed online update。
- [x] 同一 exact candidate 在單螢幕 100% DPI、四個停靠角各完成高頻展開取樣；中間 resize／移動狀態保持 hidden，第一個可見 expanded frame 均已在最終位置，錯位可見 frame 為 0。經典藍、曜石黑、柔霧灰、櫻花粉四個一般主題的收合箭頭皆無 accent 背景／外框；捲動條實際像素分別符合 `#26344B`、`#24242B`、`#D7D1C8`、`#E5D2D9`。

`1.0.6` 的 exact frozen 成品已完成既有標準安裝的 `apply-local` 與指定 UI smoke，但仍未完成乾淨 Windows 初裝、App 內一鍵更新、舊版 Updater 自我交接、custom／portable、High Contrast、多螢幕／混合 DPI、完整 UI／無障礙，以及五個 provider 的真人登入與用量驗收。離線 `apply-local` 不等於 signed online update；歷史合成候選的 canonical managed E2E 也不能改列為本版正式成品的實機驗收。逐平台狀態見 [1.0.6 CLI 實測表](docs/CLI_COMPATIBILITY.md#106-歷史正式版)。

### 1.0.5 歷史正式版

`1.0.5 / sequence 1019` 已沿用原凍結候選正式公開（[source `9f3a77a6cb340eb7ea5a89398bb8f774fce8a2dc`](https://github.com/Sokaka/ai-usage-dashboard/commit/9f3a77a6cb340eb7ea5a89398bb8f774fce8a2dc)）。同一筆 [v1.0.5 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.5) 當時成為 immutable stable／latest；Release ID 與六件成品的 asset ID、大小及 SHA256 均維持凍結值。變更與下載檔案資訊見 [1.0.5 版本說明](docs/releases/1.0.5.md)。

- [x] 原始[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/35698661125) attempt 1 通過 Release 建置與完整測試：0 warnings／0 errors，4,305 passed／0 failed／0 skipped，production line coverage 75.17%（54,119／71,995）。同一個 run 完成更新清單簽署、驗簽與六件成品凍結。
- [x] 從 draft 候選 Release 獨立下載六件成品並核對 Release／asset identity、大小、SHA256 與三份 sidecar；以 production public trust 驗證 feed 簽章與 version、sequence、source、正式網址及兩個主要成品的大小／SHA256。草稿狀態的 Release API 與 asset URL 均已確認匿名回傳 404。
- [x] 正式公開後，以未帶 GitHub 憑證或 cookie 的 client，從 latest URL 匿名下載六件成品。六件共 113,099,733 bytes，asset ID、大小、SHA256、sidecar 與原凍結候選一致；feed 簽章再次驗證通過。
- [x] 下載的 ZIP 基本結構已核對：單一頂層目錄與 328 個項目，包含 LICENSE、元件清單、App 與 Setup EXE。這不是安裝驗收。
- [x] 2026-09-22 在既有標準安裝上，以正式 `1.0.5` Updater 的 `update-online` 經 stable HTTPS feed，將 `1.0.5-icon-verify.6` 本機預覽版更新為正式 `1.0.5`。Updater 退出碼 `0`，交易 `Committed`；manifest 的版本、sequence、source、大小及 SHA256、Windows 安裝紀錄和 App 版本均相符，維護 Updater SHA256 與正式成品相同，App 重新啟動且正常回應。詳細範圍見 [1.0.5 版本說明](docs/releases/1.0.5.md)。

`1.0.5` 的 exact frozen 成品仍未完成乾淨 Windows 初裝、App 內一鍵更新、舊版 Updater 自行下載並交接新版、custom／portable 操作、完整 UI／無障礙，以及五個 provider 的真人登入與用量驗收。本次正式線上更新由 `1.0.5` 獨立 Updater 發起，不等於 App 內一鍵流程或舊版 Updater 自我交接已驗證。上方合成候選的 canonical managed E2E 雖已通過，使用的不是本版正式成品，不能改列為 `1.0.5` 的實機驗收。逐平台狀態見 [1.0.5 CLI 實測表](docs/CLI_COMPATIBILITY.md#105-正式版)。

### 1.0.4 歷史正式版

`1.0.4 / sequence 1018` 已沿用原凍結候選正式公開（[source `4fa5b3c578c2e9a8bd22f53ff72a8ef8b91d200b`](https://github.com/Sokaka/ai-usage-dashboard/commit/4fa5b3c578c2e9a8bd22f53ff72a8ef8b91d200b)）。當時同一筆 [v1.0.4 GitHub Release](https://github.com/Sokaka/ai-usage-dashboard/releases/tag/v1.0.4) 為 stable／latest；Release ID 與六件成品的 asset ID、大小及 SHA256 均維持凍結值。變更與下載檔案資訊見 [1.0.4 版本說明](docs/releases/1.0.4.md)。

- [x] 原始[候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/35682687386) attempt 1 通過 Release 建置與完整測試：0 warnings／0 errors，4,304 passed／0 failed／0 skipped，production line coverage 75.17%（54,119／71,995）。同一個 run 完成更新清單簽署、驗簽與六件成品凍結。
- [x] 從候選 Release 獨立下載六件成品並核對 asset ID、大小、SHA256 與三份 sidecar；以 production public trust 驗證 feed 簽章與 version、sequence、source、正式網址及兩個主要成品的大小／SHA256。
- [x] 正式公開後，以未帶 GitHub 憑證、cookie 或 application proxy handler 的 client，從 latest URL 匿名下載 feed 與其餘五件成品。六件共 113,099,569 bytes，asset ID、大小、SHA256、sidecar 與原凍結候選一致；feed 簽章再次驗證通過。
- [x] 下載的 ZIP 基本結構已核對：單一頂層目錄與 328 個項目，包含 LICENSE、元件清單、App 與 Setup EXE。這不是安裝驗收。
- [x] 2026-09-22 在既有標準安裝上，以正式 `1.0.4` Updater 的 `update-online` 從 `1.0.3` 經 stable HTTPS feed 更新成功。Updater 退出碼 `0`，交易 `Committed`；manifest 的版本、sequence 與 source、Windows 安裝紀錄和 App 版本均相符，維護 Updater SHA256 與正式成品相同，App 重新啟動且正常回應。舊版 `1.0.3` 保留在交易中；詳細範圍見 [1.0.4 版本說明](docs/releases/1.0.4.md)。

`1.0.4` 的 exact frozen 成品仍未完成乾淨 Windows 初裝、App 內一鍵更新、舊版 Updater 自我交接、custom／portable 操作、完整 UI／無障礙，以及五個 provider 的真人登入與用量驗收。本次正式線上更新由 `1.0.4` 獨立 Updater 發起，維護 Updater 已升至 `1.0.4`，不等於上述兩種發起流程通過。上方 `1.0.6-verify` → `1.0.7-verify` canonical managed E2E 雖通過 17 項 assertion，但使用不同的合成候選與成品，不能改列為 `1.0.4` 的實機驗收。逐平台狀態見 [1.0.4 CLI 實測表](docs/CLI_COMPATIBILITY.md#104-正式版)。

### 1.0.3 歷史正式版

`1.0.3 / sequence 1017` 已沿用原凍結候選正式公開（[source `0b7a5d922e56b9590370d776a99642d5dd671b2c`](https://github.com/Sokaka/ai-usage-dashboard/commit/0b7a5d922e56b9590370d776a99642d5dd671b2c)）。當時同一筆 `v1.0.3` GitHub Release 為 stable／latest；成品未重建、重簽或替換。變更與下載檔案資訊見 [1.0.3 版本說明](docs/releases/1.0.3.md)。

- [x] [候選 workflow](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/34839329802) 的原始 attempt 1 通過 source 歷史隱私檢查、restore、Release 建置與完整測試：0 warnings／0 errors，4,115 passed／0 failed／0 skipped，production line coverage 75.79%（51,103／67,423），門檻維持 70%。
- [x] 同一 workflow 完成更新清單簽署與驗簽，並在 private repository 內以 draft／prerelease 凍結正好六件成品。正式發布沿用同一筆 Release；三個主要檔案的 size 與 workflow 紀錄 SHA256 已列於 [1.0.3 版本說明](docs/releases/1.0.3.md)。
- [x] 已從 Release 獨立下載六件成品；asset ID、size、SHA256、三個 sidecar、build artifact 與原始 workflow freeze 全部一致。下載的 feed 另以 pinned production 公鑰完成驗簽，內容的 source、version、sequence、網址與兩個主要成品的 size／SHA256 均相符。
- [x] 2026-09-15 正式公開後，以未帶 GitHub Authorization／cookie，且停用 application proxy handler 的 client 先匿名下載 latest stable feed 並驗簽，再下載其餘五件檔案。完整 assets pagination 已耗盡；六個 frozen asset ID、總計 113,016,854 bytes、逐件 SHA256、三份 sidecar、tag target、source、version、sequence 與正式網址均相符。
- [x] 六件成品、全部 328 個 ZIP 檔案與候選 workflow log 的有界靜態隱私檢查通過，0 findings；ZIP 亦通過完整 CRC、路徑、重複名稱、symlink、dependency profile、runtime pin 與五組離線 license export 檢查。Binary 檢查有可擷取字串與容器邊界，未遞迴拆解單檔 EXE 內嵌內容，也未對圖片做 OCR。
- [x] 已在既有 Windows 主機使用 exact frozen Updater／ZIP 執行 `apply-local`。Updater 自然關閉 App，transaction 狀態為 `Committed`；328 個 payload、candidate archive、previous 完整舊樹、App 與 maintenance Updater 版本、Windows 登錄及開始選單均核對相符。App 已重新啟動並正常回應，未強制終止程序或產生更新警告；離線 installed manifest 的 source／release sequence 依設計為 null，不冒充線上更新結果。

人工 UI、無障礙、首次 Windows 提示與五個 provider 的完整真人登入／用量驗收暫緩，不列為通過，也不作本輪文件及自動檢查的前置條件。Copilot 的舊版診斷及先前修正版畫面觀察範圍見 [1.0.3 實測表](docs/CLI_COMPATIBILITY.md#103-正式版)。

本版本尚未執行乾淨 Windows／VM 安裝、解除安裝／復原、正式 HTTPS 更新與反降級及 Updater 自更新；這些項目維持暫緩。已完成的匿名下載與簽章 smoke 不代替完整線上更新驗收；候選 feed 的 sequence 1017 與 workflow 驗簽也不能代替線上更新驗收。本次成品掃描與安裝驗證未讀取帳號設定或 credentials，也未執行 provider 驗收；既有帳號與設定的保留尚未另做真人驗收。

### 1.0.2 歷史候選

`1.0.2 / sequence 1016` 私有候選（[source `ea92eda861a80894b1d8c4d12d0cffd655ff92a7`](https://github.com/Sokaka/ai-usage-dashboard/commit/ea92eda861a80894b1d8c4d12d0cffd655ff92a7)）未公開，Release 保持 draft／prerelease；變更與下載檔案資訊見 [1.0.2 版本說明](docs/releases/1.0.2.md)。以下僅適用於該版成品，不代替 `1.0.3` 驗收。

- [x] [候選 CI](https://github.com/Sokaka/ai-usage-dashboard/actions/runs/34795351636) 的原始 attempt 1 通過歷史隱私檢查、restore、建置與完整測試：4,027 passed／0 failed／0 skipped，production line coverage 75.75%（51,006／67,332），門檻維持 70%。
- [x] 同 source、原 build run／attempt 的六件成品已簽署、上傳及凍結；下載 bytes、asset ID、size、SHA256、build artifact 與原始 freeze 相符。下載的 feed 另以 pinned production 公鑰完成本機驗簽。
- [x] 既有 Windows 主機由 `.2` 驗證版以凍結 Updater／ZIP 執行 `apply-local` 換成 `1.0.2`；328 個檔案、App／maintenance 版本、Windows 登錄與開始選單捷徑核對通過，安全退出及重新啟動成功，未回報更新警告，previous 備份相符。
- [x] App、Setup、Updater、ClaudeCapture、AGYCapture、已安裝 App 與 maintenance Updater 共七組實際離線 license exports 通過；元件、文件、版本及原文 hashes 已核對，acceptance digest 格式有效。這不包含條款接受／拒絕的互動驗收。
- [x] App／Setup／ClaudeCapture 的三組 dependency profiles 核對通過；App／Setup 的 runtimeconfig 與 deps 固定為 .NET 8.0.31，套件沒有隨附第三方 CLI。
- [x] 成品有界靜態隱私檢查通過：六件成品與全部 328 ZIP entries，0 findings。可讀文字、檔名及可擷取的 binary strings 已檢查；未解壓 EXE 內嵌壓縮內容或做圖片 OCR，不代表已證明完全沒有敏感資料。

人工 UI、無障礙、首次 Windows 提示與五個 provider 的完整真人登入／用量驗收暫緩。Copilot 已另做部分受控診斷，quota 成功、訂閱解析失敗；逐平台結果見 [1.0.2 歷史實測表](docs/CLI_COMPATIBILITY.md#102-候選版)。

此歷史候選未執行乾淨 Windows／VM 安裝、解除安裝／復原、正式 HTTPS 更新與反降級、Updater 自更新及匿名下載驗收。本機 `apply-local` 的 installed manifest 為 null sequence；候選 feed 的 sequence 1016 與簽章核對不代替線上更新驗收。安裝工具沒有讀取帳號設定或 credentials，設定保留未另做真人驗收。

### 1.0.1 歷史候選

`1.0.1 / sequence 1015` 私有候選（[source `d639a8ad7cc1956c7628ae07037051859e25fe53`](https://github.com/Sokaka/ai-usage-dashboard/commit/d639a8ad7cc1956c7628ae07037051859e25fe53)）包含 Claude `/usage` 回應相容性、Antigravity 程序路徑查詢與防毒阻擋提示修正。以下僅適用於該版成品，不代替後續候選驗收。

- [x] Source CI 與候選 CI 均完成建置及完整測試，各 3,913／3,913 通過，0 failed／0 skipped；production line coverage 分別為 75.63%／75.65%。
- [x] 同 source、原 build run／attempt 的六件成品已完成簽署、上傳及 workflow freeze。下載回讀的 bytes、asset ID、size 與 SHA256 均與 build artifact、freeze 相符，未重建或替換成品。
- [x] 候選 workflow 的簽署與驗簽通過；下載回讀僅核對 bytes、來源與 metadata，未另做密碼學驗簽。
- [x] 既有 Windows 測試 profile、自訂 install roots 的離線驗收通過 13／13：下列六組授權匯出，以及 `apply-local` 全新安裝、錯誤 checksum 拒絕、reapply、`1.0.0` 安裝、null sequence 離線升級至 `1.0.1`、兩次 custom uninstall。
- [x] App、Setup、Updater、ClaudeCapture、AGYCapture 與安裝後 App 共六組實際離線 license exports 通過；components、documents、原文 hashes 與 acceptance digest 均完整核對。這六組不包含 maintenance Updater。
- [x] reapply 與解除安裝保留測試用未知檔案；兩次解除安裝均保留 synthetic user-data sentinel，驗收後只移除本次建立的 sentinel。驗收排程已刪除，本次產品程序剩餘 0；VM 維持 Running、網路斷線，7 個 checkpoints 未變。
- [x] 有界靜態公開面檢查通過：六件成品、ZIP 的 500 files（共 502 entries，含兩個目錄）及本次三份文件，0 findings。檢查可讀文字、檔名與 binary strings；未解壓 EXE 內嵌內容或做圖片 OCR，不代表已證明完全沒有敏感資料。共用規則與限制見 [CI 敏感資訊檢查](docs/CI_PRIVACY.md)。

`1.0.1` 未公開，正式網址的匿名下載、安裝及線上驗收未執行。

本候選尚未驗證乾淨 OS／profile、正式 HTTPS 更新與反降級政策、canonical 登錄／maintenance 清理、Updater 自更新，以及真人 UI／provider 登入與用量。離線 `apply-local` 不代替上述範圍；逐平台狀態見 [CLI 相容性](docs/CLI_COMPATIBILITY.md#101-候選版)。

### 1.0.0 歷史候選

以下結果只適用於 `1.0.0 / sequence 1014`、source `8eb14fe`，不代替 `1.0.1` 的成品驗收。

- [x] `1.0.0 / sequence 1014` 的私有 Windows 驗收通過 27/27：全新情境 17 案、舊版 null sequence 與 sequence 24 銜接各 5 案。
- [x] App、Setup、Updater、Claude capture、AGY capture 與 maintenance Updater 共六組實際離線 license exports 通過；文件集合、原文 hashes 與 acceptance digest 均已核對。
- [x] 驗證候選首次拒絕／接受、非互動拒絕、浮窗／鍵盤／系統匣正常退出，以及 HTTPS 安裝、already-current、錯誤簽章／未知 signer／較低 sequence 拒絕。
- [x] 兩種舊版均由原入口自然建立後升級；三個安裝情境的解除安裝均自然 exit 0，maintenance 清理及使用者資料保留通過。卸載使用 debugger 觀測，會改變時序。
- [x] 同 source、原 build run／attempt 的原六件成品已建立獨立正式 freeze，沒有重建、重簽或替換。原候選 workflow 仍為 failure，原 workflow freeze 缺失；獨立驗收不改寫該結果。
- [x] 原候選指定範圍的 source、歷史、logs／artifacts、圖片與 binaries 公開面掃描已完成；不宣稱涵蓋未知外部分發或證明所有敏感內容都不存在。
- [x] 已登錄同候選 Copilot CLI `1.0.79`／SDK `1.0.11` 的手動實測：8 項測試者回報符合、3 項部分證據。範圍與未量測細項見 [CLI 相容性](docs/CLI_COMPATIBILITY.md#github-copilot-手動實測範圍)；其餘平台與版本沒有因此改列通過。

## 已實作的產品範圍

- Windows WPF 浮窗是唯一主介面，提供帳號管理、排序、連接、用量查看、主題、系統匣及錯誤恢復。
- 設定、偏好與用量快取保存在目前 Windows 使用者範圍，具原子寫入、備份、匯入／匯出及中斷復原。
- 每張卡片有獨立快取與刷新狀態；登入失效、暫時故障、本機工具問題分別提示。背景查詢不自行觸發登入。
- 各服務依支援範圍檢查官方 CLI 來源並隔離帳號；不能確認程序或檔案安全時停止後續操作。token 不寫入帳號設定、用量快取、設定匯出或診斷。

| 服務 | 目前支援與限制 |
| --- | --- |
| Claude | 以未修改的官方 Claude Code、每卡獨立設定與官方登入查詢 `/usage`；仍屬實驗性，回傳後檢查 turn／token／cost 為零。 |
| Codex | 以官方 `app-server` 查詢帳號及多個 rate-limit 區間；每卡隔離登入與 state，仍須持續驗證上游格式相容。 |
| Grok | 以官方 Grok Build CLI 的 auth／billing 支援多帳號、重複帳號拒絕與連接復原；仍屬實驗性。 |
| GitHub Copilot | `1.0.3` 使用固定版本的官方 SDK 與本機官方 CLI，並相容新舊訂閱回應；只支援不同的 `github.com` 帳號，登入資料按卡片存於 Windows Credential Manager，不把 organization／subscription 拆成不同帳號。 |
| Antigravity／AGY | 只使用 user-installed、unmodified 官方 CLI `/usage`；每位 Windows 使用者只允許一張卡片，回傳後檢查 turn／token 為零。設定 UI 在 App process 內，不安裝 status line 或附帶 AGY Setup／Capture EXE。 |

## 候選與歷史驗證的界線

五 provider 登入／帳號隔離、較完整的人工 UI、固定 Windows 18 案與 50 案中斷復原已有歷史驗證；`1.0.1` 至 `1.0.8` 都沒有整套重跑。歷次 SDK／runtime 與成品 bytes 的變更仍須按適用性評估，歷史 PASS 不能改標為本版結果。

後續版本更新、Updater 自更新、HTTPS→HTTP 降級拒絕、磁碟不足／reapply、持久化與 rename 邊界中斷、再次復原失敗等範圍，仍按既有 source 機制證據與適用性評估處理。`1.0.0` 的 27 案不代表已重驗這些範圍，也不代表已涵蓋全部非 canonical 安裝、未知檔案或 Windows 政策環境。

以下保留長期待辦及未涵蓋的驗證範圍；不把它們一律列為本次必須重跑的門檻，本次不安排人工補測。每次交付依 [發布流程](RELEASING.md) 判斷必要補驗範圍。

## 尚待工作

### 服務相容性與額外帳號

- [ ] 將服務限流資訊接入共用暫停重試機制，包含 Codex 的 `429`／`Retry-After`；目前其他可重試錯誤已有逐步延長等待。
- [ ] 持續驗證用量查詢不建立模型 turn 或發送 prompt。受控帳號與回傳後零 turn／token／cost 檢查不能事前保證零推論用量，也不能撤回已產生的費用。
- [ ] 確認 Claude Pro／Max／Team 是否提供穩定、有版本的帳號用量 API；目前 `/usage` 仍是面向使用者的文字格式。
- [ ] 補測額外 Claude、ChatGPT 與第二個 Grok 真實授權帳號，涵蓋切換、重新登入、重啟、逐張更新、拒絕重複帳號，以及移除一張後其他卡片仍可用。
- [ ] 補齊 Copilot 的重複帳號拒絕、`401` 後重新連接及移除後底層登入資料清理查核，並持續確認 AGY 官方 print 連接與資料顯示。
- [ ] 等 AGY 有可靠的每帳號識別或 profile 後，再實作及驗證多帳號隔離；目前維持單一卡片。
- [ ] 若介面需要 token activity，再評估 Codex `account/usage/read`，不得與 rate-limit quota 混用。

### 介面、安裝與長期使用

- [ ] 以代表性多帳號資料量量測長時間 CPU、記憶體、程序數、每卡磁碟用量與實際清理時間。
- [ ] 補齊人工 UI 與無障礙驗證：系統匣顯示／隱藏／雙擊、舊偏好、帳號編輯與連接、對話框前景、匯入／還原、排隊更新、螢幕閱讀器及 High Contrast；`1.0.0` 的基本鍵盤觀測不代表整組已驗。
- [ ] 完整核對標準安裝版的實際登出／登入啟動、浮窗／Tray 偏好與不搶焦點；Windows 停用／重新啟用後行為，以及已有程序時 `--startup` 安靜結束。
- [ ] 核對更新保留已登錄、未登錄與 Windows 停用狀態；卸載只移除完全相符的 `HKCU Run`，衝突值保留並提示。
- [ ] 保留未涵蓋的條款版本變更、App 內 AGY setup 互動、Claude helper、委派入口、缺件拒絕與非 canonical 安裝驗證；不得由既有 export PASS 推論全部入口已驗。
- [ ] 在無 SDK、原始碼與舊資料的非開發 Windows 環境補齊所有服務首次連接、重啟、更新及回復驗證；既有候選 VM 的安裝測試沒有登入 provider。
- [ ] 依發布範圍補驗成品竄改、金鑰更替／遺失／洩漏演練及首次 Windows 提示；feed 簽章拒絕測試不涵蓋全部情境。

### 維護

- [ ] 逐步拆分 App 組裝、生命週期與流程控制責任，維持小步調整。
- [ ] 在 .NET 8 於 2026-11-10 結束支援前完成受支援 runtime 遷移與封裝回歸；到期後不繼續散發目前的 .NET 8 package。每次候選仍需刷新 patch／advisory 檢查。
- [ ] 將測試用 xUnit v2 遷移至 xUnit v3；它不進入正式 App 安裝包，與產品 runtime 的交付風險分開處理。

## 授權、信任與公開限制

自有 source 採 MIT，第三方元件保留各自原約與 notices。授權文件交付、使用者同意和技術驗收通過不等於供應商許可。Microsoft publisher 義務仍由發行者承擔，不能透過使用者按同意轉嫁。

Claude／AGY 的個案條款適用性仍未定論；維持官方未修改 CLI、使用者自己的登入與直接計費，不代管 session token、不代付或轉售用量。公開決策依 [RELEASING.md](RELEASING.md#最後公開決策)，不另設個別廠商回函門檻。

正式 feed RSA key 的建立、Google Drive 加密備份及同機還原已完成；未實測跨機還原，也不是離線媒體。首發不購買 Authenticode 憑證，feed 驗簽不等於 EXE 發行者簽章，Windows 提示或封鎖限制仍保留。保管方式見 [簽章私鑰保管](docs/SIGNING_KEY_CUSTODY.md)，支援範圍見 [Windows 分發手冊](INTERNAL_DISTRIBUTION.md)。
