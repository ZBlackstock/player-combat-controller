using UnityEngine;

public class PlayerParryManager : MonoBehaviour
{
    public enum ParryType { Up,Down, Left, Right};
    [field: SerializeField] public ParryType currentParryType { get; private set; }

    [field: SerializeField] public bool playerWithinParryWindow; // gets set via enabling & disabling of colliders
}
