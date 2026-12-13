using System;
using System.Collections.Generic;
using Enemies.Fungi;
using Enemies.LightBug;
using GemScripts;
using Grid;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;
using Utilities.MonoManager;

namespace Utilities
{
    public class GameManager : MonoBehaviour, IStartable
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

        [Header("LightBugs in leve")] [SerializeField]
        private List<LightBugStats> lightBugs;

        [Header("Sun")]
        [SerializeField] private Transform sun;
        [SerializeField] private SunTravelDirection sunDirection;
        [SerializeField, Min(1), Tooltip("Completed player steps to reach the end X.")]
        private int sunTravelTurns = 12;
        [SerializeField, FormerlySerializedAs("sunStartX"), Tooltip("Left endpoint of the travel path in world space.")]
        private float sunLeftX = -4f;
        [SerializeField, FormerlySerializedAs("sunEndX"), Tooltip("Right endpoint of the travel path in world space.")]
        private float sunRightX = 4f;
        [SerializeField, Min(0.1f), Tooltip("Width of the light bar in world units.")]
        private float sunWidth = 1f;

        private float previousSunX;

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

        private void OnEnable()
        {
            if (sun != null)
                RenderPipelineManager.beginCameraRendering += FitSunToCamera;
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= FitSunToCamera;
        }

        public void Beginning()
        {
         StartLevel();
        }
        private void StartLevel()
        {
            UpdateSunPosition();
            if (fungus != null)
            {
                SetUpFungi();
            }
            if (lightBugs != null)
            {
                SetUpLightBugs();
            }
        }
        public void Step()
        {
            TurnsTaken++;
            UpdateSunPosition();
            OnStepTaken?.Invoke();
        }

        private void UpdateSunPosition()
        {
            if (sun == null) return;

            Vector3 position = sun.position;
            previousSunX = position.x;
            position.x = Mathf.Lerp(SunStartX, SunEndX, SunProgress);
            sun.position = position;

            Vector3 scale = sun.localScale;
            scale.x = Mathf.Max(0.1f, sunWidth);
            sun.localScale = scale;
        }

        private void FitSunToCamera(ScriptableRenderContext context, Camera camera)
        {
            if (sun == null || !camera.orthographic || !camera.CompareTag("MainCamera")) return;

            Vector3 position = sun.position;
            position.y = camera.transform.position.y;
            sun.position = position;

            Vector3 scale = sun.localScale;
            scale.y = 2f * camera.orthographicSize;
            sun.localScale = scale;
        }

        public bool SunTouches(Bounds target, bool includeLastStep = false)
        {
            if (sun == null || !sun.gameObject.activeInHierarchy) return false;

            float currentX = sun.position.x;
            float fromX = includeLastStep ? previousSunX : currentX;
            float halfWidth = Mathf.Abs(sun.lossyScale.x) * 0.5f;
            return target.max.x >= Mathf.Min(fromX, currentX) - halfWidth
                && target.min.x <= Mathf.Max(fromX, currentX) + halfWidth;
        }

        public void ResetLevel(InputAction.CallbackContext context)
        {
            if (context.performed || context.canceled) return;
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.name);
        }
        public void Defeat()
        {
            SceneManager.LoadScene("DefeatScene");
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
