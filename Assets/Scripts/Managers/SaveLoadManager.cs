using System;
using System.IO;
using UnityEngine;
using IdleFishing.Core;
using IdleFishing.Data;

namespace IdleFishing.Managers
{
    /// <summary>
    /// Handles saving and loading game data.
    /// Supports both PlayerPrefs and JSON file storage.
    /// Automatically calculates offline earnings on load.
    /// </summary>
    public class SaveLoadManager : MonoBehaviour
    {
        [Header("Save Settings")]
        [SerializeField] private bool usePlayerPrefs = true;
        [SerializeField] private string saveFileName = "gamesave.json";
        [SerializeField] private bool useEncryption = false; // Future feature

        private const string SAVE_KEY = "GameSaveData";
        private string SaveFilePath => Path.Combine(Application.persistentDataPath, saveFileName);

        private GameData currentGameData;
        private bool hasLoadedData = false;

        #region Initialization

        private void Awake()
        {
            // Load game data on startup
            LoadGame();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            // Save when app is paused (mobile)
            if (pauseStatus)
            {
                SaveGame();
            }
        }

        private void OnApplicationQuit()
        {
            // Save when app is closed
            SaveGame();
        }

        #endregion

        #region Save System

        /// <summary>
        /// Saves current game data to storage
        /// </summary>
        public void SaveGame()
        {
            if (currentGameData == null)
            {
                Debug.LogWarning("[SaveLoadManager] No game data to save!");
                return;
            }

            // Update save timestamp
            currentGameData.UpdateSaveTime();

            try
            {
                // Serialize to JSON
                string jsonData = JsonUtility.ToJson(currentGameData, true);

                if (usePlayerPrefs)
                {
                    SaveToPlayerPrefs(jsonData);
                }
                else
                {
                    SaveToFile(jsonData);
                }

                Debug.Log($"[SaveLoadManager] Game saved successfully at {DateTime.Now}");
                GameEvents.TriggerGameSaved();
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveLoadManager] Failed to save game: {e.Message}");
            }
        }

        /// <summary>
        /// Saves game data to PlayerPrefs
        /// </summary>
        private void SaveToPlayerPrefs(string jsonData)
        {
            PlayerPrefs.SetString(SAVE_KEY, jsonData);
            PlayerPrefs.Save();
            Debug.Log("[SaveLoadManager] Saved to PlayerPrefs");
        }

        /// <summary>
        /// Saves game data to JSON file
        /// </summary>
        private void SaveToFile(string jsonData)
        {
            File.WriteAllText(SaveFilePath, jsonData);
            Debug.Log($"[SaveLoadManager] Saved to file: {SaveFilePath}");
        }

        #endregion

        #region Load System

