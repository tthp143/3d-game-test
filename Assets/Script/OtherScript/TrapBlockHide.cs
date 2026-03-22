using UnityEngine;
using System.Collections;

public class TrapBlockHide : MonoBehaviour
{
    public GameObject block;

    public float hideTime = 2f;   // 🔥 หาย 2 วิ
    public float cooldown = 3f;   // 🔥 คูลดาว

    private bool playerInZone = false;
    private bool canActivate = true;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("hero"))
        {
            playerInZone = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("hero"))
        {
            playerInZone = false;
        }
    }

    public void TryActivate()
    {
        if (playerInZone && canActivate)
        {
            StartCoroutine(HideBlock());
        }
    }

    IEnumerator HideBlock()
    {
        canActivate = false;

        // 🔴 หาย
        block.SetActive(false);

        // ⏱ รอ 2 วิ
        yield return new WaitForSeconds(hideTime);

        // 🟢 กลับมา
        block.SetActive(true);

        // ⏱ คูลดาว
        yield return new WaitForSeconds(cooldown);

        canActivate = true;
    }
}