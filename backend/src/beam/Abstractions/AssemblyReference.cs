using System.Reflection;

namespace Beam.Abstractions;

public class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
