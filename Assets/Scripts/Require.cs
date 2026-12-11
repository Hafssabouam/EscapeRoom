using UnityEngine;

// Error wad7a: smiyt l object w smiyt l field
public static class Require
{
    public static bool Field(Object value, string fieldName, Component owner)
    {
        if (value != null) return true;

        Debug.LogError(
            $"{owner.GetType().Name} on '{owner.gameObject.name}': " +
            $"field '{fieldName}' is empty!", owner);

        return false;
    }
}
