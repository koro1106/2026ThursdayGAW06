using UnityEngine;
/// <summary>
/// 剣の攻撃判定
/// </summary>
public class SwordDamage : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
        }
    }
}
