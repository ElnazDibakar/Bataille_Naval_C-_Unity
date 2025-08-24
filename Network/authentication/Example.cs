using UnityEngine;
using System.ComponentModel;
using UnityEngine.UI;
using System;

public class Example : MonoBehaviour {

    bool triggerResultEmail= false;
    bool resultEmailSucess;

    public Text resultText;
    public InputField To;
    int randomNumber;

    void Start ()
    {
        To.text = PlayerPrefs.GetString("To");
        randomNumber = UnityEngine.Random.Range(1000, 10000);
    }

    public void sendEmail()
    {
        SimpleEmailSender.Send(To.text,randomNumber, SendCompletedCallback);
    }

    private void SendCompletedCallback(object sender, AsyncCompletedEventArgs e)
    {
        if (e.Cancelled || e.Error != null)
        {
            print("email not sent: " + e.Error.ToString());

            resultEmailSucess = false;
            triggerResultEmail = true;
        }
        else
        {
            print("email successfully sent !");

            resultEmailSucess = true;
            triggerResultEmail = true;
        }
    }
}
