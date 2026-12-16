using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditorInternal;
using UnityEngine;

public static class ProfilerSpikeExport
{
    private const string OutputPath = "Logs/profiler_spikes.txt";
    private const int WorstFrames = 5;
    private const int MaxDepth = 6;
    private const float MinMs = 0.5f;

    [MenuItem("Tools/Goblfin/Exporter pics du Profiler")]
    private static void Export()
    {
        int first = ProfilerDriver.firstFrameIndex;
        int last = ProfilerDriver.lastFrameIndex;
        if (first < 0 || last < first)
        {
            Debug.LogError("[Profiler] Aucune frame en mémoire. Enregistre d'abord avec le Profiler ouvert.");
            return;
        }

        var frames = new List<(int index, float ms)>();
        for (int i = first; i <= last; i++)
        {
            using var view = ProfilerDriver.GetHierarchyFrameDataView(i, 0,
                HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName,
                HierarchyFrameDataView.columnTotalTime, false);
            if (view.valid) frames.Add((i, view.frameTimeMs));
        }

        var sb = new StringBuilder();
        sb.AppendLine($"Frames analysées : {frames.Count}");
        if (frames.Count > 0)
        {
            var sorted = frames.Select(f => f.ms).OrderBy(x => x).ToList();
            sb.AppendLine($"Médiane : {sorted[sorted.Count / 2]:F1} ms | Max : {sorted[^1]:F1} ms");
        }

        foreach (var (index, ms) in frames.OrderByDescending(f => f.ms).Take(WorstFrames))
        {
            sb.AppendLine();
            sb.AppendLine($"===== Frame {index} : {ms:F1} ms =====");
            using var view = ProfilerDriver.GetHierarchyFrameDataView(index, 0,
                HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName,
                HierarchyFrameDataView.columnTotalTime, false);
            Dump(view, view.GetRootItemID(), 0, sb);
        }

        File.WriteAllText(OutputPath, sb.ToString());
        Debug.Log($"[Profiler] Export terminé : {Path.GetFullPath(OutputPath)}");
    }

    private static void Dump(HierarchyFrameDataView view, int id, int depth, StringBuilder sb)
    {
        var children = new List<int>();
        view.GetItemChildren(id, children);
        foreach (int child in children)
        {
            float total = view.GetItemColumnDataAsFloat(child, HierarchyFrameDataView.columnTotalTime);
            if (total < MinMs) continue;

            float self = view.GetItemColumnDataAsFloat(child, HierarchyFrameDataView.columnSelfTime);
            float calls = view.GetItemColumnDataAsFloat(child, HierarchyFrameDataView.columnCalls);
            sb.AppendLine($"{new string(' ', depth * 2)}{view.GetItemName(child)}  total={total:F2}ms self={self:F2}ms calls={calls:F0}");

            if (depth < MaxDepth) Dump(view, child, depth + 1, sb);
        }
    }
}
