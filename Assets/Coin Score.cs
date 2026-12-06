using UnityEngine;
using UnityEngine.UI;
public class CoinScore:MonoBehaviour
{

    public static int scorValue = 0;
    Text scoreText;
    void Start()
    {

    }
    void Update()
    {
        scoreText = GetComponent<Text>();
        scoreText.text = "Score :" + scorValue;

    }
}
