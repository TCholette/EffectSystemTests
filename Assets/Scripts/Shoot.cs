using UnityEngine;
using UnityEngine.InputSystem;

public class Shoot : MonoBehaviour
{
    [SerializeField] private GameObject enemy;
    [SerializeField] private GameObject bulletTemplate;
    public void ShootBullet(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            GameObject bullet = Instantiate(bulletTemplate, transform);
            bullet.GetComponent<Bullet>().Init(enemy);
        }
    }
}
