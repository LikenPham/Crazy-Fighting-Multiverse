using UnityEngine;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] private PlayerSpawnPoint spawnPoint;
    [SerializeField] private StatBar healthBar;
    [SerializeField] private StatBar energyBar;

    private HealthModule health;
    private EnergyModule energy;

    private void Start()
    {
        spawnPoint.OnSpawned += Bind;
        if (spawnPoint != null && spawnPoint.Player != null)
            Bind(spawnPoint.Player);   // phòng trường hợp đã spawn trước
    }

    private void OnEnable()
    {
        PlayerSpawnPoint.PlayerSpawned += OnPlayerSpawned;
    }

    private void OnDisable()
    {
        PlayerSpawnPoint.PlayerSpawned -= OnPlayerSpawned;
        Unbind();
    }

    private void OnPlayerSpawned(GameObject player)
    {
        // event static bắn cho cả 2 người, chỉ nhận nhân vật của spawn point này
        if (spawnPoint == null || spawnPoint.Player != player) return;
        Bind(player);
    }

    private void Bind(GameObject player)
    {
        Unbind();

        health = player.GetComponent<HealthModule>();
        energy = player.GetComponent<EnergyModule>();

        if (health != null)
        {
            health.OnChanged += healthBar.SetValue2;
            healthBar.SetValue(health.Current, health.Max, instant: true);
        }
        if (energy != null)
        {
            energy.OnChanged += energyBar.SetValue2;
            energyBar.SetValue(energy.Current, energy.Max, instant: true);
        }
    }

    private void Unbind()
    {
        if (health != null) health.OnChanged -= healthBar.SetValue2;
        if (energy != null) energy.OnChanged -= energyBar.SetValue2;
    }
}