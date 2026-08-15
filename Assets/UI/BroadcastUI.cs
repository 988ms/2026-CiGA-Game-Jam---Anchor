using UnityEngine;
using UnityEngine.SceneManagement;

public class BroadcastUI : MonoBehaviour
{
    public Typewriter Typewriter;
    void Start()
    {
        Typewriter.Play(GameState.Option.Content,()=> LoadBlackScene());
    }
    public void LoadBlackScene()
    {
        SceneManager.LoadScene("BlackScreen");
    }
    void Update()
    {
        
    }
}
