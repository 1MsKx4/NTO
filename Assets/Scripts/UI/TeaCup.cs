using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TeaCup : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public RoundController game;
    public RawImage picture;
    public Texture2D normal, highlighted, spilled;
    public Text hint;
    public float hintSeconds = 1.5f;

    private bool hovered, used, canUse;
    private float hintLeft;

    public void Show(TableState data)
    {
        canUse = data.canTea;
        gameObject.SetActive(data.phase != RoundPhase.Newspaper && data.phase != RoundPhase.Ending);
        ShowRisk(data.teaLeft, data.teaUsed);
    }

    public void ShowRisk(float teaLeft, bool teaUsed)
    {
        if (used && !teaUsed)
        {
            hintLeft = 0;
            hint.text = "";
        }
        used = teaUsed;
        picture.texture = normal;
        if (used)
        {
            picture.texture = spilled;
        }
        else if (hovered && canUse)
        {
            picture.texture = highlighted;
        }
        if (hintLeft <= 0 && teaLeft > 0)
        {
            hint.text = $"Отвернулся: {teaLeft:0.0} с";
        }
        else if (hintLeft <= 0)
        {
            hint.text = "";
        }
    }

    public void Use()
    {
        if (canUse && !used)
        {
            hintLeft = 0;
            game.Tea();
        }
        else
        {
            hint.text = "Сейчас нельзя использовать";
            if (used)
            {
                hint.text = "Чашка уже использована";
            }
            hintLeft = hintSeconds;
        }
    }

    public void OnPointerEnter(PointerEventData data)
    {
        hovered = true;
        if (canUse && !used)
        {
            picture.texture = highlighted;
        }
    }

    public void OnPointerExit(PointerEventData data)
    {
        hovered = false;
        if (!used)
        {
            picture.texture = normal;
        }
    }

    private void Update()
    {
        if (hintLeft > 0)
        {
            hintLeft -= Time.deltaTime;
            if (hintLeft <= 0)
            {
                hint.text = "";
            }
        }
    }

    private void OnDisable()
    {
        hovered = false;
        hintLeft = 0;
        hint.text = "";
    }
}
