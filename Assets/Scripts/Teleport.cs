using System.Collections;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    public Transform teleportTarget;
    public GameObject player;
    public GameObject Fog;

    public float teleportCooldown = 2.0f; // Adjust the cooldown duration as needed
    private static bool globalCooldown = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!globalCooldown)
        {
            Debug.Log("Teleport Triggered");
            player.transform.position = teleportTarget.position;

            if(Fog != null){
                Fog.transform.position = teleportTarget.position;
            }

            // Start the global cooldown
            StartCoroutine(GlobalTeleportCooldown());
        }
    }

    IEnumerator GlobalTeleportCooldown()
    {
        globalCooldown = true;
        yield return new WaitForSeconds(teleportCooldown);
        globalCooldown = false;
    }
}