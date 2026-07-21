using UnityEngine;

public class Player_Block : MonoBehaviour
{
    private Animator anim;
    private bool isBlocking = false;

    public bool IsBlocking => isBlocking; // Để script khác đọc

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Đổi GetMouseButton(1) → GetKey(KeyCode.B)
        if (Input.GetKey(KeyCode.B))
        {
            if (!isBlocking)
            {
                isBlocking = true;
                anim.SetBool("isBlocking", true);
            }
        }
        else
        {
            if (isBlocking)
            {
                isBlocking = false;
                anim.SetBool("isBlocking", false);
            }
        }
    }
}