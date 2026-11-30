using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using Verse;

namespace ResearchTotal
{
    public class ResearchTotalMod : Mod
    {
        public static ResearchTotalSettings settings;

        private static readonly Color LabelColor = new Color(0.72f, 0.72f, 0.72f);
        private static readonly Color ValueColor = new Color(0.92f, 0.92f, 0.88f);
        private static readonly Color AccentColor = new Color(1f, 0.85f, 0.45f);
        private static readonly Color LineColor = new Color(1f, 1f, 1f, 0.12f);
        private static readonly Color HeaderColor = new Color(0.55f, 0.55f, 0.55f);
        private static readonly Color ResetButtonColor = new Color(0.48f, 0.12f, 0.12f);
        private static readonly List<EraSlice> NoSlices = new List<EraSlice>();

        private string targetBuffer;
        private string roundBuffer;
        private string bufferAni;
        private string bufferNeo;
        private string bufferMed;
        private string bufferInd;
        private string bufferSpa;
        private string bufferUlt;
        private string anomalyTargetBuffer;
        private string anomalyRoundBuffer;
        private string bufferAnomalyBasic;
        private string bufferAnomalyAdvanced;
        private string gravTargetBuffer;
        private string gravRoundBuffer;
        private string bufferGravNeo;
        private string bufferGravMed;
        private string bufferGravInd;
        private string bufferGravSpa;
        private string bufferGravUlt;
        private Vector2 scrollPosition;
        private bool standardExpanded;
        private bool anomalyExpanded;
        private bool gravshipExpanded;
        private int lastSettingsFrame = -100;

        // Totals, tables and their text, rebuilt only when a setting, the tech level or the colony's spending changes.
        private readonly float[] inputs = new float[24];
        private readonly float[] cachedInputs = new float[24];
        private bool cacheBuilt;
        private float floorStandard = 1f;
        private float floorAnomaly = 1f;
        private float floorGravship = 1f;
        private List<EraSlice> eraSlices = NoSlices;
        private List<EraSlice> anomalySlices = NoSlices;
        private List<EraSlice> gravshipSlices = NoSlices;
        private EraSlice eraTotal;
        private EraSlice anomalyTotal;
        private EraSlice gravshipTotal;
        private string[] standardStats;
        private string[] anomalyStats;
        private string[] gravshipStats;
        private float noteWidth = -1f;
        private float anomalyNoteHeight;
        private float gravshipNoteHeight;

        public ResearchTotalMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<ResearchTotalSettings>();
            new Harmony("cruesoe.research.total").PatchAll(typeof(ResearchTotalMod).Assembly);
        }

        public override string SettingsCategory()
        {
            return "Research: Total";
        }

        public override void WriteSettings()
        {
            RefreshCache();
            ClampAll();
            base.WriteSettings();
            if (ResearchTotalEngine.HasColony())
            {
                ResearchTotalEngine.RecalculateRemaining();
            }
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            RefreshCache();
            ClampAll();
            if (Time.frameCount > lastSettingsFrame + 1)
            {
                standardExpanded = false;
                anomalyExpanded = false;
                gravshipExpanded = false;
                scrollPosition = Vector2.zero;
            }

            lastSettingsFrame = Time.frameCount;

            bool anomalyActive = ResearchTotalEngine.AnomalyActive();
            bool gravshipActive = ResearchTotalEngine.GravshipActive();
            float contentWidth = inRect.width - 16f;
            float contentHeight = MeasureContentHeight(contentWidth);
            Rect viewRect = new Rect(0f, 0f, contentWidth, Mathf.Max(contentHeight, inRect.height));
            Widgets.BeginScrollView(inRect, ref scrollPosition, viewRect);

            float y = 0f;
            float w = viewRect.width;
            bool standardWasExpanded = standardExpanded;
            y = DrawSectionHeader(y, w, standardExpanded ? Labels.StandardOpen : Labels.StandardClosed, Labels.StandardTip, Labels.StandardResetTip, ref standardExpanded, ResetStandardSection);
            if (standardWasExpanded)
            {
                y = DrawStandardSection(new Rect(0f, y, w, 1f));
            }

            if (anomalyActive)
            {
                y += 8f;
                bool anomalyWasExpanded = anomalyExpanded;
                y = DrawSectionHeader(y, w, anomalyExpanded ? Labels.AnomalyOpen : Labels.AnomalyClosed, Labels.AnomalyTip, Labels.AnomalyResetTip, ref anomalyExpanded, ResetAnomalySection);
                if (anomalyWasExpanded)
                {
                    y = DrawAnomalySection(new Rect(0f, y, w, 1f));
                }
            }

            if (gravshipActive)
            {
                y += 8f;
                bool gravshipWasExpanded = gravshipExpanded;
                y = DrawSectionHeader(y, w, gravshipExpanded ? Labels.GravshipOpen : Labels.GravshipClosed, Labels.GravshipTip, Labels.GravshipResetTip, ref gravshipExpanded, ResetGravshipSection);
                if (gravshipWasExpanded)
                {
                    y = DrawGravshipSection(new Rect(0f, y, w, 1f));
                }
            }

            Widgets.EndScrollView();
        }

