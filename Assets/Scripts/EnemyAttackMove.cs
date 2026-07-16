using System.Collections;
using UnityEngine;
/// <summary>
/// 一定時間ごとにプレイヤーへ突進
/// </summary>
public class EnemyAttackMove : MonoBehaviour
{
    [SerializeField] Transform player;

    [Header("移動距離")]
    [SerializeField] float dashDistance = 2f;

    [Header("待機時間")]
    [SerializeField] float interval = 3f;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
        StartCoroutine(AttackLoop());
    }

    IEnumerator AttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);

            // Player方向
            Vector3 dir =
                (player.position - startPosition).normalized;

            // 前進
            transform.position =
                startPosition + dir * dashDistance;

            // 少し見せる
            yield return new WaitForSeconds(0.1f);

            // 元の位置へ戻る
            transform.position = startPosition;
        }
    }
}
