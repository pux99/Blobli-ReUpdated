using System;
using System.Linq;
using GemScripts;
using Potions;
using UnityEngine;

namespace Player
{
    public class Inventory
    {
        
        private Gem[] _stored = new Gem[4];
        private Gem[] _keys = new Gem[2];
        private Gem[] _crating = new Gem[2];
        private SO_ShadowShape _potion;
        
        public Action<Gem[]> UpdateStored;
        public Action<Gem[]> UpdateKeys;
        public Action<Gem[]> UpdateCrafting;
        public Action UpdateCraftingNoList;
        public Action<SO_ShadowShape> UpdatePotion;
        public Action<SO_ShadowShape> usePotion;

        private PotionRecipes recipes;
        public Inventory(PotionRecipes recipes)
        {
            ServiceLocator.Instance.GetService<GemManager>().SetInventory(this);
            UpdateCrafting += CheckForRecipe;
            this.recipes = recipes;
        }
        public bool TryAddGem(Gem gem)
        {
            if (gem.Type == GemType.KeyGem)
            {
                for (int i = 0; i < _keys.Length; i++)
                {
                    if (_keys[i] != null) continue;
                    _keys[i] = gem;
                    UpdateKeys?.Invoke(_keys);
                    return true;
                }
                return false;
            }
            for (int i = 0; i < _stored.Length; i++)
            {
                if (_stored[i] != null) continue;
                _stored[i] = gem;
                UpdateStored?.Invoke(_stored);
                return true;
            }
            return false;
        }
        public bool ToCrafting(int slot)
        {
            if (slot < 0 || slot >= _stored.Length) return false;

            Gem gem = _stored[slot];
            if (gem == null || Array.IndexOf(_crating, gem) >= 0) return false;

            int craftingSlot = Array.IndexOf(_crating, null);
            if (craftingSlot < 0) return false;

            _crating[craftingSlot] = gem;
            UpdateCrafting?.Invoke(_crating);
            return true;
        }
        public bool RemoveFromCraft(int slot)
        {
            bool removed = _crating[slot] != null;
            _crating[slot] = null;
            UpdateCrafting?.Invoke(_crating);
            UpdateCraftingNoList?.Invoke();
            return removed;
        }

        public void RemoveGem(int slot)
        {
            _stored[slot]=null;
            UpdateStored?.Invoke(_stored);
        }

        public bool ThrowPotion()
        {
            if (_potion == default) return false;

            usePotion?.Invoke(_potion);
            return true;
        }

        private void CheckForRecipe(Gem[] gems)
        { 
            if (gems[0] == null || gems[1] == null)
            {
                UpdatePotion?.Invoke(default);
                _potion = default;
                return;
            }
            _potion = recipes.CheckForRecipe(gems[0].Type, gems[1].Type);
            UpdatePotion?.Invoke(_potion);
        }

        public void ClearCrating()
        {
            for (int j = 0; j < _crating.Length; j++)
            {
                for (int i = 0; i < _stored.Length; i++)
                    if (_crating[j] == _stored[i])
                        RemoveGem(i);
                RemoveFromCraft(j);
            }
        }

        public bool CheckKeys()
        {
            return _keys.All(key => key != null);
        }
    }
}
