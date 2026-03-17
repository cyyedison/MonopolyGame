using System.Collections.Generic;
using UnityEngine;

namespace Monopoly
{
    public class BoardManager : MonoBehaviour
    {
        [Header("Square Transforms")]
        [Tooltip("40 Transforms in board order (0=GO, going counter-clockwise)")]
        public Transform[] SquareTransforms;

        [Header("Board Visual")]
        public Transform boardRoot;

        // Runtime data
        private BoardSquareDefinition[]          _squares;
        public  Dictionary<int, Property>        AllProperties { get; private set; } = new Dictionary<int, Property>();

        // ─── Static group mapping ──────────────────────────────────────────────

        private static readonly Dictionary<PropertyGroup, List<int>> GroupSquares = new()
        {
            { PropertyGroup.Brown,     new List<int>{ 1,  3 } },
            { PropertyGroup.LightBlue, new List<int>{ 6,  8, 9 } },
            { PropertyGroup.Pink,      new List<int>{ 11, 13, 14 } },
            { PropertyGroup.Orange,    new List<int>{ 16, 18, 19 } },
            { PropertyGroup.Red,       new List<int>{ 21, 23, 24 } },
            { PropertyGroup.Yellow,    new List<int>{ 26, 27, 29 } },
            { PropertyGroup.Green,     new List<int>{ 31, 32, 34 } },
            { PropertyGroup.DarkBlue,  new List<int>{ 37, 39 } },
            { PropertyGroup.Railroad,  new List<int>{ 5, 15, 25, 35 } },
            { PropertyGroup.Utility,   new List<int>{ 12, 28 } },
        };

        public void Initialise()
        {
            _squares = DefaultBoardData.GetSquares();

            AllProperties.Clear();
            foreach (var def in _squares)
            {
                if (def.squareType == SquareType.Property  ||
                    def.squareType == SquareType.Railroad   ||
                    def.squareType == SquareType.Utility)
                {
                    AllProperties[def.index] = new Property(def);
                }
            }
        }

        // ─── Square queries ───────────────────────────────────────────────────

        public BoardSquareDefinition GetSquareDefinition(int index) => _squares[index];

        public Property GetProperty(int squareIndex)
        {
            AllProperties.TryGetValue(squareIndex, out var prop);
            return prop;
        }

        public Transform GetSquareTransform(int squareIndex)
        {
            if (SquareTransforms == null || squareIndex >= SquareTransforms.Length) return null;
            return SquareTransforms[squareIndex];
        }

        public Vector3 GetSquareWorldPosition(int squareIndex)
        {
            var t = GetSquareTransform(squareIndex);
            return t != null ? t.position : Vector3.zero;
        }

        // ─── Movement ─────────────────────────────────────────────────────────

        public (int newSquare, bool passedGo) CalculateMove(int currentSquare, int steps)
        {
            int newSquare = (currentSquare + steps) % MonopolyConstants.BOARD_SIZE;
            bool passedGo = (currentSquare + steps) >= MonopolyConstants.BOARD_SIZE;
            return (newSquare, passedGo);
        }

        public int[] GetMovePath(int fromSquare, int steps)
        {
            var path = new int[steps];
            for (int i = 0; i < steps; i++)
                path[i] = (fromSquare + i + 1) % MonopolyConstants.BOARD_SIZE;
            return path;
        }

        // ─── Monopoly checks ──────────────────────────────────────────────────

        public bool OwnerHasMonopoly(int ownerIndex, PropertyGroup group)
        {
            if (group == PropertyGroup.None) return false;
            if (!GroupSquares.TryGetValue(group, out var squares)) return false;

            foreach (int sq in squares)
            {
                if (!AllProperties.TryGetValue(sq, out var prop)) return false;
                if (prop.OwnerIndex != ownerIndex) return false;
            }
            return true;
        }

        public List<PropertyGroup> GetPlayerMonopolies(int ownerIndex)
        {
            var result = new List<PropertyGroup>();
            foreach (var group in GroupSquares.Keys)
                if (OwnerHasMonopoly(ownerIndex, group))
                    result.Add(group);
            return result;
        }

        public int CountOwnedRailroads(int ownerIndex)
        {
            int count = 0;
            foreach (int sq in GroupSquares[PropertyGroup.Railroad])
            {
                if (AllProperties.TryGetValue(sq, out var prop) && prop.OwnerIndex == ownerIndex)
                    count++;
            }
            return count;
        }

        public int CountOwnedUtilities(int ownerIndex)
        {
            int count = 0;
            foreach (int sq in GroupSquares[PropertyGroup.Utility])
            {
                if (AllProperties.TryGetValue(sq, out var prop) && prop.OwnerIndex == ownerIndex)
                    count++;
            }
            return count;
        }

        // ─── Even build rule ──────────────────────────────────────────────────

        public bool CanBuildHouseEvenly(int ownerIndex, int targetSquare)
        {
            if (!AllProperties.TryGetValue(targetSquare, out var target)) return false;
            if (!GroupSquares.TryGetValue(target.Group, out var group)) return false;

            // All other props in group must have >= target's current houses
            foreach (int sq in group)
            {
                if (sq == targetSquare) continue;
                if (AllProperties.TryGetValue(sq, out var prop))
                    if (prop.Houses < target.Houses) return false;
            }
            return true;
        }

        public bool CanSellHouseEvenly(int ownerIndex, int targetSquare)
        {
            if (!AllProperties.TryGetValue(targetSquare, out var target)) return false;
            if (!GroupSquares.TryGetValue(target.Group, out var group)) return false;

            foreach (int sq in group)
            {
                if (sq == targetSquare) continue;
                if (AllProperties.TryGetValue(sq, out var prop))
                    if (prop.Houses > target.Houses) return false;
            }
            return true;
        }

        // ─── Nearest special squares ──────────────────────────────────────────

        public int GetNearestRailroad(int currentSquare)
        {
            int[] railroads = { 5, 15, 25, 35 };
            return GetNearest(currentSquare, railroads);
        }

        public int GetNearestUtility(int currentSquare)
        {
            int[] utilities = { 12, 28 };
            return GetNearest(currentSquare, utilities);
        }

        private int GetNearest(int from, int[] options)
        {
            int nearest = options[0];
            int minDist = int.MaxValue;
            foreach (int sq in options)
            {
                int dist = (sq - from + MonopolyConstants.BOARD_SIZE) % MonopolyConstants.BOARD_SIZE;
                if (dist < minDist) { minDist = dist; nearest = sq; }
            }
            return nearest;
        }

        // ─── Group queries ────────────────────────────────────────────────────

        public List<int> GetGroupSquares(PropertyGroup group)
        {
            GroupSquares.TryGetValue(group, out var list);
            return list ?? new List<int>();
        }

        public List<Property> GetPropertiesInGroup(PropertyGroup group)
        {
            var result = new List<Property>();
            foreach (int sq in GetGroupSquares(group))
                if (AllProperties.TryGetValue(sq, out var prop))
                    result.Add(prop);
            return result;
        }
    }
}
