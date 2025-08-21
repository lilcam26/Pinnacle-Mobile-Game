using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Only if you're using TextMeshPro input fields


public class SetGemText : MonoBehaviour
{

    public TextMeshProUGUI gemText;
    void Start()
    {
        gemText.text = " " + UserData.gems;
    }

    void Update()
    {
        
    }
}
