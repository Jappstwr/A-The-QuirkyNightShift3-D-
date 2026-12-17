using UnityEngine;

public class FladderlappenScript : MonoBehaviour
{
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

    public Transform HiddenPosition;
    public Transform ActivePosition;

    public float OpportunityValue;
    public float OpportunityTimer;
    public float CooldownValue;
    public float CooldownTimer;
    public float JumpscareValue;
    public float JumpscareTimer;
    void Start()
    {
        currentState = FladderlappenState.HiddenState;
        OpportunityTimer = OpportunityValue;
        AILevel = 20;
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
        OpportunityTimer = OpportunityValue;
    }
    public void Advance()
    {
        if (currentState == FladderlappenState.HiddenState)
        {
            currentState = FladderlappenState.ActiveState;
            Fladderlappen.transform.position = ActivePosition.position;
            SoundFXScript.Instance.PlaySoundEffect(AppearSound, 0.1f);
        }
        else if (currentState == FladderlappenState.ActiveState)
        {
            currentState = FladderlappenState.JumpscareState;
            Jumpscare();
        }
    }
    public void Jumpscare()
    {
        JumpscareTimer = JumpscareValue;

        SoundFXScript.Instance.PlaySoundEffect(JumpscareSound, 0.2f);
        AddEffect();
    }

    public void AddEffect()
    {
        //Ironno what to do here bourit
    }
}
