using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent (typeof(SFXPlayer))]
public class MetaPlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float speedIncrease = 27f;
    [SerializeField][Tooltip("Choose a value of 1 to provide no muffling")] private float moveSoundMufflerFactor = 1f;
    
    private Vector2 movement;
    private Rigidbody2D rb;
    private SFXPlayer sfx;
    private AudioSource moveSfx;

    private (float halfWidth, float halfHeight) worldDimensions;

    public UnityEvent<GameObject> Selected;

    public UnityEvent Looped;

    private void Awake()
    {
        speed = speed + GameDatabase.GamesBeat * speedIncrease;
        rb = GetComponent<Rigidbody2D>();
        sfx = GetComponent<SFXPlayer>();
        moveSfx = GetComponent<AudioSource>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetWorldDimensions();
    }

    private void FixedUpdate()
    {
        rb.AddForce(movement * speed * Time.fixedDeltaTime,ForceMode2D.Impulse);
        LoopInBounds();
        ControlMoveAudio();
    }

    private void ControlMoveAudio()
    {
        moveSfx.volume = rb.linearVelocity.magnitude / (speed * moveSoundMufflerFactor);
    }
    public void Move(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
    }

    private void GetWorldDimensions()
    {
        Vector2 worldVector = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        worldDimensions.halfWidth = -worldVector.x;
        worldDimensions.halfHeight = -worldVector.y;
    }
    
    private void LoopInBounds()
    {
        if (GameDatabase.GamesBeat == 2 && rb.linearVelocity.magnitude >= speed - 10)
        {
            Looped.Invoke();
        }

        float wrappedX = rb.transform.position.x;
        float wrappedY = rb.transform.position.y;

        if (rb.transform.position.x < -worldDimensions.halfWidth) wrappedX = worldDimensions.halfWidth;
        else if (rb.transform.position.x > worldDimensions.halfWidth) wrappedX = -worldDimensions.halfWidth;
        else if (rb.transform.position.y < -worldDimensions.halfHeight) wrappedY = worldDimensions.halfHeight;
        else if (rb.transform.position.y > worldDimensions.halfHeight) wrappedY = -worldDimensions.halfHeight;

        Vector3 wrappedPosition = new Vector3(wrappedX, wrappedY, rb.transform.position.z);

        if(!wrappedPosition.Equals(rb.transform.position))
        {
            rb.transform.position = wrappedPosition;
            float inverseVolScale = (speed * moveSoundMufflerFactor) / rb.linearVelocity.magnitude; //Float which would set volume of audio source back to 1. Chopped solution
            sfx.PlayAudioClip("loop", inverseVolScale * 0.05f);
        }


    }

    public void Select(InputAction.CallbackContext context)
    {
        Selected.Invoke(gameObject);
    }
    
}
