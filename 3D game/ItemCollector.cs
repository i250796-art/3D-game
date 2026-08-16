using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class ItemCollector : MonoBehaviour
{
    int coins = 0;

    [SerializeField] TextMeshProUGUI coinstext;
    [SerializeField] AudioSource coinSound;
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Coin")){
            Destroy(other.gameObject);
            coinSound.Play();
            coins++;
            coinstext.text = " CoInS cOlLeCtEd: " + coins;
        }
    }
}
