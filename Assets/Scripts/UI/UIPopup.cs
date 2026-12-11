using TMPro;
using UnityEditor;
using UnityEngine;

public class UIPopup : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI infoText;

    public void SetMessage(string message)
    {
        infoText.text = message;
    }

    public void OnClickOK()
    {
        // Destroy(gameObject);
        // GameManager.Instance.LoadScene(SceneType.Sample);
        EditorApplication.ExitPlaymode();
    }

}
