using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Repairs a Cloud Build workspace collision where ProjectSettings/Packages
/// is unexpectedly materialized as a regular file. Unity Services Core 1.14.0
/// expects this path to be a directory while loading its environment settings.
/// </summary>
[InitializeOnLoad]
internal sealed class UbaPackagesPathFix : IPreprocessBuildWithReport
{
    public int callbackOrder => -10000;

    static UbaPackagesPathFix()
    {
        RepairPackagesPath();
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        RepairPackagesPath();
    }

    private static void RepairPackagesPath()
    {
        string projectSettings = Path.Combine(Directory.GetCurrentDirectory(), "ProjectSettings");
        string packagesPath = Path.Combine(projectSettings, "Packages");

        if (File.Exists(packagesPath))
        {
            string backupPath = packagesPath + ".uba-file-backup";
            if (File.Exists(backupPath))
                File.Delete(backupPath);

            File.Move(packagesPath, backupPath);
            Debug.LogWarning(
                "[UBA fix] ProjectSettings/Packages was a regular file; " +
                "preserved it as Packages.uba-file-backup and recreated the expected directory.");
        }

        if (!Directory.Exists(packagesPath))
            Directory.CreateDirectory(packagesPath);
    }
}
