using System.Collections.Generic;

[System.Serializable]
public class ScenarioData
{
    public int id;
    public string name;
    public string text;
    // 次のシナリオのID。-1の場合は終了
    public int nextId;

    // 選択肢のリスト
    public List<ChoiceData> choices;
}