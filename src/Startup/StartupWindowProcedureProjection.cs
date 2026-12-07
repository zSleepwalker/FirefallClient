namespace Firefall.Reconstruction.Startup;

public enum StartupWindowProcedurePath
{
    Unmodeled,
    DestroyReturnsZero,
    CloseCallsIndirectCallback
}

public readonly record struct StartupWindowProcedurePlan(
    uint Message,
    StartupWindowProcedurePath Path,
    bool CloseRouteIncludesIndirectCall,
    uint? CloseCallbackSlotAddress,
    uint? ReturnEax,
    bool? CloseCallbackSlotEqualsHelperField);

/// <summary>
/// Projects the statically documented WM_CLOSE and WM_DESTROY routes at
/// raw E52D40. This models control flow only; it does not invoke callbacks,
/// read process memory, or establish that the helper's window-data store worked.
/// </summary>
public static class StartupWindowProcedureProjection
{
    public const uint EntryRawFileOffset = 0x00E52D40;
    public const uint EntryVirtualAddress = 0x01253940;
    public const uint MessageIndexTableRawFileOffset = 0x00E5371C;
    public const uint TargetTableRawFileOffset = 0x00E53708;
    public const uint DestroyTargetRawFileOffset = 0x00E52FEC;
    public const uint CloseTargetRawFileOffset = 0x00E52E94;
    public const uint CommonDefWindowProcRawFileOffset = 0x00E535C2;

    public const uint WmDestroy = 2;
    public const uint WmClose = 0x10;
    public const int WindowLongIndex = -21;
    public const uint WindowDataOffset = 0xB8;
    public const uint CloseCallbackOffset = 0x50;
    public const uint HelperCallbackFieldOffset = 0x108;

    /// <param name="message">The message value whose statically identified route is projected.</param>
    /// <param name="retrievedWindowData">
    /// Optional value returned by GetWindowLongA(-21), used as EDI by the close route.
    /// Supplying it does not establish that it came from the helper's store.
    /// </param>
    /// <param name="helperEngineThis">
    /// Optional engine this-pointer used by the normal helper setup path. Comparing
    /// addresses does not establish store provenance, window identity, or absence
    /// of intervening mutation.
    /// </param>
    /// <param name="closeCallbackHasNormalContinuation">
    /// Selects the statically documented normal continuation after the unresolved
    /// indirect call. This is a path choice, not evidence of runtime execution.
    /// </param>
    public static StartupWindowProcedurePlan Project(
        uint message,
        uint? retrievedWindowData = null,
        uint? helperEngineThis = null,
        bool closeCallbackHasNormalContinuation = false)
    {
        if (message == WmDestroy)
        {
            return new(
                message,
                StartupWindowProcedurePath.DestroyReturnsZero,
                CloseRouteIncludesIndirectCall: false,
                CloseCallbackSlotAddress: null,
                ReturnEax: 0,
                CloseCallbackSlotEqualsHelperField: null);
        }

        if (message != WmClose)
        {
            return new(
                message,
                StartupWindowProcedurePath.Unmodeled,
                CloseRouteIncludesIndirectCall: false,
                CloseCallbackSlotAddress: null,
                ReturnEax: null,
                CloseCallbackSlotEqualsHelperField: null);
        }

        uint? callbackSlotAddress = retrievedWindowData is uint windowData
            ? unchecked(windowData + CloseCallbackOffset)
            : null;
        bool? slotEqualsHelperField =
            callbackSlotAddress is uint slotAddress
            && helperEngineThis is uint engineThis
                ? slotAddress
                    == unchecked(engineThis + HelperCallbackFieldOffset)
                : null;

        return new(
            message,
            StartupWindowProcedurePath.CloseCallsIndirectCallback,
            CloseRouteIncludesIndirectCall: true,
            CloseCallbackSlotAddress: callbackSlotAddress,
            ReturnEax: closeCallbackHasNormalContinuation ? 1u : null,
            CloseCallbackSlotEqualsHelperField: slotEqualsHelperField);
    }
}
