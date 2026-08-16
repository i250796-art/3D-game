using UnityEngine;
using UnityEngine.SceneManagement;
public class playerLife : MonoBehaviour

{


    [SerializeField] AudioSource DeathSound;

    bool dead = false;
    private void Update()
    {
    if(transform.position.y < -2.5f && dead==false){
            Die();
    }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("enemy") && !dead)
        {
            GetComponent<MeshRenderer>().enabled = false;
            GetComponent<Rigidbody>().isKinematic = true;
            GetComponent<SphereMovement>().enabled = false;
            Die();
        }
    }

    void Die()
    {
       
        dead = true;
        Invoke(nameof(ReloadLevel), 1f);
        DeathSound.Play();
    }

    void ReloadLevel(){

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
