using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;

public class ApiConnector : MonoBehaviour
{
        private string apiUrl= "http://127.0.0.1:8000/api/test-unity";
        private string postUrl= "http://127.0.0.1:8000/api/update-score";
    
        void Start()
        {
            StartCoroutine(Getrequest(apiUrl));
        }
        IEnumerator Getrequest(string uri)
        {
            using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
            {
                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    ApiResponse data = JsonUtility.FromJson<ApiResponse>(webRequest.downloadHandler.text);
                    Debug.Log("Status: " + data.status + " | Pesan: " + data.message);
                }
                else
                {
                    Debug.LogError("GET Error: " + webRequest.error);
                }
            }
        }

        public IEnumerator PostRequest(string url, byte[] bodyRaw)
        {
            using (UnityWebRequest webRequest = new UnityWebRequest(url, "POST"))
             {
                webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
                webRequest.downloadHandler = new DownloadHandlerBuffer();
                webRequest.SetRequestHeader("Content-Type", "application/json");
            
                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.Success)
                   Debug.Log("Data terkirim sukses!");
                else
                    Debug.LogError("POST Error: " + webRequest.error);
             }
        }
    

    public void SendScore(int score, string playerName)
    {
        ScorePayload payload = new ScorePayload{ score = score,
        player_name = playerName };
    
        string json = JsonUtility.ToJson(payload);
    
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        StartCoroutine(PostRequest(postUrl, bodyRaw));
    }

    public IEnumerator TrySync()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable) yield break;

        List<ScoreData> pendingData = LoadPendingData();

        foreach (var data in pendingData)
        {
            if(!data.isSynced)
            {
                ScorePayload payload = new ScorePayload { score = data.score, player_name = data.playerName};
                byte[] bodyRaw = Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));

                yield return StartCoroutine(PostRequest(postUrl, bodyRaw));

                data.isSynced = true;
                SaveToLocal(data);
            }
        }
    }
    
    private List<ScoreData> LoadPendingData() => new List<ScoreData>();
    private void SaveToLocal(ScoreData data) {}
}

[System.Serializable]
public class ScoreData
{
    public int score;
    public string playerName;
    public bool isSynced;
}

[System.Serializable]
public class ApiResponse
{
    public string status;
    public string message;
}

[System.Serializable]
public class ScorePayload
{
    public int score;
    public string player_name;
}