        private void RefreshCache()
        {
            if (Labels.EnsureCurrent())
            {
                cacheBuilt = false;
                noteWidth = -1f;
            }

            FillInputs();
            if (cacheBuilt && SameInputs())
            {
                return;
            }

            Array.Copy(inputs, cachedInputs, inputs.Length);
            cacheBuilt = true;

            float vanilla = ResearchTotalEngine.VanillaApparentTotal();
            float vanillaAnomaly = ResearchTotalEngine.VanillaAnomalyTotal();
            float vanillaGravship = ResearchTotalEngine.VanillaGravshipTotal();
            floorStandard = Mathf.Max(1f, vanilla);
            floorAnomaly = Mathf.Max(1f, vanillaAnomaly);
            floorGravship = Mathf.Max(1f, vanillaGravship);

            eraSlices = ResearchTotalEngine.BuildEraSlices();
            anomalySlices = ResearchTotalEngine.AnomalyActive() ? ResearchTotalEngine.BuildAnomalySlices() : NoSlices;
            gravshipSlices = ResearchTotalEngine.GravshipActive() ? ResearchTotalEngine.BuildGravshipSlices() : NoSlices;
            eraTotal = TotalOf(eraSlices);
            anomalyTotal = TotalOf(anomalySlices);
            gravshipTotal = TotalOf(gravshipSlices);

            standardStats = Stats(Labels.VanillaTree, vanilla, ResearchTotalEngine.IncludedCount(),
                Mathf.Clamp(ResearchTotalEngine.CurrentTarget(), floorStandard, ResearchTotalEngine.MaxBudget), ResearchTotalEngine.CurrentSpent());
            anomalyStats = Stats(Labels.VanillaAnomaly, vanillaAnomaly, ResearchTotalEngine.AnomalyCount(),
                Mathf.Clamp(ResearchTotalEngine.CurrentAnomalyTarget(), floorAnomaly, ResearchTotalEngine.MaxBudget), ResearchTotalEngine.CurrentSpentAnomaly());
            gravshipStats = Stats(Labels.VanillaGravtech, vanillaGravship, ResearchTotalEngine.GravshipCount(),
                Mathf.Clamp(ResearchTotalEngine.CurrentGravshipTarget(), floorGravship, ResearchTotalEngine.MaxBudget), ResearchTotalEngine.CurrentSpentGravship());
        }

        private void FillInputs()
        {
            ResearchTotalSettings s = settings;
            inputs[0] = s.targetPoints;
            inputs[1] = s.roundTo;
            inputs[2] = s.eraAnimal;
            inputs[3] = s.eraNeolithic;
            inputs[4] = s.eraMedieval;
            inputs[5] = s.eraIndustrial;
            inputs[6] = s.eraSpacer;
            inputs[7] = s.eraUltra;
            inputs[8] = s.targetAnomalyPoints;
            inputs[9] = s.roundAnomalyTo;
            inputs[10] = s.anomalyBasic;
            inputs[11] = s.anomalyAdvanced;
            inputs[12] = s.targetGravshipPoints;
            inputs[13] = s.roundGravshipTo;
            inputs[14] = s.gravNeolithic;
            inputs[15] = s.gravMedieval;
            inputs[16] = s.gravIndustrial;
            inputs[17] = s.gravSpacer;
            inputs[18] = s.gravUltra;
            inputs[19] = (float)ResearchTotalEngine.PlayerTechLevel();
            inputs[20] = ResearchTotalEngine.HasColony() ? 1f : 0f;
            inputs[21] = ResearchTotalEngine.CurrentSpent();
            inputs[22] = ResearchTotalEngine.CurrentSpentAnomaly();
            inputs[23] = ResearchTotalEngine.CurrentSpentGravship();
        }

