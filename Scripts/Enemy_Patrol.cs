using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrullaje")]
    public float moveSpeed = 2f;
    public float patrolDistance = 5f; // Distancia total de patrullaje
    
    [Header("Método de Patrullaje")]
    public PatrolMode patrolMode = PatrolMode.BackAndForth;
    
    [Header("Waypoints (solo para modo Waypoints)")]
    public Transform[] waypoints; // Puntos de recorrido
    public bool loopWaypoints = true;
    
    [Header("Detección de bordes")]
    public bool detectEdges = true;
    public Transform groundCheck; // Punto para detectar suelo
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    
    [Header("Detección de paredes")]
    public bool detectWalls = true;
    public Transform wallCheck; // Punto para detectar paredes
    public float wallCheckDistance = 0.5f;
    
    [Header("Visuales")]
    public bool flipSprite = true; // Voltear sprite al cambiar dirección
    
    private Vector3 startPosition;
    private bool movingRight = true;
    private int currentWaypoint = 0;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    
    public enum PatrolMode
    {
        BackAndForth,    // Ida y vuelta entre dos puntos
        Waypoints,       // Seguir puntos específicos
        Circle           // Movimiento circular
    }

    void Start()
    {
        startPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Crear puntos de chequeo si no existen
        CreateCheckPoints();
    }

    void Update()
    {
        switch (patrolMode)
        {
            case PatrolMode.BackAndForth:
                PatrolBackAndForth();
                break;
            case PatrolMode.Waypoints:
                PatrolWaypoints();
                break;
            case PatrolMode.Circle:
                PatrolCircle();
                break;
        }
        
        // Actualizar animación si existe
        if (animator != null)
        {
            animator.SetBool("isWalking", true);
        }
    }

    private void PatrolBackAndForth()
    {
        // Calcular posición objetivo
        float targetX = movingRight ? 
            startPosition.x + patrolDistance : 
            startPosition.x - patrolDistance;
        
        // Mover hacia el objetivo
        float direction = movingRight ? 1 : -1;
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
        
        // Voltear sprite
        if (flipSprite)
        {
            FlipSprite(movingRight);
        }
        
        // Detectar si debe voltear
        bool shouldTurn = false;
        
        // Detección por distancia
        if (movingRight && transform.position.x >= targetX)
            shouldTurn = true;
        else if (!movingRight && transform.position.x <= targetX)
            shouldTurn = true;
        
        // Detección de bordes
        if (detectEdges && !IsGroundAhead())
            shouldTurn = true;
        
        // Detección de paredes
        if (detectWalls && IsWallAhead())
            shouldTurn = true;
        
        if (shouldTurn)
        {
            movingRight = !movingRight;
        }
    }

    private void PatrolWaypoints()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogWarning("No hay waypoints configurados!");
            return;
        }
        
        Transform targetWaypoint = waypoints[currentWaypoint];
        Vector2 direction = (targetWaypoint.position - transform.position).normalized;
        
        // Mover hacia el waypoint
        rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);
        
        // Voltear sprite según dirección
        if (flipSprite)
        {
            FlipSprite(direction.x > 0);
        }
        
        // Verificar si llegó al waypoint
        float distance = Vector2.Distance(transform.position, targetWaypoint.position);
        if (distance < 0.5f)
        {
            // Siguiente waypoint
            currentWaypoint++;
            
            if (currentWaypoint >= waypoints.Length)
            {
                if (loopWaypoints)
                    currentWaypoint = 0;
                else
                    currentWaypoint = waypoints.Length - 1;
            }
        }
    }

    private void PatrolCircle()
    {
        // Movimiento circular alrededor del punto inicial
        float angle = Time.time * moveSpeed;
        float x = startPosition.x + Mathf.Cos(angle) * patrolDistance;
        float y = startPosition.y + Mathf.Sin(angle) * (patrolDistance * 0.5f);
        
        Vector2 targetPosition = new Vector2(x, y);
        Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;
        
        rb.linearVelocity = direction * moveSpeed;
        
        if (flipSprite)
        {
            FlipSprite(direction.x > 0);
        }
    }

    private bool IsGroundAhead()
    {
        if (groundCheck == null) return true;
        
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private bool IsWallAhead()
    {
        if (wallCheck == null) return false;
        
        Vector2 direction = movingRight ? Vector2.right : Vector2.left;
        RaycastHit2D hit = Physics2D.Raycast(wallCheck.position, direction, wallCheckDistance, groundLayer);
        
        return hit.collider != null;
    }

    private void FlipSprite(bool facingRight)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = !facingRight;
        }
        else
        {
            // Alternativa: voltear por escala
            Vector3 scale = transform.localScale;
            scale.x = facingRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
    }

    private void CreateCheckPoints()
    {
        // Crear automáticamente puntos de chequeo si no existen
        if (detectEdges && groundCheck == null)
        {
            GameObject groundCheckObj = new GameObject("GroundCheck");
            groundCheckObj.transform.parent = transform;
            groundCheckObj.transform.localPosition = new Vector3(0.5f, -0.5f, 0);
            groundCheck = groundCheckObj.transform;
        }
        
        if (detectWalls && wallCheck == null)
        {
            GameObject wallCheckObj = new GameObject("WallCheck");
            wallCheckObj.transform.parent = transform;
            wallCheckObj.transform.localPosition = new Vector3(0.5f, 0, 0);
            wallCheck = wallCheckObj.transform;
        }
    }

    // Visualizar el área de patrullaje en el editor
    void OnDrawGizmosSelected()
    {
        Vector3 startPos = Application.isPlaying ? startPosition : transform.position;
        
        if (patrolMode == PatrolMode.BackAndForth)
        {
            Gizmos.color = Color.yellow;
            Vector3 leftPoint = startPos + Vector3.left * patrolDistance;
            Vector3 rightPoint = startPos + Vector3.right * patrolDistance;
            Gizmos.DrawLine(leftPoint, rightPoint);
            Gizmos.DrawWireSphere(leftPoint, 0.3f);
            Gizmos.DrawWireSphere(rightPoint, 0.3f);
        }
        else if (patrolMode == PatrolMode.Waypoints && waypoints != null)
        {
            Gizmos.color = Color.cyan;
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] != null)
                {
                    Gizmos.DrawWireSphere(waypoints[i].position, 0.3f);
                    if (i < waypoints.Length - 1 && waypoints[i + 1] != null)
                    {
                        Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
                    }
                    else if (loopWaypoints && i == waypoints.Length - 1 && waypoints[0] != null)
                    {
                        Gizmos.DrawLine(waypoints[i].position, waypoints[0].position);
                    }
                }
            }
        }
        else if (patrolMode == PatrolMode.Circle)
        {
            Gizmos.color = Color.green;
            DrawCircleGizmo(startPos, patrolDistance);
        }
        
        // Visualizar puntos de detección
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
        
        if (wallCheck != null)
        {
            Gizmos.color = Color.blue;
            Vector3 direction = transform.localScale.x > 0 ? Vector3.right : Vector3.left;
            Gizmos.DrawRay(wallCheck.position, direction * wallCheckDistance);
        }
    }

    private void DrawCircleGizmo(Vector3 center, float radius)
    {
        int segments = 32;
        float angle = 0f;
        Vector3 lastPoint = center + new Vector3(radius, 0, 0);
        
        for (int i = 1; i <= segments; i++)
        {
            angle = (360f / segments) * i * Mathf.Deg2Rad;
            Vector3 newPoint = center + new Vector3(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius * 0.5f,
                0
            );
            Gizmos.DrawLine(lastPoint, newPoint);
            lastPoint = newPoint;
        }
    }
}