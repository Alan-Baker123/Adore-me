using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SlimeHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth = 100;

    public SpriteRenderer healthBar;
    public Animator animator;

    private Vector3 originalScale;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        originalScale = healthBar.transform.localScale;

        animator.SetFloat("SlimeHealth", currentHealth);
    }

    public void TakeDamage()
    {
        if (isDead)
            return;

        currentHealth -= 10;
        currentHealth = Mathf.Max(currentHealth, 0);

        // Shrink health bar
        float healthPercentage = (float)currentHealth / maxHealth;

        healthBar.transform.localScale = new Vector3(
            originalScale.x * healthPercentage,
            originalScale.y,
            originalScale.z
        );

        // Update Animator parameter
        animator.SetFloat("SlimeHealth", currentHealth);

        Debug.Log("Slime Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        Debug.Log("SLIME DIED");

        // Play death animation directly
        animator.Play("Death", 0, 0f);

        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        // Wait for the death animation to finish
        yield return new WaitForSeconds(1f);

        Debug.Log("Death animation finished");

        // Stop animator on final frame
        animator.enabled = false;

        // Wait 3 seconds
        Debug.Log("Waiting 3 seconds...");

        yield return new WaitForSeconds(3f);

        Debug.Log("Loading Overworld...");

        SceneManager.LoadScene("Overworld");
    }
}
