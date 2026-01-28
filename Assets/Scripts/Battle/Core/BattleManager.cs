
using UnityEngine;












public class BattleManager:MonoBehaviour
{
    public static BattleManager Instance;
    private BugShooter bugShooter;

    private void Awake()
    {
        Instance=this;
    }
    


      private void Start()
    {
        bugShooter = FindObjectOfType<BugShooter>();
        if (bugShooter == null)
        {
            Debug.LogError("No BugShooter found in scene!");
        }
    }
   
    public void StartBattle()
    {
        bugShooter.StartShooting();
        Debug.Log("Battle Started");
    }

    public void EndBattle()
    {
        bugShooter.StopShooting();
        Debug.Log("Battle Ended");
    }


}

