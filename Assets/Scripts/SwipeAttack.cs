using UnityEngine;

public class SwipeAttack : MonoBehaviour
{
    Vector2 startPos;
    Vector2 endPos;

    // エフェクトPrefab
    public GameObject attackEffectPrefab;

    // エフェクトを出す位置
    public Transform effectPoint;

    public float minSwipeDistance = 50f;

    void Update()
    {
        // 押した瞬間
        if (Input.GetMouseButtonDown(0))
        {
            startPos = Input.mousePosition;
        }

        // 離した瞬間
        if (Input.GetMouseButtonUp(0))
        {
            endPos = Input.mousePosition;

            CheckSwipe();
        }
    }

    void CheckSwipe()
    {
        Vector2 dir = endPos - startPos;

        // 短すぎるスワイプは無視
        if (dir.magnitude < minSwipeDistance)
            return;

        dir.Normalize();

        // エフェクト再生
        PlayEffect();
        CameraShake.Instance.Shake(0.1f, 0.6f);
        // 横方向優先
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            if (dir.x > 0)
            {
                Debug.Log("左→右");
            }
            else
            {
                Debug.Log("右→左");
            }
        }
        else
        {
            if (dir.y > 0)
            {
                Debug.Log("下→上");
            }
            else
            {
                Debug.Log("上→下");
            }
        }
    }
    void PlayEffect()
    {
        Instantiate(attackEffectPrefab, effectPoint.position, Quaternion.identity);
    }
}
