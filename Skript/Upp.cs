using UnityEngine;

public class PlatformAnimationLifter : MonoBehaviour
{
    public Animator anim;
    private bool OnPlatform = false;          
    private bool RisedOnce = false;

    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.CompareTag("Player"))
        {
            // Проверяем параметр аниматора
            bool alreadyRised = anim.GetBool("RisedOnce");
            
            if(alreadyRised == false)
            {
                anim.SetBool("OnPlatform", true);
                anim.SetBool("RisedOnce", true);
            }
        }
    }
}