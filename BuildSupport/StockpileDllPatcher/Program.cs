using Mono.Cecil;
using Mono.Cecil.Cil;

if (args.Length != 3)
{
    Console.Error.WriteLine("Usage: StockpileDllPatcher <input dll> <Assembly-CSharp.dll> <output dll>");
    return 2;
}

string inputPath = Path.GetFullPath(args[0]);
string gameAssemblyPath = Path.GetFullPath(args[1]);
string outputPath = Path.GetFullPath(args[2]);

using AssemblyDefinition gameAssembly = AssemblyDefinition.ReadAssembly(gameAssemblyPath);
MethodDefinition inBounds = gameAssembly.MainModule.Types
    .Single(type => type.FullName == "Verse.GenGrid")
    .Methods.Single(method => method.Name == "InBounds"
        && method.Parameters.Count == 2
        && method.Parameters[0].ParameterType.FullName == "Verse.IntVec3"
        && method.Parameters[1].ParameterType.FullName == "Verse.Map");

using AssemblyDefinition modAssembly = AssemblyDefinition.ReadAssembly(inputPath);
TypeDefinition patchType = modAssembly.MainModule.Types.Single(type =>
    type.FullName == "StockpileStackLimitPatch.HarmonyPatches.GenPlace_PlaceSpotQualityAt");
MethodDefinition prefix = patchType.Methods.Single(method => method.Name == "Prefix");

ILProcessor il = prefix.Body.GetILProcessor();
Instruction originalFirst = prefix.Body.Instructions[0];
MethodReference importedInBounds = modAssembly.MainModule.ImportReference(inBounds);

// if (!c.InBounds(map)) return true;
il.InsertBefore(originalFirst, il.Create(OpCodes.Ldarg_0));
il.InsertBefore(originalFirst, il.Create(OpCodes.Ldarg_1));
il.InsertBefore(originalFirst, il.Create(OpCodes.Call, importedInBounds));
il.InsertBefore(originalFirst, il.Create(OpCodes.Brtrue_S, originalFirst));
il.InsertBefore(originalFirst, il.Create(OpCodes.Ldc_I4_1));
il.InsertBefore(originalFirst, il.Create(OpCodes.Ret));

Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
modAssembly.Write(outputPath);
Console.WriteLine($"Patched {prefix.FullName} with an out-of-bounds guard.");
return 0;
