using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class GameManagerScript : MonoBehaviour
{
    static extern bool SetCursorPos(int X, int Y);

    // Control
    public bool master;
    public bool resetCacheOnStart;
    [HideInInspector]
    public bool music;
    public AudioSource musicSource;

    public CanvasGroup transitionFade;
    private float keyInterval;

    private void Awake()
    {
        if(resetCacheOnStart) PlayerPrefs.DeleteAll();

        HideCursor(true);
    }

    void Start()
    {
        StartCoroutine(TransitionFadeOut());
    }

    void Update()
    {
    }
    public void Restart()
    {
        StartCoroutine(TransitionFadeIn());
    }

    IEnumerator TransitionFadeOut()
    {
        transitionFade.gameObject.SetActive(true);
        transitionFade.alpha = 1;
        while (transitionFade.alpha > 0)
        {
            transitionFade.alpha -= 0.05f;
            yield return new WaitForSeconds(0.1f);
        }
        transitionFade.gameObject.SetActive(false);
    }

    public static void HideCursor(bool b)
    {
        if (b) // hide
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else // visible
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            int xPos = Screen.width/2, yPos = Screen.height/3;
            SetCursorPos(xPos, yPos);
        }
    }

    IEnumerator TransitionFadeIn()
    {
        transitionFade.gameObject.SetActive(true);
        transitionFade.alpha = 0;
        while (transitionFade.alpha < 1)
        {
            transitionFade.alpha += 0.05f;
            yield return new WaitForSeconds(0.1f);
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BeginMusic()
    {
        if(music) musicSource.Play();
    }
}