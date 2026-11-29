using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class RatController : MonoBehaviour
{
    [SerializeField] private float speed = 2;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RatDestroy"))
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        Debug.Log("La rata se está moviendo");
    }
}
