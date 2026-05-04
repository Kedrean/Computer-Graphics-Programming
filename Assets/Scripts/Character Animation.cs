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

    // Update is called once per frame
    void Update()
    {
        
    }
}
