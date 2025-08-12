using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformScript : MonoBehaviour
{
    [SerializeField] public float move_speed = 2f;
    public float bound_Y = 6f;
    public bool moving_Platform_LEFT, moving_Platform_RIGHT, is_Breakable, is_Platform, is_Spike;
    private Animator anim;
    // Start is called before the first frame update
    void Awake()
    {
        if (is_Breakable)

            anim = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }
    void Move()
    {
        Vector2 temp = transform.position;
        temp.y += move_speed * Time.deltaTime;
        transform.position = temp;
        if (temp.y>= bound_Y)
        {
            gameObject.SetActive(false);
        }
    }
}
