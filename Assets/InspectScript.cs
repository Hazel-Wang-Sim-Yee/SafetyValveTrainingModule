using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InspectScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Text;
    [SerializeField][Multiline] private string Message;
    [SerializeField] private RectTransform panelRectTransform; 
    private int heightToAdd = 900;

    private void Start()
    {
        Text.text = Message;
        panelRectTransform.sizeDelta = new Vector2(panelRectTransform.sizeDelta.x, panelRectTransform.sizeDelta.y + heightToAdd);
    }
}
