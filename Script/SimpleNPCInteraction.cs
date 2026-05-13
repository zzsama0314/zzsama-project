using UnityEngine;
using UnityEngine.SceneManagement;

public class SimpleNPCInteraction : MonoBehaviour
{
    [Header("玩家设置")]
    public Transform playerTransform;
    public float triggerDistance = 3f;

    [Header("对战设置")]
    public string battleSceneName = "BattleScene";

    private bool inRange = false;
    private bool showDialog = false;

    // 对话框按钮区域
    private Rect yesButtonRect;
    private Rect noButtonRect;

    void Update()
    {
        if (playerTransform == null) return;

        // 计算距离
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        inRange = distance <= triggerDistance;

        // 按 E 切换对话框显示
        if (inRange && Input.GetKeyDown(KeyCode.E))
        {
            showDialog = !showDialog;
        }
    }

    // 直接在屏幕上绘制对话框
    void OnGUI()
    {
        // 左上角状态提示（可删除）
        if (playerTransform != null)
        {
            float dist = Vector3.Distance(transform.position, playerTransform.position);
            GUI.Label(new Rect(10, 10, 300, 30), $"距离: {dist:F2}  {(inRange ? "按 E 对话" : "")}");
        }

        // 如果对话框未显示，不绘制
        if (!showDialog) return;

        // 绘制半透明黑色背景
        GUI.Box(new Rect(0, 0, Screen.width, Screen.height), "");

        // 对话框主区域
        float boxWidth = 300;
        float boxHeight = 150;
        float boxX = (Screen.width - boxWidth) / 2;
        float boxY = (Screen.height - boxHeight) / 2;

        GUI.Box(new Rect(boxX, boxY, boxWidth, boxHeight), "是否与 NPC 对战？");

        // 按钮尺寸
        float buttonWidth = 100;
        float buttonHeight = 40;
        float buttonY = boxY + boxHeight - buttonHeight - 20;

        yesButtonRect = new Rect(boxX + 40, buttonY, buttonWidth, buttonHeight);
        noButtonRect = new Rect(boxX + boxWidth - buttonWidth - 40, buttonY, buttonWidth, buttonHeight);

        // 绘制按钮
        if (GUI.Button(yesButtonRect, "对战"))
        {
            // 点击对战，切换场景
            SceneManager.LoadScene(battleSceneName);
        }

        if (GUI.Button(noButtonRect, "取消"))
        {
            showDialog = false;
        }
    }

    // 碰撞设置：保持默认，不勾选 Is Trigger，即可实现阻挡
    // 确保 NPC 有 Collider（不勾选 Trigger），玩家也有 Collider 和 Rigidbody（或至少一方有 Rigidbody）
}