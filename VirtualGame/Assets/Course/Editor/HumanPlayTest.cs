using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;

// 模擬「第一次玩的人」從頭玩到結局，邊玩邊錄影，量總時長：sh run-tests.sh HumanPlayTest
// 閱讀：每秒讀 9 個字＋1 秒（偏快，量出來的時間只會比真人短）；選項先想 2 秒；小遊戲用人的手速
// 影片幀存到 ../recording/，再用 ffmpeg 接成 mp4（見 tools/record_demo.sh）
public class HumanPlayTest
{
    const int Fps = 10, W = 1280, H = 720;
    const float CharsPerSecond = 9f;

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Time.captureFramerate = 0;
        if (EditorApplication.isPlaying) yield return new ExitPlayMode();
        EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.None;
    }

    [UnityTest, Timeout(3600000)]
    public IEnumerator PlaysLikeAHuman()
    {
        string dir = "../recording";
        if (System.IO.Directory.Exists(dir)) System.IO.Directory.Delete(dir, true);
        System.IO.Directory.CreateDirectory(dir);

        EditorSceneManager.OpenScene("Assets/Course/Scenes/Round1.unity");
        EditorSettings.enterPlayModeOptionsEnabled = true;
        EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
        yield return new EnterPlayMode();

        CampaignDirector d = Object.FindFirstObjectByType<CampaignDirector>();
        d.AutoWalk = true;
        d.AutoWalkSeconds = 6f;   // 走到下一位同事大約 6 秒
        Time.timeScale = 1;
        Time.captureFramerate = Fps;   // 遊戲時間固定每幀 0.1 秒：錄影和計時都不受電腦快慢影響
        var rng = new System.Random(2026);
        float readyAt = -1, nextAct = 0;
        int frame = 0, games = 0, cooldown = 0;
        bool inGame = false;
        var rt = new RenderTexture(W, H, 24);
        var tex = new Texture2D(W, H, TextureFormat.RGB24, false);

        float now = 0;   // 用幀數算時間（每幀固定 0.1 秒）：測試裡的 Time.time 不可靠
        float inGames = 0;
        while (readyAt < 0 || now - readyAt < 8f)
        {
            now = frame / (float)Fps;
            Assert.Less(now, 3000f, "卡住了，最後的階段：" + d.Now);
            if (d.Now == CampaignDirector.Phase.Ending && readyAt < 0) readyAt = now;   // 結局卡多錄 8 秒
            MonitorGame g = d.CurrentGame;
            if (cooldown > 0) cooldown--;   // 按完等兩幀，讓導演換到下一句再讀
            else if (g != null && g.Running)
            {
                inGames += 1f / Fps;
                if (!inGame) { inGame = true; games++; nextAct = now + (g is RobotGame ? 20f : 3f); }   // 先看懂畫面；寫機器人程式要想比較久
                if (now >= nextAct)
                {
                    g.AutoPlay();
                    nextAct = now + HandDelay(g, rng);
                }
            }
            else if (d.WaitingChoice || d.WaitingContinue)
            {
                inGame = false;
                if (readyAt < 0 && nextAct < 0) nextAct = now + ReadSeconds(d.Reading, rng) + (d.WaitingChoice ? 2f : 0);
                else if (nextAct >= 0 && now >= nextAct)
                {
                    if (d.WaitingChoice) d.Pick(rng.Next(d.ChoiceCount)); else d.Continue();
                    nextAct = -1;
                    cooldown = 2;
                }
            }
            else if (g == null) { inGame = false; nextAct = -1; }
            Capture(rt, tex, $"{dir}/f{frame++:D5}.jpg");
            yield return null;
        }
        float minutes = readyAt / 60f;
        Debug.Log($"[HumanPlay] 玩到結局：{minutes:0.0} 分鐘（遊戲時間），其中玩小遊戲 {inGames / 60f:0.0} 分鐘、{games} 個小遊戲、★ {d.TotalStars} / {d.MaxStars}、{d.Ending}、{frame} 幀");
        System.IO.File.WriteAllText($"{dir}/minutes.txt", $"{minutes:0.0}");
        yield return new ExitPlayMode();
    }

    static float ReadSeconds(string text, System.Random r) =>
        (1f + (text?.Length ?? 0) / CharsPerSecond) * (0.85f + (float)r.NextDouble() * 0.3f);

    // 人的手速：要瞄準時機的遊戲反應快一點，要想的遊戲一步 1.5～3 秒
    static float HandDelay(MonitorGame g, System.Random r)
    {
        float x = (float)r.NextDouble();
        if (g is RhythmGame || g is DeployGame) return x < 0.25f ? 0.4f : 0.1f;   // 偶爾漏拍
        if (g is SwarmGame) return 0.3f;
        if (g is TowerGame) return 2f + x;
        return 1.5f + x * 1.5f;
    }

    static Camera uiCam;

    static Color32[] Read(RenderTexture rt, Texture2D tex)
    {
        RenderTexture.active = rt;
        tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
        RenderTexture.active = null;
        return tex.GetPixels32();
    }
    const int RecLayer = 31;   // 錄影時字幕暫時搬到這一層，只讓 uiCam 拍

    // 先拍 3D 畫面（有景深等後製），再用另一台「不加後製」的相機把字幕疊上去：
    // 跟真的玩一樣，字幕不會被景深糊掉
    static void Capture(RenderTexture rt, Texture2D tex, string path)
    {
        Camera cam = Camera.main;
        cam.targetTexture = rt;
        cam.Render();
        cam.targetTexture = null;
        if (!uiCam)
        {
            uiCam = new GameObject("Recording UI Cam").AddComponent<Camera>();
            uiCam.enabled = false;
            uiCam.clearFlags = CameraClearFlags.SolidColor;
            uiCam.cullingMask = 1 << RecLayer;
            uiCam.GetUniversalAdditionalCameraData().renderPostProcessing = false;
        }
        var moved = new List<(Canvas c, Transform[] all, int[] layers)>();
        foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (c.renderMode != RenderMode.ScreenSpaceOverlay || !c.isRootCanvas) continue;
            var all = c.GetComponentsInChildren<Transform>(true);
            var layers = new int[all.Length];
            for (int i = 0; i < all.Length; i++) { layers[i] = all[i].gameObject.layer; all[i].gameObject.layer = RecLayer; }
            c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = uiCam; c.planeDistance = 1;
            moved.Add((c, all, layers));
        }
        // 字幕分別畫在黑底、白底上，兩張相減就知道每個點有多透明，再疊到 3D 畫面上
        Color32[] scene = Read(rt, tex);
        uiCam.targetTexture = rt;
        uiCam.backgroundColor = Color.black; uiCam.Render(); Color32[] onBlack = Read(rt, tex);
        uiCam.backgroundColor = Color.white; uiCam.Render(); Color32[] onWhite = Read(rt, tex);
        uiCam.targetTexture = null;
        for (int i = 0; i < scene.Length; i++)
        {
            Color32 a = onBlack[i], b = onWhite[i], c = scene[i];
            scene[i] = new Color32((byte)Mathf.Min(255, a.r + (b.r - a.r) * c.r / 255), (byte)Mathf.Min(255, a.g + (b.g - a.g) * c.g / 255), (byte)Mathf.Min(255, a.b + (b.b - a.b) * c.b / 255), 255);
        }
        tex.SetPixels32(scene);
        foreach (var (c, all, layers) in moved)
        {
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            for (int i = 0; i < all.Length; i++) all[i].gameObject.layer = layers[i];
        }
        System.IO.File.WriteAllBytes(path, tex.EncodeToJPG(92));
    }
}
