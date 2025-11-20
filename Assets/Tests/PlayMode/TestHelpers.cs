using UnityEngine;

public static class TestHelpers
{
    public static T Create<T>(string name) where T : Component
    {
        GameObject g = new GameObject(name);
        return g.AddComponent<T>();
    }

    public static T AddSafe<T>(this GameObject obj) where T : Component
    {
        return obj.AddComponent<T>();
    }

    public static void DisableUpdate(Component c)
    {
        c.GetType().GetProperty("enabled")?.SetValue(c, false);
    }
}