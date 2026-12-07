using Firefall.Reconstruction.Startup;

internal static class StartupWindowProcedureChecks
{
    public static void Run(Action<string, bool> check)
    {
        StartupWindowProcedurePlan destroy =
            StartupWindowProcedureProjection.Project(StartupWindowProcedureProjection.WmDestroy);
        check("WM_DESTROY selects its zero-return route without a callback",
            destroy.Path == StartupWindowProcedurePath.DestroyReturnsZero
            && destroy.ReturnEax == 0
            && !destroy.CloseRouteIncludesIndirectCall
            && destroy.CloseCallbackSlotAddress is null);

        StartupWindowProcedurePlan closeWithoutCapture =
            StartupWindowProcedureProjection.Project(StartupWindowProcedureProjection.WmClose);
        StartupWindowProcedurePlan closeWithCapturedWindowData =
            StartupWindowProcedureProjection.Project(
                StartupWindowProcedureProjection.WmClose,
                retrievedWindowData: 0x10203040);
        check("The WM_CLOSE route includes an unresolved indirect call and computes only its slot address from captured EDI",
            closeWithoutCapture.Path == StartupWindowProcedurePath.CloseCallsIndirectCallback
            && closeWithoutCapture.CloseRouteIncludesIndirectCall
            && closeWithoutCapture.CloseCallbackSlotAddress is null
            && closeWithoutCapture.ReturnEax is null
            && closeWithCapturedWindowData.CloseCallbackSlotAddress == 0x10203090
            && closeWithCapturedWindowData.ReturnEax is null);

        StartupWindowProcedurePlan normalContinuation =
            StartupWindowProcedureProjection.Project(
                StartupWindowProcedureProjection.WmClose,
                retrievedWindowData: 0x10203040,
                closeCallbackHasNormalContinuation: true);
        check("The WM_CLOSE normal continuation returns one without assigning a callback target",
            normalContinuation.ReturnEax == 1
            && normalContinuation.CloseRouteIncludesIndirectCall
            && normalContinuation.CloseCallbackSlotAddress == 0x10203090);

        StartupWindowProcedurePlan helperAlias =
            StartupWindowProcedureProjection.Project(
                StartupWindowProcedureProjection.WmClose,
                retrievedWindowData: 0x203040B8,
                helperEngineThis: 0x20304000);
        StartupWindowProcedurePlan unknownWindowData =
            StartupWindowProcedureProjection.Project(
                StartupWindowProcedureProjection.WmClose,
                helperEngineThis: 0x20304000);
        StartupWindowProcedurePlan differentWindowData =
            StartupWindowProcedureProjection.Project(
                StartupWindowProcedureProjection.WmClose,
                retrievedWindowData: 0x203040B9,
                helperEngineThis: 0x20304000);
        check("The slot address comparison is independent of SetWindowLongA provenance",
            helperAlias.CloseCallbackSlotAddress == 0x20304108
            && helperAlias.CloseCallbackSlotEqualsHelperField == true
            && unknownWindowData.CloseCallbackSlotEqualsHelperField is null
            && differentWindowData.CloseCallbackSlotEqualsHelperField == false);

        StartupWindowProcedurePlan activateApplication =
            StartupWindowProcedureProjection.Project(0x1C, closeCallbackHasNormalContinuation: true);
        StartupWindowProcedurePlan otherMessage =
            StartupWindowProcedureProjection.Project(0x1234);
        check("WM_ACTIVATEAPP and other messages remain unmodeled instead of being assigned to a common path",
            activateApplication.Path == StartupWindowProcedurePath.Unmodeled
            && activateApplication.ReturnEax is null
            && !activateApplication.CloseRouteIncludesIndirectCall
            && activateApplication.CloseCallbackSlotAddress is null
            && otherMessage.Path == StartupWindowProcedurePath.Unmodeled
            && otherMessage.ReturnEax is null);

        StartupWindowProcedurePlan wrappedSlot =
            StartupWindowProcedureProjection.Project(
                StartupWindowProcedureProjection.WmClose,
                retrievedWindowData: uint.MaxValue - 0x4F);
        check("The projected callback slot uses 32-bit address arithmetic",
            wrappedSlot.CloseCallbackSlotAddress == 0);
    }
}
