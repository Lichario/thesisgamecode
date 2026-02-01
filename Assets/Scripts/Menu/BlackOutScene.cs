using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class BlackOutScene : MonoBehaviour
{
    BlackOutScript blackOutScript;
    reSimpleSampleCharacterControl charController;

    void Start(){
        blackOutScript = FindFirstObjectByType<BlackOutScript>();
        charController = FindFirstObjectByType<reSimpleSampleCharacterControl>();
    }

    public IEnumerator ChangeScene(){
        charController.scoreText.enabled = false; 
        blackOutScript.FadeIn();        
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene("BlackOutScene");
    }

    private void OnTriggerEnter(Collider collision){
        if(collision.gameObject.tag == "Player"){
            StartCoroutine(ChangeScene());
        }
    }
}
