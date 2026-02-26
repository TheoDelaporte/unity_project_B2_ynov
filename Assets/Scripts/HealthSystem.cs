using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthSystem : MonoBehaviour
{
    public float vieMax = 100f;
    private float vieActuelle;
    
    [Header("UI")]
    public Slider barreDeVie; 
    public GameObject winTextObject;

    [Header("Invincibilité")]
    public float tempsInvincible = 1f;
    private float chronoInvincibilite = 0f;

    void Start()
    {
        vieActuelle = vieMax;
        MettreAJourUI();
    }

    void Update()
    {
        if (chronoInvincibilite > 0)
        {
            chronoInvincibilite -= Time.deltaTime;
        }
    }

    public void PrendreDegat(float degats)
    {
        if (chronoInvincibilite > 0) 
        {
            return; 
        }

        vieActuelle -= degats;
        MettreAJourUI();

        chronoInvincibilite = tempsInvincible;

        if (vieActuelle <= 0)
        {
            Die();
        }
    }

    void MettreAJourUI()
    {
        if(barreDeVie != null) {
            barreDeVie.value = vieActuelle / vieMax; 
        }
    }

    void Die()
    {
        FindObjectOfType<GameManager>().AfficherGameOver();
        Destroy(gameObject);
    }
}