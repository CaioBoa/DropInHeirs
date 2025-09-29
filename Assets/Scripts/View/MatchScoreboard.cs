using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Autobattler2D.Core;

namespace Autobattler2D.View
{
    public class MatchScoreboard : MonoBehaviour
    {
        [Header("Left Team")]
        [SerializeField] private TextMeshProUGUI leftNameText;
        [SerializeField] private Slider leftHealthBar;

        [Header("Right Team")]
        [SerializeField] private TextMeshProUGUI rightNameText;
        [SerializeField] private Slider rightHealthBar;

        private string _leftName = "Left";
        private string _rightName = "Right";

        public void SetNames(string leftName, string rightName)
        {
            _leftName = string.IsNullOrEmpty(leftName) ? "Left" : leftName;
            _rightName = string.IsNullOrEmpty(rightName) ? "Right" : rightName;

            if (leftNameText != null)
                leftNameText.text = _leftName;
            if (rightNameText != null)
                rightNameText.text = _rightName;
        }

        public void Refresh(BoardState state)
        {
            if (state == null)
            {
                ApplyTotals(0f, 1f, 0f, 1f);
                return;
            }

            var (leftCurrent, leftMax) = SumHealth(state.LeftBoard);
            var (rightCurrent, rightMax) = SumHealth(state.RightBoard);
            ApplyTotals(leftCurrent, leftMax, rightCurrent, rightMax);
        }

        public void Refresh(BoardState state, string leftName, string rightName)
        {
            SetNames(leftName, rightName);
            Refresh(state);
        }

        private void ApplyTotals(float leftCurrent, float leftMax, float rightCurrent, float rightMax)
        {
            leftMax = Mathf.Max(1f, leftMax);
            rightMax = Mathf.Max(1f, rightMax);

            if (leftHealthBar != null)
            {
                leftHealthBar.minValue = 0f;
                leftHealthBar.maxValue = leftMax;
                leftHealthBar.value = Mathf.Clamp(leftCurrent, 0f, leftMax);
            }

            if (rightHealthBar != null)
            {
                rightHealthBar.minValue = 0f;
                rightHealthBar.maxValue = rightMax;
                rightHealthBar.value = Mathf.Clamp(rightCurrent, 0f, rightMax);
            }
        }

        private static (float current, float max) SumHealth(UnitState[] board)
        {
            if (board == null)
                return (0f, 0f);

            float current = 0f;
            float max = 0f;
            for (int i = 0; i < board.Length; i++)
            {
                var unit = board[i];
                if (unit == null)
                    continue;

                current += Mathf.Max(0f, unit.Stats.GetCurrent(StatType.HP));
                max += Mathf.Max(0f, unit.Stats.GetMax(StatType.HP));
            }

            return (current, max);
        }
    }
}
