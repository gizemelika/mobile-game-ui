using UnityEngine;

public class PopupController : MonoBehaviour
{
    public void HidePopup()
    {
        transform.parent.gameObject.SetActive(false);
    }
}
