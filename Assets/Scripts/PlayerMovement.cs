using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float rotationSpeed = 200f;
    public float lookLimit = 40f;
    public LayerMask groundMask;
    public float groundCheckDistance = 1.1f;

    public GameObject mobileUI;
    public Button forwardButton;
    public Button backwardButton;
    public Button jumpButton;
    public Button restartButton;

    private Rigidbody rb;
    private bool isGrounded;
    private float rotationY = 0f;
    private float rotationX = 0f;
    private float moveDirection = 0f;
    private bool isMobile;
    private bool isDragging;
    private Vector2 lastTouchPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

#if UNITY_EDITOR || UNITY_STANDALONE
        isMobile = false;
#else
        isMobile = true;
#endif

        if (mobileUI != null)
            mobileUI.SetActive(isMobile);

        if (isMobile)
        {
            AddHoldListeners(forwardButton, 1f);
            AddHoldListeners(backwardButton, -1f);

            EventTrigger jumpTrigger = jumpButton.gameObject.AddComponent<EventTrigger>();
            var jumpDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            jumpDown.callback.AddListener((data) => Jump());
            jumpTrigger.triggers.Add(jumpDown);

            restartButton.onClick.AddListener(RestartScene);
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }

    void Update()
    {
        if (!isMobile)
        {
            float move = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
            transform.Translate(Vector3.forward * move);

            float mouseX = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;

            rotationY += mouseX;
            rotationX -= mouseY;
            rotationX = Mathf.Clamp(rotationX, -lookLimit, lookLimit);
            transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);

            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
                Jump();

            if (Input.GetKeyDown(KeyCode.R))
                RestartScene();
        }
        else
        {
            if (moveDirection != 0)
                transform.Translate(Vector3.forward * moveSpeed * moveDirection * Time.deltaTime);

            if (Input.touchCount > 0)
            {
                foreach (Touch touch in Input.touches)
                {
                    if (touch.phase == TouchPhase.Moved)
                    {
                        Vector2 delta = touch.deltaPosition;
                        rotationY += delta.x * 0.1f;
                        rotationX -= delta.y * 0.1f;
                        rotationX = Mathf.Clamp(rotationX, -lookLimit, lookLimit);
                        transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);
                    }
                }
            }
        }
    }

    void FixedUpdate()
    {
        Ray ray = new Ray(transform.position, Vector3.down);
        isGrounded = Physics.Raycast(ray, groundCheckDistance, groundMask);
    }

    void Jump()
    {
        if (isGrounded)
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void AddHoldListeners(Button btn, float direction)
    {
        EventTrigger trigger = btn.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = btn.gameObject.AddComponent<EventTrigger>();

        var pointerDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        pointerDown.callback.AddListener((data) => moveDirection = direction);

        var pointerUp = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        pointerUp.callback.AddListener((data) => moveDirection = 0f);

        trigger.triggers.Add(pointerDown);
        trigger.triggers.Add(pointerUp);
    }
}
