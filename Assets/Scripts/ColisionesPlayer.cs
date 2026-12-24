using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ColisionesPlayer : MonoBehaviour
{
    public AudioSource reproductor;
    public AudioClip agua;
    public AudioClip estadio;
    public Image pizza;
    public Image cafe;
    public GameObject video;

    void Start(){
        pizza.gameObject.SetActive(false);
        cafe.gameObject.SetActive(false);
        video.SetActive(false);
    }

    private void OnTriggerEnter(Collider obj)
    {
        if (obj.tag == "fuente"){
            reproductor.PlayOneShot(agua);
        }
        if (obj.tag == "estadio"){
            reproductor.PlayOneShot(estadio);
        }
        if (obj.tag == "comida"){
            pizza.gameObject.SetActive(true);
        }
        if (obj.tag == "cafe"){
            cafe.gameObject.SetActive(true);
        }
        if (obj.tag == "cine"){
            video.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider obj){
        reproductor.Stop();
        if (obj.tag == "comida"){
            pizza.gameObject.SetActive(false);
        }
        if (obj.tag == "cafe"){
            cafe.gameObject.SetActive(false);
        }
        if (obj.tag == "cine"){
            video.SetActive(false);
        }
        if (obj.tag == "estadio"){
            video.SetActive(false);
        }
    }
}
