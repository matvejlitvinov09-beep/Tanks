using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class TankController : MonoBehaviour
{
    public Transform TurretPivot => turretPivot;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotationSpeed = 100f;

    [Header("Acceleration")]
    [SerializeField] private float acceleration = 3f;
    [SerializeField] private float deceleration = 5f;
    [SerializeField] private float turnAcceleration = 6f;

    [Header("Turret")]
    [SerializeField] private Transform turretPivot;
    [SerializeField] private float turretKeyboardRotationSpeed = 75f;
    [SerializeField, Min(0f)] private float turretMouseSensitivity = 0.15f;

    [Header("Barrel")]
    [SerializeField] private Transform barrelPivot;
    [SerializeField] private float minBarrelAngle = -5f;
    [SerializeField] private float maxBarrelAngle = 20f;
    [SerializeField] private float barrelKeyboardRotationSpeed = 30f;
    [SerializeField, Min(0f)] private float barrelMouseSensitivity = 0.15f;

    private Rigidbody tankRigidbody;

    private float targetMoveInput;
    private float targetTurnInput;
    private float currentMoveInput;
    private float currentTurnInput;
    private Vector3 previousMousePosition;
    private bool wasMoving;
    private float barrelElevationAngle;

    private void Awake()
    {
        tankRigidbody = GetComponent<Rigidbody>();
        tankRigidbody.interpolation = RigidbodyInterpolation.Interpolate;

        if (barrelPivot != null)
        {
            // Положительный угол — ствол вверх, поэтому начальный наклон берём с обратным знаком
            barrelElevationAngle = Mathf.Clamp(
                -Mathf.DeltaAngle(0f, barrelPivot.localEulerAngles.x),
                minBarrelAngle,
                maxBarrelAngle
            );
        }
    }

    private void OnEnable()
    {
        previousMousePosition = Input.mousePosition;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
            previousMousePosition = Input.mousePosition;
    }

    private void Update()
    {
        Vector2 mouseDelta = ReadMouseDelta();
        ReadMovementInput();
        RotateTurret(mouseDelta);
        ElevateBarrel(mouseDelta);
    }

    private void FixedUpdate()
    {
        SmoothInput();
        MoveAndRotate();
    }

    private void SmoothInput()
    {
        float moveChangeSpeed =
            targetMoveInput == 0f ? deceleration : acceleration;

        currentMoveInput = Mathf.MoveTowards(
            currentMoveInput,
            targetMoveInput,
            moveChangeSpeed * Time.fixedDeltaTime
        );

        currentTurnInput = Mathf.MoveTowards(
            currentTurnInput,
            targetTurnInput,
            turnAcceleration * Time.fixedDeltaTime
        );
    }

    private void MoveAndRotate()
    {
        float turn =
            currentTurnInput *
            rotationSpeed *
            Time.fixedDeltaTime;

        Quaternion rotationDelta =
            Quaternion.Euler(0f, turn, 0f);

        Quaternion nextRotation =
            tankRigidbody.rotation * rotationDelta;

        Vector3 moveDirection =
            nextRotation * Vector3.forward;

        float speedMultiplier = currentMoveInput < 0f ? 0.6f : 1f;

        Vector3 nextPosition =
            tankRigidbody.position +
            moveDirection *
            currentMoveInput *
            moveSpeed *
            speedMultiplier *
            Time.fixedDeltaTime;

        tankRigidbody.MoveRotation(nextRotation);
        tankRigidbody.MovePosition(nextPosition);

        bool isMoving = Mathf.Abs(currentMoveInput) > 0.05f;
        if (isMoving && !wasMoving)
        {
            Debug.Log("Танк начал движение");
        }
        else if (!isMoving && wasMoving)
        {
            Debug.Log("Танк остановился");
        }
        wasMoving = isMoving;
    }

    private void ReadMovementInput()
    {
        targetMoveInput = GetButtonAxis(KeyCode.DownArrow, KeyCode.UpArrow);
        targetTurnInput = GetButtonAxis(KeyCode.LeftArrow, KeyCode.RightArrow);
    }

    private static float GetButtonAxis(KeyCode negativeKey, KeyCode positiveKey)
    {
        float negative = Input.GetKey(negativeKey) ? 1f : 0f;
        float positive = Input.GetKey(positiveKey) ? 1f : 0f;
        return positive - negative;
    }

    private Vector2 ReadMouseDelta()
    {
        Vector3 mousePosition = Input.mousePosition;
        Vector2 delta = new Vector2(
            mousePosition.x - previousMousePosition.x,
            mousePosition.y - previousMousePosition.y
        );

        previousMousePosition = mousePosition;
        return delta;
    }

    private void RotateTurret(Vector2 mouseDelta)
    {
        if (turretPivot == null)
            return;

        float keyboardInput = GetButtonAxis(KeyCode.Z, KeyCode.X);

        float rotationAmount =
            keyboardInput * turretKeyboardRotationSpeed * Time.deltaTime +
            mouseDelta.x * turretMouseSensitivity;

        turretPivot.Rotate(0f, rotationAmount, 0f, Space.Self);
    }

    private void ElevateBarrel(Vector2 mouseDelta)
    {
        if (barrelPivot == null)
            return;

        // E поднимает ствол, Q опускает; движение мыши вверх тоже поднимает ствол
        float keyboardInput = GetButtonAxis(KeyCode.Q, KeyCode.E);

        float elevationDelta =
            keyboardInput * barrelKeyboardRotationSpeed * Time.deltaTime +
            mouseDelta.y * barrelMouseSensitivity;

        float targetAngle = Mathf.Clamp(
            barrelElevationAngle + elevationDelta,
            minBarrelAngle,
            maxBarrelAngle
        );

        float appliedDelta = targetAngle - barrelElevationAngle;

        // Поворот по локальной оси X: отрицательный угол поднимает ствол вверх
        barrelPivot.Rotate(-appliedDelta, 0f, 0f, Space.Self);
        barrelElevationAngle = targetAngle;
    }
}