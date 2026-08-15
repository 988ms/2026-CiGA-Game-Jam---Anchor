using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
public class BlackScreenUI : MonoBehaviour
{
    public Typewriter Typewriter;
    private void Start()
    {
        GameState.Start();
        GameAPI.DayPassApplayEffect();
        NightUI();
    }
    //我们的顺序是：今天结束的独白、第二天、第二天独白、结束，进入Main页面
    void NightUI()
    {
        if (GameState.CurrentDay == 1) NightUIOver();
        else
        {

            var nodes = GameAPI.GetCurrentNightMonologue();
            if (nodes.Count != 0)
            {
                Typewriter.Play(new List<string>(nodes), () => NightUIOver());

            }
            else NightUIOver();
        }
    }
    void NightUIOver()//夜晚UI结束之后
    {

        string day = "Day " + GameState.CurrentDay.ToString();
        Typewriter.Play(new List<string> { day }, () => DayUIOver());
    }
    void DayUIOver()//Day UI之后加载独白
    {
        var nodes = GameAPI.GetCurrentDayMonologue();
        Debug.Log(nodes.Count);
        if (nodes.Count != 0)
        {
            Typewriter.Play(new List<string>(nodes), () => MonoLogueOver());

        }else MonoLogueOver();
    }
    void MonoLogueOver()//独白之后加载场景
    {
        GameAPI.ApplyDayBeginEffect();
        if (GameAPI.TryGetEndingData())
        {
            //TriggerEnding(GameAPI .GetEndingData());
            TriggerEnding();
            return;
        }
        //TODO : 结局触发
        SceneManager.LoadScene("Main");
    }
    void TriggerEnding()
    {
        //GameState.Data.Ended = true;
        //SceneManager.LoadScene(data.ID);
        //if (data.BlackScreenOnly)
        //{

        //    Typewriter.Play(new List<ContentNode>(data.Content), () => MonoLogueOver());
        //}
        //else
        //{
        //    SceneManager.LoadScene("Main");
        //}
        SceneManager.LoadScene(GetEndingID());
    }
     string GetEndingID()
    {
        var Data = GameState.Data;
        if (Data.San <= 0)
            return ("EndingA");
        if (Data.TrustOfPeople >= 80)
            return ("EndingE");
        if (Data.TrustOfPeople >= 50)
            return ("EndingC");
        //if (Data.TrustOfGove >= 50)
            return ("EndingB");
        //return ("");
    }

    void EndBackToTitle()
    {
        //TODO,退回菜单
    }
}
