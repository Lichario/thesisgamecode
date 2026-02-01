using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class BlackOutOppositeScene : MonoBehaviour
{
    BlackOutScript blackOutScript;

    void Start(){
        blackOutScript = FindFirstObjectByType<BlackOutScript>();

        blackOutScript.FadeOut();
    }
}
