using UnityEngine;
using UnityEngine.SceneManagement;
public class TheEnd : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Sphere")
        {
SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex +1);

        }
        
    
    }



    }

