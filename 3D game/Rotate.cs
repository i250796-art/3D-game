using UnityEngine;

public class Rotate : MonoBehaviour
{

    [SerializeField] float sX;
    [SerializeField] float sY;
    [SerializeField] float sZ;


    void Update()
    {
        transform.Rotate(360 * sX * Time.deltaTime, 360 * sY * Time.deltaTime, 360 * sZ * Time.deltaTime);

    }
}
