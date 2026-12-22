using UnityEngine;

public class FladderlappenScript : MonoBehaviour
{
    public Camera PlayerCamera;
    public LayerMask ObstructionMask;

    public AudioClip AppearSound;
    public AudioClip DisengageSound;
    public AudioClip JumpscareSound;
    public enum FladderlappenState
    {
        HiddenState,
        ActiveState,
        JumpscareState
    }

    public FladderlappenState currentState;

    public GameObject Fladderlappen;
    public int AILevel;
    public bool IsActiveThisNight;
    public int Night;

    public Transform HiddenPosition;
    public Transform ActivePosition;

    public float OpportunityValue;
    public float OpportunityTimer;
    public float CooldownValue;
    public float CooldownTimer;
    public float JumpscareValue;
    public float JumpscareTimer;

    public float VanishValue;
    public float SpottedVanishValue;
    public float VanishTimer;

    public float deathValue;
    public float DeathTimer;
    void Start()
    {
        //Night = IDK
        AILevel = 0;
        if (Night == 1)
        {
            IsActiveThisNight = false;
        }
        else if (Night == 2)
        {
            IsActiveThisNight = false;
        }
        else if (Night == 3)
        {
            AILevel = 2;
            IsActiveThisNight = true;
        }
        else if (Night == 4)
        {
            AILevel = 5;
            IsActiveThisNight = true;
        }
        else if (Night == 5)
        {
            AILevel = 11;
            IsActiveThisNight = true;
        }

        currentState = FladderlappenState.HiddenState;
        OpportunityTimer = OpportunityValue;
        AILevel = 7;
        CooldownTimer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (CooldownTimer > 0)
        {
            CooldownTimer -= Time.deltaTime;
        }
        else if (currentState == FladderlappenState.JumpscareState)
        {
            JumpscareTimer -= Time.deltaTime;
            if (JumpscareTimer <= 0)
            {
                Respawn();
            }
        }
        else if (currentState == FladderlappenState.ActiveState)
        {
            CheckFOV();

            VanishTimer -= Time.deltaTime;
            if (VanishTimer <= 0)
            {
                SoundFXScript.Instance.PlaySoundEffect(DisengageSound, 1f);
                Respawn();
            }
        }
        else
        {
            OpportunityTimer -= Time.deltaTime;
            if (OpportunityTimer <= 0)
            {
                OpportunityTimer = OpportunityValue;

                int decider = Random.Range(0, 20);
                if (AILevel > decider)
                {
                    Advance();
                }
            }
        }
    }
    public void Respawn()
    {
        currentState = FladderlappenState.HiddenState;
        Fladderlappen.transform.position = HiddenPosition.position;
        CooldownTimer = CooldownValue;
        VanishTimer = VanishValue;
        OpportunityTimer = OpportunityValue;
        DeathTimer = deathValue;
    }
    public void Advance()
    {
        if (currentState == FladderlappenState.HiddenState)
        {
            currentState = FladderlappenState.ActiveState;
            Fladderlappen.transform.position = ActivePosition.position;
            SoundFXScript.Instance.PlaySoundEffect(AppearSound, 0.1f);

            VanishTimer = VanishValue;
            DeathTimer = deathValue;
        }
    }
    public void Jumpscare()
    {
        currentState = FladderlappenState.JumpscareState;

        JumpscareTimer = JumpscareValue;

        SoundFXScript.Instance.PlaySoundEffect(JumpscareSound, 0.2f);
        AddEffect();
    }

    public void CheckFOV()
    {
        Vector3 viewportPoint = PlayerCamera.WorldToViewportPoint(Fladderlappen.transform.position);

        bool isInView =
            viewportPoint.z > 0 &&
            viewportPoint.x >= 0 &&
            viewportPoint.x <= 1 &&
            viewportPoint.y >= 0 &&
            viewportPoint.y <= 1;

        if (isInView)
        {
            Vector3 direction = Fladderlappen.transform.position - PlayerCamera.transform.position;

            float distance = direction.magnitude;

            if (Physics.Raycast(
                PlayerCamera.transform.position,
                direction.normalized,
                distance,
                ObstructionMask))
            {
                isInView = false;
            }
        }

        if (isInView)
        {
            VanishTimer = SpottedVanishValue;

            DeathTimer -= Time.deltaTime;

            if (DeathTimer <= 0)
            {
                currentState = FladderlappenState.JumpscareState;
                Jumpscare();
            }
        }
        else
        {
            DeathTimer = deathValue;
        }
    }
    public void AddAILevel()
    {
        if (IsActiveThisNight)
        {
            AILevel += 3;
        }
    }
    public void AddEffect()
    {
        //Ironno what to do here bourit
    }
}
