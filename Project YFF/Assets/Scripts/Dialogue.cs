using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GameDialogue
{
    public Dictionary<string, Character> Characters { get; set; }
}

public class Character
{
    public Dictionary<int, GameState> GameStates { get; set; }
}

public class GameState
{
    public Dictionary<int, Level> Levels { get; set; }
}

public class Level
{
    public Dictionary<int, string> Texts { get; set; }
}

public class Dialogue : MonoBehaviour
{
    public static GameDialogue Dialogues = null;

    public static void RetriveDialogue()
    {
        string jsonDialogue = File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "Dialog.json"));
        Dialogues = JsonConvert.DeserializeObject<GameDialogue>(jsonDialogue);
    }

    public static int DialogueLenght(string characterName, int gameState, int nextLevel)
    {
        if (Dialogues == null)
        {
            return 0;
        }
        return Dialogues.Characters[characterName].GameStates[gameState].Levels[nextLevel].Texts.Count;
    }

    public static string RetrieveText(string characterName, int gameState, int nextLevel, int textIndex)
    {
        if (Dialogues == null)
        {
            Console.WriteLine("Try and retrieve dialogue first.");
            return "Try and retrieve dialogue first.";
        }

        if (Dialogues.Characters == null)
        {
            Console.WriteLine("No characters available in dialogues.");
            return "No characters available in dialogues.";
        }

        if (!Dialogues.Characters.ContainsKey(characterName))
        {
            Console.WriteLine($"Character '{characterName}' not found.");
            return $"Character '{characterName}' not found.";
        }

        var character = Dialogues.Characters[characterName];
        if (character.GameStates == null || !character.GameStates.ContainsKey(gameState))
        {
            Console.WriteLine($"Game state '{gameState}' not found for character '{characterName}'.");
            return $"Game state '{gameState}' not found for character '{characterName}'.";
        }

        var gameStateData = character.GameStates[gameState];
        if (gameStateData.Levels == null || !gameStateData.Levels.ContainsKey(nextLevel))
        {
            Console.WriteLine($"Level '{nextLevel}' not found in game state '{gameState}' for character '{characterName}'.");
            return $"Level '{nextLevel}' not found in game state '{gameState}' for character '{characterName}'.";
        }

        var level = gameStateData.Levels[nextLevel];
        if (level.Texts == null || !level.Texts.ContainsKey(textIndex))
        {
            Console.WriteLine($"Text index '{textIndex}' not found in level '{nextLevel}' for character '{characterName}'.");
            return $"Text index '{textIndex}' not found in level '{nextLevel}' for character '{characterName}'.";
        }

        return level.Texts[textIndex];
    }



}
