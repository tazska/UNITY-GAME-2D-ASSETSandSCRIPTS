using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    public float maxHealth = 100f;
    public float currentHealth;
    
    [Header("UI")]
    public Image healthBar; 
    public Color healthyColor = Color.deepPink;
    public Color lowHealthColor = Color.gray;
    
    [Header("Daño")]
    public float damageAmount = 10f; 
    public float invincibilityTime = 1f;
    private bool isInvincible = false;
    
    [Header("Efectos visuales")]
    public bool enableFlashing = true; 
    private SpriteRenderer spriteRenderer;
    
    [Header("Game Over")]
    public GameObject gameOverPanel; 
    
    private Animator animator;
    private Rigidbody2D Rigidbody2D;

    void Start()
    {
        currentHealth = maxHealth;
        Rigidbody2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        
        UpdateHealthBar();
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Update()
    {
        UpdateHealthBar();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Enemy") && !isInvincible)
        {
            TakeDamage(damageAmount);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.CompareTag("Enemy") && !isInvincible)
        {
            TakeDamage(damageAmount);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isInvincible) return;
        
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        UpdateHealthBar();
        
        
        if (animator != null)
        {
            animator.SetTrigger("hurt");
            Rigidbody2D.AddForce(Vector2.up * 150);
            Rigidbody2D.AddForce(Vector2.left * 150);
            
        }
        
        
        StartCoroutine(InvincibilityCoroutine());
        
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            
            healthBar.fillAmount = currentHealth / maxHealth;
            
            
            float healthPercent = currentHealth / maxHealth;
            if (healthPercent > 0.5f)
                healthBar.color = healthyColor;
            else if (healthPercent > 0.25f)
                healthBar.color = Color.Lerp(lowHealthColor, healthyColor, (healthPercent - 0.25f) * 4);
            else
                healthBar.color = lowHealthColor;
        }
    }

    private IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;
        
        
        if (enableFlashing && spriteRenderer != null)
        {
            float elapsed = 0f;
            while (elapsed < invincibilityTime)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
                yield return new WaitForSeconds(0.1f);
                elapsed += 0.1f;
            }
            spriteRenderer.enabled = true; // Asegurar que quede visible
        }
        else
        {
            yield return new WaitForSeconds(invincibilityTime);
        }
        
        isInvincible = false;
    }

    private void Die()
    {
        Debug.Log("¡El jugador ha muerto!");
        
        
        if (animator != null)
        {
            animator.SetTrigger("death");
        }
        
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        
        GetComponent<Laura_Movement>().enabled = false;
        
        // Opcional: Reiniciar el nivel después de un tiempo
        // StartCoroutine(RestartLevel());
    }

    // Opcional: Reiniciar nivel
    /*
    private IEnumerator RestartLevel()
    {
        yield return new WaitForSeconds(2f);
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
    */
}