using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
/// <summary>
/// プレイヤーHP
/// </summary>
public class PlayerHP : MonoBehaviour
{
    [Header("HP")]
    public int maxHP = 100;

    int currentHP;

    [Header("UI")]
    [SerializeField] Slider hpBar;

    void Start()
    {
        currentHP = maxHP;

        hpBar.maxValue = maxHP;
        hpBar.value = currentHP;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;

        // 0未満にならないようにする
        currentHP = Mathf.Max(currentHP, 0);

        hpBar.value = currentHP;

        Debug.Log("Player HP : " + currentHP);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("ゲームオーバー");

        SceneManager.LoadScene("GameOverScene");
    }
}
