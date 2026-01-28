using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// public class NewBehaviourScript : MonoBehaviour
// {
//     // Start is called before the first frame update
//     void Start()
//     {
        
//     }

//     // Update is called once per frame
//     void Update()
//     {
        
//     }
// }




using UnityEngine;
using System.Collections;

public class BugShooter : MonoBehaviour
{
    public Transform firePoint;
    public float shootInterval = 1.5f;
    public float range = 10f;
    public int damage = 1;

    private Coroutine shootRoutine;
     private Transform player;





    private void Start()
{
    GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
    if (playerObj != null)
    {
        player = playerObj.transform;
    }
    else
    {
        Debug.LogError("BugShooter: Player not found! Make sure Player has tag 'Player'");
    }
}

    public void StartShooting()
    {
        if (shootRoutine != null) return;
        shootRoutine = StartCoroutine(ShootLoop());
    }

    public void StopShooting()
    {
        if (shootRoutine == null) return;
        StopCoroutine(shootRoutine);
        shootRoutine = null;
    }

    private IEnumerator ShootLoop()
    {
        while (true)
        {
            Debug.Log("Bug is shooting");
            ShootRay();
            yield return new WaitForSeconds(shootInterval);
        }
    }

    private void ShootRay()
    {
        firePoint.LookAt(player.position);
        Ray ray = new Ray(firePoint.position, firePoint.forward);
        RaycastHit hit;

    

        Debug.DrawRay(firePoint.position, firePoint.forward * range, Color.red,   2f);
    }
} 