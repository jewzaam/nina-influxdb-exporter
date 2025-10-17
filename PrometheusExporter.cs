#region "copyright"

/*
    Copyright Dale Ghent <daleg@elemental.org>

    This Source Code Form is subject to the terms of the Mozilla Public
    License, v. 2.0. If a copy of the MPL was not distributed with this
    file, You can obtain one at http://mozilla.org/MPL/2.0/
*/

#endregion "copyright"

using DaleGhent.NINA.PrometheusExporter.Prometheus;
using DaleGhent.NINA.PrometheusExporter.Stream;
using NINA.Core.Utility;
using NINA.Equipment.Interfaces.Mediator;
using NINA.Plugin;
using NINA.Plugin.Interfaces;
using NINA.Profile.Interfaces;
using NINA.WPF.Base.Interfaces.Mediator;
using System;
using System.ComponentModel.Composition;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Settings = DaleGhent.NINA.PrometheusExporter.Properties.Settings;

namespace DaleGhent.NINA.PrometheusExporter {

    [Export(typeof(IPluginManifest))]
    public class PrometheusExporter : PluginBase {
        public readonly CancellationTokenSource cts;
        private HttpMetricsServer metricsServer;

        [ImportingConstructor]
        public PrometheusExporter(IProfileService profileService,
                                IImageSaveMediator imageSaveMediator,
                                ICameraMediator cameraMediator,
                                IDomeMediator domeMediator,
                                IFilterWheelMediator filterWheelMediator,
                                IFlatDeviceMediator flatDeviceMediator,
                                IFocuserMediator focuserMediator,
                                IGuiderMediator guiderMediator,
                                IRotatorMediator rotatorMediator,
                                ISafetyMonitorMediator safetyMonitorMediator,
                                ISwitchMediator switchMediator,
                                ITelescopeMediator telescopeMediator,
                                IWeatherDataMediator weatherDataMediator) {
            if (Settings.Default.UpgradeSettings) {
                Settings.Default.Upgrade();
                Settings.Default.UpgradeSettings = false;
                CoreUtil.SaveSettings(Settings.Default);
            }

            cts = new();

            PrometheusExporterOptions ??= new(profileService);

            CameraData ??= new(PrometheusExporterOptions, cameraMediator);
            DomeData ??= new(PrometheusExporterOptions, domeMediator);
            FilterWheelData ??= new(PrometheusExporterOptions, filterWheelMediator);
            FlatDeviceData ??= new(PrometheusExporterOptions, flatDeviceMediator);
            FocuserData ??= new(PrometheusExporterOptions, focuserMediator);
            GuidingData ??= new(PrometheusExporterOptions, guiderMediator);
            MountData ??= new(PrometheusExporterOptions, telescopeMediator);
            RotatorData ??= new(PrometheusExporterOptions, rotatorMediator);
            SafetyMonitorData ??= new(PrometheusExporterOptions, safetyMonitorMediator);
            SwitchData ??= new(PrometheusExporterOptions, switchMediator);
            WeatherData ??= new(PrometheusExporterOptions, weatherDataMediator);
            ImageMetadata ??= new(PrometheusExporterOptions, imageSaveMediator);
            MiscData ??= new(PrometheusExporterOptions, profileService);
        }

        public override async Task Initialize() {
            try {
                // Set plugin version info
                var version = Assembly.GetExecutingAssembly().GetName().Version;
                MetricsRegistry.PluginInfo.WithLabels(version.ToString()).Set(1);

                // Start HTTP metrics server
                metricsServer = new HttpMetricsServer(PrometheusExporterOptions.HttpPort);
                await metricsServer.Start(cts.Token);

                // Start periodic data collection
                _ = Task.Run(() => MiscData.Run(cts.Token));
            } catch (Exception ex) {
                Logger.Error($"Failed to initialize Prometheus exporter: {ex.Message}");
            }
        }

        public override Task Teardown() {
            cts.Cancel();

            metricsServer?.Stop();
            metricsServer?.Dispose();

            PrometheusExporterOptions.RemoveProfileHandler();
            CameraData.Dispose();
            DomeData?.Dispose();
            FilterWheelData.Dispose();
            FlatDeviceData.Dispose();
            FocuserData.Dispose();
            GuidingData.Dispose();
            MountData.Dispose();
            RotatorData.Dispose();
            SafetyMonitorData.Dispose();
            SwitchData.Dispose();
            WeatherData.Dispose();

            MiscData.Dispose();
            ImageMetadata.Dispose();

            cts.Dispose();

            return base.Teardown();
        }

        public static PrometheusExporterOptions PrometheusExporterOptions { get; private set; }

        public CameraData CameraData { get; set; }
        public DomeData DomeData { get; set; }
        public FilterWheelData FilterWheelData { get; set; }
        public FlatDeviceData FlatDeviceData { get; set; }
        public FocuserData FocuserData { get; set; }
        public GuidingData GuidingData { get; set; }
        public MountData MountData { get; set; }
        public RotatorData RotatorData { get; set; }
        public SafetyMonitorData SafetyMonitorData { get; set; }
        public SwitchData SwitchData { get; set; }
        public WeatherData WeatherData { get; set; }
        public MiscData MiscData { get; set; }
        public ImageMetadata ImageMetadata { get; private set; }
    }
}


