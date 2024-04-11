using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using YG;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private Building[] _buildings;
    [SerializeField] private UnlockArea[] _unlockAreas;
    [SerializeField] private List<Chest> _chests;
    [SerializeField] private Lootable[] _separateLootables;

    private readonly List<CinemachineVirtualCamera> _newAvailableAreaCameras = new();
    private Coroutine _moveCameraToPointsCoroutine;

    public static event Func<bool> GPlayerInBuilding;
    public static event Action<bool> GNewUnlockAreasIsShowing;

    public bool ExistsActiveUnlockArea => _unlockAreas.Any(area => area.IsActive);

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SetIDs();
        GameData.Instanse.MaxSecretsCount = _chests.Count;
        Load();
        Initialize();
        YandexGame.GameReadyAPI();
    }

    private void OnEnable()
    {
        Building.GStatsChanged += SaveBuildings;
        UnlockArea.GCostChanged += SaveUnlockAreas;
        UnlockArea.GMoveCamera += MoveCameraToNewAvailableArea;
        Building.GPlayerInBuilding += PlayerInBuildingState;
        Chest.GChestCollected += SaveChests;
        Lootable.GOnLootedRegenerative += SaveSeparateLootables;
    }

    private void OnDisable()
    {
        Building.GStatsChanged -= SaveBuildings;
        UnlockArea.GCostChanged -= SaveUnlockAreas;
        UnlockArea.GMoveCamera -= MoveCameraToNewAvailableArea;
        Building.GPlayerInBuilding -= PlayerInBuildingState;
        Chest.GChestCollected -= SaveChests;
        Lootable.GOnLootedRegenerative -= SaveSeparateLootables;
    }

    private void SaveBuildings()
    {
        if (YandexGame.savesData.TutorialRobHouseDone)
            SaveLoad.SaveBuildings(_buildings.Select(building => building.Save()));        
    }

    private void SaveUnlockAreas()
    {
        SaveLoad.SaveUnlockAreas(_unlockAreas.Select(area => area.Save()));
    }

    private void SaveChests()
    {
        SaveLoad.SaveChests(_chests.Select(chest => chest.ID).ToList());
        GameData.Instanse.UpdateTotalSecrets(_chests.Count);
    }

    private void SaveChests(int removedID)
    {
        _chests.Remove(_chests.Where(chest => chest.ID == removedID).First());
        SaveChests();
    }

    private void SaveSeparateLootables()
    {
        SaveLoad.SaveSeparateLootables(_separateLootables.Select(lootable => lootable.Save()));
    }

    private void Load()
    {
        if (SaveLoad.HasBuildingsSave)
        {
            var loadedBuildings = SaveLoad.LoadBuildings();
            foreach (var building in _buildings)
            {
                if (loadedBuildings.ContainsKey(building.ID))
                    building.Load(loadedBuildings[building.ID]);
            }    
        }
        if (SaveLoad.HasUnlockAreasSave)
        {
            var loadedUnlockAreas = SaveLoad.LoadUnlockAreas();
            foreach (var unlockArea in _unlockAreas)
            {
                if (loadedUnlockAreas.ContainsKey(unlockArea.ID))
                    unlockArea.Load(loadedUnlockAreas[unlockArea.ID]);
            }
        }
        if (SaveLoad.HasSeparateLootablesSave)
        {
            var loadedSeparateLootables = SaveLoad.LoadSeparateLootables();
            foreach (var lootables in _separateLootables)
            {
                if (loadedSeparateLootables.ContainsKey(lootables.ID))
                    lootables.Load(loadedSeparateLootables[lootables.ID]);
            }
        }
        if (SaveLoad.HasChestsSave)
        {
            foreach (var chest in _chests)
            {
                if (!YandexGame.savesData.ChestsIDs.Contains(chest.ID))
                {
                    chest.enabled = false;
                    Destroy(chest.gameObject);
                }
            }
            _chests = _chests.Where(chest => chest.enabled).ToList();
            GameData.Instanse.UpdateTotalSecrets(_chests.Count);
        }
    }

    private void Initialize()
    {
        foreach (var building in _buildings)
            building.Initialize();

        AudioManager.Instanse.PlayMusic(AudioType.MusicTheme);
    }

    private void SetIDs()
    {
        SetIDsRange(0, _buildings);
        SetIDsRange(100, _unlockAreas);
        SetIDsRange(200, _chests.ToArray());
        SetIDsRange(300, _separateLootables);
        SetIDsRange(1000, _buildings.SelectMany(building => building.GetIdentifiables()).ToArray());
    }

    private void SetIDsRange(int startId, IIdentifiable[] identifiables)
    {
        var count = identifiables.Count();
        for (int i = 0, id = startId; i < count; i++, id++)
            identifiables[i].ID = id;
    }

    private void MoveCameraToNewAvailableArea(CinemachineVirtualCamera toCamera)
    {
        if (!YandexGame.savesData.TutorialDone)
            return;

        _newAvailableAreaCameras.Add(toCamera);
        var playerInBuilding = GPlayerInBuilding?.Invoke();
        if (!playerInBuilding.GetValueOrDefault())
        {
            StopAllCoroutines();
            _moveCameraToPointsCoroutine = StartCoroutine(ProcessMoveCameraToPoints(_newAvailableAreaCameras));
        }          
    }

    private void PlayerInBuildingState(bool value, Building arg)
    {
        if (value == false && _moveCameraToPointsCoroutine == null && _newAvailableAreaCameras.Count > 0 && YandexGame.savesData.TutorialDone)
            _moveCameraToPointsCoroutine = StartCoroutine(ProcessMoveCameraToPoints(_newAvailableAreaCameras));
    }

    private IEnumerator ProcessMoveCameraToPoints(IEnumerable<CinemachineVirtualCamera> toCameras)
    {
        var delay = 3.0f;
        var wait = new WaitForSeconds(delay);
        //NewUnlockAreasIsShowing?.Invoke(true);
        foreach (var camera in _newAvailableAreaCameras)
        {
            CameraChanger.Instance.TemporarilySwitchCamera(camera, delay);
            yield return wait;
        }
        _newAvailableAreaCameras.Clear();
        _moveCameraToPointsCoroutine = null;
        //NewUnlockAreasIsShowing?.Invoke(false);
    }
}
