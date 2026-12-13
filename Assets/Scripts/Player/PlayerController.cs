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
        public PotionRecipes recipes;
        private Inventory _inventory;
        public Inventory Inventory => _inventory;

        public Potion currentPotion;
        public List<Gem> GemsInInventory= new List<Gem>();
        
        private void Awake()
        {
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

            Vector3Int playerTile = _gridManager.PlayerTile();
            if (TryDefeat(_gridManager.TileHasLight(playerTile) || _gameManager.IsTileInSunlight(playerTile))) return;

            if(_isMoving)
            {
                Vector3 destination = _startingPos + _dir;
                Vector3 nextPosition = Vector3.MoveTowards(transform.position, destination, speed * deltaTime);
                bool reachedDestination = Vector3.Distance(nextPosition, destination) < 0.1f;
                transform.position = reachedDestination ? destination : nextPosition;

                Vector3Int newTile = _gridManager.PlayerTile();
                if (newTile != playerTile && TryDefeat(_gameManager.IsTileInSunlight(newTile))) return;
                if (reachedDestination && CompleteStep(newTile)) return;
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

        private bool CompleteStep(Vector3Int destinationTile)
        {
            currentPotion.HideIndicator();
            _isMoving = false;
            PlayFootstep(destinationTile);
            _gameManager.Step();
            return TryDefeat(_gameManager.IsTileInSunlight(destinationTile, includeLastStep: true));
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

            string pickupEvent = gem.Type == GemType.KeyGem ? "Play_Key_Place" : "Play_Gem_Pickup";
            AkSoundEngine.PostEvent(pickupEvent, gameObject);
        }

        private void UsePotion(SO_ShadowShape indicator)
        {
            currentPotion.SetShape(indicator);
            if (currentPotion.UsePotion(_lastDir))
                AkSoundEngine.PostEvent("Play_Shadow_Place", gameObject);
        }
    }
}
