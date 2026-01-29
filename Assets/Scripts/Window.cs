using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Window : MonoBehaviour
{
    public Sprite[] Sprites;
    public enum STATUS
    {
        DEACTIVE,
        ACTIVE,
    }
    public STATUS CurrentStatus;
    // Start is called before the first frame update
    void Start()
    {
        HandleActiveStatus(STATUS.DEACTIVE);
    }

    public void HandleActiveStatus(STATUS status)
    {
        CurrentStatus = status;
        this.GetComponent<Image>().sprite = Sprites[(int)CurrentStatus];
    }

    public void HandleClick()
    {
        if(CurrentStatus == STATUS.ACTIVE)
        {
            HandleActiveStatus(STATUS.DEACTIVE);
            GameManager.Instance.HandleCloseLight();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
