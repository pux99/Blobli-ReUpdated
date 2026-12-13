using Grid;
using Potions;
using UnityEngine;
using UnityEngine.InputSystem;
using Utilities;
using Utilities.MonoManager;
using System.Collections.Generic;
using GemScripts;
using UnityEngine.Serialization;
using System.Collections;

namespace Player
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class PlayerController : MonoBehaviour, IUpdatable, IStartable
    {
        [SerializeField] private float speed;
        private CustomMonoManager _customMonoManager;

        private InputAction _moveAction;
        private bool _isMoving;
        private bool _isRotating;
        private Vector3 _dir;
        private Vector3 _lastDir;
        private Vector3 _startingPos;
        private Quaternion _angle;
        private GameManager _gameManager;
        private GridManager _gridManager;
        private SpriteRenderer _spriteRenderer;
        public PotionRecipes recipes;
        private Inventory _inventory;
        public Inventory Inventory => _inventory;

        public Potion currentPotion;
        public List<Gem> GemsInInventory= new List<Gem>();
        
        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _moveAction = InputSystem.actions.FindAction("Move");
            _startingPos = transform.position;
            _customMonoManager = ServiceLocator.Instance.GetService<CustomMonoManager>();
            _customMonoManager.RegisterOnStart(this);
            currentPotion.Awake();
        }
        //Preguntarle al profe si se puede cambiar el orden de ejecucion
        //para que se ejecute primero el customupdate manager y para poder usar el awake y no el start
        public void Beginning()
        { 
            _customMonoManager.RegisterOnUpdate(this);
            _inventory = new Inventory(recipes);
            _inventory.usePotion+=UsePotion;
            _inventory.UpdateCraftingNoList += currentPotion.HideIndicator;
            currentPotion.PotionThrown += _inventory.ClearCrating;
            _gameManager = ServiceLocator.Instance.GetService<GameManager>();
            _gridManager = ServiceLocator.Instance.GetService<GridManager>();
        }


        public void Move()
        {
            if (_isMoving) return;
            
            _dir = _moveAction.ReadValue<Vector2>();
            if (_dir == Vector3.zero) return;
            if (_dir != _lastDir)
            {
                LookDir();
                return;
            }
            if (!_gridManager.CanPlayerMove(_dir)||_isRotating) return;
            _startingPos = transform.position;
            _isMoving = true;
        }

        public void Tick(float deltaTime)
        {
            if (!isActiveAndEnabled) return;

            Bounds playerBounds = _spriteRenderer.bounds;
            if (TryDefeat(_gridManager.TileHasLight(_gridManager.WorldToCell(transform.position))
                || _gameManager.SunTouches(playerBounds))) return;

            if(_isMoving)
            {
                Vector3 destination = _startingPos + _dir;
                Vector3 nextPosition = Vector3.MoveTowards(transform.position, destination, speed * deltaTime);
                bool reachedDestination = Vector3.Distance(nextPosition, destination) < 0.1f;
                transform.position = reachedDestination ? destination : nextPosition;

                playerBounds.Encapsulate(_spriteRenderer.bounds);
                if (TryDefeat(_gameManager.SunTouches(playerBounds))) return;
                if (reachedDestination && CompleteStep()) return;
            }
            if (_isRotating)
            {
                transform.rotation=Quaternion.RotateTowards(transform.rotation, _angle, speed*200 * deltaTime);
                if (Quaternion.Angle(transform.rotation,  _angle) < 0.1f)
                    ResetRotation();
            }
        }

        private void LookDir()
        {
            var angle = Mathf.Atan2(_dir.y, _dir.x) * Mathf.Rad2Deg;
            var offset=90;
            if (((Vector2)_lastDir == Vector2.right && (Vector2)_dir == Vector2.left) || ((Vector2)_lastDir == Vector2.up && (Vector2)_dir == Vector2.down))//ver como hacer para cambiar el sentido de giro(no la pregunta esta bien pero no la conseciencia
            {
                offset = 90+360;
            }
            _angle = Quaternion.Euler(0f, 0f, angle - offset);
            _lastDir = _dir;
            _isRotating = true;
        }

        private void ResetRotation()
        {
            if (currentPotion.ShadowIndicator) currentPotion.UpdateRotation(_lastDir);
            _isRotating = false;
            transform.rotation = _angle;
        }

        private bool CompleteStep()
        {
            currentPotion.HideIndicator();
            _isMoving = false;
            PlayFootstep(_gridManager.WorldToCell(transform.position));
            _gameManager.Step();
            return TryDefeat(_gameManager.SunTouches(_spriteRenderer.bounds, includeLastStep: true));
        }

        private void PlayFootstep(Vector3Int cell)
        {
            string surface = "Ground";
            if (_gridManager.IsShadowTile(cell))
                surface = "Shadow";
            else if (_gameManager.HasFungiAt(cell))
                surface = "Mushroom";

            AkSoundEngine.SetSwitch("Tile", surface, gameObject);
            AkSoundEngine.PostEvent("Play_Footstep", gameObject);
        }

        private bool TryDefeat(bool exposedToLight)
        {
            if (!exposedToLight) return false;

            gameObject.SetActive(false);
            _gameManager.Defeat();
            return true;
        }

        public void TryPickUp()
        {
            GemManager gemManager = ServiceLocator.Instance.GetService<GemManager>();
            Gem gem = gemManager.PickupGem(transform.position);
            if (gem == null) return;
            if(!_inventory.TryAddGem(gem))return;
            gemManager.RemoveGem(gem.GameObject);
            gem.GameObject.transform.parent = transform;
            gem.GameObject.SetActive(false);
            AkSoundEngine.PostEvent("Play_Gem_Pickup", gameObject);
        }

        private void UsePotion(SO_ShadowShape indicator)
        {
            currentPotion.SetShape(indicator);
            if (currentPotion.UsePotion(_lastDir))
                AkSoundEngine.PostEvent("Play_Shadow_Place", gameObject);
        }
    }
}
