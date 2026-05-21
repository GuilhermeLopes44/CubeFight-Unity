using CubeFight.Core;
using UnityEngine;

namespace CubeFight.Player
{
  public class PlayerIdentity : MonoBehaviour
  {
    [SerializeField] PlayerSlot slot;
    [SerializeField] bool isHuman = true;
    [SerializeField] string displayName = "Jogador";

    public PlayerSlot Slot => slot;
    public bool IsHuman => isHuman;
    public string DisplayName => displayName;

    public void Configure(PlayerSlot playerSlot, bool human, string name)
    {
      slot = playerSlot;
      isHuman = human;
      displayName = name;
    }
  }
}
