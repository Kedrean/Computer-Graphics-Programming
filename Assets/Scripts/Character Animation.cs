using UnityEngine;

public class CharacterAnimation : MonoBehaviour
{
    Animator characterAnimation; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterAnimation = GetComponent<Animator>();
    }

    public void OnClick(string animatorType)
    {
        characterAnimation.SetTrigger(animatorType);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            characterAnimation.SetTrigger("Idle");
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            characterAnimation.SetTrigger("Run");
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            characterAnimation.SetTrigger("Jump");
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            characterAnimation.SetTrigger("Attack");
        }
        if (Input.GetKeyDown(KeyCode.H))
        {
            characterAnimation.SetTrigger("Hurt");
        }
    }
}
