using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

public class ConfirmUI : MonoBehaviour
{

    public static async Task<ConfirmUI> CreateConfirmUI( string info, UnityAction onConfirm , UnityAction onCancel ) {
        var ui = await UIManager.CreateUI<ConfirmUI>(null, "ConfirmUI");
        ui.onConfirm = onConfirm;
        ui.onCancel = onCancel;
        ui.txtInfo.text = info;
        return ui;
    }

    public TMPro.TextMeshProUGUI txtInfo;

    public UnityAction onConfirm, onCancel;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnConfirmClick() {
        onConfirm();
        Destroy(gameObject);
    }

    public void OnCancelClick() {
        onCancel();
        Destroy(gameObject);
    }
}
