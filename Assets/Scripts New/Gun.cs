using Assets.NewScripts.Interface;
using UnityEngine;

namespace Assets.NewScripts
{
    public class Gun : IWeapon
    {
        public void Attack()
        {
            Debug.Log("Gun attack!");
        }

      
    }
}
