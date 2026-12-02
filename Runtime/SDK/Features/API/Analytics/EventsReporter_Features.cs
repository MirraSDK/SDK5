using System.Collections.Generic;
using MirraGames.SDK.SourceGenerator;
using MirraGames.SDK.Common;
using UnityEngine.UIElements;

namespace MirraGames.SDK.Features {

#if UNITY_6000_0_OR_NEWER
    [UxmlElement]
#endif
    public partial class EventsReporter_Features : FeaturesContainer {

#if !UNITY_6000_0_OR_NEWER
        public new class UxmlFactory : UxmlFactory<EventsReporter_Features> { }
#endif

        public EventsReporter_Features() {
            SetInfo("Events Reporter", nameof(IAnalytics), nameof(EventsReporterProvider));

            CreateButton($"{nameof(IEventsReporter.Report)} event", () => {
                MirraSDK.Analytics.Report("customEvent");
            });
            CreateButton($"{nameof(IEventsReporter.Report)} event value", () => {
                MirraSDK.Analytics.Report("customEvent", "customValue");
            });
            CreateButton($"{nameof(IEventsReporter.Report)} event parameters", () => {
                MirraSDK.Analytics.Report("customEvent", new Dictionary<string, object> {
                    { "customKey1", "customValue1" },
                    { "customKey2", "customValue2" },
                    { "customKey3", "customValue3" },
                    { "customKey4", "customValue4" }
                });
            });
        }

    }

}