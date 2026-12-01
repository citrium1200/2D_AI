using UnityEngine;
using UnityEngine.InputSystem;

public class camMove : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] float speed;
    void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, player.transform.position, speed * Time.deltaTime);
    }
}
