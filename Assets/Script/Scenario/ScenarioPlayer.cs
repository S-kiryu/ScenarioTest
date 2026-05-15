using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ScenarioPlayer : MonoBehaviour
{
    public ScenarioLoader loader;
    [Header("名前")] public Text nameText;
    [Header("テキスト")] public Text dialogueText;

    private int currentId = 0;

    void Start()
    {
        Show();
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Next();
        } 
    }


    // 現在のIDに対応するシナリオデータを表示する
    public void Show()
    {
        if (!loader.scenarioDict.ContainsKey(currentId))
        {
            return;
        }
        // 現在のIDに対応するシナリオデータを取得
        var data = loader.scenarioDict[currentId];

        nameText.text = data.name;
        dialogueText.text = data.text;
    }

    //次のシナリオに進む
    public void Next()
    {
        //今のIDが存在するかチェック
        if (!loader.scenarioDict.ContainsKey(currentId))
        {
            return;
        }

        var data = loader.scenarioDict[currentId];

        if (data.nextId == -1)
        {
            Debug.Log("終了！");
            return;
        }

        // 次のIDが存在するかチェック
        if (!loader.scenarioDict.ContainsKey(data.nextId))
        {
            return;
        }

        currentId = data.nextId;
        Show();
    }
}