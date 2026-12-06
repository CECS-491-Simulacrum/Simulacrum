namespace Simulacrum.Domain.Entities;

public abstract record PropertyValue;

// There is an implicit constructor and a property being made
public sealed record TextValue(string Text) : PropertyValue;

public sealed record FileValue(Guid FileId) : PropertyValue;