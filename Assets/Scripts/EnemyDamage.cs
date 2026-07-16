using UnityEngine;
/// <summary>
/// 敵接触ダメージ
/// </summary>
public class EnemyDamage : MonoBehaviour
{
    public int damage = 10;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHP hp = collision.gameObject.GetComponent<PlayerHP>();

            if (hp != null)
            {
                hp.TakeDamage(damage);
            }
        }
    }
}
