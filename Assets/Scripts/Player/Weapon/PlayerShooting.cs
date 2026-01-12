using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    private PlayerMovement playerMovement;
    private PlayerAnimation animations;
    private bool canShoot;
    private bool wantToShoot;
    private bool isShooting;
    private bool cooldownActive;
    private bool automaticShooting;
    private bool isGunFXActive;
    [Header("Weapon cooldowns")]
    [SerializeField] private float singleShootCooldown = 1f;
    [SerializeField] private float autoShootCooldown = 0.1f;
    [SerializeField] private float gunShootFXCooldown = 0.5f;

    [Header("VFX")]
    [SerializeField] private GameObject gunFlashFX;

    [Header("Bullet")]
    [SerializeField] private Transform muzzleTransform;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float fixedBulletHeight = 1.5f;

    public Action OnShootingPressed;
    public Action OnShootingReleased;
    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        animations = GetComponent<PlayerAnimation>();
    }

    private void OnEnable()
    {
        playerMovement.OnAimLimitReached += HandleAimLimit;
        canShoot = false;
        isShooting = false;
        cooldownActive = false;
        automaticShooting = true;
        isGunFXActive = false;
        animations.UpdateAutomaticFire(true);
        gunFlashFX.SetActive(false);
        AudioManager.Instance.PlaySound("Gunshot", transform.position);
    }
    private void HandleAimLimit(bool limitReached)
    {
        canShoot = !limitReached; // Disable shooting when limit reached
    }

    public void ShootInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            wantToShoot = true;
        }
        else if (context.canceled)
        {
            wantToShoot = false;
        }
    }

    public void OnShootButtonInputDown()
    {
        wantToShoot = true;
        OnShootingPressed?.Invoke();
    }

    public void OnShootButtonInputUp()
    {
        wantToShoot = false;
        OnShootingReleased?.Invoke();
    }

    private void Update()
    {
        if (canShoot && wantToShoot && !isShooting && !playerMovement.IsRunning)
        {
            ShootWeapon();
        }
        else
        {
            animations.UpdateShooting(false);
        }
    }
    private void ShootWeapon()
    {
        if (!cooldownActive && !automaticShooting)
        {
            isShooting = true;
            SpawnBullet();
            animations.UpdateShooting(true);
            //AudioManager.Instance.Play("Shoot", transform.position);
            cooldownActive = true;
            StartCoroutine(Cooldown(singleShootCooldown));
        }

        if (!cooldownActive && automaticShooting)
        {
            isShooting = true;
            SpawnBullet();
            animations.UpdateShooting(true);
            cooldownActive = true;
            StartCoroutine(Cooldown(autoShootCooldown));
            if (!isGunFXActive)
            {
                isGunFXActive = true;
                StartCoroutine(CooldownGunFX(gunShootFXCooldown));
            }
        }
    }
    private IEnumerator CooldownGunFX(float delay)
    {
        gunFlashFX.SetActive(true);
        yield return new WaitForSeconds(delay);
        gunFlashFX.SetActive(false);
        isGunFXActive = false;
    }
    private IEnumerator Cooldown(float delay)
    {
        yield return new WaitForSeconds(delay);
        cooldownActive = false;
        isShooting = false;
    }

    private void SpawnBullet()
    {
        Vector3 spawnPos = muzzleTransform.position;
        Vector3 forwardFlat = muzzleTransform.forward;
        forwardFlat.y = 0;
        forwardFlat.Normalize();
        Quaternion flatRotation = Quaternion.LookRotation(forwardFlat);
        spawnPos.y = fixedBulletHeight;
        GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, flatRotation);
        Bullet bullet = bulletObj.GetComponent<Bullet>();
        bullet.shooterType = "Player";
    }
}
