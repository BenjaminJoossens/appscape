using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Finish : MonoBehaviour
{
    [SerializeField] private Text KeyAmount;
    [SerializeField] private FadeOut LockObject;
    [SerializeField] private GameObject doorKey;
    [SerializeField] private GameObject KeyAmountText ;

    private Animator animator;

    private AudioSource completedSound;

    private bool isCompleted = false;
    public itemCollector itemCollectorScript;

    public int required;
    

    private void Start()
    {
        completedSound = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        KeyAmount.text = required.ToString();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player" && !isCompleted && itemCollectorScript.keys==required)
        {
            Destroy(doorKey);
            Destroy(KeyAmountText);
            LockObject.StartFadeOut(); // Start fading out
            Invoke("StartAnimation", LockObject.fadeDuration);
            completedSound.Play();
            isCompleted = true;
            Invoke("CompleteLevel", 2f);
        }
        
    }

    private void CompleteLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private void StartAnimation()
    {
        animator.SetTrigger("StartAnimation");
    }
}