        private bool SameInputs()
        {
            for (int i = 0; i < inputs.Length; i++)
            {
                if (inputs[i] != cachedInputs[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static EraSlice TotalOf(List<EraSlice> slices)
        {
            EraSlice total = new EraSlice(Labels.Total);
            for (int i = 0; i < slices.Count; i++)
            {
                total.count += slices[i].count;
                total.vanilla += slices[i].vanilla;
                total.scaled += slices[i].scaled;
            }

            total.Format();
            return total;
        }

        private static string[] Stats(string vanillaLabel, float vanilla, int count, float target, float spent)
        {
            float ratio = vanilla > 0f ? target / vanilla : 0f;
            return new string[]
            {
                vanillaLabel,
                "ResearchTotal_VanillaValue".Translate(EraSlice.Points(vanilla), count),
                "ResearchTotal_ScaledValue".Translate(EraSlice.Points(target), ratio.ToString("0.00")),
                EraSlice.Points(spent) + " / " + EraSlice.Points(target)
            };
        }

        private float DrawSectionHeader(float y, float w, string label, string headerTip, string resetTip, ref bool expanded, Action onReset)
        {
            Text.Font = GameFont.Medium;
            float height = Text.LineHeight + 8f;
            Rect row = new Rect(0f, y, w, height);
            Rect resetRect = new Rect(row.xMax - 110f, row.y + (row.height - 30f) / 2f, 110f, 30f);
            Rect toggleRect = new Rect(row.x, row.y, resetRect.x - row.x - 8f, row.height);

            Widgets.DrawHighlightIfMouseover(toggleRect);
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(toggleRect, label);
            Text.Anchor = TextAnchor.UpperLeft;
            TooltipHandler.TipRegion(toggleRect, headerTip);
            if (Widgets.ButtonInvisible(toggleRect))
            {
                expanded = !expanded;
            }

            Text.Font = GameFont.Small;
            TooltipHandler.TipRegion(resetRect, resetTip);
            if (DrawColoredButton(resetRect, Labels.Reset, ResetButtonColor, Color.white))
            {
                onReset?.Invoke();
            }

            y += height + 6f;
            Widgets.DrawLineHorizontal(0f, y, w, LineColor);
            y += 10f;
            return y;
        }

        private static bool DrawColoredButton(Rect rect, string label, Color background, Color textColor)
        {
            if (Event.current.type == EventType.Repaint)
            {
                Color fill = Mouse.IsOver(rect)
                    ? Color.Lerp(background, Color.white, 0.12f)
                    : background;
                Widgets.DrawBoxSolid(rect, new Color(fill.r, fill.g, fill.b, 0.90f));
                TextAnchor previousAnchor = Text.Anchor;
                Color previous = GUI.color;
                Text.Anchor = TextAnchor.MiddleCenter;
                GUI.color = textColor;
                Widgets.Label(rect, label);
                GUI.color = previous;
                Text.Anchor = previousAnchor;
            }

            if (Event.current.type != EventType.MouseDown || Event.current.button != 0 || !Mouse.IsOver(rect))
            {
                return false;
            }

            Event.current.Use();
            return true;
        }

        private void ResetStandardSection()
        {
            settings.ResetStandard();
            targetBuffer = null;
            roundBuffer = null;
            bufferAni = null;
            bufferNeo = null;
            bufferMed = null;
            bufferInd = null;
            bufferSpa = null;
            bufferUlt = null;
            AfterSectionReset();
        }

        private void ResetAnomalySection()
        {
            settings.ResetAnomaly();
            anomalyTargetBuffer = null;
            anomalyRoundBuffer = null;
            bufferAnomalyBasic = null;
            bufferAnomalyAdvanced = null;
            AfterSectionReset();
        }

        private void ResetGravshipSection()
        {
            settings.ResetGravship();
            gravTargetBuffer = null;
            gravRoundBuffer = null;
            bufferGravNeo = null;
            bufferGravMed = null;
            bufferGravInd = null;
            bufferGravSpa = null;
            bufferGravUlt = null;
            AfterSectionReset();
        }

        private void AfterSectionReset()
        {
            RefreshCache();
            ClampAll();
            RecalculateIfInGame();
        }

        private static void RecalculateIfInGame()
        {
            if (ResearchTotalEngine.HasColony())
            {
                ResearchTotalEngine.RecalculateRemaining();
            }
        }

        private float DrawStandardSection(Rect start)
        {
            float y = start.y;
            float w = start.width;

            DrawRoundRow(new Rect(start.x, y, w, 28f), Labels.RoundTo, ref settings.roundTo, ref roundBuffer);
            y += 36f;

            Widgets.DrawLineHorizontal(start.x, y, w, LineColor);
            y += 12f;

            y = DrawCaption(start.x, y, w, Labels.PointTarget);
            DrawTargetField(new Rect(start.x, y, w, 30f), ref settings.targetPoints, ref targetBuffer, floorStandard, ResearchTotalEngine.MaxBudget);
            y += 38f;

            DrawPresets(new Rect(start.x, y, w, 28f));
            y += 40f;

            y = DrawCaption(start.x, y, w, Labels.EraWeights);
            DrawEraWeights(new Rect(start.x, y, w, 28f));
            y += 40f;

            y = DrawTableAndStats(start.x, y, w, eraSlices, eraTotal, Labels.Era, standardStats);
            return y;
        }

        private float DrawAnomalySection(Rect start)
        {
            float y = start.y;
            float w = start.width;
            y = DrawNote(start.x, y, w, Labels.AnomalyNote, anomalyNoteHeight);

            DrawRoundRow(new Rect(start.x, y, w, 28f), Labels.RoundKnowledgeTo, ref settings.roundAnomalyTo, ref anomalyRoundBuffer);
            y += 36f;

            y = DrawCaption(start.x, y, w, Labels.KnowledgeTarget);
            DrawTargetField(new Rect(start.x, y, w, 30f), ref settings.targetAnomalyPoints, ref anomalyTargetBuffer, floorAnomaly, ResearchTotalEngine.MaxBudget);
            y += 38f;

            DrawAnomalyPresets(new Rect(start.x, y, w, 28f));
            y += 40f;

            y = DrawCaption(start.x, y, w, Labels.CategoryWeights);
            DrawAnomalyWeights(new Rect(start.x, y, w, 28f));
            y += 40f;

            y = DrawTableAndStats(start.x, y, w, anomalySlices, anomalyTotal, Labels.Category, anomalyStats);
            return y;
        }

        private float DrawGravshipSection(Rect start)
        {
            float y = start.y;
            float w = start.width;
            y = DrawNote(start.x, y, w, Labels.GravshipNote, gravshipNoteHeight);

            DrawRoundRow(new Rect(start.x, y, w, 28f), Labels.RoundTo, ref settings.roundGravshipTo, ref gravRoundBuffer);
            y += 36f;

            Widgets.DrawLineHorizontal(start.x, y, w, LineColor);
            y += 12f;

            y = DrawCaption(start.x, y, w, Labels.PointTarget);
            DrawTargetField(new Rect(start.x, y, w, 30f), ref settings.targetGravshipPoints, ref gravTargetBuffer, floorGravship, ResearchTotalEngine.MaxBudget);
            y += 38f;

            DrawGravshipPresets(new Rect(start.x, y, w, 28f));
            y += 40f;

            y = DrawCaption(start.x, y, w, Labels.EraWeights);
            DrawGravshipWeights(new Rect(start.x, y, w, 28f));
            y += 40f;

            y = DrawTableAndStats(start.x, y, w, gravshipSlices, gravshipTotal, Labels.Era, gravshipStats);
            return y;
        }

        private static float DrawCaption(float x, float y, float w, string text)
        {
            GUI.color = LabelColor;
            Widgets.Label(new Rect(x, y, w, 22f), text);
            GUI.color = Color.white;
            return y + 24f;
        }

        private static float DrawTableAndStats(float x, float y, float w, List<EraSlice> slices, EraSlice total, string groupLabel, string[] stats)
        {
            float tableH = TableBlockHeight(slices.Count);
            Rect table = new Rect(x, y, w, tableH);
            Widgets.DrawMenuSection(table);
            DrawEraTable(table.ContractedBy(12f, 6f), slices, total, groupLabel);
            y += tableH + 8f;

            float summaryH = SummaryHeight();
            Rect summary = new Rect(x, y, w, summaryH);
            Widgets.DrawMenuSection(summary);
            DrawStats(summary.ContractedBy(12f, 6f), stats);
            return y + summaryH;
        }

        private static float SummaryHeight()
        {
            return ResearchTotalEngine.HasColony() ? 72f : 52f;
        }

        private static float DrawNote(float x, float y, float w, string text, float height)
        {
            GUI.color = LabelColor;
            Widgets.Label(new Rect(x, y, w, height), text);
            GUI.color = Color.white;
            return y + height + 8f;
        }

        private void MeasureNotes(float width)
        {
            if (width == noteWidth)
            {
                return;
            }

            noteWidth = width;
            Text.Font = GameFont.Small;
            Text.WordWrap = true;
            anomalyNoteHeight = Mathf.Ceil(Text.CalcHeight(Labels.AnomalyNote, width));
            gravshipNoteHeight = Mathf.Ceil(Text.CalcHeight(Labels.GravshipNote, width));
        }

        private static void DrawRoundRow(Rect roundRow, string label, ref float value, ref string buffer)
        {
            Text.Anchor = TextAnchor.MiddleLeft;
            GUI.color = LabelColor;
            Widgets.Label(roundRow.LeftPart(0.32f), label);
            GUI.color = Color.white;
            Text.Anchor = TextAnchor.UpperLeft;
            Rect roundField = new Rect(roundRow.x + roundRow.width * 0.32f, roundRow.y, 120f, roundRow.height);
            Widgets.TextFieldNumeric(roundField.ContractedBy(0f, 1f), ref value, ref buffer, 1f, 10000f);
        }

        private void DrawTargetField(Rect rect, ref float value, ref string buffer, float floor, float max)
        {
            if (string.IsNullOrEmpty(buffer) || buffer.IndexOf('E') >= 0 || buffer.IndexOf('e') >= 0)
            {
                buffer = FormatTarget(value);
            }

            string text = Widgets.TextField(rect, buffer);
            if (text == buffer)
            {
                return;
            }

            StringBuilder digits = new StringBuilder(text.Length);
            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsDigit(text[i]))
                {
                    digits.Append(text[i]);
                }
            }

            buffer = digits.ToString();
            if (buffer.Length == 0)
            {
                return;
            }

            if (float.TryParse(buffer, NumberStyles.Integer, CultureInfo.InvariantCulture, out float parsed))
            {
                value = Mathf.Clamp(parsed, floor, max);
            }
        }

        private void DrawPresets(Rect rect)
        {
            if (PresetButton(rect, 0, Labels.Vanilla))
            {
                settings.targetPoints = floorStandard;
                targetBuffer = FormatTarget(settings.targetPoints);
                RecalculateIfInGame();
            }

            DrawPreset(rect, 1, "1M", 1000000f);
            DrawPreset(rect, 2, "2.5M", 2500000f);
            DrawPreset(rect, 3, "5M", 5000000f);
            DrawPreset(rect, 4, "10M", 10000000f);
        }

        private void DrawPreset(Rect rect, int index, string label, float amount)
        {
            if (!PresetButton(rect, index, label))
            {
                return;
            }

            settings.targetPoints = Mathf.Clamp(amount, floorStandard, ResearchTotalEngine.MaxBudget);
            targetBuffer = FormatTarget(settings.targetPoints);
            RecalculateIfInGame();
        }

        private void DrawAnomalyPresets(Rect rect)
        {
            if (PresetButton(rect, 0, Labels.Vanilla))
            {
                settings.targetAnomalyPoints = floorAnomaly;
                anomalyTargetBuffer = FormatTarget(settings.targetAnomalyPoints);
                RecalculateIfInGame();
            }

            DrawAnomalyPreset(rect, 1, "2.5k", 2500f);
            DrawAnomalyPreset(rect, 2, "5k", 5000f);
            DrawAnomalyPreset(rect, 3, "10k", 10000f);
            DrawAnomalyPreset(rect, 4, "25k", 25000f);
        }

        private void DrawAnomalyPreset(Rect rect, int index, string label, float amount)
        {
            if (!PresetButton(rect, index, label))
            {
                return;
            }

            settings.targetAnomalyPoints = Mathf.Clamp(amount, floorAnomaly, ResearchTotalEngine.MaxBudget);
            anomalyTargetBuffer = FormatTarget(settings.targetAnomalyPoints);
            RecalculateIfInGame();
        }

        private void DrawGravshipPresets(Rect rect)
        {
            if (PresetButton(rect, 0, Labels.Vanilla))
            {
                settings.targetGravshipPoints = floorGravship;
                gravTargetBuffer = FormatTarget(settings.targetGravshipPoints);
                RecalculateIfInGame();
            }

            DrawGravshipPreset(rect, 1, "5k", 5000f);
            DrawGravshipPreset(rect, 2, "10k", 10000f);
            DrawGravshipPreset(rect, 3, "15k", 15000f);
            DrawGravshipPreset(rect, 4, "20k", 20000f);
        }

        private void DrawGravshipPreset(Rect rect, int index, string label, float amount)
        {
            if (!PresetButton(rect, index, label))
            {
                return;
            }

            settings.targetGravshipPoints = Mathf.Clamp(amount, floorGravship, ResearchTotalEngine.MaxBudget);
            gravTargetBuffer = FormatTarget(settings.targetGravshipPoints);
            RecalculateIfInGame();
        }

        // One of five equal buttons across the row.
        private static bool PresetButton(Rect row, int index, string label)
        {
            float gap = 6f;
            float bw = (row.width - gap * 4f) / 5f;
            return Widgets.ButtonText(new Rect(row.x + (bw + gap) * index, row.y, bw, row.height), label);
        }

        private void DrawAnomalyWeights(Rect rect)
        {
            float gap = 6f;
            float w = (rect.width - gap) / 2f;
            DrawEraField(new Rect(rect.x, rect.y, w, rect.height), Labels.Basic, ref settings.anomalyBasic, ref bufferAnomalyBasic);
            DrawEraField(new Rect(rect.x + w + gap, rect.y, w, rect.height), Labels.Advanced, ref settings.anomalyAdvanced, ref bufferAnomalyAdvanced);
        }

        private void DrawGravshipWeights(Rect rect)
        {
            float gap = 6f;
            float w = (rect.width - gap * 4f) / 5f;
            DrawEraField(new Rect(rect.x, rect.y, w, rect.height), Labels.Neolithic, ref settings.gravNeolithic, ref bufferGravNeo);
            DrawEraField(new Rect(rect.x + (w + gap), rect.y, w, rect.height), Labels.Medieval, ref settings.gravMedieval, ref bufferGravMed);
            DrawEraField(new Rect(rect.x + (w + gap) * 2f, rect.y, w, rect.height), Labels.Industrial, ref settings.gravIndustrial, ref bufferGravInd);
            DrawEraField(new Rect(rect.x + (w + gap) * 3f, rect.y, w, rect.height), Labels.Spacer, ref settings.gravSpacer, ref bufferGravSpa);
            DrawEraField(new Rect(rect.x + (w + gap) * 4f, rect.y, w, rect.height), Labels.Ultra, ref settings.gravUltra, ref bufferGravUlt);
        }

        private void DrawEraWeights(Rect rect)
        {
            bool tribals = ResearchTotalEngine.TribalsActive();
            int count = tribals ? 6 : 5;
            float gap = 6f;
            float w = (rect.width - gap * (count - 1)) / count;
            float x = rect.x;
            if (tribals)
            {
                DrawEraField(new Rect(x, rect.y, w, rect.height), Labels.Animal, ref settings.eraAnimal, ref bufferAni);
                x += w + gap;
            }

            DrawEraField(new Rect(x, rect.y, w, rect.height), Labels.Neolithic, ref settings.eraNeolithic, ref bufferNeo);
            x += w + gap;
            DrawEraField(new Rect(x, rect.y, w, rect.height), Labels.Medieval, ref settings.eraMedieval, ref bufferMed);
            x += w + gap;
            DrawEraField(new Rect(x, rect.y, w, rect.height), Labels.Industrial, ref settings.eraIndustrial, ref bufferInd);
            x += w + gap;
            DrawEraField(new Rect(x, rect.y, w, rect.height), Labels.Spacer, ref settings.eraSpacer, ref bufferSpa);
            x += w + gap;
            DrawEraField(new Rect(x, rect.y, w, rect.height), Labels.Ultra, ref settings.eraUltra, ref bufferUlt);
        }

        private static void DrawEraField(Rect rect, string label, ref float value, ref string buffer)
        {
            Text.Anchor = TextAnchor.MiddleLeft;
            GUI.color = LabelColor;
            Widgets.Label(rect.LeftPart(0.42f), label);
            GUI.color = Color.white;
            Text.Anchor = TextAnchor.UpperLeft;
            Widgets.TextFieldNumeric(rect.RightPart(0.58f).ContractedBy(0f, 2f), ref value, ref buffer, 0.25f, 10f);
        }

        // stats: vanilla label, vanilla value, scaled value, completed value.
        private static void DrawStats(Rect rect, string[] stats)
        {
            bool inColony = ResearchTotalEngine.HasColony();
            float row = rect.height / (inColony ? 3f : 2f);
            DrawStatRow(new Rect(rect.x, rect.y, rect.width, row), stats[0], stats[1], false);
            DrawStatRow(new Rect(rect.x, rect.y + row, rect.width, row), Labels.ScaledTotal, stats[2], true);
            if (inColony)
            {
                DrawStatRow(new Rect(rect.x, rect.y + row * 2f, rect.width, row), Labels.Completed, stats[3], false);
            }
        }

        private static void DrawEraTable(Rect rect, List<EraSlice> slices, EraSlice total, string groupLabel)
        {
            float headerH = 22f;
            DrawEraHeader(new Rect(rect.x, rect.y, rect.width, headerH), groupLabel);
            if (slices.Count == 0)
            {
                return;
            }

            float rowH = Mathf.Min(24f, (rect.height - headerH) / (slices.Count + 1));
            for (int i = 0; i < slices.Count; i++)
            {
                DrawEraRow(new Rect(rect.x, rect.y + headerH + rowH * i, rect.width, rowH), slices[i], i % 2 == 0);
            }

            DrawEraTotal(new Rect(rect.x, rect.y + headerH + rowH * slices.Count, rect.width, rowH), total);
        }

        private static void DrawEraHeader(Rect rect, string groupLabel)
        {
            GUI.color = HeaderColor;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(Col(rect, 0f, 0.28f), groupLabel);
            Text.Anchor = TextAnchor.MiddleRight;
            Widgets.Label(Col(rect, 0.28f, 0.14f), Labels.Techs);
            Widgets.Label(Col(rect, 0.42f, 0.29f), Labels.Vanilla);
            Widgets.Label(Col(rect, 0.71f, 0.29f), Labels.Scaled);
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;
        }

        private static void DrawEraRow(Rect rect, EraSlice slice, bool stripe)
        {
            if (stripe)
            {
                Widgets.DrawHighlight(rect);
            }

            Text.Anchor = TextAnchor.MiddleLeft;
            GUI.color = LabelColor;
            Widgets.Label(Col(rect, 0f, 0.28f), slice.label);
            GUI.color = ValueColor;
            Text.Anchor = TextAnchor.MiddleRight;
            Widgets.Label(Col(rect, 0.28f, 0.14f), slice.countText);
            Widgets.Label(Col(rect, 0.42f, 0.29f), slice.vanillaText);
            GUI.color = AccentColor;
            Widgets.Label(Col(rect, 0.71f, 0.29f), slice.scaledText);
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;
        }

        private static void DrawEraTotal(Rect rect, EraSlice slice)
        {
            Widgets.DrawTitleBG(rect);
            Text.Anchor = TextAnchor.MiddleLeft;
            GUI.color = AccentColor;
            Widgets.Label(Col(rect, 0f, 0.28f), slice.label);
            Text.Anchor = TextAnchor.MiddleRight;
            Widgets.Label(Col(rect, 0.28f, 0.14f), slice.countText);
            Widgets.Label(Col(rect, 0.42f, 0.29f), slice.vanillaText);
            Widgets.Label(Col(rect, 0.71f, 0.29f), slice.scaledText);
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;
        }

        private static Rect Col(Rect rect, float start, float width)
        {
            return new Rect(rect.x + rect.width * start, rect.y, rect.width * width, rect.height);
        }

        private static void DrawStatRow(Rect rect, string label, string value, bool accent)
        {
            Text.Anchor = TextAnchor.MiddleLeft;
            GUI.color = LabelColor;
            Widgets.Label(rect.LeftPart(0.32f), label);
            GUI.color = accent ? AccentColor : ValueColor;
            Text.Anchor = TextAnchor.MiddleRight;
            Widgets.Label(rect.RightPart(0.68f), value);
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;
        }

        private void ClampAll()
        {
            settings.targetPoints = Mathf.Clamp(settings.targetPoints, floorStandard, ResearchTotalEngine.MaxBudget);
            settings.roundTo = Mathf.Clamp(Mathf.Round(settings.roundTo), 1f, 10000f);
            settings.eraAnimal = ResearchTotalSettings.ClampEra(settings.eraAnimal, 1.00f);
            settings.eraNeolithic = ResearchTotalSettings.ClampEra(settings.eraNeolithic, 1.00f);
            settings.eraMedieval = ResearchTotalSettings.ClampEra(settings.eraMedieval, 1.15f);
            settings.eraIndustrial = ResearchTotalSettings.ClampEra(settings.eraIndustrial, 1.50f);
            settings.eraSpacer = ResearchTotalSettings.ClampEra(settings.eraSpacer, 2.00f);
            settings.eraUltra = ResearchTotalSettings.ClampEra(settings.eraUltra, 2.50f);
            settings.targetAnomalyPoints = Mathf.Clamp(settings.targetAnomalyPoints, floorAnomaly, ResearchTotalEngine.MaxBudget);
            settings.roundAnomalyTo = Mathf.Clamp(Mathf.Round(settings.roundAnomalyTo), 1f, 10000f);
            settings.anomalyBasic = ResearchTotalSettings.ClampEra(settings.anomalyBasic, 1.00f);
            settings.anomalyAdvanced = ResearchTotalSettings.ClampEra(settings.anomalyAdvanced, 1.50f);
            settings.targetGravshipPoints = Mathf.Clamp(settings.targetGravshipPoints, floorGravship, ResearchTotalEngine.MaxBudget);
            settings.roundGravshipTo = Mathf.Clamp(Mathf.Round(settings.roundGravshipTo), 1f, 10000f);
            settings.gravNeolithic = ResearchTotalSettings.ClampEra(settings.gravNeolithic, 1.00f);
            settings.gravMedieval = ResearchTotalSettings.ClampEra(settings.gravMedieval, 1.15f);
            settings.gravIndustrial = ResearchTotalSettings.ClampEra(settings.gravIndustrial, 1.50f);
            settings.gravSpacer = ResearchTotalSettings.ClampEra(settings.gravSpacer, 2.00f);
            settings.gravUltra = ResearchTotalSettings.ClampEra(settings.gravUltra, 2.50f);
        }

        private static float TableBlockHeight(int rows)
        {
            int n = Mathf.Max(1, rows);
            return 12f + 22f + (n + 1) * 24f + 12f;
        }

        private static float HeaderBlockHeight()
        {
            Text.Font = GameFont.Medium;
            float h = Text.LineHeight + 8f + 16f;
            Text.Font = GameFont.Small;
            return h;
        }

        private float MeasureContentHeight(float width)
        {
            MeasureNotes(width);
            float h = HeaderBlockHeight();
            if (standardExpanded)
            {
                h += 36f + 12f + 24f + 38f + 40f + 24f + 40f;
                h += TableBlockHeight(eraSlices.Count) + 8f;
                h += SummaryHeight();
            }

            if (ResearchTotalEngine.AnomalyActive())
            {
                h += 8f + HeaderBlockHeight();
                if (anomalyExpanded)
                {
                    h += anomalyNoteHeight + 8f;
                    h += 36f + 24f + 38f + 40f + 24f + 40f;
                    h += TableBlockHeight(anomalySlices.Count) + 8f;
                    h += SummaryHeight();
                }
            }

            if (ResearchTotalEngine.GravshipActive())
            {
                h += 8f + HeaderBlockHeight();
                if (gravshipExpanded)
                {
                    h += gravshipNoteHeight + 8f;
                    h += 36f + 12f + 24f + 38f + 40f + 24f + 40f;
                    h += TableBlockHeight(gravshipSlices.Count) + 8f;
                    h += SummaryHeight();
                }
            }

            h += 16f;
            return h;
        }

        private static string FormatTarget(float value)
        {
            return Mathf.RoundToInt(Mathf.Clamp(value, 0f, ResearchTotalEngine.MaxBudget)).ToString(CultureInfo.InvariantCulture);
        }
    }
}
