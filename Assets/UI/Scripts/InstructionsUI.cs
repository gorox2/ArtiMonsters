using UnityEngine;

public class InstructionsUI : MonoBehaviour
{
    public playerMove pMove;
    public PlayerAttack pAttack;

    

    void Start()
    {
        gameObject.SetActive(true);
        pMove.enabled = false;
        pAttack.enabled = false;
    }

    

    public void onOKClick()
    {
        pMove.enabled=true;
        pAttack.enabled=true;
        gameObject.SetActive(false);
    }
}
