using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// CSVファイルは以下の形式で作成されていること
/// このシナリオのID,このシナリオの名前,このシナリオのテキスト,次のシナリオのID,
/// 選択肢1のテキスト,選択肢1の次のシナリオのID,
/// 選択肢2のテキスト,選択肢2の次のシナリオのID,...
/// </summary>
public class ScenarioLoader : MonoBehaviour
{
    // シナリオIDをキー、シナリオデータを値とする辞書
    public Dictionary<int, ScenarioData> scenarioDict = new Dictionary<int, ScenarioData>();

    void Start()
    {
        LoadCSV();
    }

    // CSVファイルを読み込んでシナリオデータを辞書に格納する
    void LoadCSV()
    {
        // ResourcesフォルダからCSVファイルを読み込む
        //TextAssetはUnityでテキストファイルを扱うためのクラス
        TextAsset csv = Resources.Load<TextAsset>("scenario");

        // CSVの内容を行ごとに読み取るためのStringReaderを作成
        //StringReaderは行ごとに読み取れるようにする
        StringReader reader = new StringReader(csv.text);

        bool isHeader = true;

        // CSVの内容を行ごとに読み取る
        while (reader.Peek() != -1)
        {
            string line = reader.ReadLine();

            //一行目はヘッダーなのでスキップ
            if (isHeader)
            {
                isHeader = false;
                continue;
            }
            // 行をカンマで分割してデータを取得
            string[] data = line.Split(',');

            // シナリオデータを作成
            ScenarioData scenario = new ScenarioData
            {
                id = int.Parse(data[0]),
                name = data[1],
                text = data[2],
                nextId = int.Parse(data[3]),
                choices = new List<ChoiceData>()
            };

            if (data.Length > 5 && !string.IsNullOrEmpty(data[4]))
            {
                for (int i = 4; i < data.Length; i += 2)
                {
                    // 範囲チェック
                    if (i + 1 >= data.Length) break;

                    // 空チェック
                    if (string.IsNullOrEmpty(data[i])) continue;

                    scenario.choices.Add(new ChoiceData
                    {
                        text = data[i],
                        nextId = int.Parse(data[i + 1])
                    });
                }
            }

            //ディクショナリーにシナリオデータを追加
            scenarioDict.Add(scenario.id, scenario);
        }
    }
}