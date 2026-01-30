using System;
using UnityEngine;

public class BookstoreCalculator : MonoBehaviour
{
    public float coverPriceX;   // price per book
    public int copiesY;         // copies sold

    void Start()
    {
        CostCalculator();
    }

    void CostCalculator()
    {
        float cost = 0.6f*coverPriceX*copiesY;    //price with 40% discount
        float shipping = 3.0f;                    // Shipping cost 
        if (copiesY  > 1)
        {
            shipping += 0.75f*(copiesY-1);                    //cost after purchasing multiple copies 
        }
        float single = 0.6f * coverPriceX;
        
        float one = single;
        float wholesale = cost + shipping;
        float revenue = coverPriceX * copiesY;
        float profit = revenue - cost - shipping;

        Debug.Log("Single Copy " + "$" + single);
        Debug.Log("Copies sold " + copiesY);
        Debug.Log("Paid without shipping " + "$" + cost);
        Debug.Log("Original Price " + "$"+ coverPriceX);
        Debug.Log("Wholesale = " + "$"+ wholesale);
        Debug.Log("Revenue = " + "$"+ revenue);
        Debug.Log("Profit = " + "$"+ profit);
    }
    









}
