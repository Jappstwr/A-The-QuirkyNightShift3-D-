using Unity.VisualScripting;
using UnityEngine;

public class ClankarenScript : MonoBehaviour
{
    public AudioClip VentSound;
    public AudioClip DisengageSound;
    public AudioClip JumpscareSound;
    public enum ClankarenState
    {
        HiddenState,
        ActiveState,
        JumpscareState
    }

    public ClankarenState currentState;

    public GameObject Clankaren;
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
        SoundFXScript.Instance.StartFlashlight();
        SoundFXScript.Instance.StartAmbience();
        SoundFXScript.Instance.StartComputer();

        currentState = ClankarenState.HiddenState;
        OpportunityTimer = OpportunityValue;
        AILevel = 5;
        CooldownTimer = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (CooldownTimer > 0)
        {
            CooldownTimer -= Time.deltaTime;
        }
        else if(currentState == ClankarenState.JumpscareState)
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
        currentState = ClankarenState.HiddenState;
        Clankaren.transform.position = HiddenPosition.position;
        CooldownTimer = CooldownValue;
        OpportunityTimer = OpportunityValue;
    }
    public void Advance()
    {
        if (currentState == ClankarenState.HiddenState)
        {
            currentState = ClankarenState.ActiveState;
            Clankaren.transform.position = ActivePosition.position;
            SoundFXScript.Instance.PlaySoundEffect(VentSound, 0.1f);
        }
        else if (currentState == ClankarenState.ActiveState)
        {
            currentState = ClankarenState.JumpscareState;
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
