using System;
using System.Linq;
using UnityEngine;
using Verse;
using RimWorld;

namespace _1001_MorePreciousMineralsContinued
{
    public class Settings : ModSettings
    {
        public const int MinimumPercentIncrease = 0;
        public const int MaximumPercentIncrease = 500;
        private const string PercentIncreaseSettingKey = "MorePreciousMineralsContinued.percentIncrease";

        public int percentIncrease = 50;

        // Scale the center value by the configured percentage while preserving
        // the original 3,000-value spread.
        public float valueRangeMin => 5000f * (1f + percentIncrease / 100f) - 1500f;
        public float valueRangeMax => 5000f * (1f + percentIncrease / 100f) + 1500f;

        public override void ExposeData()
        {
            base.ExposeData();

            Scribe_Values.Look(ref percentIncrease, PercentIncreaseSettingKey, 50);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                // The value loaded by Scribe is authoritative. Do not replace it
                // with a UI input buffer when a save is loaded.
                percentIncrease = Math.Max(
                    MinimumPercentIncrease,
                    Math.Min(MaximumPercentIncrease, percentIncrease));

                ApplyToGenStep();
            }
        }

        public void ApplyToGenStep()
        {
            GenStepDef preciousLumpDef = DefDatabase<GenStepDef>.AllDefs
                .FirstOrDefault(def => def.defName == "PreciousLump");

            if (preciousLumpDef?.genStep is GenStep_PreciousLump preciousLump)
            {
                preciousLump.totalValueRange = new FloatRange(valueRangeMin, valueRangeMax);
            }
        }
    }

    public class MPMCSettingsController : Mod
    {
        private string percentIncreaseBuffer;

        public Settings settings;

        public MPMCSettingsController(ModContentPack content) : base(content)
        {
            settings = GetSettings<Settings>();
            percentIncreaseBuffer = settings.percentIncrease.ToString();
            settings.ApplyToGenStep();
        }

        public override string SettingsCategory()
        {
            return "MorePreciousMineralsContinued.ModName".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Rect labelRect = new Rect(inRect.xMin, inRect.yMin, 100f, 32f);
            Widgets.Label(
                labelRect,
                "MorePreciousMineralsContinued.percentIncrease".Translate());
            TooltipHandler.TipRegion(
                labelRect,
                "MorePreciousMineralsContinued.percentIncreaseTooltip".Translate());

            if (percentIncreaseBuffer == null)
            {
                percentIncreaseBuffer = settings.percentIncrease.ToString();
            }

            // Keep the slider immediately to the left of the numeric text field.
            // Both controls modify the same persisted setting.
            const float textFieldWidth = 72f;
            const float controlGap = 8f;
            float textFieldX = inRect.xMax - textFieldWidth;
            float sliderX = inRect.xMin + 110f;
            float sliderWidth = Mathf.Max(60f, textFieldX - sliderX - controlGap);

            float sliderValue = Widgets.HorizontalSlider(
                new Rect(sliderX, inRect.yMin + 16f, sliderWidth, 16f),
                settings.percentIncrease,
                Settings.MinimumPercentIncrease,
                Settings.MaximumPercentIncrease,
                false,
                null,
                "0%",
                "500%",
                1f);

            int sliderPercent = Mathf.RoundToInt(sliderValue);
            if (sliderPercent != settings.percentIncrease)
            {
                settings.percentIncrease = sliderPercent;
                percentIncreaseBuffer = sliderPercent.ToString();
            }

            // Keep the text buffer intact while the user is typing. Incomplete
            // or out-of-range text must not overwrite the last valid setting.
            percentIncreaseBuffer = Widgets.TextField(
                new Rect(textFieldX, inRect.yMin, textFieldWidth, 32f),
                percentIncreaseBuffer);

            if (int.TryParse(percentIncreaseBuffer.Trim(), out int parsedValue)
                && parsedValue >= Settings.MinimumPercentIncrease
                && parsedValue <= Settings.MaximumPercentIncrease)
            {
                settings.percentIncrease = parsedValue;
            }

            settings.ApplyToGenStep();
        }
    }
}
