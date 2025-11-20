using UnityEngine;

public class FloatingText : MonoBehaviour
{
    [SerializeField] private TextMesh textMesh;

    public void Setup(bool isDefending)
    {
        if (isDefending)
        {
            textMesh.text = "BLOCKED";
            textMesh.color = Color.red;
        }
        else
        {
            int number = Random.Range(1, 101);
            textMesh.text = number.ToString();
            textMesh.color = Color.white;
        }
    }
}
