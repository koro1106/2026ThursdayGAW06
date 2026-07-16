using UnityEngine;
using UnityEngine.EventSystems;
/// <summary>
/// 移動ボタン
/// </summary>
public class MoveButton : MonoBehaviour,
    IPointerDownHandler,
    IPointerUpHandler
{
    public enum Direction
    {
        Left,
        Right
    }

    [SerializeField] PlayerMove player;
    [SerializeField] Direction direction;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (direction == Direction.Left)
        {
            player.SetMoveLeft(true);
        }
        else
        {
            player.SetMoveRight(true);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (direction == Direction.Left)
        {
            player.SetMoveLeft(false);
        }
        else
        {
            player.SetMoveRight(false);
        }
    }
}
