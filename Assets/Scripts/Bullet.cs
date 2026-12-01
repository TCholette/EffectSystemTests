using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed;
    private Vector3 _target;

    public void Init(GameObject target)
    {
        _target = target.transform.position;
    }
    private void Update()
    {
        transform.position += new Vector3(_speed * Time.deltaTime, 0, 0);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
    }
}
