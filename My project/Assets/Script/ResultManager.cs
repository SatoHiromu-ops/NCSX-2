using UnityEngine;
using TMPro;

public class ResultManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI resultScoreText;

    void Start()
    {
        resultScoreText.text =
            "Score : " + ScoreManager.Instance.Score;
    }
}