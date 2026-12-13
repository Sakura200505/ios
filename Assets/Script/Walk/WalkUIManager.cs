
using UnityEngine;
using TMPro;

public class WalkUIManager : MonoBehaviour
{
    [Header("散歩中UI")]
    [SerializeField] private GameObject walkPanel;

    [Header("ペットUI")]
    [SerializeField] private GameObject petObject;

    [Header("タイマー")]
    [SerializeField] private TMP_Text timerText;

    private void Update()
    {
        if (WalkManager.Instance == null)
            return;

        bool walking = WalkManager.Instance.isWalking;

        Debug.Log($"WalkScene確認：isWalking={walking} / 残り時間={WalkManager.Instance.GetRemainingTime()}");

        // WalkPanelの表示切り替え
        if (walkPanel != null)
        {
            walkPanel.SetActive(walking);
        }

        // ペットの表示切り替え
        if (petObject != null)
        {
            petObject.SetActive(!walking);
        }

        // タイマーが設定されていない場合
        if (timerText == null)
            return;

        // 散歩していない場合
        if (!walking)
        {
            timerText.text = "00:00";
            return;
        }

        // 残り時間を取得
        float remain = WalkManager.Instance.GetRemainingTime();

        int minute = Mathf.FloorToInt(remain / 60f);
        int second = Mathf.FloorToInt(remain % 60f);

        timerText.text = $"{minute:00}:{second:00}";
    }
}
