
using System.Collections.Generic;       
using System.Threading.Tasks;           
using Firebase.Firestore;               
using Firebase.Extensions;              
using UnityEngine;                      
public static class UserData
{
    public static int gems;
    public static int wins;
    public static int rank;
    public static int gamesPlayed;
    public static bool hasPlayed;
    public static string email;
    private static DocumentReference docRef;

    public static void Initialize(string emails, string uid, bool isNewUser)
    {
        docRef = FirebaseFirestore.DefaultInstance.Collection("users").Document(uid);

        if (isNewUser)
        {
            var newUserData = new Dictionary<string, object>
            {
                { "email", emails },
                { "gems", 0 },
                { "wins", 0 },
                { "gamesPlayed", 0 },
                { "rank", 100 },
                { "hasPlayed", false }
            };
            docRef.SetAsync(newUserData);
            gems = 0;
            wins = 0;
            gamesPlayed = 0;
            rank = 100;
            email = emails;
            hasPlayed = false;
            UnityEngine.SceneManagement.SceneManager.LoadScene("Tutorial");

        }
        else
        {
            FetchUserDataFromDatabase();
        }
    }

    private static async void FetchUserDataFromDatabase()
    {
        DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();
        if (snapshot.Exists)
        {
            gems = snapshot.GetValue<int>("gems");
            wins = snapshot.GetValue<int>("wins");
            gamesPlayed = snapshot.GetValue<int>("gamesPlayed");
            hasPlayed = snapshot.GetValue<bool>("hasPlayed");
            rank = snapshot.GetValue<int>("rank");
            email = snapshot.GetValue<string>("email");
            if (hasPlayed)
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("Home");
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("Tutorial");
            }
            
        }
    }

    public static void UpdateGems(int newGems)
    {
        gems = newGems;
        docRef.UpdateAsync("gems", newGems);
    }

    public static void UpdateHasPlayed()
    {
        hasPlayed = true;
        docRef.UpdateAsync("hasPlayed", true);
    }

    public static void AddLoss()
    {
        gamesPlayed++;
        int newRank = (int)(rank - 2);
        rank = newRank;
        docRef.UpdateAsync("rank", newRank);
        docRef.UpdateAsync("gamesPlayed", gamesPlayed);
    }

    public static void AddWin()
    {
        wins++;
        int newRank = (int)(rank + 8);
        rank = newRank;
        docRef.UpdateAsync("wins", wins);
        docRef.UpdateAsync("rank", newRank);
    }

}
