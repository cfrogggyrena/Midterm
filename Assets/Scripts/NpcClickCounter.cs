using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class NpcClickCounter : MonoBehaviour
{
    private const int DefaultClicksToDestroy = 5;
    private const string TotalClicksPreferenceKey = "TotalNpcClicks";

    private static int totalClicks;

    [SerializeField, Min(1)]
    private int clicksToDestroy = DefaultClicksToDestroy;

    private bool isBeingDestroyed;

    public static event Action<NpcClickCounter, int> TotalClicksChanged;

    public static int TotalClicks => totalClicks;

    public int ClickCount { get; private set; }

    public int ClicksToDestroy => Mathf.Max(1, clicksToDestroy);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void LoadTotalClicks()
    {
        totalClicks = PlayerPrefs.GetInt(TotalClicksPreferenceKey, 0);
        TotalClicksChanged = null;
    }

    public static void ResetTotalClicks()
    {
        totalClicks = 0;
        PlayerPrefs.SetInt(TotalClicksPreferenceKey, totalClicks);
        PlayerPrefs.Save();
        TotalClicksChanged?.Invoke(null, totalClicks);
    }

    public void RegisterClick(ParticleSystem destructionEffectPrefab)
    {
        if (isBeingDestroyed)
        {
            return;
        }

        ClickCount++;
        totalClicks++;
        PlayerPrefs.SetInt(TotalClicksPreferenceKey, totalClicks);
        PlayerPrefs.Save();
        TotalClicksChanged?.Invoke(this, totalClicks);

        if (ClickCount >= ClicksToDestroy)
        {
            DestroyNpc(destructionEffectPrefab);
        }
    }

    private void DestroyNpc(ParticleSystem destructionEffectPrefab)
    {
        isBeingDestroyed = true;

        if (destructionEffectPrefab == null)
        {
            Debug.LogError(
                "Assign an NPC destruction ParticleSystem prefab on the Player.",
                this
            );
        }
        else
        {
            ParticleSystem effect = Instantiate(
                destructionEffectPrefab,
                transform.position,
                Quaternion.identity
            );
            effect.Play();

            ParticleSystem.MainModule main = effect.main;
            if (!main.loop)
            {
                float effectLifetime =
                    main.duration + main.startLifetime.constantMax;
                Destroy(effect.gameObject, effectLifetime);
            }
        }

        Destroy(gameObject);
    }
}
