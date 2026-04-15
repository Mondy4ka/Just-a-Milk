using System;

[Serializable]
public class SceneDictionaryPair
{
    public string SceneName;    
    public SceneType SceneType;
}

public enum SceneType
{
    Menu,
    Level1,
    Level2,
    Level3,
    Level4,
}