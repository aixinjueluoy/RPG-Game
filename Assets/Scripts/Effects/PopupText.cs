using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

public class PopupText : MonoBehaviour
{
    [SerializeField] private TextMeshPro myText;
    [SerializeField] private float speed;
    [SerializeField] private float disappearSpeed;
    [SerializeField] private float colorLoseSpeed;
    [SerializeField] private float lifttime;
    private float textTimer;
    private void Start()
    {
        textTimer = lifttime;
    }
    private void Update()
    {
        textTimer -= Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x, transform.position.y + 1), speed * Time.deltaTime);

        if(textTimer<0)
        {
            float alpha = myText.color.a - colorLoseSpeed * Time.deltaTime;
            myText.color = new Color(myText.color.r, myText.color.g, myText.color.b, alpha);
            if(myText.color.a<.5)
                speed = disappearSpeed;
            if (myText.color.a <= 0)
                Destroy(gameObject);

        }
    }
}
