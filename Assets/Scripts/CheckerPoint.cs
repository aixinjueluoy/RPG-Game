using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckerPoint : MonoBehaviour
{
    private Animator anim;
    public string checkpointID;
    public bool isActive;
    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    [ContextMenu("Creat checkpoint ID")]
    private void GenerateID()
    {
        checkpointID = System.Guid.NewGuid().ToString();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>())
        {
            ActivateCheckPoint();
        }

    }
    public void ActivateCheckPoint()
    {
        if (isActive==false)
            AudioManager.instance.PlaySFX(5);
        anim.SetBool("active", true);
        isActive = true;
    }
}
