using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public float degats = 20f;

    void OnCollisionEnter(Collision collision)
{
    HealthSystem vieDuJoueur = collision.gameObject.GetComponent<HealthSystem>();

    if (vieDuJoueur != null)
    {
        vieDuJoueur.PrendreDegat(degats);
        Debug.Log("L'ennemi a mordu le joueur !");
    }
}
}