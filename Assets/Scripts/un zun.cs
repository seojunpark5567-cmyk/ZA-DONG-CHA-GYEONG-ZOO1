using UnityEngine;
using UnityEngine.InputSystem;

public class unzun : MonoBehaviour
{
    public ParticleSystem fire;
    float normalSpeed = 10f;
    float driftSpeed = 8f;

    float normalTurnSpeed = 600f;
    float driftTurnSpeed = 850f;

    float movespeed;
    float turnspeed;
    public TrailRenderer rightskid;
    public TrailRenderer leftskid;

    Rigidbody2D r2d;
    Vector2 moveDir;

    public int lap = 0;
    public int maxlap = 3;
    public int nextpoint = 1;

    public float boostGauge = 0f;
    public bool boostReady = false;

    bool isBoosting = false;
    float boostTime = 0f;
    float boostDuration = 4f;

    bool wasDrifting = false;
    public float driftGauge = 0f;

    void Start()
    {
        r2d = GetComponent<Rigidbody2D>();

        movespeed = normalSpeed;
        turnspeed = normalTurnSpeed;

        moveDir = transform.up;
        leftskid.emitting = false;
        rightskid.emitting = false;
        fire.Stop();
    }

    void Update()
    {
        if (samyiill.canMove == false)
        {
            r2d.linearVelocity = Vector2.zero;
            return;
        }

        bool isDrifting = Keyboard.current.leftShiftKey.isPressed;

        boostReady = boostGauge >= 100f && !isBoosting;

        if (isDrifting) //&& !isBoosting(이거 넣으면 부스터 쓸때 드리프트 안됨ㅁㅁ)
        {
            leftskid.emitting = true;
            rightskid.emitting = true;
            movespeed = driftSpeed;
            turnspeed = driftTurnSpeed;

            moveDir = Vector2.Lerp(moveDir, transform.up, 1f * Time.deltaTime);

            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                if (isBoosting)
                { 
                    driftGauge += 60f * Time.deltaTime; 
                }
                else
                { 
                    driftGauge += 25f * Time.deltaTime;
                }
            }

            wasDrifting = true;
        }
        else
        {
            leftskid.emitting = false;
            rightskid.emitting = false;
            if (wasDrifting)
            {
                boostGauge += driftGauge;
                boostGauge = Mathf.Clamp(boostGauge, 0f, 100f);

                driftGauge = 0f;
                wasDrifting = false;
            }

            turnspeed = normalTurnSpeed;

            moveDir = Vector2.Lerp(moveDir, transform.up, 8f * Time.deltaTime);
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame &&
            !isBoosting &&
            !isDrifting &&
            boostGauge >= 100f)
        {
            isBoosting = true;
            boostTime = boostDuration;
            boostGauge = 0f;
            fire.Play(); 
        }

        if (isBoosting)
        {
            boostTime -= Time.deltaTime;

            float boostPercent = boostTime / boostDuration;

            movespeed = Mathf.Lerp(normalSpeed, 18f, boostPercent);

            if (boostTime <= 0)
            {
                isBoosting = false;
                fire.Stop();
            }
        }
        else if (!isDrifting)
        {
            movespeed = Mathf.Lerp(movespeed, normalSpeed, 5f * Time.deltaTime);
        }

        if (Keyboard.current.upArrowKey.isPressed)
        {
            r2d.linearVelocity = moveDir.normalized * movespeed;
        }
        else if (Keyboard.current.downArrowKey.isPressed)
        {
            r2d.linearVelocity = -transform.up * movespeed * 0.5f;
        }
        else
        {
            r2d.linearVelocity = Vector2.Lerp(
                r2d.linearVelocity,
                Vector2.zero,
                3f * Time.deltaTime
            );
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            r2d.MoveRotation(r2d.rotation - turnspeed * Time.deltaTime);
        }

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            r2d.MoveRotation(r2d.rotation + turnspeed * Time.deltaTime);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (wasDrifting)
        {
            driftGauge = 0f;
            boostGauge=Mathf.Clamp(boostGauge, 0f, 100f);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == nextpoint.ToString())
        {
            nextpoint++;
        }

        if (other.gameObject.name == "finishline")
        {
            if (nextpoint > 15)
            {
                if (lap < maxlap)
                {
                    lap++;
                    FindFirstObjectByType<Timer>().Lapfinish();
                }

                nextpoint = 1;

                if (lap >= maxlap)
                {
                    FindFirstObjectByType<samyiill>().finish();
                    enabled = false;
                }
            }
        }
    }
}