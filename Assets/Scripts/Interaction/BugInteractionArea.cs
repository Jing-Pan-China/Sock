using System.Collections;
using System.Collections.Generic;

using System.Runtime.CompilerServices;
using UnityEngine;

public class BugInteractionArea : MonoBehaviour
{
    // Start is called before the first frame update
   
   
    private void OnTriggerEnter(Collider other)
    {
       
       
        if (other.CompareTag("Player"))
        {
        //    BattleManager.Instance.StartBattle(bug);
        BattleManager.Instance.StartBattle();
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Debug.Log("Player Exit bug area");
            // BattleManager.Instance.EndBattle(bug);
           BattleManager.Instance.EndBattle();

        }
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
