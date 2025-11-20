using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSwitch : MonoBehaviour
{
    public GameObject cam0;
    public GameObject cam1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (cam1 != null)
                cam1.gameObject.SetActive(true);
            if (cam0 != null)
                cam0.gameObject.SetActive(false);

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (cam0 != null)
                cam0.gameObject.SetActive(true);
            if (cam1 != null)
                cam1.gameObject.SetActive(false);
            

        }
    }

}
