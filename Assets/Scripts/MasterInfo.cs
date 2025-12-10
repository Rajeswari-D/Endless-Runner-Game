using UnityEngine;

public class MasterInfo : MonoBehaviour
{
    public static int coinCount = 0;
    [SerializeField] GameObject coinDisplay;
    public static int gemCount = 0;
    [SerializeField] GameObject gemDisplay;
    public static int distanceRun = 0;
    [SerializeField] GameObject distanceDisplay;
    void Update()
    {
        coinDisplay.GetComponent<TMPro.TMP_Text>().text = "COINS: " + coinCount;
        gemDisplay.GetComponent<TMPro.TMP_Text>().text = "GEMS: " + gemCount;
        distanceDisplay.GetComponent<TMPro.TMP_Text>().text = "DISTANCE: " + distanceRun + " m";
    }
}
