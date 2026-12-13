using System.Buffers;
using UnityEngine;

namespace GaiasRemedy
{
    public class NPCController : Interactable
    {
        [SerializeField] private DialogueData dialogue;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Collider2D[] colliders;
        [Tooltip("Facing order: South, West, East, North.")]
        [SerializeField] private Sprite[] healthySprites = new Sprite[4];
        [SerializeField] private Sprite[] sickSprites = new Sprite[4];
        [SerializeField] private float sickThreshold = 0.5f;
        [SerializeField] private float absentThreshold = 1f;
        [Tooltip("\"!\" shown above the head while the NPC has a quest for Gaia.")]
        [SerializeField] private Transform questMarker;
        [SerializeField] private float markerBobHeight = 0.08f;
        [SerializeField] private float markerBobSpeed = 3f;

        private Vector3 markerBasePosition;

        private int facing;

        public NPCState State { get; private set; }

        public override bool CanInteract => State != NPCState.Absent;

        private void OnEnable()
        {
            GameEvents.DegradationChanged += OnWorldChanged;
            GameEvents.FlagSet += OnFlagSet;
            GameEvents.QuestStateChanged += OnQuestChanged;
        }

        private void OnDisable()
        {
            GameEvents.DegradationChanged -= OnWorldChanged;
            GameEvents.FlagSet -= OnFlagSet;
            GameEvents.QuestStateChanged -= OnQuestChanged;
        }

        private void Awake()
        {
            if (questMarker != null)
                markerBasePosition = questMarker.localPosition;
        }

        private void Start() => Evaluate();

        private void Update()
        {
            if (questMarker != null && questMarker.gameObject.activeSelf)
                questMarker.localPosition = markerBasePosition + Vector3.up * (Mathf.Sin(Time.time * markerBobSpeed) * markerBobHeight);
        }

        private void OnQuestChanged(QuestState _) => RefreshMarker();

        private void OnWorldChanged(float _) => Evaluate();

        private void OnFlagSet(string _) => Evaluate();

        public NPCState EvaluateState(GameState state)
        {
            if (state.degradation == 0 && state.rosemaryQuest != QuestState.NotStarted)
                return NPCState.Recovered;
            if (state.degradation >= absentThreshold)
                return NPCState.Absent;
            if (state.degradation >= sickThreshold)
                return NPCState.Sick;
            return NPCState.Healthy;
        }

        private void Evaluate()
        {
            if (Manager == null)
                return;

            State = EvaluateState(Manager.State);
            bool present = State != NPCState.Absent;

            if (spriteRenderer != null)
                spriteRenderer.enabled = present;
            foreach (Collider2D col in colliders)
            {
                if (col != null)
                    col.enabled = present;
            }
            RefreshSprite();
            RefreshMarker();
        }

        private void RefreshMarker()
        {
            if (questMarker != null && Manager != null)
                questMarker.gameObject.SetActive(Manager.Quests.RosemaryHasQuestFor(State));
        }

        public override void Interact(PlayerInteractor interactor)
        {
            FaceTowards(interactor.transform.position);

            string key = Manager.Quests.RosemaryDialogueKey(State);
            Say(dialogue, key, () => Manager.Quests.OnRosemaryDialogueFinished(key));
        }

        private void FaceTowards(Vector3 target)
        {
            Vector2 delta = target - transform.position;
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                facing = delta.x < 0f ? 1 : 2;
            else
                facing = delta.y < 0f ? 0 : 3;
            RefreshSprite();
        }

        private void RefreshSprite()
        {
            if (spriteRenderer == null)
                return;

            Sprite[] set = State == NPCState.Sick ? sickSprites : healthySprites;
            if (set != null && facing < set.Length && set[facing] != null)
                spriteRenderer.sprite = set[facing];
        }
    }
}
