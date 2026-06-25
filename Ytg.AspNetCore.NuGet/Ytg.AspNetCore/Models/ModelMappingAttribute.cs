namespace Ytg.AspNetCore.Models;

[AttributeUsage(AttributeTargets.Class)]
public sealed class ModelMappingAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Method)]
public sealed class AssignPropertiesAttribute : Attribute
{
}
