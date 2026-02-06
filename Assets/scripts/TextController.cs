using UnityEngine;
using TMPro;

public class TextController : MonoBehaviour
{
    // Referencia al texto para mostrar la puntuación en la interfaz
    [SerializeField] TextMeshProUGUI txtScore;
    [SerializeField] TextMeshProUGUI txtlives;

    private void OnGUI()
    {
        // Actualizamos el texto de la puntuación
        txtScore.text = string.Format("{0,3:D3}", GameManager.score);  // Formateamos a 3 dígitos
        txtlives.text = GameManager.lives.ToString();
    }
}
