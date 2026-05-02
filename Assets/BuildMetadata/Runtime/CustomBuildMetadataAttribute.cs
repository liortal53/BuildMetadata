using System;

namespace BuildMetadata
{
    /// <summary>
    /// Mark a class with this attribute to extend <see cref="BuildMetadataData"/> with additional
    /// properties. The source generator will fold each public property into a generated
    /// <c>partial BuildMetadataData</c>, and <c>BuildMetadataProcessor</c> will populate the values
    /// at build time by instantiating the class and reading its properties.
    ///
    /// Classes must live in the same assembly as <see cref="BuildMetadataData"/> so the generator
    /// can emit the partial extension into the correct assembly.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public sealed class CustomBuildMetadataAttribute : Attribute { }
}
