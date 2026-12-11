using UnityEngine;

public class UIManager : Singleton<UIManager>
{
    private UIMain uiMain;

    public UIMain UIMainProprety
    {
        get
        {
            return uiMain;
        }
    }

    public void ShowMain()
    {
        // 리소스 폴더에서 uiPopup 프리팹을 불러옴.
        GameObject uiMainPrefab = Resources.Load<GameObject>("Prefabs/UIMain");
        if (uiMainPrefab == null)
        {
            Debug.LogError("Prefabs/UIPopup이 없습니다!! 확인해!!!");
            return;
        }

        // 실제 씬에 만들어진 uiPopup을 담아둡니다.
        var newUI = Instantiate(uiMainPrefab);
        uiMain = newUI.GetComponent<UIMain>();
    }

    /// <summary>
    /// Popup을 보여주는 메소드.
    /// </summary>
    public void ShowPopup(string message)
    {
        // 리소스 폴더에서 uiPopup 프리팹을 불러옴.
        GameObject uiPopup = Resources.Load<GameObject>("Prefabs/UIPopup");
        if (uiPopup == null)
        {
            Debug.LogError("Prefabs/UIPopup이 없습니다!! 확인해!!!");
            return;
        }

        // 실제 씬에 만들어진 uiPopup을 담아둡니다.
        var newUI = Instantiate(uiPopup);
        UIPopup newUIPopup = newUI.GetComponent<UIPopup>();
        // 컴포넌트를 가져왔는데 컴포넌트가 존재하지 않는 경우.
        if (newUIPopup == null)
        {
            Debug.LogError("야!! UIPopup 오브젝트에 컴포넌트 붙여라!!!!!!");
            return;
        }

        newUIPopup.SetMessage(message);
    }



}
