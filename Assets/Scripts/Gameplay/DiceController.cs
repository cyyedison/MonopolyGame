using System;
using System.Collections;
using UnityEngine;
using Monopoly.Events;

namespace Monopoly
{
    public class DiceController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private DiceAnimationController diceAnimation;

        public int Die1 { get; private set; }
        public int Die2 { get; private set; }
        public int Total => Die1 + Die2;
        public bool IsDoubles => Die1 == Die2;

        public bool IsRolling { get; private set; }

        public void Roll(Action<int, int> onComplete)
        {
            if (IsRolling) return;
            StartCoroutine(RollCoroutine(onComplete));
        }

        private IEnumerator RollCoroutine(Action<int, int> onComplete)
        {
            IsRolling = true;

            if (diceAnimation != null)
                yield return diceAnimation.PlayRollAnimation();
            else
                yield return new WaitForSeconds(MonopolyConstants.DICE_ROLL_DURATION);

            Die1 = UnityEngine.Random.Range(1, 7);
            Die2 = UnityEngine.Random.Range(1, 7);

            if (diceAnimation != null)
                diceAnimation.ShowResult(Die1, Die2);

            OnDiceRolled.Event?.Invoke(Die1, Die2, IsDoubles);

            if (IsDoubles)
                OnDoublesRolled.Event?.Invoke(Die1 + Die2);

            IsRolling = false;
            onComplete?.Invoke(Die1, Die2);
        }

        /// <summary>Roll with a forced result — used for utility rent and testing.</summary>
        public void RollForUtility(Action<int, int> onComplete)
        {
            StartCoroutine(UtilityRollCoroutine(onComplete));
        }

        private IEnumerator UtilityRollCoroutine(Action<int, int> onComplete)
        {
            if (diceAnimation != null)
                yield return diceAnimation.PlayRollAnimation();
            else
                yield return new WaitForSeconds(0.8f);

            Die1 = UnityEngine.Random.Range(1, 7);
            Die2 = UnityEngine.Random.Range(1, 7);

            if (diceAnimation != null)
                diceAnimation.ShowResult(Die1, Die2);

            onComplete?.Invoke(Die1, Die2);
        }
    }
}
