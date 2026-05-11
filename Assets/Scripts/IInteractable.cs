namespace Game.Core.Interfaces
{
    /// <summary>
    /// Contract for any object the player can interact with (coins, doors, NPCs, etc.).
    /// Implement this interface on any GameObject that should respond to player interaction.
    /// </summary>
    public interface IInteractable
    {
        void Interact();
    }
}