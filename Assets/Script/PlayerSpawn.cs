using UnityEngine;
using Fusion;

public class PlayerSpawn : SimulationBehaviour, IPlayerJoined
{
    public GameObject playerPrefab;

    public void PlayerJoined(PlayerRef player)
    {
        if (player == Runner.LocalPlayer)
        {
            Runner.Spawn(playerPrefab, new Vector3(0, 1, 0), Quaternion.identity,
                player, (runner, obj) =>
                {
                    // Sau khi spawn, lấy PlayerSetup và gọi SetupCamera
                    var playerSetup = obj.GetComponent<PlayerSetup>();
                    if (playerSetup != null)
                        playerSetup.SetupCamera();
                });
        }
    }

}
