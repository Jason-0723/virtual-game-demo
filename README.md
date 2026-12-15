# 工程師的一天（Demo 版）

讓**不是資工系的人**，用不到 20 分鐘體驗資工系畢業生的第一份工作：先面試，再上班三天。

《數位孿生與 VR 虛擬場景製作》（大三上）期末專案 Demo。Unity 6 製作，主角是作者本人的 3D 掃描模型。

![面試：銘傳大學的電腦教室](docs/images/classroom.jpg)

遊戲裡有三樣東西是真的：
- **人**：主角是作者本人。
- **場地**：面試的電腦教室照銘傳大學的教室照片重建。
- **天氣**：開遊戲時查桃園龜山現在的天氣（[Open-Meteo](https://open-meteo.com/)），辦公室窗外跟著變。沒有網路也能玩。

**遊玩影片**：[下載 Demo 錄影](https://github.com/Jason-0723/virtual-game-demo/releases/latest/download/EngineerDay-Demo-Video.mp4)（46 MB，約 17 分鐘，沒有聲音），從面試玩到結局。

## 怎麼玩

1. 到 [Releases](../../releases/latest) 下載 `EngineerDay-Demo.zip`（94 MB，只有 Windows 版），在 zip 上按右鍵選「解壓縮全部」。旁邊的 Source code 不是遊戲。
2. 打開 `工程師的一天.exe`，不用安裝。如果 Windows 跳出保護畫面，點「其他資訊」→「仍要執行」。
3. 大部分只要用滑鼠點，選項也可以按數字鍵。週一要用 WASD 或方向鍵走去認識同事，同事會站起來跟你握手。

一個關卡的流程：
- 客服接到客訴 → 組長 Joe 寄一封「公文」到你的公司信箱 → 你才開始處理。
- 同事在工作群組問你問題。題目從題庫隨機抽，選項也每次打亂。
- 你在電腦螢幕上玩一個小遊戲，拿 0～3 顆星。
- 結果卡會教一個資工小知識，外加一則「刻板印象 vs 真相」。

| 章節 | 關卡 |
|---|---|
| 面試・銘傳大學校園徵才 | 寫程式給外送機器人 |
| 週一・菜鳥報到 | 除錯大逃殺（求生射擊）、術語節奏大師（A S D 或 ← ↓ → 打節奏）、第一次上線 |
| 週三・上線連環爆 | 收信審查站（查出假冒的信）、硬碟搶救隊（排檔案方塊消行） |
| 週五・裁員名單 | 行事曆拼圖、防火牆守城戰（塔防） |

- 你的選擇會影響「主管信任」和「技術債」，最後走向不同的結局。
- 完整版有 25 關，這個 Demo 是 8 關，約 17 分鐘玩到結局。

## 遊戲畫面

**前期：面試和週一**

| 認識同事會握手 | 公文派工 |
|---|---|
| ![](docs/images/handshake.jpg) | ![](docs/images/memo.jpg) |
| **除錯大逃殺** | **術語節奏大師** |
| ![](docs/images/swarm.jpg) | ![](docs/images/rhythm.jpg) |

**後期：週三到結局**

| 收信審查站 | 硬碟搶救隊 |
|---|---|
| ![](docs/images/inspect.jpg) | ![](docs/images/blocks.jpg) |
| **行事曆拼圖** | **防火牆守城戰** |
| ![](docs/images/schedule.jpg) | ![](docs/images/tower.jpg) |
| **關卡地圖** | **結局（6 種之一）** |
| ![](docs/images/map.jpg) | ![](docs/images/ending.jpg) |

## 開發

- Unity **6000.3.25f1**、URP、Cinemachine 3、Input System。
- 場景由程式產生，不要手動改 `Round1.unity`。下面的指令都要**先關掉 Unity** 再跑。

```bash
sh build-scene.sh            # 重建場景
sh run-tests.sh RoundTest    # 自動試玩全部關卡並截圖
```
