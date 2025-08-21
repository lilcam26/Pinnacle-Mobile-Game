using UnityEngine;
using Firebase.Firestore;
using TMPro;
using System.Collections.Generic;
using System.Threading.Tasks;

public class LBManager : MonoBehaviour
{
    [Header("UI References")]
    public Transform contentParent; // Content object inside ScrollView
    public GameObject rowPrefab;

    private FirebaseFirestore db;

    private async void Start()
    {
        db = FirebaseFirestore.DefaultInstance;
        await LoadLeaderboard();
    }

    private async Task LoadLeaderboard()
    {
        // Query top 100 by rank, then gems
        Query query = db.Collection("users")
            .OrderByDescending("rank")
            .OrderByDescending("gems")
            .Limit(100);

        QuerySnapshot snapshot = await query.GetSnapshotAsync();

        int place = 1;
        foreach (DocumentSnapshot doc in snapshot.Documents)
        {
            Dictionary<string, object> data = doc.ToDictionary();

            string email = data.ContainsKey("email") ? data["email"].ToString() : "Unknown";
            double rank = data.ContainsKey("rank") ? System.Convert.ToDouble(data["rank"]) : 0;
            long gems = data.ContainsKey("gems") ? System.Convert.ToInt64(data["gems"]) : 0;

            GameObject row = Instantiate(rowPrefab, contentParent);
            TextMeshProUGUI[] texts = row.GetComponentsInChildren<TextMeshProUGUI>();

            texts[0].text = place.ToString();        
            texts[1].text = email.Split('@')[0];             
            texts[2].text = rank.ToString();
            texts[3].text = gems.ToString();  

            place++; 
        }
    }
}