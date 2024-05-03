using Cinemachine;
using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class TutorialSystem : MonoBehaviour
{
    [SerializeField] private float _startingTaskDelay;
    [SerializeField] private float _switchingCameraDelay;
    [SerializeField] private GameObject _arrow3dPrefab;
    [SerializeField] private GameObject _arrow2d;
    [SerializeField] private MovementController _player;
    [SerializeField] private GameObject _controls;
    [SerializeField] private OpenClosePopup _upgradePopup;

    [Header("Arrow points")]
    [SerializeField] private Transform _crackDoorArrowPoint;
    [SerializeField] private Transform[] _lootableAreaPoints;
    [SerializeField] private Transform _sellItemsPoint;
    [SerializeField] private Transform _sellButton;
    [SerializeField] private Button _closeMarketPanelButton;
    [SerializeField] private Button _upgradePanelButton;
    [SerializeField] private Button _closeUpgradePanelButton;
    [SerializeField] private Transform _buyUpgradeButton;
    [SerializeField] private Transform _unlockArea;
    [SerializeField] private Transform _nextHouseDoorHackingZone;
    [SerializeField] private Transform _safePoint;

    [Header("Walls")]
    [SerializeField] private GameObject _robWalls;
    [SerializeField] private GameObject _sellWalls;

    [Header("Virtual Cameras")]
    [SerializeField] private CinemachineVirtualCamera _doorCamera;
    [SerializeField] private CinemachineVirtualCamera _houseCamera;
    [SerializeField] private CinemachineVirtualCamera _blackMarketCamera;
    [SerializeField] private CinemachineVirtualCamera _unlockAreaCamera;
    [SerializeField] private CinemachineVirtualCamera _nextHouseCamera;

    private readonly List<Transform> _arrows = new();

    public static event Action<TutorialPopupContentType> GShowTutorialPopup;
    public static event Action TutorialCompleted;

    private void Start()
    {
        if (!YandexGame.savesData.TutorialEnterBuildingWithEnemyDone)
            Building.GPlayerInBuildingWithEnemyFirstly += OnEnterBuildingWithEnemy;

        if (!YandexGame.savesData.TutorialLootSafeDone)
            Safe.Filled += OnSafeFilled;

        //if (!YandexGame.savesData.TutorialBuildingUpgradesDone)
        //    Building.GPlayerInBuilding += OnPlayerEnterBuilding;

        if (YandexGame.savesData.TutorialDone)
            return;

        _upgradePanelButton.interactable = false;

        if (!YandexGame.savesData.TutorialCrackDoorDone)
            StartCrackDoorTututial();
        else if (!YandexGame.savesData.TutorialRobHouseDone)
            StartRobHouseTutorial();
        else if (!YandexGame.savesData.TutorialSellItemsDone)
            StartSellItemsTutorial();
        else if (!YandexGame.savesData.TutorialBuyUpgradeDone)
            StartBuyUpgradeTutorial();
        else if (!YandexGame.savesData.TutorialBuyZoneDone)
            StartBuyZoneTutorial();
    }

    private void StartCrackDoorTututial()
    {
        TaskManager.Instance.StartTask(TaskType.TutorialCrackDoors, 1, -1);
        TaskManager.GTaskCompleted += OnCrackedDoor;
        CreateArrow(_crackDoorArrowPoint.position);
        _robWalls.SetActive(true);
        _controls.SetActive(true);
        _player.SubscribeOnMove(OnPlayerMove);
        //CameraChanger.Instance.TemporarilySwitchCamera(_doorCamera, _switchingCameraDelay, () =>
        //{
        //    _controls.SetActive(true);
        //    _player.SubscribeOnMove(OnPlayerMove);
        //});
    }

    private void OnPlayerMove(bool value)
    {
        if (value == true)
        {
            _player.UnsubscribeOnMove(OnPlayerMove);
            _controls.SetActive(false);
        }
    }

    private void OnCrackedDoor(TaskType type)
    {
        if (type != TaskType.TutorialCrackDoors)
            return;
        SaveLoad.SaveTutorialCrackDoorDoneBoolean(true);
        TaskManager.GTaskCompleted -= OnCrackedDoor;
        MetricaSender.TutorialStep("Взломать дверь");
        ClearArrows();
        DOVirtual.DelayedCall(_startingTaskDelay, StartRobHouseTutorial);
    }

    private void StartRobHouseTutorial()
    {
        TaskManager.Instance.StartTask(TaskType.TutorialRobHouse, 3, -1);
        TaskManager.GTaskCompleted += OnRobbedHouse;
        foreach (var point in _lootableAreaPoints)
            CreateArrow(point.position);
        _robWalls.SetActive(true);
        CameraChanger.Instance.TemporarilySwitchCamera(_houseCamera, _switchingCameraDelay);
    }

    private void OnRobbedHouse(TaskType type)
    {
        if (type != TaskType.TutorialRobHouse)
            return;
        SaveLoad.SaveTutorialRobHouseDoneBoolean(true);
        TaskManager.GTaskCompleted -= OnRobbedHouse;
        MetricaSender.TutorialStep("Ограбить дом");
        ClearArrows();
        _robWalls.SetActive(false);
        DOVirtual.DelayedCall(_startingTaskDelay, StartSellItemsTutorial);
    }

    private void StartSellItemsTutorial()
    {
        TaskManager.Instance.StartTask(TaskType.TutorialSellItems, 1, -1);
        TaskManager.GTaskCompleted += OnSoldItems;
        BlackMarketArea.PlayerStayed += OnOpenedMarketPopup;
        _sellWalls.SetActive(true);
        CameraChanger.Instance.TemporarilySwitchCamera(_blackMarketCamera, _switchingCameraDelay);
        CreateArrow(_sellItemsPoint.position);
    }

    private void OnOpenedMarketPopup()
    {
        BlackMarketArea.PlayerStayed -= OnOpenedMarketPopup;
        _closeMarketPanelButton.interactable = false;
        DOVirtual.DelayedCall(0.5f, () =>
        {
            _arrow2d.SetActive(true);
            _arrow2d.transform.position = _sellButton.position;
        });
    }

    private void OnSoldItems(TaskType type)
    {
        if (type != TaskType.TutorialSellItems)
            return;
        TaskManager.GTaskCompleted -= OnSoldItems;
        OpenClosePopup.GOpened += OnClosedMarketPanel;
        MetricaSender.TutorialStep("Продать предметы");
        _closeMarketPanelButton.interactable = true;
        _arrow2d.transform.position = _closeMarketPanelButton.transform.position;
        ClearArrows();
    }

    private void OnClosedMarketPanel(bool opened)
    {
        if (opened)
            return;
        OpenClosePopup.GOpened -= OnClosedMarketPanel;
        SaveLoad.SaveTutorialSellItemsDoneBoolean(true);
        _arrow2d.SetActive(false);
        DOVirtual.DelayedCall(_startingTaskDelay, StartBuyUpgradeTutorial);
    }

    private void StartBuyUpgradeTutorial()
    {
        TaskManager.Instance.StartTask(TaskType.TutorialBuyUpgrade, 1, -1);
        TaskManager.GTaskCompleted += OnBoughtUpgrade;
        _upgradePopup.SubscribeOnOpened(OnOpenedUpgradesPopup);
        _arrow2d.SetActive(true);
        _arrow2d.transform.position = _upgradePanelButton.transform.position;
        _upgradePanelButton.interactable = true;
        _sellWalls.SetActive(true);
    }

    private void OnOpenedUpgradesPopup()
    {
        _upgradePopup.UnsubscribeOnOpened(OnOpenedUpgradesPopup);
        _closeUpgradePanelButton.interactable = false;
        DOVirtual.DelayedCall(0.25f, () => _arrow2d.transform.position = _buyUpgradeButton.position);
    }

    private void OnBoughtUpgrade(TaskType type)
    {
        if (type != TaskType.TutorialBuyUpgrade)
            return;
        TaskManager.GTaskCompleted -= OnBoughtUpgrade;
        OpenClosePopup.GOpened += OnClosedUpgradesPopup;
        MetricaSender.TutorialStep("Купить улучшение");
        _closeUpgradePanelButton.interactable = true;
        _arrow2d.transform.position = _closeUpgradePanelButton.transform.position;
    }

    private void OnClosedUpgradesPopup(bool opened)
    {
        if (opened)
            return;
        _arrow2d.SetActive(false);
        OpenClosePopup.GOpened -= OnClosedUpgradesPopup;
        SaveLoad.SaveTutorialBuyUpgradeDoneBoolean(true);
        DOVirtual.DelayedCall(_startingTaskDelay, StartBuyZoneTutorial);
    }

    private void StartBuyZoneTutorial()
    {
        TaskManager.Instance.StartTask(TaskType.TutorialBuyZone, 1, -1);
        TaskManager.GTaskCompleted += OnBoughtZone;
        _unlockArea.gameObject.SetActive(true);
        _sellWalls.SetActive(true);
        CreateArrow(_unlockArea.position);
        CameraChanger.Instance.TemporarilySwitchCamera(_unlockAreaCamera, _switchingCameraDelay);
    }

    private void OnBoughtZone(TaskType type)
    {
        if (type != TaskType.TutorialBuyZone)
            return;
        SaveLoad.SaveTutorialBuyZoneDoneBoolean(true);
        TaskManager.GTaskCompleted -= OnBoughtZone;
        MetricaSender.TutorialStep("Открыть зону");
        ClearArrows();
        CreateArrow(_nextHouseDoorHackingZone.position);
        _upgradePanelButton.interactable = true;
        DayCycle.Instance.RunPhase(DayCycleType.Day);
        CameraChanger.Instance.TemporarilySwitchCamera(_nextHouseCamera, _switchingCameraDelay);
        TutorialCompleted?.Invoke();
        DOVirtual.DelayedCall(_startingTaskDelay, () =>
        {
            TaskManager.Instance.StartTask(TaskType.HackHouse, 1, 20);
            SaveLoad.SaveTutorialDoneBoolean(true);
        });
    }

    private void OnEnterBuildingWithEnemy()
    {
        Building.GPlayerInBuildingWithEnemyFirstly -= OnEnterBuildingWithEnemy;
        SaveLoad.SaveTutorialEnterBuildingWithEnemyDoneBoolean(true);
        MetricaSender.TutorialStep("Окно со стелсом");
        GShowTutorialPopup?.Invoke(TutorialPopupContentType.Steath);
    }

    private void OnSafeFilled()
    {
        Safe.Filled -= OnSafeFilled;
        SaveLoad.SaveTutorialLootSafeDoneBoolean(true);
        MetricaSender.TutorialStep("Окно с сейфом");
        CreateArrow(_safePoint.position);
        GShowTutorialPopup?.Invoke(TutorialPopupContentType.Prison);
    }

    //private void OnPlayerEnterBuilding(bool value, Building _)
    //{
    //    if (value || !YandexGame.savesData.TutorialDone)
    //        return;
    //    Building.GPlayerInBuilding -= OnPlayerEnterBuilding;
    //    SaveLoad.SaveTutorialBuildingUpgradesDoneBoolean(true);
    //    GShowTutorialPopup?.Invoke(TutorialPopupContentType.BuildingUpgrades);
    //}

    private void CreateArrow(Vector3 position)
    {
        _arrows.Add(Instantiate(_arrow3dPrefab, position, Quaternion.identity, transform).transform);
    }

    private void ClearArrows()
    {
        foreach (var arrow in _arrows)
        {
            if (arrow != null)
                Destroy(arrow.gameObject);
        }
        _arrows.Clear();
    }
}
