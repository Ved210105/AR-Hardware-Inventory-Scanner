using UnityEngine;

public class SwipeScript : MonoBehaviour
{
    private Vector3 startPos;
    private Vector3 endPos;
    private Vector3 direction;

    private float touchTimeStart;
    private float touchTimeFinish;
    private float timeInterval;
    private const float throwforce = 60f; 

    private Rigidbody rb;
    private Camera mainCamera;

    [SerializeField]
    private float spawnDistance = 0.5f;

    [SerializeField]
    private float yOffset = -0.1f; 

    public bool respawned = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        mainCamera = Camera.main;
        ResetBall();

        Debug.Log("Initial clearFlags: " + mainCamera.clearFlags);
        mainCamera.clearFlags = CameraClearFlags.SolidColor;
        Debug.Log("After setting clearFlags: " + mainCamera.clearFlags);
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            HandleTouch(Input.GetTouch(0));
        }
        else if (Input.GetMouseButtonDown(0))
        {
            HandleMouseDown(Input.mousePosition);
        }
        else if (Input.GetMouseButtonUp(0))
        {
            HandleMouseUp(Input.mousePosition);
        }
    }
        
    private void HandleTouch(Touch touch)
    {
        if (touch.phase == TouchPhase.Began)
        {
            touchTimeStart = Time.time;
            startPos = GetWorldPosition(touch.position);
            rb.isKinematic = false;
        }
        else if (touch.phase == TouchPhase.Ended)
        {
            touchTimeFinish = Time.time;
            endPos = GetWorldPosition(touch.position);

            ApplyForce();
          
        }
    }

    private void HandleMouseDown(Vector3 mousePosition)
    {
        touchTimeStart = Time.time;
        startPos = GetWorldPosition(mousePosition);
        rb.isKinematic = false;
    }

    private void HandleMouseUp(Vector3 mousePosition)
    {
        touchTimeFinish = Time.time;
        endPos = GetWorldPosition(mousePosition);

        ApplyForce();
      
    }

    private Vector3 GetWorldPosition(Vector3 screenPosition)
    {
        screenPosition.z = transform.position.z - mainCamera.transform.position.z;
        return mainCamera.ScreenToWorldPoint(screenPosition);
    }

    private void ApplyForce()
    {
        timeInterval = touchTimeFinish - touchTimeStart;
        direction = endPos - startPos;

        rb.AddForce(new Vector3(direction.x, direction.y, direction.magnitude) * throwforce / timeInterval);
    }

    private void ResetBall()
    {
        respawned = true;
        rb.isKinematic = true;
        rb.linearVelocity = Vector3.zero;

        Vector3 spawnPosition = mainCamera.transform.position + mainCamera.transform.forward * spawnDistance;
        spawnPosition.y += yOffset;
        transform.position = spawnPosition;
        transform.rotation = mainCamera.transform.rotation;
    }
}
