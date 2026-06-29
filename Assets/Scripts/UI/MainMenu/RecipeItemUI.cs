using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RecipeItemUI : MonoBehaviour
{
    [Header("해금 뷰")]
    [SerializeField] private GameObject      unlockedView;
    [SerializeField] private Image           foodIcon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Image           matAIcon;
    [SerializeField] private Image           matBIcon;

    [Header("미해금 뷰")]
    [SerializeField] private GameObject lockedView;

    public void Setup(string foodName, bool unlocked, Sprite foodSprite, Sprite matASprite, Sprite matBSprite)
    {
        unlockedView?.SetActive(unlocked);
        lockedView?.SetActive(!unlocked);

        if (!unlocked) return;

        if (nameText) nameText.text = foodName;
        ApplyIcon(foodIcon,  foodSprite);
        ApplyIcon(matAIcon,  matASprite);
        ApplyIcon(matBIcon,  matBSprite);
    }

    static void ApplyIcon(Image img, Sprite sprite)
    {
        if (img == null) return;
        img.sprite = sprite;
        img.color  = sprite != null ? Color.white : new Color(0.50f, 0.50f, 0.55f, 1f);
    }
}
