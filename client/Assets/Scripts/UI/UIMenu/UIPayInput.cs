using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPayInput : MonoBehaviour
{
    [SerializeField] private TMP_InputField _amountInput;
    [SerializeField] private Button _confirmButton;
    [SerializeField] private Button _cancelButton;

    protected void Awake()
    {
        _confirmButton.onClick.AddListener(OnClickConfirm);
        _cancelButton.onClick.AddListener(OnClickCancel);
    }

    protected void OnEnable()
    {
        _amountInput.text = string.Empty;
    }

    private void OnClickCancel()
    {
        gameObject.SetActive(false);
    }

    private async void OnClickConfirm()
    {
        if (double.TryParse(_amountInput.text, out double amount))
        {
            if (amount <= 0)
            {
                UIDialog.Show("จำนวนเงินต้องมากกว่า 0");
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(false);
            API.APIResponse<UserPay> res = await API.Customer.AddUserPay(ProgramController.userData.id, amount);

            if (res != null)
            {
                if (res.success)
                {
                    UIDialog.Show("สำเร็จ!!");
                }
            }
        }
        else
        {
            UIDialog.Show("ใส่จำนวนเงินผิดพลาด");
        }
    }
}
