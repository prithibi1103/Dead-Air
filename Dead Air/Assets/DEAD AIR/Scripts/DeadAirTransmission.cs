
using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class DeadAirTransmission : MonoBehaviour
{
    private TMP_Text display;

    private float nextUpdate;
    private float frequency = 87.9f;
    private string signal = "UNSTABLE";

    private string[] warnings =
    {
        "DO NOT RESPOND.",
        "SOMETHING IS LISTENING.",
        "SIGNAL ORIGIN UNKNOWN.",
        "REMAIN SILENT.",
        "CONNECTION COMPROMISED.",
        "YOU ARE NOT ALONE.",
        "IT CAN HEAR YOU."
    };

    private string currentWarning = "DO NOT RESPOND.";

    void Awake()
    {
        display = GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (Time.unscaledTime >= nextUpdate)
        {
            frequency = Random.Range(87.5f, 108f);

            signal = Random.value > 0.7f
                ? "CRITICAL"
                : "UNSTABLE";

            currentWarning =
                warnings[Random.Range(0, warnings.Length)];

            nextUpdate = Time.unscaledTime
                + Random.Range(2f, 5f);
        }

        string cursor =
            Mathf.FloorToInt(Time.unscaledTime * 2) % 2 == 0
            ? "_" : " ";

        display.text =
            "<color=#B34A4A>INCOMING TRANSMISSION</color>\n\n" +
            "FREQUENCY: " + frequency.ToString("F1") + " MHz\n" +
            "SOURCE: UNKNOWN\n" +
            "SIGNAL: " + signal + "\n\n" +
            "<color=#FF3949>" + currentWarning +
            "</color>" + cursor;
    }
}
