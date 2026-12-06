 using UnityEngine;
 using UnityEngine.UI;

public class TimeCounter:MonoBehaviour
{
    public GameObject timeIsUp;
    private Text time1;
    private static float timer = 10f;

    void Start()
    {


    }

    void Update()
    {

        time1 = GetComponent<Text>();

        timer -= Time.deltaTime;
        time1.text = "Time Left:" + Mathf.Round(timer);

        if (timer <= 0)
        {
            timeIsUp.gameObject.SetActive(true);
            Time.timeScale = 0;
        }

    }


}
