using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Physics Settings")]
    [SerializeField] private float launchForce = 20f;
    [SerializeField] private float maxLaunchForce = 50f;
    [SerializeField] private float dragCoefficient = 0.5f;
    
    private Rigidbody rb;
    private Vector3 launchDirection;
    private float currentCharge = 0f;
    private bool isCharging = false;
    
    [Header("Visual Feedback")]
    [SerializeField] private LineRenderer trajectoryLine;
    [SerializeField] private int trajectoryPoints = 20;
    [SerializeField] private float trajectoryTimeStep = 0.1f;
    
    [Header("Camera Reference")]
    [SerializeField] private Camera mainCamera;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        
        rb.useGravity = true;
        rb.drag = dragCoefficient; 
        rb.mass = 1f;
    }
    
    private void Update()
    {
        HandleLaunchInput();
    }
    
    private void HandleLaunchInput()
    {
        //Mouse Input
        if (Input.GetMouseButtonDown(0))
        {
            isCharging = true;
            currentCharge = 0f;
        }
        
        if (Input.GetMouseButton(0) && isCharging)
        {
            //Cast ray from camera to determine direction
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            Plane gamePlane = new Plane(Vector3.up, transform.position);
            
            if (gamePlane.Raycast(ray, out float distance))
            {
                Vector3 targetPoint = ray.GetPoint(distance);
                launchDirection = (targetPoint - transform.position).normalized;
                
            }
            
            //Charge up the force
            currentCharge += Time.deltaTime * launchForce;
            currentCharge = Mathf.Min(currentCharge, maxLaunchForce);
            
            //Show trajectory preview
            if (trajectoryLine != null)
            {
                DrawTrajectoryPreview();
            }
        }
        
        if (Input.GetMouseButtonUp(0) && isCharging)
        {
            LaunchBall();
        }
    }
    
    private void LaunchBall()
    {
        //Newton's Second Law: F = ma
        rb.AddForce(launchDirection * currentCharge, ForceMode.Impulse);
        
        isCharging = false;
        
        if (trajectoryLine != null)
        {
            trajectoryLine.enabled = false;
        }
        
    }
    
    private void DrawTrajectoryPreview()
    {
        trajectoryLine.enabled = true;
        trajectoryLine.positionCount = trajectoryPoints;
        
        Vector3 startPosition = transform.position;
        Vector3 startVelocity = launchDirection * (currentCharge / rb.mass);
        
        for (int i = 0; i < trajectoryPoints; i++)
        {
            float time = i * trajectoryTimeStep;
        
            Vector3 gravity = Physics.gravity;
            Vector3 position = startPosition + startVelocity * time + 0.5f * gravity * time * time;
            
            trajectoryLine.SetPosition(i, position);
        }
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        //Newton's Third Law
        
        //Calculate bounce using reflection
        Vector3 incomingVelocity = rb.velocity;
        Vector3 normal = collision.contacts[0].normal;
        
        if (collision.gameObject.CompareTag("Hazard"))
        {
            GameManager.Instance.LoseLife();
            ResetBall();
        }
    }
    
    public void ResetBall()
    {
        // Reset to starting position
        transform.position = Vector3.zero + Vector3.up * 0.5f;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        currentCharge = 0f;
    }
    
}