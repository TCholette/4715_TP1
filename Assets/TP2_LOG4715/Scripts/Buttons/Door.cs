using FMODUnity;
using UnityEngine;

public class Door : ToggleWithButton
{
    [SerializeField] protected Animator anim;
    [SerializeField] protected Collider2D collision;
    [SerializeField] protected StudioEventEmitter sound;

    protected override void Open()
    {
        anim.SetBool("isOpen", true);
        sound.Play();
        sound.EventInstance.setParameterByNameWithLabel("DoorState", "opening");
    }

    protected override void Close()
    {
        anim.SetBool("isOpen", false);
        if (collision != null)
        {
            collision.enabled = true;
            sound.Play();
            sound.EventInstance.setParameterByNameWithLabel("DoorState", "closing");
        }
    }

    public virtual void EndOpen()
    {
        if (collision != null)
        {
            collision.enabled = false;
        }
    }
}
