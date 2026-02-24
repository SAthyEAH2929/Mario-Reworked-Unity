using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelect : MonoBehaviour
{
    public static string selectedCharacter;

    public void SelectMario()
    {
        selectedCharacter = "Mario";
        SceneManager.LoadScene("1-1");
    }

    public void SelectBill()
    {
        selectedCharacter = "Bill";
        SceneManager.LoadScene("1-1");
    }

    public void SelectLance()
    {
        selectedCharacter = "Lance";
        SceneManager.LoadScene("1-1");
    }

    public void SelectRyu()
    {
        selectedCharacter = "Ryu";
        SceneManager.LoadScene("1-1");
    }
}
