using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

namespace GaiasRemedy
{
    [DefaultExecutionOrder(-100)]
    [RequireComponent(typeof(DayCycle), typeof(EnvironmentController), typeof(InventorySystem))]
    [RequireComponent(typeof(QuestSystem), typeof(EndingController))]
    public class GameManager : MonoBehaviour
    {
        private const string ResourcePath = "GameManager";

        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private List<ItemData> itemDatabase = new List<ItemData>();

        private int pauseRequests;
        private int lastUnlockFrame = -1;
        private SaveData pendingPlacement;
        private bool introPending;

        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; } = new GameState();
        public InputActionAsset Input => inputActions;
        public bool InGameplay { get; private set; }

        public DayCycle DayCycle { get; private set; }
        public EnvironmentController Environment { get; private set; }
        public InventorySystem Inventory { get; private set; }
        public QuestSystem Quests { get; private set; }
        public EndingController Endings { get; private set; }

        public bool IsTimePaused => pauseRequests > 0 || Time.timeScale == 0f || Endings.EndingActive;

        public bool InputLocked => IsTimePaused || !InGameplay;

        public bool UnlockedThisFrame => lastUnlockFrame == Time.frameCount;
        public bool CanSave => InGameplay && !Endings.EndingActive;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null)
                return;

            GameManager prefab = Resources.Load<GameManager>(ResourcePath);

            GameManager instance = Instantiate(prefab);
            instance.name = "GameManager";
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            DayCycle = GetComponent<DayCycle>();
            Environment = GetComponent<EnvironmentController>();
            Inventory = GetComponent<InventorySystem>();
            Quests = GetComponent<QuestSystem>();
            Endings = GetComponent<EndingController>();

            if (inputActions != null)
                inputActions.FindActionMap("Gameplay", true).Enable();
            else
                Debug.LogError("GameManager has no InputActionAsset assigned.");

            InputSystemUIInputModule uiModule = GetComponentInChildren<InputSystemUIInputModule>(true);
            if (uiModule != null && uiModule.actionsAsset == null)
                uiModule.AssignDefaultActions();

            SceneManager.sceneLoaded += OnSceneLoaded;
            GameEvents.PlantCollected += OnPlantCollected;
        }

        private void OnDestroy()
        {
            if (Instance != this)
                return;

            SceneManager.sceneLoaded -= OnSceneLoaded;
            GameEvents.PlantCollected -= OnPlantCollected;
            Instance = null;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            InGameplay = scene.name != SceneNames.MainMenu;
            pauseRequests = 0;
            Time.timeScale = 1f;
            GameEvents.RaiseSceneReady(InGameplay);

            if (InGameplay)
                PublishFullState();

        pendingPlacement = null;
        }

        public void StartNewGame()
        {
            State = new GameState();
            introPending = true;
            pauseRequests = 0;
            Endings.ResetEnding();
            GameEvents.RaiseNewGameStarted();
            PublishFullState();
            LoadScene(SceneNames.GaiasHouse, GameState.StartSpawnId);
        }

        public bool SaveGame()
        {
            if (!CanSave)
                return false;

            GameObject player = GameObject.FindWithTag("Player");
            if (player == null)
                return false;

            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            SaveData data = new SaveData
            {
                savedAtUtc = System.DateTime.UtcNow.ToString("o"),
                sceneName = SceneManager.GetActiveScene().name,
                playerPosition = player.transform.position,
                playerFacing = movement != null ? movement.Facing : Vector2.down,
                state = State
            };
            
            return SaveSystem.Write(data);
        }

        public bool ContinueGame()
        {
            if (!SaveSystem.TryRead(out SaveData data))
                return false;

            data.state.Sanitize(DayCycle.TotalDays);
            State = data.state;
            introPending = false;
            pauseRequests = 0;
            Environment.SnapToDegradation(State.degradation);
            pendingPlacement = data;
            LoadScene(data.sceneName, State.spawnId);
            return true;
        }

        public bool TryConsumePlayerPlacement(out Vector2 position, out Vector2 facing)
        {
            position = Vector2.zero;
            facing = Vector2.down;
            if (pendingPlacement == null)
                return false;

            position = pendingPlacement.playerPosition;
            facing = pendingPlacement.playerFacing;
            pendingPlacement = null;
            return true;
        }

        public void ReturnToMainMenu()
        {
            Endings.ResetEnding();
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneNames.MainMenu);
        }

        public void LoadScene(string sceneName, string spawnId)
        {
            State.spawnId = spawnId;
            SceneManager.LoadScene(sceneName);
        }

        public void PushPause() => pauseRequests++;

        public void PopPause()
        {
            pauseRequests = Mathf.Max(0, pauseRequests - 1);
            if (pauseRequests == 0)
                lastUnlockFrame = Time.frameCount;
        }

        private void RefreshDegradation()
        {
            State.degradation = State.ComputeDegradation();
            GameEvents.RaiseDegradationChanged(State.degradation);
        }

        public void SetFlag(string flag)
        {
            if (!State.AddFlag(flag))
                return;

            if (flag == Flags.HeartleafPlanted)
                RefreshDegradation();

            GameEvents.RaiseFlagSet(flag);
        }

        public bool HasFlag(string flag) => State.HasFlag(flag);

        public ItemData FindItem(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            foreach (ItemData item in itemDatabase)
            {
                if (item != null && item.id == id)
                    return item;
            }

            Debug.LogWarning($"Item '{id}' is not registered in the GameManager item database.");
            return null;
        }

        public void ShowThought(string text)
        {
            if (!string.IsNullOrEmpty(text))
                GameEvents.RaiseThought(text);
        }

        private void PublishFullState()
        {
            GameEvents.RaiseDegradationChanged(State.degradation);
            GameEvents.RaiseInventoryChanged();
            GameEvents.RaiseQuestStateChanged(State.rosemaryQuest);
            GameEvents.RaiseGreenhouseChanged();
            DayCycle.PublishClock(true);
        }

        private void OnPlantCollected(PlantData plant)
        {
            State.AddFlag(Flags.Collected(plant.id));
            RefreshDegradation();
        }

        public bool ReturnPlant(PlantData plant)
        {
            if (plant == null || !Inventory.Has(plant))
                return false;

            Inventory.Remove(plant);
            State.RemoveFlag(Flags.Collected(plant.id));
            RefreshDegradation();
            GameEvents.RaisePlantReturned(plant);
            return true;
        }

        public bool ConsumeIntroPending()
        {
            if (!introPending)
                return false;

            introPending = false;
            return true;
        }
    }
}
