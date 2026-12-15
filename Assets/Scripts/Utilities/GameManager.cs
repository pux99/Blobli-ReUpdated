using Enemies.Fungi;
using Enemies.LightBug;
using GemScripts;
using Grid;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;
using Utilities.MonoManager;

namespace Utilities
{
    public class GameManager : MonoBehaviour, IStartable, IUpdatable
    {
        public enum SunTravelDirection
        {
            LeftToRight,
            RightToLeft
        }

        [Header("Enemies generic data")] [SerializeField]
        private EnemySO genericData;

        [Header("Fungus in level")] [SerializeField]
        private List<FungiStats> fungus;

        [Header("LightBugs in level")] [SerializeField]
        private List<LightBugStats> lightBugs;

        #region Sun
        [Header("Sun")]
        [SerializeField] private Transform sun;
        [SerializeField] private SunTravelDirection sunDirection;
        [SerializeField, Min(1), Tooltip("Completed player steps to reach the end X.")]
        private int sunTravelTurns = 12;
        [SerializeField, FormerlySerializedAs("sunStartX"), Tooltip("Left endpoint of the travel path in world space.")]
        private float sunLeftX = -4f;
        [SerializeField, FormerlySerializedAs("sunEndX"), Tooltip("Right endpoint of the travel path in world space.")]
        private float sunRightX = 4f;
        [SerializeField, Min(0f), Tooltip("Distance from the sun pivot to the lit column in the direction of travel, in world units.")]
        private float sunLightLead;

        private GridManager gridManager;
        private float previousSunX;
        #endregion

        [Header("Audio")]
        [SerializeField] private AK.Wwise.Event startAmbience;
        [SerializeField] private AK.Wwise.Event stopAmbience;

        [Header("Audio Parameters")]
        [SerializeField] private AK.Wwise.RTPC turnsRtpc;
        [SerializeField] private AK.Wwise.RTPC sunExposureRtpc;
        [SerializeField, Min(0.1f), Tooltip("Horizontal distance at which SunExposure reaches 0.")]
        private float maxExposureDistance = 8f;

        public event Action OnStepTaken;
        public int TurnsTaken { get; private set; }
        public SunTravelDirection SunDirection => sunDirection;
        public int SunTravelTurns => Mathf.Max(1, sunTravelTurns);
        public float SunStartX => SunDirection == SunTravelDirection.LeftToRight
            ? Mathf.Min(sunLeftX, sunRightX)
            : Mathf.Max(sunLeftX, sunRightX);
        public float SunEndX => SunDirection == SunTravelDirection.LeftToRight
            ? Mathf.Max(sunLeftX, sunRightX)
            : Mathf.Min(sunLeftX, sunRightX);
        public float SunProgress => Mathf.Clamp01((float)TurnsTaken / SunTravelTurns);

        private void Awake()
        {

            ServiceLocator.Instance.RegisterService(this);

            ServiceLocator.Instance.GetService<CustomMonoManager>().RegisterOnStart(this);
            
            if (gemManager.gemContainer != null) gemManager.Awake();
            
            if (altar.altar != null) altar.Awake(this);
        }

        public void Beginning()
        {
            StartLevel();
            UpdateTurnsAudio();
            UpdateSunExposureAudio();

            ServiceLocator.Instance.GetService<CustomMonoManager>().RegisterOnUpdate(this);

            startAmbience.Post(gameObject);
        }
        private void StartLevel()
        {
            if (sun != null)
                gridManager = ServiceLocator.Instance.GetService<GridManager>();

            UpdateSunPosition();
            if (fungus != null)
            {
                SetUpFungi();
            }
            if (lightBugs != null)
            {
                SetUpLightBugs();
            }
            KillAmbience();
        }
        public void Step()
        {
            TurnsTaken++;
            UpdateSunPosition();
            UpdateTurnsAudio();
            OnStepTaken?.Invoke();
        }

        public void Tick(float deltaTime)
        {
            UpdateSunExposureAudio();
        }

