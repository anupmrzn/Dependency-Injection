using Assets.NewScripts.Interface;
using UnityEngine;

namespace Assets.NewScripts
{
    public class Sword : IWeapon
    {
        public void Attack()
        {
            Debug.Log("Sword attack!");
        }
    }

}