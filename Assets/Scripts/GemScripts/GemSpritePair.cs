using System;
using System.Collections.Generic;
using UnityEngine;

namespace GemScripts
{
    [CreateAssetMenu(fileName = "Gem-Sprite-Pair", menuName = "ScriptableObjects/Gem-Sprite-Pair", order = 1)]
    public class GemSpritePair : ScriptableObject, ISerializationCallbackReceiver
    {
        [SerializeField] private List<GemSpritePairForArray> PairArray;
        public Dictionary<Sprite, GemType> keyValuePairs = new Dictionary<Sprite, GemType>();

        public void OnBeforeSerialize() { }

        public void OnAfterDeserialize()
        {
            keyValuePairs.Clear();
            if (PairArray == null) return;

            foreach (var pair in PairArray)
            {
                if (pair.sprite == null) continue;
                keyValuePairs[pair.sprite] = pair.gemType; // indexer: no exception on duplicate keys
            }
        }
    }

    [Serializable]
    public class GemSpritePairForArray
    {
        public Sprite sprite;
        public GemType gemType;
    }
}