using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.UI;
using StarterAssets;
using TMPro;

public class ActiveWeapon : MonoBehaviour
{
    Weapon weapon;
    CinemachineCamera vCam;

    float initTime;
    float defaultFOV;
    float defaultZoomSens;
    int currentAmmo;

    FirstPersonController fpc;
    [SerializeField] WeaponSO weaponSO;
    [SerializeField] WeaponSO startingWeapon;
    [SerializeField] GameObject zoomEffect;
    [SerializeField] float zoomSens;
    [SerializeField] TMP_Text currentAmmoUI;
    [SerializeField] TMP_Text totalAmmoUI;


    void Start()
    {
        weapon = FindFirstObjectByType<Weapon>();
        WeaponSwitch(startingWeapon);
        initTime = 0;
        vCam = FindFirstObjectByType<CinemachineCamera>();
        fpc = FindFirstObjectByType<FirstPersonController>();
        defaultFOV = vCam.Lens.FieldOfView;
        defaultZoomSens = 1;
        
    }

    void Update()
    {
        initTime += Time.deltaTime;
        HandleShoot();
        HandleZoom();
    }

    void HandleShoot()
    {
        if (Input.GetKey(KeyCode.Mouse0) && currentAmmo > 0)
        {
            if (initTime >= weaponSO.rateOfFire)
            {
                
                weapon.Shoot(weaponSO);
                
                ChangeAmmo(-1);
                initTime = 0;
            }
        }
    }

    void HandleZoom()
    {
        if (!weaponSO.canZoom) return;

        if (Input.GetKey(KeyCode.Mouse1))
        {
            vCam.Lens.FieldOfView = weaponSO.zoomFOV;
            zoomEffect.SetActive(true);
            fpc.ChangeSens(zoomSens);
        }
        else
        {
            vCam.Lens.FieldOfView = defaultFOV;
            zoomEffect.SetActive(false);
            fpc.ChangeSens(defaultZoomSens);
        }

    }
    public void WeaponSwitch(WeaponSO weaponSO)
    {
        Debug.Log("Weapon Changed! " + weaponSO.name);

        if (weapon)
        {
            Destroy(weapon.gameObject);
        }
        totalAmmoUI.text = weaponSO.magazineSize.ToString("D2");
        currentAmmo = weaponSO.magazineSize;
        currentAmmoUI.text = weaponSO.magazineSize.ToString("D2");
        Weapon newWeapon = Instantiate(weaponSO.weaponPrefab, transform).GetComponent<Weapon>();
        weapon = newWeapon;
        this.weaponSO = weaponSO;
    }

    public void ChangeAmmo(int amount)
    {
        currentAmmo += amount;
        currentAmmoUI.text = currentAmmo.ToString("D2");
    }
}

/*
using UnityEngine; using Unity.Cinemachine; public class ActiveWeapon : MonoBehaviour { Weapon weapon; float initTime; CinemachineCamera vCam; float defaultFOV; [SerializeField] WeaponSO weaponSO; void Start() { initTime = 0; vCam = FindFirstObjectByType<CinemachineCamera>(); weapon = FindFirstObjectByType<Weapon>(); defaultFOV = vCam.Lens.FieldOfView; } void Update() { initTime += Time.deltaTime; HandleShoot(); HandleZoom(); } void HandleShoot() { if (Input.GetKey(KeyCode.Mouse0)) { if (initTime >= weaponSO.rateOfFire) { weapon.Shoot(weaponSO); initTime = 0; } } } void HandleZoom() { if (!weaponSO.canZoom) return; if (Input.GetKey(KeyCode.Mouse1)) { vCam.Lens.FieldOfView = weaponSO.zoomFOV; } else { vCam.Lens.FieldOfView = defaultFOV; } } }
*/