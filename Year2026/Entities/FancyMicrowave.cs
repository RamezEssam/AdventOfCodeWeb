namespace Year2026.Entities
{
    internal class FancyMicrowave
    {
        public readonly List<MicrowaveButton> Buttons;

        public FancyMicrowave(List<MicrowaveButton> buttons)
        {
            Buttons = buttons;
        }

        /// <summary>
        /// Sums the distinct screen values reachable in 1 to <paramref name="n"/> presses,
        /// where any button may be pressed at any position (repeats allowed).
        /// </summary>
        /// <param name="n">Maximum number of presses. Defaults to the number of buttons.</param>
        /// <param name="useCheckedPush">
        /// When true, presses use <see cref="MicrowaveButton.PushChecked"/>, so a press that
        /// would show more than <see cref="MicrowaveButton.MaxDisplayDigits"/> digits does nothing.
        /// </param>
        public long GetReachableScreenValues(int? n = null, bool useCheckedPush = true)
        {
            int maxPresses = n ?? Buttons.Count;
            var results = new HashSet<long>();

            // Screen states are keyed by their text, since buttons like Append and
            // Backspace act on the displayed digits, not just the numeric value.
            var start = new MicrowaveDisplayValue();
            var visited = new HashSet<string> { start.GetTextDisplayValue() };
            var frontier = new List<MicrowaveDisplayValue> { start };

            for (int depth = 1; depth <= maxPresses &&frontier.Count > 0; depth++)
            {
                var next = new List<MicrowaveDisplayValue>();
                foreach (var screen in frontier)
                {
                    foreach (var btn in Buttons)
                    {
                        var after = new MicrowaveDisplayValue();
                        after.SetDisplayValue(useCheckedPush ? btn.PushChecked(screen) : btn.Push(screen));
                        results.Add(after.GetDisplayValue());

                        // A state seen at an earlier depth has already been expanded
                        // with at least as many presses left, so skip it.
                        if (visited.Add(after.GetTextDisplayValue()))
                        {
                            next.Add(after);
                        }
                    }
                }
                frontier = next;
            }

            return results.Sum();
        }
    }
}
