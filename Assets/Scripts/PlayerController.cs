using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The raven: moves with A/D or arrows, jumps with Space/W/Up.
/// Has coyote time, jump buffering, a shorter jump when the key is released early
/// and squash &amp; stretch on jump and landing.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpVelocity = 15f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.12f;

    [Header("Visual")]
    [SerializeField] private Transform visual;
    [SerializeField] private SpriteRenderer spriteRenderer;

    public bool IsInvulnerable { get; private set; }

    private Rigidbody2D body;
    private ContactFilter2D groundFilter;
    private float lastGroundedTime = -10f;
    private float lastJumpPressedTime = -10f;
    private bool wasGrounded;
    private bool frozen;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        var collider = GetComponent<Collider2D>();
        if (collider != null) collider.sharedMaterial = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };

        groundFilter = new ContactFilter2D { useTriggers = false, useNormalAngle = true, minNormalAngle = 45f, maxNormalAngle = 135f };
    }

    private void Update()
    {
        var game = GameManager.Instance;
        bool canMove = !frozen && game != null && game.CanPlayerMove;
        var keyboard = Keyboard.current;

        float input = 0f;
        bool jumpPressed = false, jumpReleased = false;
        if (canMove && keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input += 1f;
            jumpPressed = keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame;
            jumpReleased = keyboard.spaceKey.wasReleasedThisFrame || keyboard.wKey.wasReleasedThisFrame || keyboard.upArrowKey.wasReleasedThisFrame;
        }

        bool grounded = body.simulated && body.IsTouching(groundFilter);
        if (grounded) lastGroundedTime = Time.time;
        if (grounded && !wasGrounded && body.linearVelocity.y <= 0.1f) Land();
        wasGrounded = grounded;

        if (jumpPressed) lastJumpPressedTime = Time.time;

        if (canMove)
        {
            body.linearVelocity = new Vector2(input * moveSpeed, body.linearVelocity.y);

            if (Time.time - lastJumpPressedTime <= jumpBufferTime && Time.time - lastGroundedTime <= coyoteTime)
                Jump();

            if (jumpReleased && body.linearVelocity.y > 0f)
                body.linearVelocity = new Vector2(body.linearVelocity.x, body.linearVelocity.y * 0.5f);

            if (input != 0f) spriteRenderer.flipX = input < 0f;
        }
        else if (body.simulated)
        {
            body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
        }
    }

    private void Jump()
    {
        lastJumpPressedTime = -10f;
        lastGroundedTime = -10f;
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpVelocity);
        AudioManager.Play(AudioManager.Sfx.Jump, 0.6f);

        visual.DOKill();
        visual.localScale = new Vector3(0.8f, 1.25f, 1f);
        visual.DOScale(1f, 0.25f).SetEase(Ease.OutQuad).SetLink(gameObject);
    }

    private void Land()
    {
        visual.DOKill();
        visual.localScale = new Vector3(1.2f, 0.8f, 1f);
        visual.DOScale(1f, 0.2f).SetEase(Ease.OutBack).SetLink(gameObject);
    }

    public void Respawn(Vector3 position, bool invulnerable = false)
    {
        frozen = false;
        body.simulated = true;
        transform.position = position;
        body.linearVelocity = Vector2.zero;
        visual.DOKill();
        visual.localScale = Vector3.one;
        visual.localRotation = Quaternion.identity;
        spriteRenderer.DOKill();
        spriteRenderer.color = Color.white;

        IsInvulnerable = invulnerable;
        if (invulnerable)
        {
            spriteRenderer.DOFade(0.2f, 0.1f).SetLoops(12, LoopType.Yoyo).SetLink(gameObject)
                          .OnComplete(() =>
                          {
                              spriteRenderer.color = Color.white;
                              IsInvulnerable = false;
                          });
        }
    }

    public void Freeze()
    {
        frozen = true;
        if (body.simulated) body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
    }

    public void Die()
    {
        frozen = true;
        body.simulated = false;
        visual.DOKill();
        visual.DORotate(new Vector3(0, 0, 180f), 0.6f).SetLink(gameObject);
        spriteRenderer.DOFade(0f, 0.6f).SetLink(gameObject);
    }
}
