using UnityEngine;
using System.Collections;

public class TrapBlockActive : MonoBehaviour
{
    public GameObject block; // block ที่จะโผล่

    public float activeTime = 2f;   // โผล่ 2 วิ
    public float cooldown = 3f;     // คูลดาว 3 วิ

    private bool playerInZone = false;
    private bool canActivate = true;

    // ------------------------
    // Player เข้ามาในระยะ
    // ------------------------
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

    // ------------------------
    // เรียกจาก Player ตอนกระโดด
    // ------------------------
    public void TryActivate()
    {
        if (playerInZone && canActivate)
        {
            StartCoroutine(ActivateBlock());
        }
    }

    IEnumerator ActivateBlock()
    {
        canActivate = false;

        block.SetActive(true);   // โผล่
        yield return new WaitForSeconds(activeTime);

        block.SetActive(false);  // หาย

        yield return new WaitForSeconds(cooldown);
        canActivate = true;
    }
}