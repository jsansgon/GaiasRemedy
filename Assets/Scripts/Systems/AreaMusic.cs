using UnityEngine;
using UnityEngine.SceneManagement;

namespace GaiasRemedy
{
    [RequireComponent(typeof(AudioSource))]
    public class AreaMusic : MonoBehaviour
    {
        [SerializeField] private AudioClip villageTrack;
        [SerializeField] private AudioClip pathsTrack;

        private AudioSource musicSource;

        private void Awake()
        {
            musicSource = GetComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void Start()
        {
            SetTrack(SceneManager.GetActiveScene().name);
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SetTrack(scene.name);
        }

        private void SetTrack(string sceneName)
        {
            AudioClip nextTrack = null;

            if (sceneName == "Scene_GaiasHouse"
                || sceneName == "Scene_Greenhouse"
                || sceneName == "Scene_Village")
            {
                nextTrack = villageTrack;
            }
            else if (sceneName == "Scene_FieldPath"
                || sceneName == "Scene_Forest"
                || sceneName == "Scene_LakePath")
            {
                nextTrack = pathsTrack;
            }

            if (nextTrack == musicSource.clip && musicSource.isPlaying)
                return;

            if (nextTrack == null)
            {
                musicSource.Stop();
                musicSource.clip = null;
                return;
            }

            musicSource.clip = nextTrack;
            musicSource.Play();
        }
    }
}