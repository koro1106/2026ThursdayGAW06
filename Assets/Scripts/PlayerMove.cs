using UnityEngine;
/// <summary>
/// プレイヤー移動
/// </summary>
public class PlayerMove : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;

    bool moveLeft;
    bool moveRight;

    void Update()
    {
        if (moveLeft)
        {
            transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
        }

        if (moveRight)
        {
            transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
        }
    }

    public void SetMoveLeft(bool value)
    {
        moveLeft = value;
    }

    public void SetMoveRight(bool value)
    {
        moveRight = value;
    }
}
