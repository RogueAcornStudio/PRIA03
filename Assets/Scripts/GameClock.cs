using Unity.Netcode;
using UnityEngine;
using TMPro;

public class GameClock : NetworkBehaviour
{
    [SerializeField] private TMP_Text gameTime;

    private NetworkVariable<float> elapsedTime = new(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private void Update()
    {
        if (!IsSpawned) return;

        if (IsServer)
            elapsedTime.Value += Time.deltaTime;

        int minutes = Mathf.FloorToInt(elapsedTime.Value / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime.Value % 60f);

        if (gameTime != null)
            gameTime.text = $"{minutes:00}:{seconds:00}";
    }
}