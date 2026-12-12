using System.Text.Json.Serialization;

namespace Simulacrum.Domain.Entities;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(TextValue), "text")]
[JsonDerivedType(typeof(FileValue), "file")]
public abstract record PropertyValue;

// There is an implicit constructor and a property being made
public sealed record TextValue(string Text) : PropertyValue;

public sealed record FileValue(Guid FileId) : PropertyValue;