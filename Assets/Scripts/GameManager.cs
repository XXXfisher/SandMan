using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject CloseEyesAnimation;
    public int Count;
    public Slider CountSlider;
    public GameObject InputField;
    public AudioSource Asource;
    private int stage;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        stage = 0;
    }

    public void HandleCloseLight()
    {
        HandlePlayClickSound();
        Count++;
        CountSlider.value = Count;
        if(Count>=10)
        {
            this.transform.GetChild(0).GetComponent<Animator>().SetTrigger("Ending");
        }
        else Invoke("OpenRandomLight", 1f);
    }

    public void HandlePlayClickSound()
    {
        Asource.Play();
    }


    public void OpenRandomLight()
    {
        GameObject[] windows = GameObject.FindGameObjectsWithTag("WINDOWS");
        if(windows.Length!=0) windows[Random.Range(0, windows.Length)].GetComponent<Window>().HandleActiveStatus(Window.STATUS.ACTIVE);
    }

    public void HandleClick()
    {
        if(stage == 0)
        {
            InputField.SetActive(true);
            stage++;
        }
        else if(stage == 1)
        {
            HandleCompleteInput();
        }
    }


    public void HandleCompleteInput()
    {
        CloseEyesAnimation.SetActive(true);
        CloseEyesAnimation.GetComponent<Animator>().SetTrigger("CloseEye");
        Invoke("HandleLoadNextScene", 5f);
    }

    public void HandleLoadNextScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    // Start is called before the first frame update
    void Start()
    {
        if(CloseEyesAnimation!=null) CloseEyesAnimation.SetActive(false);
        Count = 0;
        Invoke("OpenRandomLight", 1f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