        private void UpdateTurnsAudio()
        {
            turnsRtpc.SetGlobalValue(SunProgress * 100f);
        }

        private void UpdateSunExposureAudio()
        {
            if (sun == null || gridManager == null) return;

            float lead = SunDirection == SunTravelDirection.LeftToRight ? sunLightLead : -sunLightLead;
            float distance = Mathf.Abs(gridManager.player.position.x - (sun.position.x + lead));
            float exposure = (1f - Mathf.Clamp01(distance / maxExposureDistance)) * 100f;

            sunExposureRtpc.SetGlobalValue(exposure);
        }

        private void UpdateSunPosition()
        {
            if (sun == null) return;

            Vector3 position = sun.position;
            previousSunX = position.x;
            position.x = Mathf.Lerp(SunStartX, SunEndX, SunProgress);
            sun.position = position;
        }

        public bool IsTileInSunlight(Vector3Int cell, bool includeLastStep = false)
        {
            if (sun == null || !sun.gameObject.activeInHierarchy || gridManager == null) return false;

            Vector3 lightPosition = sun.position;
            float lead = SunDirection == SunTravelDirection.LeftToRight ? sunLightLead : -sunLightLead;
            lightPosition.x += lead;
            int currentColumn = gridManager.WorldToCell(lightPosition).x;
            if (!includeLastStep || TurnsTaken == 0) return cell.x == currentColumn;

            lightPosition.x = previousSunX + lead;
            int previousColumn = gridManager.WorldToCell(lightPosition).x;
            return cell.x >= Mathf.Min(previousColumn, currentColumn) && cell.x <= Mathf.Max(previousColumn, currentColumn);
        }

        public void ResetLevel(InputAction.CallbackContext context)
        {
            if (context.performed || context.canceled) return;

            KillAmbience();
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.name);
        }
        public void Defeat()
        {
            KillAmbience();
            SceneManager.LoadScene("DefeatScene");
        }

        public void Victory()
        {
            KillAmbience();
            SceneManager.LoadScene("VictoryScene");
        }

        public void KillAmbience()
        {
            sunExposureRtpc.SetGlobalValue(0);
            turnsRtpc.SetGlobalValue(0);
            stopAmbience.Post(gameObject);
        }


        #region Fungi
        private readonly List<Fungi> spawnedFungi = new();
            private void SetUpFungi()
            {
                foreach (var stat in fungus)
                {
                    Fungi fungi = new Fungi(
                        stat,
                        genericData
                    );
                    OnStepTaken += fungi.OnStepTaken;
                    spawnedFungi.Add(fungi);
                }
            }

            public bool HasFungiAt(Vector3Int cell)
            {
                foreach (var fungi in spawnedFungi)
                {
                    if (fungi.OccupiesCell(cell)) return true;
                }

                return false;
            }
            
        #endregion
        
        #region LightBug
            private readonly List<LightBug> spawnedLightBugs = new();
            private void SetUpLightBugs()
            {
                foreach (var stat in lightBugs)
                {
                    LightBug lightBug = new LightBug(
                        stat,
                        genericData
                    );
                    OnStepTaken += lightBug.OnStepTaken;
                    spawnedLightBugs.Add(lightBug);
                }
            }

            private void OnDrawGizmosSelected()
            {
                foreach (var bug in lightBugs)
                {
                    Vector3 currentPos = bug.lightBugGameObject.transform.position;
                    Gizmos.color = Color.black;
                    Gizmos.DrawSphere(currentPos, 0.2f);
                    
                    for (int i = 0; i < bug.directions.Count; i++)
                    {
                        Vector3 nextPos = currentPos + bug.directions[i];
                        
                        Gizmos.DrawLine(currentPos, nextPos);

                        currentPos = nextPos;
                        
                        Gizmos.DrawSphere(currentPos, 0.2f);
                    }
                }
            }

            #endregion

        #region Gems

            public GemManager gemManager;
            public Altar altar;

        #endregion


        
    }
}
