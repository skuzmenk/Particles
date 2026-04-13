using UnityEngine;

public class KatanaElementController : MonoBehaviour
{
    [Header("Налаштування клавіш")]
    public KeyCode toggleKey = KeyCode.Alpha1; 
    [Header("Ефекти")]
    public ParticleSystem weaponEffect;  
    public GameObject weaponLight;      
    [Header("Додаткові ефекти (опціонально)")]
    public ParticleSystem igniteVFX;    
    public ParticleSystem extinguishVFX; 

    private bool isActive = true;

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleWeaponEffect();
        }
    }

    void ToggleWeaponEffect()
    {
        isActive = !isActive;

        if (weaponEffect != null)
        {
            if (isActive) weaponEffect.Play();
            else weaponEffect.Stop();
        }

        if (weaponLight != null)
        {
            weaponLight.SetActive(isActive);
        }

        if (isActive && igniteVFX != null) igniteVFX.Play();
        if (!isActive && extinguishVFX != null) extinguishVFX.Play();
    }
}