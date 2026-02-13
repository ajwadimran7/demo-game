using UnityEngine;

namespace SurvivalGame.Core
{
    public enum WeaponType { Melee, Ranged }

    [CreateAssetMenu(fileName = "NewWeapon", menuName = "Survival/Weapon")]
    public class WeaponData : ScriptableObject
    {
        public string weaponName;
        public WeaponType weaponType;
        public float damage = 10f;
        public float attackRate = 1f;
        public float range = 2f;
        public GameObject prefab;
        public GameObject projectilePrefab;
        public AudioClip attackSound;
        public AudioClip hitSound;
    }
}
