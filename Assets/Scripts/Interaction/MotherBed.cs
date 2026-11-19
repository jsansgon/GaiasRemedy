namespace GaiasRemedy
{
    public class MotherBed : Interactable
    {
        [UnityEngine.SerializeField] private DialogueData dialogue;

        public override void Interact(PlayerInteractor interactor)
        {
            Say(dialogue, "day" + Manager.State.day);
        }
    }
}
