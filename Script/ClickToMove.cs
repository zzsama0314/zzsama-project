using UnityEngine;

public class ClickToMove : MonoBehaviour
{
    public float speed = 5f;
    private Vector3 targetPosition;
    private bool isMoving = false;
    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            Debug.LogError("玩家缺少 CharacterController 组件！");
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            int groundMask = LayerMask.GetMask("Ground");

            if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundMask))
            {
                targetPosition = hit.point;
                isMoving = true;
            }
        }

        if (isMoving)
        {
            MoveTowardsTarget();
        }
    }

    void MoveTowardsTarget()
    {
        // 计算水平方向（忽略 Y 轴差异）
        Vector3 horizontalTarget = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
        Vector3 direction = (horizontalTarget - transform.position).normalized;

        // 移动距离
        float moveDistance = speed * Time.deltaTime;
        Vector3 move = direction * moveDistance;

        // 使用 CharacterController 移动（自动处理碰撞）
        controller.Move(move);

        // 面向移动方向
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        }

        // 检查是否到达（忽略高度）
        if (Vector3.Distance(transform.position, horizontalTarget) < 0.2f)
        {
            isMoving = false;
        }
    }
}