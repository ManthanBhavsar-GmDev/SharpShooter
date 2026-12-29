using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/WeaponSO")]
public class WeaponSO : ScriptableObject
{
    public GameObject weaponPrefab;
    public int damage;
    public int magazineSize;
    public float rateOfFire;
    public float zoomFOV;
    public bool canZoom;

}
