using Runtime.Project.Scripts.Core;
using UnityEngine;

namespace Goblfin
{
    [CreateAssetMenu(fileName = "TableData", menuName = "Items/TableData")]
    public class TableData : ScriptableObject
    {
        [field: SerializeField] public LayerMask CheeseLayer { get; private set; }
        [field: SerializeField] public IElementState WhatState { get; private set; } = new BurningState();
    }
}
