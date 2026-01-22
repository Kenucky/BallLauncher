using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private int pointValue = 10;
    [SerializeField] private bool respawns = false;
    [SerializeField] private float respawnDelay = 3f;
    [SerializeField] private GameObject hitEffect;
    
    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        // Check if ball hit the target
        if (collision.gameObject.CompareTag("Ball"))
        {
            HitTarget();
        }
    }
    
    private void HitTarget()
    {
        // Award points
        GameManager.Instance.AddScore(pointValue);
        
        // Visual feedback
        if (hitEffect != null)
        {
            Instantiate(hitEffect, transform.position, Quaternion.identity);
        }
        
        // Handle respawn or destruction
        if (respawns)
        {
            StartCoroutine(RespawnTarget());
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private System.Collections.IEnumerator RespawnTarget()
    {
        // Hide target
        spriteRenderer.enabled = false;
        col.enabled = false;
        
        yield return new WaitForSeconds(respawnDelay);
        
        // Show target again
        spriteRenderer.enabled = true;
        col.enabled = true;
    }
}