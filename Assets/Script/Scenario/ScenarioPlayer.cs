using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ScenarioPlayer : MonoBehaviour
{
    public ScenarioLoader loader;
    [Header("名前")] public Text nameText;
    [Header("テキスト")] public Text dialogueText;
    public GameObject choiceButtonPrefab;
    public Transform choiceParent;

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
        if (data.choices != null && data.choices.Count > 0)
        {
            ShowChoices();
        }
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

        if (data.choices != null && data.choices.Count > 0)
        {
            return; // 分岐中は進めない
        }

        // 次のIDが存在するかチェック
        if (!loader.scenarioDict.ContainsKey(data.nextId))
        {
            return;
        }

        currentId = data.nextId;
        Show();
    }

    public void ShowChoices()
    {
        var data = loader.scenarioDict[currentId];

        // 既存ボタン削除
        foreach (Transform child in choiceParent)
        {
            Destroy(child.gameObject);
        }

        foreach (var choice in data.choices)
        {
            // ボタン生成
            GameObject buttonObj = Instantiate(choiceButtonPrefab, choiceParent);

            // テキスト設定
            Text text = buttonObj.GetComponentInChildren<Text>();
            Debug.Log(text);
            text.text = choice.text;

            // ボタン処理
            Button btn = buttonObj.GetComponent<Button>();
            int nextId = choice.nextId;

            btn.onClick.AddListener(() =>
            {
                OnSelect(nextId);
            });
        }
    }

    public void OnSelect(int nextId)
    {
        currentId = nextId;

        // 選択肢消す
        foreach (Transform child in choiceParent)
        {
            Destroy(child.gameObject);
        }

        Show();
    }
}