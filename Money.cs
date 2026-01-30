using UnityEngine;

public class Money : MonoBehaviour
{
    //bills that go into the code
    public int x;
    int hBill = 0;
    int fBill = 0;
    int twBill = 0;
    int tBill = 0;
    int fvBill = 0;
    int oBill = 0;
    void payHundred()     //funtions to calculate the amount needed to be given
    {
        if (x > 100)
        {
            hBill++;
            x = x - 100;
            payHundred();
        }
        else
        {
            payFifty();
        }
    }

    void payFifty()
    {
        if (x > 50)
        {
            fBill++;
            x = x - 50;
            payFifty();
        }
        else
        {
            payTwenty();
        }

    }

    void payTwenty()
    {
        if (x > 20)
        {
            twBill++;
            x = x - 20;
            payTwenty();
        }
        else
        {
            payTen();
        }

    }

    void payTen()
    {
        if (x > 10)
        {
            tBill++;
            x = x - 10;
            payTen();
        }
        else
        {
            payFive();
        }

    }
    void payFive()
    {
        if (x > 5)
        {
            fvBill++;
            x = x - 5;
            payFive();
        } 
        else
        {
            payOne();
        }
        
    }
    
    void payOne()
    {
        if (x >= 1)
        {
            oBill++;
            x = x - 1;
            payOne();
        }
    }
    void Start()   //actual imput start
    {
        payHundred();
        payFifty();
        payTwenty();
        payTen();
        payFive();
        payOne();

        Debug.Log("I got " + hBill + " hundred bills.");   //feedback shown in console
        Debug.Log("I got " + fBill + " fifty bills.");
        Debug.Log("I got " + twBill + " twenty bills");
        Debug.Log("I got " + tBill + " ten bills.");
        Debug.Log("I got " + fvBill + " five bills");
        Debug.Log("I got " + oBill + " one bills>.");
    }


}





