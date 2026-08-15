using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Typewriter : MonoBehaviour
{
    [Header("绑定")]
    [SerializeField] private TMP_Text textComponent;
    [SerializeField] private float defaultCharDelay = 0.03f;
    [SerializeField] private string indicatorChar = "▼";
    [SerializeField] private float blinkInterval = 0.5f;

    [Header("事件")]
    public UnityEvent onTypingComplete;

    // 新增：当开始显示某一行的节点时触发，会传递对应的 ContentNode
    public UnityEvent<ContentNode> onNodeStart;

    private Action onCompleteCallback;

    // 原始数据
    private List<string> lines;
    private List<ContentNode> currentNodes;   // 新增：节点列表
    private int currentLineIndex;
    private bool isTyping;
    private bool waitingForConfirm;
    private Coroutine typeRoutine;
    private Coroutine blinkRoutine;

    private int visibleCount;
    private int targetVisibleCount;

    // 透明度标签
    private const string ALPHA_VISIBLE = "<alpha=#FF>";
    private const string ALPHA_HIDDEN = "<alpha=#00>";

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Skip();
        }
    }

    // ----------------------------------------------------------------
    // 原有重载：Play(List<string>)
    // ----------------------------------------------------------------
    public void Play(List<string> textLines, Action onComplete = null, float charDelay = -1f)
    {
        StartPlay(textLines, null, onComplete, charDelay);
    }

    // ----------------------------------------------------------------
    // 新增重载：Play(List<ContentNode>)
    // ----------------------------------------------------------------
    public void Play(List<ContentNode> nodes, Action onComplete = null, float charDelay = -1f)
    {
        // 从节点列表中提取纯文本行
        List<string> textLines = new List<string>();
        foreach (var node in nodes)
            textLines.Add(node.Content);

        StartPlay(textLines, nodes, onComplete, charDelay);
    }

    /// <summary>
    /// 内部统一的启动方法
    /// </summary>
    private void StartPlay(List<string> textLines, List<ContentNode> nodes, Action onComplete, float charDelay)
    {
        StopAllCoroutines();
        lines = textLines;
        currentNodes = nodes;          // 保存节点列表（可能为 null）
        onCompleteCallback = onComplete;
        currentLineIndex = 0;
        isTyping = true;
        waitingForConfirm = false;

        textComponent.text = "";
        textComponent.maxVisibleCharacters = 0;
        visibleCount = 0;

        float delay = charDelay > 0 ? charDelay : defaultCharDelay;
        typeRoutine = StartCoroutine(TypeLineRoutine(delay));
    }

    public void Skip()
    {
        if (!isTyping && !waitingForConfirm)
        {
            if (lines != null && currentLineIndex >= lines.Count)
            {
                Complete();
            }
            return;
        }

        if (isTyping)
        {
            StopCoroutine(typeRoutine);
            textComponent.maxVisibleCharacters = targetVisibleCount;
            visibleCount = targetVisibleCount;
            isTyping = false;
            EnterConfirmState();
        }
        else if (waitingForConfirm)
        {
            NextLine();
        }
    }

    public void NextLine()
    {
        if (!waitingForConfirm) return;

        waitingForConfirm = false;
        StopBlink();
        textComponent.text = "";

        currentLineIndex++;
        if (currentLineIndex < lines.Count)
        {
            typeRoutine = StartCoroutine(TypeLineRoutine(defaultCharDelay));
        }
        else
        {
            Complete();
        }
    }

    private void AppendNewLineToText()
    {
        textComponent.text = lines[currentLineIndex] + "  " + ALPHA_HIDDEN + indicatorChar;
    }

    private IEnumerator TypeLineRoutine(float delay)
    {
        // ----- 预留扩展点：触发节点开始事件 -----
        ContentNode currentNode = null;
        if (currentNodes != null && currentLineIndex < currentNodes.Count)
        {
            currentNode = currentNodes[currentLineIndex];
        }
        onNodeStart?.Invoke(currentNode);   // 即使为 null 也会触发，订阅者可自行判断
        // --------------------------------------

        AppendNewLineToText();
        targetVisibleCount = lines[currentLineIndex].Length + 2;
        textComponent.maxVisibleCharacters = 0;
        visibleCount = 0;
        isTyping = true;

        while (visibleCount < targetVisibleCount)
        {
            visibleCount++;
            textComponent.maxVisibleCharacters = visibleCount;
            yield return new WaitForSeconds(delay);
        }

        isTyping = false;
        EnterConfirmState();
    }

    private void EnterConfirmState()
    {
        waitingForConfirm = true;
        textComponent.text = textComponent.text.Replace(ALPHA_HIDDEN, ALPHA_VISIBLE);
        textComponent.maxVisibleCharacters = textComponent.text.Length;
        StartBlink();
    }

    #region 闪烁
    private void StartBlink()
    {
        StopBlink();
        blinkRoutine = StartCoroutine(BlinkRoutine());
    }

    private IEnumerator BlinkRoutine()
    {
        while (true)
        {
            if (textComponent.text.Contains(ALPHA_VISIBLE))
                textComponent.text = textComponent.text.Replace(ALPHA_VISIBLE, ALPHA_HIDDEN);
            else
                textComponent.text = textComponent.text.Replace(ALPHA_HIDDEN, ALPHA_VISIBLE);
            yield return new WaitForSeconds(blinkInterval);
        }
    }

    private void StopBlink()
    {
        if (blinkRoutine != null)
        {
            StopCoroutine(blinkRoutine);
            blinkRoutine = null;
        }
    }
    #endregion

    private void Complete()
    {
        isTyping = false;
        waitingForConfirm = false;
        onTypingComplete?.Invoke();
        onCompleteCallback?.Invoke();
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }
}