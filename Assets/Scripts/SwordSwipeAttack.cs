using System.Collections;
using UnityEngine;

public class SwordSwipeAttack : MonoBehaviour
{
    Vector2 startPos;
    Vector2 endPos;

    public float minSwipeDistance = 50f;

    [Header("剣設定")]
    public Transform sword;
    public Collider swordCollider;

    public float attackAngle = 120f;
    public float attackTime = 0.2f;

    bool isAttacking;

    public int damage = 20;
    void Start()
    {
        swordCollider.enabled = false;
    }
    void Update()
    {
        if (isAttacking) return;

        if (Input.GetMouseButtonDown(0))
        {
            startPos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            endPos = Input.mousePosition;
            CheckSwipe();
        }
    }

    void CheckSwipe()
    {
        Vector2 dir = endPos - startPos;

        if (dir.magnitude < minSwipeDistance)
            return;

        dir.Normalize();

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            if (dir.x > 0)
            {
                StartCoroutine(Swing(-60f, 60f));
            }
            else
            {
                StartCoroutine(Swing(60f, -60f));
            }
        }
        else
        {
            if (dir.y > 0)
            {
                StartCoroutine(Swing(120f, 0f));
            }
            else
            {
                StartCoroutine(Swing(0f, 120f));
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        EnemyHP hp = other.GetComponent<EnemyHP>();

        if (hp != null)
        {
            hp.TakeDamage(damage);
        }
    }
    IEnumerator Swing(float startAngle, float endAngle)
    {
        isAttacking = true;

        swordCollider.enabled = true;

        float time = 0f;

        while (time < attackTime)
        {
            time += Time.deltaTime;

            float angle =
                Mathf.Lerp(startAngle, endAngle,
                time / attackTime);

            sword.localRotation =
                Quaternion.Euler(0, 0, angle);

            yield return null;
        }

        swordCollider.enabled = false;

        isAttacking = false;
    }
}
