using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace OffsetLab.Tide.EditorTools
{
    public static partial class TideBuilder
    {
        private static string[] PlayableScenes()
        {
            string[] paths=new string[Route.Titles.Length+1];
            for (int i=0;i<paths.Length;i++)
            {
                string path=Route.PathFor(i==Route.Titles.Length?-1:i);
                if(!File.Exists(path)) throw new FileNotFoundException("Missing route scene",path);
                paths[i]=path;
            }
            return paths;
        }

        [MenuItem("Tools/Offset Lab/Build Windows player")]
        public static void BuildWindows()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
            string folder=Application.isBatchMode?Path.GetFullPath("WindowsCourse"):
                EditorUtility.SaveFolderPanel("Choose an empty build folder",Path.GetFullPath("."),"TideWindows");
            if(string.IsNullOrEmpty(folder))return;
            if (Directory.Exists(folder) && Directory.GetFileSystemEntries(folder).Length>0)
                throw new InvalidOperationException("Choose an empty folder for the new player.");
            Directory.CreateDirectory(folder);
            BuildReport report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes=PlayableScenes(),
                locationPathName=Path.Combine(folder,"TideLine.exe"),
                target=BuildTarget.StandaloneWindows64, options=BuildOptions.None
            });
            if (report.summary.result!=BuildResult.Succeeded) throw new InvalidOperationException("Build failed. Check the Console.");
            Debug.Log($"TIDE Windows build {report.summary.result}, {report.summary.totalErrors} errors, {report.summary.totalWarnings} warnings");
        }

        [MenuItem("Tools/Offset Lab/Generate missing scenes/All pairs")]
        public static void GenerateAll()
        {
            FirstPair();
            SecondPair();
            ThirdPair();
            FourthPair();
            FifthPair();
            SixthPair();
        }
    }
}
