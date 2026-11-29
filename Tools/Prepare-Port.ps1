[CmdletBinding()]
param(
    [string]$Source = 'C:\Users\brun1\Downloads\EpicPCv2.0.0-decomp',
    [string]$Destination = (Join-Path (Split-Path $PSScriptRoot -Parent) 'Game'),
    # LOCALAPPDATA and WindowsApps aliases are redirected inside this sandbox.
    [string]$Python = 'C:\Users\brun1\AppData\Local\Python\pythoncore-3.14-64\python.exe'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$Source = [IO.Path]::GetFullPath($Source).TrimEnd('\')
$Destination = [IO.Path]::GetFullPath($Destination).TrimEnd('\')
if ($Source -eq $Destination -or $Destination.StartsWith($Source + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'The working copy must be separate from the reference project.'
}
if (!(Test-Path -LiteralPath "$Source\ProjectSettings\ProjectVersion.txt")) { throw 'Not a Unity source project.' }
if (!(Test-Path -LiteralPath $Destination)) {
    & robocopy $Source $Destination /E /COPY:DAT /DCOPY:DAT /R:1 /W:1 /NFL /NDL /NJH /NJS /NP
    if ($LASTEXITCODE -ge 8) { throw "Copy failed: $LASTEXITCODE" }
}
$scriptDir = 'Assets\Scripts\Assembly-CSharp'
$pointerFiles = @('CharacterControllerBattleGround','ConsumableBattleButtonController','DragController',
    'OnScreenDebugLog','PinchZoom','RageMeterController','TouchInputHandler','UICamera','UISwipeInputTrigger','UITapHoldTrigger')
$pending = [Collections.Generic.List[object]]::new()
$manifest = [Collections.Generic.List[object]]::new()
$previousPatches = @{}
$previousManifest = Join-Path $root 'Reports\patch-manifest.json'
if (Test-Path -LiteralPath $previousManifest) {
    foreach ($entry in @(Get-Content -LiteralPath $previousManifest -Raw | ConvertFrom-Json)) { $previousPatches[$entry.Path] = $entry }
}
function Replace-Exact([string]$text, [string]$before, [string]$after, [int]$count = 1) {
    $actual = [regex]::Matches($text, [regex]::Escape($before)).Count
    if ($actual -ne $count) { throw "Expected $count matches, got $actual for: $before" }
    return $text.Replace($before, $after)
}
foreach ($name in ($pointerFiles + @('SceneLoadingMgr','ShopWindowStateMgr','CampProp','AndroidBackButtonMgr','BattleResultWon','NGUITools','SalesManagerService','StorageUnityImpl','AssetInfoExtensions','ABHLocaService','FontInitializer','ProfileStringSerializedImpl','AppResumeService','VideoCutsceneStateMgr','ComicCutsceneStateMgr','DIContainerBalancing','ShopService','ClassItemInfo','OnScreenDebugLog'))) {
    $relative = "$scriptDir\$name.cs"
    $baseline = [IO.File]::ReadAllText((Join-Path $Source $relative))
    $changed = $baseline
    if ($name -in $pointerFiles) {
        foreach ($pair in @(
            @('Input.mousePosition','EpicPort.Input.PortInput.MousePosition'),
            @('Input.mouseScrollDelta','EpicPort.Input.PortInput.MouseScrollDelta'),
            @('Input.GetMouseButtonDown(','EpicPort.Input.PortInput.GetMouseButtonDown('),
            @('Input.GetMouseButtonUp(','EpicPort.Input.PortInput.GetMouseButtonUp('),
            @('Input.GetMouseButton(','EpicPort.Input.PortInput.GetMouseButton(')
        )) { $changed = $changed.Replace($pair[0], $pair[1]) }
    }
    if ($name -eq 'SceneLoadingMgr') {
        $changed = Replace-Exact $changed 'private bool LoadedFirstTime;' 'private bool LoadedFirstTime;
    public float PortStartupSceneProgress
    {
        get { if (m_LoadedLevels.Count <= 1) return 0; int loaded = 0; foreach (bool ready in m_LoadedLevels.Values) if (ready) loaded++; return (float)loaded / m_LoadedLevels.Count; }
    }'
    }
    if ($name -eq 'ShopWindowStateMgr') {
        $changed = Replace-Exact $changed 'private bool m_leaving;' 'private bool m_leaving;
    public bool PortCanNavigate { get { return !m_leaving && !m_movingToIndex && (m_offerRootAnimation == null || (!m_offerRootAnimation.IsPlaying("ShopOffers_Out") && !m_offerRootAnimation.IsPlaying("ShopOffers_In") && !m_offerRootAnimation.IsPlaying("ShopOffers_Enter") && !m_offerRootAnimation.IsPlaying("ShopOffers_Leave"))); } }'
    }
    if ($name -eq 'ConsumableBattleButtonController') {
        # Console focus navigation cannot drag the elixir onto a bird (the virtual
        # cursor is independent of the focus target). Expose the game's own direct
        # consumable-on-target path so X on a bird applies it.
        $consumableBridge = @'
    public bool PortHasConsumable { get { return m_battleMgr != null && (m_consumable != null || m_instantBuyOffer != null); } }
    public void PortUseOn(ICombatant combatant, Vector3 screenPos)
    {
        if (m_battleMgr == null) return;
        if (m_consumable != null && combatant != null && ConsumableUseOnCharacterPossible(combatant))
        {
            ConsumableClickedForCombatant((ConsumableItemGameData)m_consumable, combatant);
        }
        else if (m_instantBuyOffer != null)
        {
            OnDragRelease(screenPos);
        }
    }

'@
        $changed = Replace-Exact $changed 'private void OnDestroy()' ($consumableBridge + 'private void OnDestroy()')
    }
    if ($name -eq 'CampProp') {
        $changed = Replace-Exact $changed 'private bool m_ClickDisabled;' 'private bool m_ClickDisabled;
    public bool PortCanSelect { get { return m_IsInitialized && m_Model != null && !m_ClickDisabled; } }'
    }
    if ($name -eq 'AndroidBackButtonMgr') {
        $changed = Replace-Exact $changed 'Input.GetKeyDown(KeyCode.Joystick8Button19)' 'EpicPort.Input.PortInput.BackPressed'
    }
    if ($name -eq 'BattleResultWon') {
        # SerializeField is not valid on an event. Remove only this misplaced
        # decompiler attribute, preserving the event and every serialized field.
        $changed = [regex]::Replace($changed, '\[SerializeField\](\s+\[method: MethodImpl\(32\)\]\s+public event Action OnWheelSpinned;)', '$1')
        if ($changed -ceq $baseline) { throw 'Expected misplaced SerializeField attribute on OnWheelSpinned.' }
    }
    if ($name -eq 'NGUITools') {
        $changed = Replace-Exact $changed 'using UnityEngine;' "using UnityEngine;`nusing UnityEngine.Profiling;"
    }

    if ($name -eq 'DIContainerBalancing') {
        $shopOverrides = @'
    public static void ApplyPortShopOfferFixes()
    {
        DebugLog.Log("[EpicPort] Applying shop overrides");
        ICollection<PremiumShopOfferBalancingData> premiumOffers = m_service.GetBalancingDataList<PremiumShopOfferBalancingData>();
        foreach (string id in new[] { "offer_lucky_coins_4", "offer_lucky_coins_5", "offer_lucky_coins_bf1", "offer_lucky_coins_bf2" })
        {
            PremiumShopOfferBalancingData stalePremium = premiumOffers.FirstOrDefault(o => o.NameId == id);
            if (stalePremium != null) premiumOffers.Remove(stalePremium);
        }

        ICollection<BuyableShopOfferBalancingData> offers = m_service.GetBalancingDataList<BuyableShopOfferBalancingData>();
        foreach (string id in new[] { "port_lucky_coin_pack_5", "port_lucky_coin_pack_50", "port_lucky_coin_pack_500", "offer_lucky_coins_1", "offer_lucky_coins_2", "offer_lucky_coins_3" })
        {
            BuyableShopOfferBalancingData stale = offers.FirstOrDefault(o => o.NameId == id);
            if (stale != null) offers.Remove(stale);
        }

        // Same records and gold prices as the All Stars 1.2.8 shop data.
        int[] amounts = { 5, 50, 500 };
        int[] prices = { 100, 900, 8000 };
        string[] locaIds = { "offer_lucky_coins_01", "offer_lucky_coins_02", "offer_lucky_coins_03" };
        string[] assetIds = { "ShopOffer_LuckyCoins_1", "ShopOffer_LuckyCoins_3", "ShopOffer_LuckyCoins_4" };
        for (int i = 0; i < amounts.Length; i++)
        {
            int amount = amounts[i];
            BuyableShopOfferBalancingData pack = new BuyableShopOfferBalancingData();
            pack.NameId = "offer_lucky_coins_" + (i + 1);
            pack.Level = i + 1;
            pack.Category = "shop_global_premium_soft";
            pack.SortPriority = 0;
            pack.SlotId = 3 + i;
            pack.LocaId = locaIds[i];
            pack.AssetId = assetIds[i];
            pack.AtlasNameId = "ShopAndSocialElements";
            pack.OfferContents = new Dictionary<string, int> { { "lucky_coin", amount } };
            pack.BuyRequirements = new List<Requirement>
            {
                new Requirement { RequirementType = RequirementType.PayItem, NameId = "gold", Value = prices[i] }
            };
            pack.ShowRequirements = new List<Requirement>();
            pack.HideUnlessOnSale = false;
            offers.Add(pack);
        }

        Dictionary<string, int> elitePrices = new Dictionary<string, int>
        {
            { "skin_eliteavenger", 1200 }, { "skin_elitebard", 1500 }, { "skin_eliteberserk", 1000 },
            { "skin_elitecannoneer", 750 }, { "skin_elitecaptn", 1500 }, { "skin_elitecleric", 500 },
            { "skin_elitedruid", 1000 }, { "skin_eliteguardian", 750 }, { "skin_eliteillusionist", 1200 },
            { "skin_eliteknight", 500 }, { "skin_elitelightningbird", 600 }, { "skin_elitemage", 500 },
            { "skin_elitemarksmen", 1500 }, { "skin_elitepaladin", 1500 }, { "skin_elitepirate", 500 },
            { "skin_elitepriest", 3000 }, { "skin_eliteprincess", 1000 }, { "skin_eliterainbird", 1000 },
            { "skin_eliterogues", 700 }, { "skin_elitesamurai", 800 }, { "skin_eliteseadog", 1200 },
            { "skin_eliteskulkers", 2000 }, { "skin_elitespies", 1200 }, { "skin_elitestoneguard", 1000 },
            { "skin_elitethunderbird", 1500 }, { "skin_elitetreasurehunters", 1500 }, { "skin_elitetricksters", 500 },
            { "skin_elitewinterfighter", 1000 }, { "skin_elitewitch", 1200 }, { "skin_elitewizard", 800 }
        };

        foreach (BuyableShopOfferBalancingData offer in offers)
        {
            if (offer.NameId == "offer_class_skin_container_02" || offer.NameId == "offer_class_skin_fake")
            {
                offer.HideUnlessOnSale = true;
                continue;
            }
            if (offer.NameId == null || !offer.NameId.StartsWith("offer_class_") || offer.OfferContents == null) continue;
            string eliteId = offer.OfferContents.Keys.FirstOrDefault(id => id.StartsWith("skin_elite"));
            if (eliteId == null || offer.BuyRequirements == null) continue;
            Requirement baseClass = offer.BuyRequirements.FirstOrDefault(r => r.RequirementType == RequirementType.HaveClass);
            Requirement bird = offer.BuyRequirements.FirstOrDefault(r => r.RequirementType == RequirementType.HaveBird);
            if (baseClass == null) continue;

            offer.Category = "shop_global_classes";
            offer.HideUnlessOnSale = false;
            offer.ShowRequirements = new List<Requirement>();
            if (bird != null) offer.ShowRequirements.Add(new Requirement { RequirementType = RequirementType.HaveBird, NameId = bird.NameId, Value = bird.Value });
            offer.ShowRequirements.Add(new Requirement { RequirementType = RequirementType.HaveClass, NameId = baseClass.NameId, Value = baseClass.Value });
            offer.ShowRequirements.Add(new Requirement { RequirementType = RequirementType.NotHaveClass, NameId = eliteId, Value = 1f });

            int elitePrice;
            if (elitePrices.TryGetValue(eliteId, out elitePrice))
            {
                Requirement pay = offer.BuyRequirements.FirstOrDefault(r => r.RequirementType == RequirementType.PayItem);
                if (pay == null)
                {
                    pay = new Requirement { RequirementType = RequirementType.PayItem };
                    offer.BuyRequirements.Add(pay);
                }
                pay.NameId = "gold";
                pay.Value = elitePrice;
            }
        }
    }

'@
        $changed = Replace-Exact $changed 'public static void Reset()' ($shopOverrides + 'public static void Reset()')
        # The birdday block runs inside GetTrustedTimeEx's callback, which may never
        # fire offline. Apply the shop records synchronously while the list is built.
        $eliteOverride = @'
            ApplyPortShopOfferFixes();

'@
        $changed = Replace-Exact $changed 'balancingDataList23.Add(buyableShopOfferBalancingData22);' ($eliteOverride + 'balancingDataList23.Add(buyableShopOfferBalancingData22);')
    }

    if ($name -eq 'ClassItemInfo') {
        # All Stars exposes the class upgrade/skin button without the unlock_skins item.
        $changed = Replace-Exact $changed 'm_SwitchSkinButtonObject.SetActive(flag && flag2);' 'm_SwitchSkinButtonObject.SetActive(flag);'
    }
    if ($name -eq 'OnScreenDebugLog') {
        # This in-game debug console draws a dark bar on PS4 but accepts no input there.
        $guiAnchor = "private void OnGUI()`n`t{`n`t`tif (!m_initDone)"
        if ($changed.Contains($guiAnchor)) { $changed = Replace-Exact $changed $guiAnchor "private void OnGUI()`n`t{`n`t`treturn;`n`t`tif (!m_initDone)" }
    }
    if ($name -eq 'ShopService') {
        # Re-apply the shop records whenever the shop builds its offer list; the
        # static constructor may run before the serialized balancing data is ready.
        $changed = Replace-Exact $changed 'List<BasicShopOfferBalancingData> list = new List<BasicShopOfferBalancingData>();' ('DIContainerBalancing.ApplyPortShopOfferFixes();' + "`n        " + 'List<BasicShopOfferBalancingData> list = new List<BasicShopOfferBalancingData>();')
    }
    if ($name -eq 'SalesManagerService') {
        $changed = Replace-Exact $changed '!DIContainerInfrastructure.GetCurrentPlayer().Data.UniqueSpecialShopOffers.Contains(item.NameId)' '(DIContainerInfrastructure.GetCurrentPlayer().Data.UniqueSpecialShopOffers == null || !DIContainerInfrastructure.GetCurrentPlayer().Data.UniqueSpecialShopOffers.Contains(item.NameId))'
        # Use the game's own timestamp conversion, already used by GetCurrentTimestamp.
        $changed = Replace-Exact $changed 'value.TotalSeconds()' 'DIContainerLogic.GetTimingService().GetTimestamp(value)'
        $changed = Replace-Exact $changed 'value.AddSeconds(sale.Duration).TotalSeconds()' 'DIContainerLogic.GetTimingService().GetTimestamp(value.AddSeconds(sale.Duration))'
    }
    if ($name -eq 'CharacterControllerBattleGround') {
        $consoleBattle = @'
    public bool PortShowInfo()
    {
        if (!isActiveAndEnabled || m_Model == null || m_AssetController == null || m_BattleMgr == null) return false;
        OnTapBegin();
        return m_IsTapping;
    }

    public void PortHideInfo()
    {
        if (m_IsTapping && m_BattleMgr != null) OnTapReleased();
    }

    public bool PortCanChooseActions
    {
        get { return m_BattleMgr != null && m_BattleMgr.m_BirdTurnStarted && !m_BattleMgr.m_blocked && !m_BattleMgr.m_LockControlHUDs && !m_BattleMgr.AutoBattle && !m_BattleMgr.AnyCharacterIsActingOrInQueue(); }
    }
    public bool PortCanAct
    {
        get { return isActiveAndEnabled && m_BoxCollider != null && m_BoxCollider.enabled && m_Model != null && m_Model.IsParticipating && !m_Model.IsKnockedOut && m_Model.CombatantFaction == Faction.Birds && !m_Model.ActedThisTurn && m_AllowDrag && m_BattleMgr != null && !m_BattleMgr.m_blocked && !m_BattleMgr.m_LockControlHUDs && !m_BattleMgr.AutoBattle && !CurrentlyAnimating(); }
    }
    public bool PortActOn(CharacterControllerBattleGround target, Vector2 screenPosition)
    {
        if (!PortCanAct || target == null || target.GetModel() == null || !target.GetModel().IsParticipating || target.GetModel().IsKnockedOut) return false;
        if (DIContainerInfrastructure.TutorialMgr.IsCurrentlyLocked && (gameObject.layer != LayerMask.NameToLayer("TutorialScenery") || target.gameObject.layer != LayerMask.NameToLayer("TutorialScenery"))) return false;
        if (target == this) HandleClicked();
        else { HandleDrag(); HandleRelease(screenPosition); }
        return m_CommandGiven;
    }

'@
        $changed = Replace-Exact $changed 'private void OnTouchClicked()' ($consoleBattle + 'private void OnTouchClicked()')
    }
    if ($name -eq 'RageMeterController') {
        $consoleRage = @'
    public bool PortActivateFor(CharacterControllerBattleGround target)
    {
        // The chili tutorial disables ordinary bird dragging; rage has its own eligibility checks.
        if (target == null || !target.isActiveAndEnabled || target.GetModel() == null || target.m_BoxCollider == null || !target.m_BoxCollider.enabled || m_battleMgr == null || m_battleMgr.m_LockControlHUDs || !m_battleMgr.IsRagemeterUsePossible || m_DragTrigger == null || !m_DragTrigger.isActiveAndEnabled) return false;
        Collider hitArea = m_DragTrigger.GetComponent<Collider>();
        if (hitArea == null || !hitArea.enabled || !hitArea.gameObject.activeInHierarchy) return false;
        if (DIContainerInfrastructure.TutorialMgr.IsCurrentlyLocked && target.gameObject.layer != LayerMask.NameToLayer("TutorialScenery")) return false;
        if (!ActivateRageSkillForCombatant(target.GetModel())) return false;
        if (m_DraggableTransform != null) StartCoroutine(ResetRageMeterAfterUse());
        return true;
    }

'@
        $changed = Replace-Exact $changed 'public void ActivateRageSkillForCombatantAndResetRageMeter(ICombatant combatant)' ($consoleRage + 'public void ActivateRageSkillForCombatantAndResetRageMeter(ICombatant combatant)')
    }
    if ($name -eq 'ComicCutsceneStateMgr') {
        $changed = Replace-Exact $changed 'private bool m_Left;' "private bool m_Left;`n    private bool m_PortReady, m_PortLeaving;"
        $cancelExit = '(\}, delegate\r?\n\t\t\{\r?\n)(\t\t\}\);)'
        if ([regex]::Matches($changed, $cancelExit).Count -ne 1) { throw 'Expected one comic exit cancellation callback.' }
        $changed = [regex]::Replace($changed, $cancelExit, ('$1' + "`t`t`tm_Left = false;`n" + '$2'))
        $changed = Replace-Exact $changed 'm_PlayButton.enabled = true;' "m_PlayButton.enabled = true;`n        m_PortReady = true;"
        $start = '(private IEnumerator LeaveCoroutine\(Action actionAfterLeave\)\s*\{)'
        if ([regex]::Matches($changed, $start).Count -ne 1) { throw 'Expected one comic leave coroutine.' }
        $changed = [regex]::Replace($changed, $start, ('$1' + "`n        if (!m_PortReady || m_PortLeaving) yield break;`n        m_PortLeaving = true;`n        DeRegisterEventHandler();"))
        $lookup = 'if (DIContainerLogic.InventoryService.TryGetItemGameData(DIContainerInfrastructure.GetCurrentPlayer().InventoryGameData, DIContainerInfrastructure.GetCoreStateMgr().m_CurrentPendingStorySequence, out m_storySequenceItem))'
        $changed = Replace-Exact $changed $lookup ('if (!string.IsNullOrEmpty(DIContainerInfrastructure.GetCoreStateMgr().m_CurrentPendingStorySequence) && ' + $lookup.Substring(4))
        $clicked = '(private void HandleClicked\(\)\s*\{)'
        if ([regex]::Matches($changed, $clicked).Count -ne 1) { throw 'Expected one comic advance handler.' }
        $changed = [regex]::Replace($changed, $clicked, ('$1' + "`n        if (!m_PortReady || m_PortLeaving || m_Left) return;"))
        $consoleComic = @'
    public void PortAdvance() { HandleClicked(); }
    public void PortSkip()
    {
        if (!m_PortReady || m_PortLeaving || m_Left) return;
        Leave(delegate { DIContainerInfrastructure.GetCoreStateMgr().GotoWorldMap(); });
    }

'@
        $changed = Replace-Exact $changed 'private void OnTouchClicked()' ($consoleComic + 'private void OnTouchClicked()')
    }
    if ($name -eq 'DragController') {
        $consoleMap = @'
    public bool PortCanNavigate { get { return m_ActiveArray.All(active => active); } }
    public void PortFocusWorldPoint(Vector3 worldPoint)
    {
        if (!PortCanNavigate || m_camera == null) return;
        StopCoroutine("MomentumDragging");
        Vector3 target = transform.position + new Vector3(worldPoint.x - m_camera.transform.position.x, worldPoint.y - m_camera.transform.position.y, 0);
        Vector2 outside = GetOutOfBoundsValue(target);
        transform.position = target + new Vector3(outside.x, outside.y, 0);
    }
    public void PortPan(float deltaX, float deltaY)
    {
        if (!PortCanNavigate) return;
        StopCoroutine("MomentumDragging");
        Vector3 target = transform.position + new Vector3(deltaX, deltaY, 0);
        Vector2 outside = GetOutOfBoundsValue(target);
        transform.position = target + new Vector3(outside.x, outside.y, 0);
    }

'@
        $changed = Replace-Exact $changed 'public void CalculateBounds()' ($consoleMap + 'public void CalculateBounds()')
    }
    if ($name -eq 'VideoCutsceneStateMgr') {
        $changed = Replace-Exact $changed 'private void OnTouchClicked()' ('public void PortSkip() { HandleClicked(); }' + "`n`n" + 'private void OnTouchClicked()')
        $changed = Replace-Exact $changed 'private bool m_VideoFinished = false;' "private bool m_VideoFinished = false;`n    private bool m_ReadyToLeave;`n    private bool m_LeaveStarted;"
        $changed = Replace-Exact $changed 'Enter();' "m_ReadyToLeave = true;`n            Enter();"
        $leaveStart = '(private IEnumerator LeaveCoroutine\(Action actionAfterLeave\)\s*\{)'
        if ([regex]::Matches($changed, $leaveStart).Count -ne 1) { throw 'Expected one video leave coroutine.' }
        $changed = [regex]::Replace($changed, $leaveStart, ('$1' + "`n        if (!m_ReadyToLeave || m_LeaveStarted) yield break;`n        m_LeaveStarted = true;`n        DeRegisterEventHandler();"))
        $lookup = 'if (DIContainerLogic.InventoryService.TryGetItemGameData(DIContainerInfrastructure.GetCurrentPlayer().InventoryGameData, DIContainerInfrastructure.GetCoreStateMgr().m_CurrentPendingStorySequence, out m_storySequenceItem))'
        $changed = Replace-Exact $changed $lookup ('if (!string.IsNullOrEmpty(DIContainerInfrastructure.GetCoreStateMgr().m_CurrentPendingStorySequence) && ' + $lookup.Substring(4))
        $clickCleanup = '(private void HandleClicked\(\)[\s\S]*?)\r?\n\t\tDeRegisterEventHandler\(\);'
        if ([regex]::Matches($changed, $clickCleanup).Count -ne 1) { throw 'Expected one video click cleanup.' }
        $changed = [regex]::Replace($changed, $clickCleanup, '$1')
        $fallbackStart = '(private void FallbackToComicCutscene\(\)\s*\{)'
        if ([regex]::Matches($changed, $fallbackStart).Count -ne 1) { throw 'Expected one comic fallback.' }
        $changed = [regex]::Replace($changed, $fallbackStart, ('$1' + "`n        if (m_LeaveStarted) return;`n        m_LeaveStarted = true;`n        m_ReadyToLeave = false;"))
        $changed = Replace-Exact $changed 'yield return new WaitUntil(() => m_VideoFinished);' "yield return new WaitUntil(() => m_VideoFinished || m_LeaveStarted);`n            if (m_LeaveStarted) yield break;"
        $videoErrorHandler = @'
    private void HandleVideoError(VideoPlayer player, string message)
    {
        if (m_LeaveStarted) return;
        DebugLog.Log("[VideoCutsceneStateMgr] Video playback failed; using comic fallback: " + message);
        FallbackToComicCutscene();
        player.Stop();
    }

'@
        $changed = Replace-Exact $changed 'private void PlayVideo(string videoPath)' ($videoErrorHandler + 'private void PlayVideo(string videoPath)')
        $changed = Replace-Exact $changed 'videoPlayer.Play();' 'videoPlayer.errorReceived += HandleVideoError;'
        $videoEnd = '(videoPlayer\.loopPointReached \+= delegate\s*\{\s*m_VideoFinished = true;\s*\};)'
        if ([regex]::Matches($changed, $videoEnd).Count -ne 1) { throw 'Expected one video completion handler.' }
        $changed = [regex]::Replace($changed, $videoEnd, ('$1' + "`n        videoPlayer.Play();"))
    }
    if ($name -eq 'StorageUnityImpl') {
        $changed = Replace-Exact $changed 'using System.IO;' "using System.IO;`nusing System.Globalization;"
        foreach ($directory in @('prefs_linux','prefs')) {
            $changed = Replace-Exact $changed "Path.Combine(Application.persistentDataPath, `"$directory`", key)" "EpicPort.Storage.LocalSaveFiles.PathForKey(Path.Combine(Application.persistentDataPath, `"$directory`"), key)"
        }
        $changed = Replace-Exact $changed 'File.WriteAllText(GetFile(key), data);' 'EpicPort.Storage.LocalSaveFiles.WriteText(GetFile(key), data);'
        $floatWrite = '(public bool SetFloat\(string key, float value\)\s*\{\s*SetFileData\(key, )value\.ToString\(\)'
        if ([regex]::Matches($changed, $floatWrite).Count -ne 1) { throw 'Expected one floating-point save writer.' }
        $changed = [regex]::Replace($changed, $floatWrite, '$1value.ToString("R", CultureInfo.InvariantCulture)')
        $changed = Replace-Exact $changed 'value.ToString()' 'value.ToString(CultureInfo.InvariantCulture)'
        $changed = Replace-Exact $changed 'int.Parse(data)' 'int.Parse(data, CultureInfo.InvariantCulture)' 2
        $changed = Replace-Exact $changed 'float.Parse(data)' 'EpicPort.Storage.LocalSaveFiles.ParseFloat(data)' 2
        $changed = Replace-Exact $changed 'Directory.Delete(GetFile(""));' 'foreach (string file in Directory.GetFiles(GetFile(""))) File.Delete(file);'
    }
    if ($name -eq 'ABHLocaService') {
        $bypass = '(?m)^[\t ]*// since it seems some languages[^\r\n]*\r?\n[\t ]*if \(languageName.Contains\("Chinese"\) \|\| languageName.Contains\("Japanese"\) \|\| languageName.Contains\("Korean"\)\)\r?\n[\t ]*languageName = "English";'
        if ([regex]::Matches($changed, $bypass).Count -ne 1) { throw 'Expected the legacy Asian localization bypass.' }
        $changed = [regex]::Replace($changed, $bypass, '')
        $changed = Replace-Exact $changed 'string text = null;' "#if UNITY_ANDROID && !UNITY_EDITOR`n        string text = null;"
        $changed = Replace-Exact $changed 'return text;' "return text;`n#else`n        return System.Globalization.CultureInfo.CurrentUICulture.Name;`n#endif"
        $languageLine = 'string text = Application.systemLanguage.ToString();'
        $mappedLanguage = @'
            if (text == "ChineseSimplified") text = "Chinese (Simplified)";
            else if (text == "ChineseTraditional") text = "Chinese (Traditional)";
'@
        $changed = Replace-Exact $changed $languageLine ($languageLine + "`n" + $mappedLanguage)
        $changed = Replace-Exact $changed 'm_currentLanguageRegion.ToLower().Equals("tw")' 'm_currentLanguageRegion.ToLower().Equals("tw") || m_currentLanguageRegion.ToLower().Equals("hk") || m_currentLanguageRegion.ToLower().Equals("mo")'
    }
    if ($name -eq 'FontInitializer') {
        $eraseReferences = 'else\s*\{\s*foreach \(FontPair fontPair2 in fontSet.m_FontPairs\)\s*\{\s*fontPair2.m_FontReplacement = null;\s*\}\s*\}'
        if ([regex]::Matches($changed, $eraseReferences).Count -ne 1) { throw 'Expected one destructive inactive-font reset.' }
        $changed = [regex]::Replace($changed, $eraseReferences, '')
        $changed = Replace-Exact $changed 'm_CurrentReplacementFonts = new List<UIFont>();' "ResetFonts();`n        m_CurrentReplacementFonts = new List<UIFont>();"
    }
    if ($name -eq 'ProfileStringSerializedImpl') {
        $writeStart = $changed.IndexOf('string value = DIContainerInfrastructure.GetStringSerializer().Serialize(player);', [StringComparison]::Ordinal)
        $activityStart = $changed.IndexOf('if (player.LastSaveTimestamp != 0)', [StringComparison]::Ordinal)
        if ($writeStart -lt 0 -or $activityStart -le $writeStart) { throw 'Expected the profile write before its metadata update.' }
        $writeBlock = $changed.Substring($writeStart, $activityStart - $writeStart)
        $changed = $changed.Remove($writeStart, $activityStart - $writeStart)
        $doneLog = 'DebugLog.Log(GetType(), "SaveProfile done, success = " + flag);'
        $changed = Replace-Exact $changed $doneLog ($writeBlock + $doneLog)
        $saveStart = @'
        if (player == null) return false;
        uint previousTimestamp = player.LastSaveTimestamp;
        int previousActivity = player.ActivityIndicator;
        string previousClientVersion = player.ClientVersion;
        bool committed = false;
        try
        {
            player.SetParserVersionPropertyValue
'@
        $changed = Replace-Exact $changed 'player.SetParserVersionPropertyValue' $saveStart
        $changed = Replace-Exact $changed 'CurrentProfile = player;' "CurrentProfile = player;`n            committed = true;"
        $serializeLine = 'string value = DIContainerInfrastructure.GetStringSerializer().Serialize(player);'
        $changed = Replace-Exact $changed $serializeLine ($serializeLine + "`n        if (string.IsNullOrEmpty(value)) throw new InvalidOperationException(`"Profile serialization produced an empty payload.`");")
        $saveFinally = @'
            return flag;
        }
        finally
        {
            if (!committed)
            {
                player.LastSaveTimestamp = previousTimestamp;
                player.ActivityIndicator = previousActivity;
                player.ClientVersion = previousClientVersion;
            }
        }
'@
        $changed = Replace-Exact $changed 'return flag;' $saveFinally
        $changed = Replace-Exact $changed 'return true;' 'return CurrentProfile != null;'
    }
    if ($name -eq 'AppResumeService') {
        $changed = Replace-Exact $changed 'private string lastHash = string.Empty;' "private string lastHash = string.Empty;`n    private bool m_ProfileSyncInProgress;`n    private bool m_LocalSavePending;"
        $changed = Replace-Exact $changed 'DIContainerInfrastructure.GetCoreStateMgr().m_CronJob.RegisterCronJobBlock("app_resume");' ''
        $changed = Replace-Exact $changed 'ABH.Shared.Models.PlayerData currentProfile = DIContainerInfrastructure.GetProfileMgr().CurrentProfile;' ''
        $resumeLog = 'DebugLog.Log("[AppResumeService] OnAppResumed...");'
        $profileGuard = @'
        var currentProfile = DIContainerInfrastructure.GetProfileMgr().CurrentProfile;
        if (currentProfile == null)
        {
            DebugLog.Error("[AppResumeService] Cannot resume without a player profile.");
            return false;
        }
'@
        $changed = Replace-Exact $changed $resumeLog ($resumeLog + "`n" + $profileGuard)
        $condition = 'if (m_lastSynchAfterPausedTimestamp == DateTime.MinValue || DIContainerLogic.GetDeviceTimingService().TimeSince(m_lastSynchAfterPausedTimestamp).TotalSeconds > 15.0)'
        $changed = Replace-Exact $changed $condition ('if (m_LocalSavePending && !TrySaveLocalProfile()) return false;' + "`n        " + 'if (!m_ProfileSyncInProgress && (m_lastSynchAfterPausedTimestamp == DateTime.MinValue || DIContainerLogic.GetDeviceTimingService().TimeSince(m_lastSynchAfterPausedTimestamp).TotalSeconds > 15.0))')
        $snapshot = @'
            byte[] snapshot;
            try { snapshot = DIContainerInfrastructure.GetBinarySerializer().SerializeToBytes(currentProfile); }
            catch (Exception exception)
            {
                DebugLog.Error("[AppResumeService] Resume serialization failed: " + exception.Message);
                return false;
            }
            if (snapshot == null)
'@
        $changed = Replace-Exact $changed 'if (currentProfile == null || DIContainerInfrastructure.GetBinarySerializer().SerializeToBytes(currentProfile) == null)' $snapshot
        $changed = Replace-Exact $changed 'md5.ComputeHash(DIContainerInfrastructure.GetBinarySerializer().SerializeToBytes(currentProfile))' 'md5.ComputeHash(snapshot)'
        $dispatch = 'DIContainerInfrastructure.RemoteStorageService.SyncProfileAndResolveConflict\(DIContainerInfrastructure.GetProfileMgr\(\).CurrentProfile, HandleConflictAndResume, delegate\s*\{\s*DIContainerInfrastructure.GetCoreStateMgr\(\).m_CronJob.DeRegisterCronJobBlockReason\("app_resume"\);\s*\}\);'
        if ([regex]::Matches($changed, $dispatch).Count -ne 1) { throw 'Expected one resume synchronization dispatch.' }
        $guardedDispatch = @'
            var cronJob = DIContainerInfrastructure.GetCoreStateMgr().m_CronJob;
            cronJob.RegisterCronJobBlock("app_resume");
            m_ProfileSyncInProgress = true;
            try
            {
                DIContainerInfrastructure.RemoteStorageService.SyncProfileAndResolveConflict(currentProfile, HandleConflictAndResume, delegate
                {
                    m_ProfileSyncInProgress = false;
                    cronJob.DeRegisterCronJobBlockReason("app_resume");
                });
            }
            catch (Exception exception)
            {
                m_ProfileSyncInProgress = false;
                cronJob.DeRegisterCronJobBlockReason("app_resume");
                DebugLog.Error("[AppResumeService] Resume synchronization failed: " + exception.Message);
                return false;
            }
'@
        $changed = [regex]::Replace($changed, $dispatch, $guardedDispatch)
        $changed = Replace-Exact $changed 'Resume too short to check and synch Profile' 'Resume sync skipped while pending or within the sync interval'
        $pause = '(public void OnAppPaused\(\)\s*\{)'
        if ([regex]::Matches($changed, $pause).Count -ne 1) { throw 'Expected one app pause handler.' }
        $saveOnPause = @'

        var profile = DIContainerInfrastructure.GetProfileMgr();
        if (profile.CurrentProfile == null) return;
        if (!TrySaveLocalProfile()) return;
'@
        $changed = [regex]::Replace($changed, $pause, ('$1' + $saveOnPause))
        $saveHelper = @'
private bool TrySaveLocalProfile()
    {
        try
        {
            if (DIContainerInfrastructure.GetProfileMgr().SaveCurrentProfile())
            {
                m_LocalSavePending = false;
                return true;
            }
            DebugLog.Error("[AppResumeService] Local profile save was rejected.");
        }
        catch (Exception exception)
        {
            DebugLog.Error("[AppResumeService] Local profile save failed: " + exception.Message);
        }
        m_LocalSavePending = true;
        return false;
    }

    private bool CheckServerTime()
'@
        $changed = Replace-Exact $changed 'private bool CheckServerTime()' $saveHelper
    }
    if ($name -eq 'AssetInfoExtensions') {
        $declaration = 'public static string GetFilePathWithPixedFileTripleSlashes(this AssetInfo info)'
        $localPath = @'
private static string GetLocalFilePath(this AssetInfo info)
    {
        Uri uri;
        return Uri.TryCreate(info.FilePath, UriKind.Absolute, out uri) && uri.IsFile ? uri.LocalPath : info.FilePath;
    }

    public static string GetFilePathWithPixedFileTripleSlashes(this AssetInfo info)
'@
        $changed = Replace-Exact $changed $declaration $localPath
        $changed = Replace-Exact $changed 'info.GetFilePathWithPixedFileTripleSlashes().Replace("file:///", string.Empty)' 'info.GetLocalFilePath()' 2
        $changed = Replace-Exact $changed 'File.Delete("/private" + info.FilePath);' 'File.Delete(info.GetLocalFilePath());'
        $changed = Replace-Exact $changed 'File delete FAILED: /private' 'File delete FAILED: '
    }
    if ($name -eq 'UICamera') {
        $changed = Replace-Exact $changed 'Cursor.visible = true;' 'Cursor.visible = !EpicPort.Input.PortInput.ConsoleNavigation;'
        $changed = Replace-Exact $changed 'Input.GetAxis(axis)' 'EpicPort.Input.PortInput.GetAxis(axis)'
        $changed = Replace-Exact $changed 'if ((useKeyboard || useController) && !disableController && !ignoreControllerInput)' 'if ((useKeyboard || useController) && !disableController && !ignoreControllerInput && !EpicPort.Input.PortInput.ConsoleNavigation && !EpicPort.Input.PortInput.ControllerActive && !EpicPort.Input.PortInput.BackPressed)'
        $changed = Replace-Exact $changed 'if (currentTouch.clickNotification != 0 && currentTouch.pressed == currentTouch.current)' 'if (!EpicPort.Input.PortInput.CancelledThisFrame && currentTouch.clickNotification != 0 && currentTouch.pressed == currentTouch.current)'
        $changed = Replace-Exact $changed 'else if (currentTouch.dragStarted)' 'else if (currentTouch.dragStarted && !EpicPort.Input.PortInput.CancelledThisFrame)'
    }
    if ($name -in @('CharacterControllerBattleGround','ConsumableBattleButtonController','RageMeterController')) {
        # Use each original release method's existing miss/cancel cleanup; never
        # resolve an attack, consumable, or rage target during a cancelled gesture.
        $changed = Replace-Exact $changed 'if (!Physics.Raycast(ray, out hitInfo, 10000f,' 'if (EpicPort.Input.PortInput.CancelledThisFrame || !Physics.Raycast(ray, out hitInfo, 10000f,'
    }
    $target = Join-Path $Destination $relative
    $current = [IO.File]::ReadAllText($target)
    $sourceHash = (Get-FileHash -LiteralPath (Join-Path $Source $relative) -Algorithm SHA256).Hash
    if ($current -cne $baseline -and $current -cne $changed) {
        $previous = $previousPatches[$relative]
        $ownedPrevious = $previous -and $previous.SourceSHA256 -eq $sourceHash -and $previous.PatchedSHA256 -eq (Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash
        if (!$ownedPrevious) { throw "Working copy has other edits; refusing to overwrite: $relative" }
    }
    $pending.Add([pscustomobject]@{Path=$target; Text=$changed})
    $manifest.Add([pscustomobject]@{Path=$relative; SourceSHA256=$sourceHash})
}
$assetsRelative = 'Assets\Scripts\Patch\AssetsServiceLocalImpl.cs'
$assetsBase = [IO.File]::ReadAllText((Join-Path $Source $assetsRelative))
$assetsChanged = Replace-Exact $assetsBase 'throw new NotImplementedException();' 'return this;'
$assetsChanged = Replace-Exact $assetsChanged 'if (assetInfoFor != null && assetInfoFor.Hash == metadataDict[key].Hash)' 'if (assetInfoFor != null && assetInfoFor.Hash == metadataDict[key].Hash && File.Exists(assetInfoFor.FilePath))'
$errorLog = 'DebugLog.Error("[AssetsServiceLocalImpl] Loading assets metadata error (code " + error + ") for: " + string.Join(",", fileList));'
$assetsChanged = Replace-Exact $assetsChanged $errorLog ($errorLog + "`n            onError(fileList, error);")
$resultLine = 'Dictionary<string, AssetInfo> result = obj.ToABhAssetInfos();'
$missingCheck = @'
        string[] missing = files.Where(file => !result.ContainsKey(file)).ToArray();
        if (missing.Length > 0)
        {
            onError(missing, 2);
            return;
        }
'@
$assetsChanged = Replace-Exact $assetsChanged $resultLine ($resultLine + "`n" + $missingCheck)
$cachedLog = 'DebugLog.Log("[AssetsServiceLocalImpl] LoadAllNewAssets: No new assets found which must be loaded.");'
$assetsChanged = Replace-Exact $assetsChanged $cachedLog ($cachedLog + "`n            onSuccess(new Dictionary<string, string>());")
# The callback means changed balancing; fixed offline data must not restart every map entry.
$assetsTarget = Join-Path $Destination $assetsRelative
$assetsCurrent = [IO.File]::ReadAllText($assetsTarget)
if ($assetsCurrent -cne $assetsBase -and $assetsCurrent -cne $assetsChanged) {
    $previous = $previousPatches[$assetsRelative]
    $ownedPrevious = $previous -and $previous.SourceSHA256 -eq (Get-FileHash -LiteralPath (Join-Path $Source $assetsRelative) -Algorithm SHA256).Hash -and $previous.PatchedSHA256 -eq (Get-FileHash -LiteralPath $assetsTarget -Algorithm SHA256).Hash
    if (!$ownedPrevious) { throw 'Local asset service has other edits; refusing to overwrite.' }
}
$pending.Add([pscustomobject]@{Path=$assetsTarget; Text=$assetsChanged})
$manifest.Add([pscustomobject]@{Path=$assetsRelative; SourceSHA256=(Get-FileHash -LiteralPath (Join-Path $Source $assetsRelative) -Algorithm SHA256).Hash})
$inputRelative = 'ProjectSettings\InputManager.asset'
$inputBase = [IO.File]::ReadAllText((Join-Path $Source $inputRelative))
$inputChanged = $inputBase
foreach ($axis in @(@('EpicPort Cursor X',0,0,1),@('EpicPort Cursor Y',1,1,1))) {
    $entry = @"
  - serializedVersion: 3
    m_Name: $($axis[0])
    descriptiveName:
    descriptiveNegativeName:
    negativeButton:
    positiveButton:
    altNegativeButton:
    altPositiveButton:
    gravity: 0
    dead: 0
    sensitivity: 1
    snap: 0
    invert: $($axis[2])
    type: 2
    axis: $($axis[1])
    joyNum: $($axis[3])
"@
    $inputChanged = $inputChanged.TrimEnd() + "`n" + $entry + "`n"
}
$inputTarget = Join-Path $Destination $inputRelative
$inputCurrent = [IO.File]::ReadAllText($inputTarget)
if ($inputCurrent.Replace("`r`n", "`n") -cne $inputBase.Replace("`r`n", "`n") -and $inputCurrent.Replace("`r`n", "`n") -cne $inputChanged.Replace("`r`n", "`n")) { throw 'InputManager has other edits; refusing to overwrite.' }
$pending.Add([pscustomobject]@{Path=$inputTarget; Text=$inputChanged})
$manifest.Add([pscustomobject]@{Path=$inputRelative; SourceSHA256=(Get-FileHash -LiteralPath (Join-Path $Source $inputRelative) -Algorithm SHA256).Hash})
$settingsRelative = 'ProjectSettings\ProjectSettings.asset'
$settingsBase = [IO.File]::ReadAllText((Join-Path $Source $settingsRelative))
# Editor play mode must also use the lab identity, before a desktop build exists.
$settingsChanged = Replace-Exact $settingsBase '  companyName: Rovio Entertainment Ltd.' '  companyName: PS4PortLab'
$settingsChanged = Replace-Exact $settingsChanged '  productName: EpicPC' '  productName: EpicPortLab'
$settingsTarget = Join-Path $Destination $settingsRelative
$settingsCurrent = [IO.File]::ReadAllText($settingsTarget)
if ($settingsCurrent -cne $settingsBase -and $settingsCurrent -cne $settingsChanged) { throw 'Player settings have other edits; refusing to overwrite.' }
$pending.Add([pscustomobject]@{Path=$settingsTarget; Text=$settingsChanged})
$manifest.Add([pscustomobject]@{Path=$settingsRelative; SourceSHA256=(Get-FileHash -LiteralPath (Join-Path $Source $settingsRelative) -Algorithm SHA256).Hash})
# These optional packages fail in the pinned editor and have no consumers in this offline reference.
$packageRelative = 'Packages\manifest.json'
$packageBase = [IO.File]::ReadAllText((Join-Path $Source $packageRelative))
$packageChanged = Replace-Exact $packageBase '    "com.unity.ads": "3.7.5",' ''
$packageChanged = Replace-Exact $packageChanged '    "com.unity.shadergraph": "12.1.7",' ''
$dependencies = ($packageChanged | ConvertFrom-Json).dependencies
$lockRelative = 'Packages\packages-lock.json'
$lockBase = [IO.File]::ReadAllText((Join-Path $Source $lockRelative))
$lockObject = $lockBase | ConvertFrom-Json
$depths = @{}
$queue = [Collections.Generic.Queue[string]]::new()
foreach ($dependency in $dependencies.PSObject.Properties) { $depths[$dependency.Name] = 0; $queue.Enqueue($dependency.Name) }
while ($queue.Count) {
    $packageName = $queue.Dequeue()
    $locked = $lockObject.dependencies.PSObject.Properties[$packageName]
    if (!$locked) { throw "Missing locked dependency: $packageName" }
    foreach ($dependency in $locked.Value.dependencies.PSObject.Properties) {
        if (!$depths.ContainsKey($dependency.Name)) {
            $depths[$dependency.Name] = $depths[$packageName] + 1
            $queue.Enqueue($dependency.Name)
        }
    }
}
foreach ($locked in @($lockObject.dependencies.PSObject.Properties)) {
    if (!$depths.ContainsKey($locked.Name)) { $lockObject.dependencies.PSObject.Properties.Remove($locked.Name) }
    else { $locked.Value.depth = $depths[$locked.Name] }
}
$lockChanged = ($lockObject | ConvertTo-Json -Depth 30) + "`n"
foreach ($packagePatch in @(
    [pscustomobject]@{Relative=$packageRelative; Baseline=$packageBase; Changed=$packageChanged},
    [pscustomobject]@{Relative=$lockRelative; Baseline=$lockBase; Changed=$lockChanged}
)) {
    $packageTarget = Join-Path $Destination $packagePatch.Relative
    $packageCurrent = [IO.File]::ReadAllText($packageTarget)
    if ($packageCurrent -cne $packagePatch.Baseline -and $packageCurrent -cne $packagePatch.Changed) {
        throw ('Package file has other edits; refusing to overwrite: ' + $packagePatch.Relative)
    }
    $pending.Add([pscustomobject]@{Path=$packageTarget; Text=$packagePatch.Changed})
    $manifest.Add([pscustomobject]@{Path=$packagePatch.Relative; SourceSHA256=(Get-FileHash -LiteralPath (Join-Path $Source $packagePatch.Relative) -Algorithm SHA256).Hash})
}
# Every source transformation is validated before any original file is written.
if (!(Test-Path -LiteralPath $Python -PathType Leaf)) { throw 'Python is missing; pass -Python with the installed interpreter path.' }
$localizationReport = Join-Path $root 'Reports\localization-repair.json'
& $Python (Join-Path $root 'Tools\Repair-LocalizationFraming.py') $Source $Destination $localizationReport
if ($LASTEXITCODE -ne 0) { throw 'Localization framing validation/repair failed; no C# source changes were applied.' }
foreach ($repair in (Get-Content -LiteralPath $localizationReport -Raw | ConvertFrom-Json)) {
    $manifest.Add([pscustomobject]@{Path=$repair.Path; SourceSHA256=$repair.SourceSHA256})
}
$fontReport = Join-Path $root 'Reports\font-resources.json'
& $Python (Join-Path $root 'Tools\Prepare-FontResources.py') $Source $Destination $fontReport
if ($LASTEXITCODE -ne 0) { throw 'Derived font validation/preparation failed; no C# source changes were applied.' }
foreach ($item in $pending) { [IO.File]::WriteAllText($item.Path, $item.Text, [Text.UTF8Encoding]::new($false)) }
$overlay = Join-Path $root 'PortOverlay'
foreach ($file in Get-ChildItem -LiteralPath $overlay -Recurse -File) {
    $relative = $file.FullName.Substring($overlay.Length + 1)
    $target = Join-Path $Destination $relative
    [IO.Directory]::CreateDirectory((Split-Path $target -Parent)) | Out-Null
    Copy-Item -LiteralPath $file.FullName -Destination $target -Force
}
foreach ($entry in $manifest) {
    $entry | Add-Member -NotePropertyName PatchedSHA256 -NotePropertyValue (Get-FileHash -LiteralPath (Join-Path $Destination $entry.Path) -Algorithm SHA256).Hash
}
[IO.Directory]::CreateDirectory((Join-Path $root 'Reports')) | Out-Null
$manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $root 'Reports\patch-manifest.json') -Encoding utf8
Write-Output "Prepared $Destination; $($manifest.Count) existing files adapted. Reference unchanged."
