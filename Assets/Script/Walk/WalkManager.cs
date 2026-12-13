
using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class WalkManager : MonoBehaviour
{
    public static WalkManager Instance;

    [Header("散歩状態")]
    public bool isWalking;
    public DateTime endTime;

    private void Awake()
    {
        Debug.Log($"WalkManager Awake {GetInstanceID()}");

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        Debug.Log($"WalkManager Start {GetInstanceID()}");
        Load();
    }

    private void Update()
    {
        // 散歩時間が終了したら終了処理
        if (isWalking && DateTime.Now >= endTime)
        {
            FinishWalk();
        }
    }

    // 散歩開始
    public void StartWalk()
    {
        Debug.Log("散歩開始");

        // すでに散歩中なら開始しない
        if (isWalking)
        {
            Debug.Log("現在散歩中です");
            return;
        }

        // デイリーの散歩回数を確認
        if (!DailyManager.Instance.AddWalk())
        {
            Debug.Log("今日はもう散歩できません");
            return;
        }

        isWalking = true;

        // 散歩時間（テスト用30秒）
        endTime = DateTime.Now.AddSeconds(30);

        Save();

        // WalkSceneへ移動
        SceneManager.LoadScene("WalkScene");

        Debug.Log($"散歩開始 残り回数:{DailyManager.Instance.GetRemainingWalk()}");
    }

    // 散歩終了
    private void FinishWalk()
    {
        if (!isWalking)
            return;

        isWalking = false;

        Debug.Log("散歩終了");

        // ランダムアイテム獲得
        if (ItemManager.Instance != null)
        {
            ItemManager.Instance.GetRandomItem();
        }

        Save();

        // WalkSceneにいる場合はMainSceneへ戻る
        if (SceneManager.GetActiveScene().name == "WalkScene")
        {
            SceneManager.LoadScene("MainScene");
        }
    }

    // ホーム画面に戻る
    public void GoHome()
    {
        SceneManager.LoadScene("MainScene");
    }

    // 散歩画面に戻る
    public void GoWalkScene()
    {
        if (!isWalking)
        {
            Debug.Log("現在散歩中ではありません");
            return;
        }

        SceneManager.LoadScene("WalkScene");
    }

    // 散歩可能かどうかを確認
    public bool CanWalk()
    {
        return !isWalking && DailyManager.Instance.CanWalk();
    }

    // 残り時間を取得
    public float GetRemainingTime()
    {
        if (!isWalking)
            return 0;

        return Mathf.Max(
            0,
            (float)(endTime - DateTime.Now).TotalSeconds
        );
    }

    // セーブ
    public void Save()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.Save();
        }
    }

    // ロード
    private void Load()
    {
        if (SaveManager.Instance == null)
            return;

        SaveData data = SaveManager.Instance.Load();

        if (data == null)
            return;

        isWalking = data.IsWalking;

        if (!isWalking)
            return;

        endTime = DateTime.Parse(data.walkEndTime);

        // ロード時点ですでに終了していた場合
        if (DateTime.Now >= endTime)
        {
            FinishWalk();
        }
    }
}
