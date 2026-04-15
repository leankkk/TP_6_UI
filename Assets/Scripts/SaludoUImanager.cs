using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SaludoUImanager : MonoBehaviour
{
    public TextMeshProUGUI txtsaludo;
    // Start is called before the first frame update
    void Start()
    {
        txtsaludo.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
