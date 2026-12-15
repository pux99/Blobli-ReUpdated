using Player;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Utilities;
using Utilities.MonoManager;

    [Serializable]
    public class Altar : IUpdatable, IStartable
    {
        private Inventory _inventory;
        private Transform _playerTransform;
        [SerializeField] private float interactionRange = 1.0f;
        [SerializeField] private KeyCode interactionKey = KeyCode.F;
        [SerializeField] PlayerController playerController;
        private CustomMonoManager _customMonoManager;
        
        private MonoBehaviour _monoBehaviour;
        [SerializeField] public GameObject altar;
        
        [Header("Audio")]
        [SerializeField] private AK.Wwise.Event setRecintoAltar;
        [SerializeField] private AK.Wwise.Event setRecintoExterior;
        [SerializeField] private float audioRange = 3.0f;
        private bool? _playerInAudioRange; // null = not checked yet

    public void Awake(MonoBehaviour mono)
        {
            ServiceLocator.Instance.RegisterService(this);
            _customMonoManager = ServiceLocator.Instance.GetService<CustomMonoManager>();
            _customMonoManager.RegisterOnStart(this);
            _monoBehaviour = mono;
        }
    
        public void Beginning()
        {
            _playerTransform =  playerController.transform;
            _customMonoManager.RegisterOnUpdate(this);
            _monoBehaviour.StartCoroutine(Delay());
        }

        private IEnumerator Delay()
        {
            yield return new WaitForEndOfFrame();
            _inventory =  playerController.Inventory;
        }
    public void Tick(float deltaTime)
    {
        if (!_playerTransform) return;

        float distance = Vector2.Distance(altar.transform.position, _playerTransform.position);
        UpdateRecinto(distance <= audioRange);

        if (_inventory == null) return;
        if (!Input.GetKeyDown(interactionKey)) return;
        if (distance > interactionRange) return;

        if (_inventory.CheckKeys())
        {
            ServiceLocator.Instance.GetService<GameManager>().Victory();
        }
    }

    private void UpdateRecinto(bool isNear)
    {
        if (_playerInAudioRange == isNear) return; // nothing changed

        _playerInAudioRange = isNear;
        AK.Wwise.Event recintoEvent = isNear ? setRecintoAltar : setRecintoExterior;
        recintoEvent.Post(_monoBehaviour.gameObject);
    }
}