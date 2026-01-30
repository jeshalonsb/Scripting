using UnityEngine;

public class Win_Percentage : MonoBehaviour
{
    public int firstPointX;
    public int wonPointY;
    public int lostPointZ;

    private void Start()
    {
        float percentage = (firstPointX+wonPointY+lostPointZ)/3;

        Debug.Log("Player win probability is " +  percentage+"%");
    }
}
