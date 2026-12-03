using Firefall.Reconstruction.Startup;

internal static class StructuredChatCase12Checks
{
    public static void Run(Action<string, bool> check)
    {
        check("Structured chat case12 preserves owner layout, equality, initialization, and notification evidence",
            StructuredChatMessageNativeLayout.Case12OwnerCollectionOffset == 0x1FC
            && StructuredChatMessageNativeLayout.Case12OwnerNodeKeyOffset == 0x10
            && StructuredChatMessageNativeLayout.Case12OwnerNodeValueOffset == 0x18
            && StructuredChatMessageNativeLayout.Case12OwnerKeyCountFileOffset == 0x6F6600
            && StructuredChatMessageNativeLayout.Case12OwnerFindOrCreateFileOffset == 0x6F6420
            && StructuredChatMessageNativeLayout.Case12OwnerEmptyMapInitializationFileOffset == 0x6F7F00
            && StructuredChatMessageNativeLayout.Case12MapEqualsFileOffset == 0x6FE010
            && StructuredChatMessageNativeLayout.Case12ChatIdField == "chatId"
            && StructuredChatMessageNativeLayout.Case12EntityIdField == "entityId");

        foreach (uint decodedEntryCount in new uint[] { 0, 1, 255, 256, uint.MaxValue })
        {
            CheckUpdate($"empty-owner notification gate handles decoded count {decodedEntryCount}",
                ownerKeyPresent: false, ownerCollectionCount: 0, decodedEntryCount,
                mapsEqual: false, compare: false, assign: true, notify: decodedEntryCount != 0);
            foreach (bool mapsEqual in new[] { false, true })
            {
                CheckUpdate($"present-key equality handles decoded count {decodedEntryCount}, equal={mapsEqual}",
                    ownerKeyPresent: true, ownerCollectionCount: 1, decodedEntryCount,
                    mapsEqual, compare: true, assign: !mapsEqual, notify: !mapsEqual);
            }
        }

        CheckUpdate("empty owner collection and empty decoded map assign without comparison or notification",
            ownerKeyPresent: false, ownerCollectionCount: 0, decodedEntryCount: 0,
            mapsEqual: true, compare: false, assign: true, notify: false);
        CheckUpdate("empty owner collection and nonempty decoded map assign and notify",
            ownerKeyPresent: false, ownerCollectionCount: 0, decodedEntryCount: 1,
            mapsEqual: false, compare: false, assign: true, notify: true);
        CheckUpdate("nonempty owner collection with absent key and empty map skips assignment despite mapsEqual=false",
            ownerKeyPresent: false, ownerCollectionCount: 1, decodedEntryCount: 0,
            mapsEqual: false, compare: true, assign: false, notify: false);
        CheckUpdate("nonempty owner collection with absent key and nonempty map assigns despite mapsEqual=true",
            ownerKeyPresent: false, ownerCollectionCount: 1, decodedEntryCount: 1,
            mapsEqual: true, compare: true, assign: true, notify: true);
        CheckUpdate("present key compares equal maps and suppresses assignment and notification",
            ownerKeyPresent: true, ownerCollectionCount: 1, decodedEntryCount: 0,
            mapsEqual: true, compare: true, assign: false, notify: false);
        CheckUpdate("present key assigns and notifies for a different map",
            ownerKeyPresent: true, ownerCollectionCount: 1, decodedEntryCount: 1,
            mapsEqual: false, compare: true, assign: true, notify: true);

        bool rejectedInconsistentObservations = false;
        try
        {
            _ = StructuredChatMessageNativeLayout.CaptureCase12MapUpdate(
                ownerKeyPresent: true, ownerCollectionCount: 0,
                decodedOuterEntryCount: 0, mapsEqual: true);
        }
        catch (ArgumentException exception)
        {
            rejectedInconsistentObservations = exception.ParamName == "ownerCollectionCount";
        }
        check("case12 rejects a present key with a zero total owner count",
            rejectedInconsistentObservations);

#pragma warning disable CS0618
        StructuredChatMapUpdateSnapshot legacyAbsent =
            StructuredChatMessageNativeLayout.CaptureCase12MapUpdate(
                ownerKeyPresent: false, decodedOuterEntryCount: 0, mapsEqual: true);
        StructuredChatMapUpdateSnapshot legacyPresent =
            StructuredChatMessageNativeLayout.CaptureCase12MapUpdate(
                ownerKeyPresent: true, decodedOuterEntryCount: 0, mapsEqual: true);
#pragma warning restore CS0618
        check("legacy case12 overload preserves its documented key-presence count assumption",
            !legacyAbsent.CompareExistingMap
            && legacyAbsent.AssignDecodedMap
            && legacyAbsent.EventCode is null
            && legacyPresent.CompareExistingMap
            && !legacyPresent.AssignDecodedMap
            && legacyPresent.EventCode is null);

        void CheckUpdate(
            string name,
            bool ownerKeyPresent,
            uint ownerCollectionCount,
            uint decodedEntryCount,
            bool mapsEqual,
            bool compare,
            bool assign,
            bool notify)
        {
            StructuredChatMapUpdateSnapshot update =
                StructuredChatMessageNativeLayout.CaptureCase12MapUpdate(
                    ownerKeyPresent, ownerCollectionCount, decodedEntryCount, mapsEqual);
            check($"Structured chat case12: {name}",
                update.CompareExistingMap == compare
                && update.AssignDecodedMap == assign
                && update.EventCode == (notify ? 268 : (int?)null));
        }
    }
}
