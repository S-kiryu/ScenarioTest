using UnityEngine;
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

    // 現在のIDに対応するシナリオデータを表示する
    public void Show()
    {
        if (!loader.scenarioDict.ContainsKey(currentId))
        {
            //Debug.LogError($"ID {currentId} が存在しない！");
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
            //Debug.LogError($"現在ID {currentId} が存在しない！");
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
            //Debug.LogError($"次のID {data.nextId} が存在しない！");
            return;
        }

        currentId = data.nextId;
        Show();
    }
}