using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChoosingDraftUI : MonoBehaviour
{
    public BroadcastOptionHoverArea a1;
    public BroadcastOptionHoverArea a2;
    public Button TrueOptButton;
    public Button FalseOptButton;
    public Button ReadDescriptionButton;

    // 描述界面相关成员
    public TMP_Text DescText;
    public Button NextButton;
    public Button PreviousButton;
    public int Index;
    public Button CancelDescButton;
    public GameObject DescUI;
    public GameObject modalInputBlocker;
    public List<string> Descs = new List<string>();

    private void Awake()
    {
        GameState.BroadcastData = GameAPI.GetCurrentDayBroadcast();
        a1.broadcastData = GameState.BroadcastData;
        a2.broadcastData = GameState.BroadcastData;
        LoadDescs();
        ReadDescriptionButton.onClick.AddListener(OnDescriptionButtonClicked);
        CancelDescButton.onClick.AddListener(OnCancelDescButtonClicked);
        PreviousButton.onClick.AddListener (OnPreviousButtonClicked);
        NextButton.onClick.AddListener(OnNextButtonClicked);
        if (ReadDescriptionButton != null && Descs.Count == 0)
        {
            ReadDescriptionButton.interactable = false;
        }
        
    }
    private void Start()
    {
        OnDescriptionButtonClicked();
    }
    private void OnDestroy()
    {
        ReadDescriptionButton.onClick = null;
        CancelDescButton.onClick.RemoveAllListeners();
        PreviousButton.onClick.RemoveAllListeners();
        NextButton.onClick.RemoveAllListeners();
    }
    void LoadDescs()
    {
        Descs.Clear();
        if (GameState.BroadcastData?.Descriptions == null) return;

        foreach (var a in GameState.BroadcastData.Descriptions)
        {
            if (!string.IsNullOrEmpty(a))
                Descs.Add(a);
        }
    }

    public void OnTrueButtonClicked()
    {

        GameState.Data.ChosenOpt.Add(true);
        GameState.Option = GameAPI.ChoseOption(true);
        LoadBroadCast();
    }

    public void OnFalseButtonClicked()
    {
        GameState.Data.ChosenOpt.Add(false);
        GameState.Option = GameAPI.ChoseOption(false);
        LoadBroadCast();
    }

    public void LoadBroadCast()//这一块到时候需要适配黑屏的渐变效果
    {
        SceneManager.LoadScene("Broadcast");
    }

    // 点击“查看描述”按钮
    public void OnDescriptionButtonClicked()
    {
        // 如果播报数量不为0，才打开查看界面
        if (Descs.Count == 0)
        {
            SetDescriptionModalBlocked(false);
            return;
        }

        Index = 0;
        DescUI.SetActive(true);
        SetDescriptionModalBlocked(true);
        UpdateDescDisplay();
    }

    // 上一条
    public void OnPreviousButtonClicked()
    {
        if (Index > 0)
        {
            Index--;
            UpdateDescDisplay();
        }
    }

    // 下一条
    public void OnNextButtonClicked()
    {
        if (Index < Descs.Count - 1)
        {
            Index++;
            UpdateDescDisplay();
        }
    }

    // 取消/关闭描述界面
    public void OnCancelDescButtonClicked()
    {
        DescUI.SetActive(false);
        SetDescriptionModalBlocked(false);
    }

    // 刷新文本与按钮状态
    private void UpdateDescDisplay()
    {
        if (Descs.Count == 0) return;

        DescText.text = Descs[Index];

        // 根据当前节点和总数，决定上下按钮是否可按
        PreviousButton.gameObject.SetActive(Index > 0);
        NextButton.gameObject.SetActive(Index < Descs.Count - 1);
    }

    private void SetDescriptionModalBlocked(bool blocked)
    {
        if (modalInputBlocker != null)
            modalInputBlocker.SetActive(blocked);
    }
}