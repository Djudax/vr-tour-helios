using UnityEngine;

namespace Helios.Interaction
{
    public enum SocketItemType
    {
        None,
        EnergyCell,
        OxygenTank,
        Tool
    }

    /// <summary>Мітка типу предмета, за якою сокет вирішує, чи приймати його.</summary>
    public class SocketItem : MonoBehaviour
    {
        [SerializeField] private SocketItemType itemType = SocketItemType.None;

        public SocketItemType ItemType => itemType;
    }
}
