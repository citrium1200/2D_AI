using UnityEngine;

public class playerController : MonoBehaviour
{
    public float speed = 15f;
    public GameObject player;
    [SerializeField] GameObject moveParticle;

    void Update()
    {
        Vector3 move = new Vector3(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"), 0);
        transform.position += move * speed * Time.deltaTime;
        Vector3 direction = move.normalized;

        if (move != Vector3.zero)
        {
            transform.up = direction;
            moveParticle.SetActive(true);
        } else
        {
            moveParticle.SetActive(false);
        }
    } 
}
