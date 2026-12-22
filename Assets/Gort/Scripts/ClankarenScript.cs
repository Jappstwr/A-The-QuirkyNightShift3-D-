using Unity.VisualScripting;
using UnityEngine;

public class ClankarenScript : MonoBehaviour
{
    public GameObject VentLight;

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

    public float ScareValue;
    public float ScareTimer;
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
            AILevel = 1;
            IsActiveThisNight = true;
        }
        else if (Night == 3)
        {
            AILevel = 2;
            IsActiveThisNight = true;
        }
        else if (Night == 4)
        {
            AILevel = 4;
            IsActiveThisNight = true;
        }
        else if (Night == 5)
        {
            AILevel = 10;
            IsActiveThisNight = true;
        }

        currentState = ClankarenState.HiddenState;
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
        else if(currentState == ClankarenState.JumpscareState)
        {
            JumpscareTimer -= Time.deltaTime;
            if (JumpscareTimer <= 0)
            {
                Respawn();
            }
        }
        else if (currentState == ClankarenState.ActiveState)
        {
            CheckFlash();

            if (ScareTimer <= 0)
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
            ScareTimer = ScareValue;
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

    public void CheckFlash()
    {
        if (VentLight.activeSelf)
        {
            ScareTimer -= Time.deltaTime;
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
