using System.Collections;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public GameObject hitBox;
    public float attackDuration = 0.2f;

    // La hemos hecho pública para que el PlayerInputHandler pueda llamarla
    public void PerformAttack()
    {
        StartCoroutine(DoAttack());
    }

    IEnumerator DoAttack()
    {
        Debug.Log("¡Swing!");
        hitBox.SetActive(true);
        yield return new WaitForSeconds(attackDuration);
        hitBox.SetActive(false);
    }
}