        /// <summary>
        /// Loads game data from storage
        /// </summary>
        public void LoadGame()
        {
            try
            {
                string jsonData = null;

                // Try to load from storage
                if (usePlayerPrefs)
                {
                    jsonData = LoadFromPlayerPrefs();
                }
                else
                {
                    jsonData = LoadFromFile();
                }

                // If data exists, deserialize it
                if (!string.IsNullOrEmpty(jsonData))
                {
                    currentGameData = JsonUtility.FromJson<GameData>(jsonData);
                    Debug.Log("[SaveLoadManager] Game loaded successfully");
                    hasLoadedData = true;
                }
                else
                {
                    // No save data found, create new game
                    Debug.Log("[SaveLoadManager] No save data found, creating new game");
                    CreateNewGame();
                }

                // Trigger loaded event
                GameEvents.TriggerGameLoaded(currentGameData);
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveLoadManager] Failed to load game: {e.Message}");
                CreateNewGame();
            }
        }

        /// <summary>
        /// Loads game data from PlayerPrefs
        /// </summary>
        private string LoadFromPlayerPrefs()
        {
            if (PlayerPrefs.HasKey(SAVE_KEY))
            {
                Debug.Log("[SaveLoadManager] Loading from PlayerPrefs");
                return PlayerPrefs.GetString(SAVE_KEY);
            }
            return null;
        }

        /// <summary>
        /// Loads game data from JSON file
        /// </summary>
        private string LoadFromFile()
        {
            if (File.Exists(SaveFilePath))
            {
                Debug.Log($"[SaveLoadManager] Loading from file: {SaveFilePath}");
                return File.ReadAllText(SaveFilePath);
            }
            return null;
        }

        /// <summary>
        /// Creates a new game with default values
        /// </summary>
        private void CreateNewGame()
        {
            currentGameData = new GameData();
            hasLoadedData = true;
            Debug.Log("[SaveLoadManager] New game created");
        }

        #endregion

        #region Data Access

        /// <summary>
        /// Gets the current game data
        /// </summary>
        public GameData GetGameData()
        {
            return currentGameData;
        }

        /// <summary>
        /// Updates the game data (use this to modify save data)
        /// </summary>
        public void SetGameData(GameData newData)
        {
            currentGameData = newData;
        }

        /// <summary>
        /// Checks if game data has been loaded
        /// </summary>
        public bool HasLoadedData()
        {
            return hasLoadedData;
        }

        #endregion

        #region Utility

        /// <summary>
        /// Deletes all save data (for testing or reset)
        /// </summary>
        public void DeleteSaveData()
        {
            if (usePlayerPrefs)
            {
                PlayerPrefs.DeleteKey(SAVE_KEY);
                PlayerPrefs.Save();
                Debug.Log("[SaveLoadManager] PlayerPrefs save deleted");
            }
            else
            {
                if (File.Exists(SaveFilePath))
                {
                    File.Delete(SaveFilePath);
                    Debug.Log($"[SaveLoadManager] Save file deleted: {SaveFilePath}");
                }
            }

            CreateNewGame();
            GameEvents.TriggerGameLoaded(currentGameData);
        }

        /// <summary>
        /// Calculates offline time since last save
        /// </summary>
        public TimeSpan GetOfflineTime()
        {
            if (currentGameData == null)
                return TimeSpan.Zero;

            DateTime lastSaveTime = currentGameData.GetLastSaveTime();
            DateTime currentTime = DateTime.Now;

            TimeSpan offlineTime = currentTime - lastSaveTime;

            // Ensure positive time (in case of clock changes)
            if (offlineTime.TotalSeconds < 0)
                offlineTime = TimeSpan.Zero;

            return offlineTime;
        }

        /// <summary>
        /// Exports game data as JSON string (for debugging or cloud save)
        /// </summary>
        public string ExportGameData()
        {
            if (currentGameData == null)
                return null;

            return JsonUtility.ToJson(currentGameData, true);
        }

        /// <summary>
        /// Imports game data from JSON string (for debugging or cloud save)
        /// </summary>
        public bool ImportGameData(string jsonData)
        {
            try
            {
                GameData importedData = JsonUtility.FromJson<GameData>(jsonData);
                if (importedData != null)
                {
                    currentGameData = importedData;
                    GameEvents.TriggerGameLoaded(currentGameData);
                    Debug.Log("[SaveLoadManager] Game data imported successfully");
                    return true;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveLoadManager] Failed to import game data: {e.Message}");
            }
            return false;
        }

        #endregion

        #region Debug

        [ContextMenu("Save Game")]
        private void DebugSaveGame()
        {
            SaveGame();
        }

        [ContextMenu("Load Game")]
        private void DebugLoadGame()
        {
            LoadGame();
        }

        [ContextMenu("Delete Save")]
        private void DebugDeleteSave()
        {
            DeleteSaveData();
        }

        [ContextMenu("Print Save Path")]
        private void DebugPrintSavePath()
        {
            Debug.Log($"[SaveLoadManager] Save file path: {SaveFilePath}");
        }

        [ContextMenu("Print Game Data")]
        private void DebugPrintGameData()
        {
            if (currentGameData != null)
            {
                Debug.Log($"[SaveLoadManager] Game Data:\n{JsonUtility.ToJson(currentGameData, true)}");
            }
            else
            {
                Debug.Log("[SaveLoadManager] No game data loaded");
            }
        }

        #endregion
    }
}
