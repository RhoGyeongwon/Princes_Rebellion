using TMPro;
using UnityEngine;

public class HowToPanelController : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private TextMeshProUGUI back;
    [SerializeField] private TextMeshProUGUI[] moveKeyText;
    [SerializeField] private TextMeshProUGUI[] dodgeRollKey;
    [SerializeField] private TextMeshProUGUI[] basicAttackKey;
    [SerializeField] private TextMeshProUGUI[] cameraViewKey;
    [SerializeField] private TextMeshProUGUI[] aimKey;
    [SerializeField] private TextMeshProUGUI[] activeKey;

    private void Start()
    {
        ShowPopupPanel();
    }
    public void ShowPopupPanel()
    {
        LoadControlPanel();
    }

    public void LoadControlPanel()
    {
        string language = UserInformations.LanguageSelect;

        switch (language)
        {
            case "한국어":
                back.text = "뒤로가기";
                foreach (var text in moveKeyText)
                {
                    text.text = "방향키";
                }

                foreach (var text in dodgeRollKey)
                {
                    text.text = "구르기 / 회피";
                }

                foreach (var text in basicAttackKey)
                {
                    text.text = "기본 공격";
                }

                foreach (var text in cameraViewKey)
                {
                    text.text = "카메라 시점 변경";
                }

                foreach (var text in aimKey)
                {
                    text.text = "액티브 스킬 사용 시,\n방향 지정";
                }

                foreach (var text in activeKey)
                {
                    text.text = "* 액티브 스킬 발동 키";
                }
                break;
            case "English":
                back.text = "Back";
                foreach (var text in moveKeyText)
                {
                    text.text = "Movement";
                }

                foreach (var text in dodgeRollKey)
                {
                    text.text = "Dodge /\nRoll";
                }

                foreach (var text in basicAttackKey)
                {
                    text.text = "Basic\nAttack";
                }

                foreach (var text in cameraViewKey)
                {
                    text.text = "Change\nCamera View";
                }

                foreach (var text in aimKey)
                {
                    text.text = "Aim Active Skill";
                }

                foreach (var text in activeKey)
                {
                    text.text = "* Use Active Skill";
                }
                break;
        }
    }
}
