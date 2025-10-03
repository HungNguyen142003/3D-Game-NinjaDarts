using UnityEngine;

public class DragAndShoot3D : MonoBehaviour
{
    [Header("Movement")]
    public float maxPower;
    [Tooltip("Set gravity to 0 if you want a top down ball game like billiard.")]
    public float gravity = 1f;
    [Tooltip("Slow the ball movement while aiming to make it easier to aim.")]
    [Range(0f, 0.1f)] public float slowMotion;

    [Tooltip("Allows you to aim and shoot even when the ball is still moving.")]
    public bool shootWhileMoving = false;
    [Tooltip("Drag forward to aim instead of reverse aiming.")]
    public bool forwardDragging = true;
    [Tooltip("Show the dragging line on the screen so you will not get confused where you are aiming.")]
    public bool showLineOnScreen = false;
    [Tooltip("Allow you to click anywhere on the screen to start aiming, turn off if you only want to aim by clicking on the ball.")]
    public bool freeAim = true;

    public GameObject explosionEffect;

    Transform direction;
    Rigidbody rb;
    LineRenderer line;
    LineRenderer screenLine;

    // Vectors
    Vector3 startPosition;
    Vector3 targetPosition;
    Vector3 startMousePos;
    Vector3 currentMousePos;

    float shootPower;
    bool canShoot = true;
    bool isAiming = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = gravity > 0f;
        if (!rb.useGravity) rb.linearVelocity = Vector3.zero;

        line = GetComponent<LineRenderer>();
        direction = transform.GetChild(0);
        screenLine = direction.GetComponent<LineRenderer>();
    }

    //void Update()
    //{
    //    if (Input.touchCount > 0)
    //    {
    //        Touch touch = Input.GetTouch(0);

    //        switch (touch.phase)
    //        {
    //            case TouchPhase.Began:
    //                if (freeAim)
    //                    MouseClick(); 
    //                else
    //                    BallClick();
    //                break;

    //            case TouchPhase.Moved:
    //                if (isAiming)
    //                {
    //                    MouseDrag(); 

    //                    if (shootWhileMoving)
    //                        rb.linearVelocity /= (1 + slowMotion);
    //                }
    //                break;

    //            case TouchPhase.Ended:
    //                if (isAiming)
    //                {
    //                    MouseRelease();
    //                }
    //                break;
    //        }
    //    }

    //    if (shootWhileMoving)
    //        return;

    //    if (rb.linearVelocity.magnitude < 0.7f)
    //    {
    //        rb.linearVelocity = Vector3.zero;
    //        canShoot = true;
    //    }
    //}

    void Update()
    {
#if UNITY_EDITOR
        SimulateTouchWithMouse();
#else
    HandleTouchInput();
#endif

        if (shootWhileMoving)
            return;

        if (rb.linearVelocity.magnitude < 0.7f)
        {
            rb.linearVelocity = Vector3.zero;
            canShoot = true;
        }
    }

    void HandleTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    if (freeAim)
                        MouseClick();
                    else
                        BallClick();
                    break;

                case TouchPhase.Moved:
                    if (isAiming)
                    {
                        MouseDrag();

                        if (shootWhileMoving)
                            rb.linearVelocity /= (1 + slowMotion);
                    }
                    break;

                case TouchPhase.Ended:
                    if (isAiming)
                    {
                        MouseRelease();
                    }
                    break;
            }
        }
    }

    void SimulateTouchWithMouse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (freeAim)
                MouseClick();
            else
                BallClick();
        }

        if (Input.GetMouseButton(0) && isAiming)
        {
            MouseDrag();

            if (shootWhileMoving)
                rb.linearVelocity /= (1 + slowMotion);
        }

        if (Input.GetMouseButtonUp(0) && isAiming)
        {
            MouseRelease();
        }
    }


    private bool objectClicked()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            if (hit.collider.gameObject == gameObject)
                return true;
        }
        return false;
    }

    void MouseClick()
    {
        isAiming = true;
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.WorldToScreenPoint(transform.position).z));

        if (shootWhileMoving)
        {
            //Vector3 dir = transform.position - mouseWorldPos;
            //transform.right = forwardDragging ? -dir : dir;
            startMousePos = mouseWorldPos;
        }
        else
        {
            if (canShoot)
            {
                //Vector3 dir = transform.position - mouseWorldPos;
                //transform.right = forwardDragging ? -dir : dir;
                startMousePos = mouseWorldPos;
            }
        }
    }

    void BallClick()
    {
        if (!objectClicked())
            return;

        isAiming = true;

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.WorldToScreenPoint(transform.position).z));

        if (shootWhileMoving)
        {
            //Vector3 dir = transform.position - mouseWorldPos;
            //transform.right = forwardDragging ? -dir : dir;
            startMousePos = transform.position;
        }
        else
        {
            if (canShoot)
            {
                //Vector3 dir = transform.position - mouseWorldPos;
                //transform.right = forwardDragging ? -dir : dir;
                startMousePos = transform.position;
            }
        }
    }

    void MouseDrag()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.WorldToScreenPoint(transform.position).z));
        currentMousePos = mouseWorldPos;
        currentMousePos.y = transform.position.y;
        if (!freeAim)
            startMousePos = transform.position;

        if (shootWhileMoving || canShoot)
        {
            LookAtShootDirection();

            DrawLine();

            if (showLineOnScreen)
                DrawScreenLine();

            line.enabled = true;

            if (showLineOnScreen)
                screenLine.enabled = true;
        }
    }

    void MouseRelease()
    {
        if (shootWhileMoving || canShoot)
        {
            shootPower = maxPower;
            Shoot();
            screenLine.enabled = false;
            line.enabled = false;
        }

        isAiming = false;
    }

    void LookAtShootDirection()
    {
        Vector3 dir = startMousePos - currentMousePos;
        dir.y = 0;

        if (forwardDragging)
            transform.right = -dir;
        else
            transform.right = dir;

        float dis = Vector3.Distance(startMousePos, currentMousePos);
        dis *= 4;
        shootPower = maxPower;
        if (dis < maxPower)
        {
            direction.localPosition = new Vector3(dis / 6f, 0, 0);
            shootPower = dis;
        }
        else
        {
            shootPower = maxPower;
            direction.localPosition = new Vector3(maxPower / 6f, 0, 0);
        }
    }

    public void Shoot()
    {
        canShoot = false;
        Vector3 directionXZ = (startMousePos - currentMousePos);
        directionXZ.y = 0; 

        if (directionXZ.magnitude == 0)
            directionXZ = Vector3.forward; 

        directionXZ.Normalize();

        rb.linearVelocity = directionXZ * shootPower;
    }

    void DrawScreenLine()
    {
        screenLine.positionCount = 2;

        Vector3 startMousePosXZ = new Vector3(startMousePos.x, transform.position.y, startMousePos.z);
        Vector3 currentMousePosXZ = new Vector3(currentMousePos.x, transform.position.y, currentMousePos.z);

        screenLine.SetPosition(0, startMousePosXZ);
        screenLine.SetPosition(1, currentMousePosXZ);
    }

    void DrawLine()
    {
        startPosition = transform.position;
        line.positionCount = 2;
        line.SetPosition(0, startPosition);

        targetPosition = direction.position;
        line.SetPosition(1, targetPosition);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            Instantiate(explosionEffect, collision.transform.position, Quaternion.identity); 
            Destroy(collision.gameObject);
            FindObjectOfType<GameManager>().CheckWinCondition();

        }
    }
}
