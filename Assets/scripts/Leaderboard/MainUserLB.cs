using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; 


public class MainUserLB : MonoBehaviour
{
    public TextMeshProUGUI mUsername;
    public TextMeshProUGUI mRank;
    public TextMeshProUGUI mGems;
    
    void Start()
    {

        mUsername.text = UserData.email.Split('@')[0]; 
        mRank.text = UserData.rank.ToString();
        mGems.text = UserData.gems.ToString();

    }

   
    void Update()
    {
        
    }
}
