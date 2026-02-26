using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float tempsRestant = 60f; // 1 minute
    public TextMeshProUGUI texteChrono;
    private bool jeuEnCours = true;

    void Update()
    {
        if (jeuEnCours && tempsRestant > 0)
        {
            tempsRestant -= Time.deltaTime; 
            
            texteChrono.text = "Temps : " + tempsRestant.ToString("F0"); 
        }
        else if (jeuEnCours && tempsRestant <= 0)
        {
            jeuEnCours = false;
            tempsRestant = 0;
            Debug.Log("TEMPS ÉCOULÉ !");
        }
    }
}