#region "copyright"

/*
    Copyright Dale Ghent <daleg@elemental.org>

    This Source Code Form is subject to the terms of the Mozilla Public
    License, v. 2.0. If a copy of the MPL was not distributed with this
    file, You can obtain one at http://mozilla.org/MPL/2.0/
*/

#endregion "copyright"

using DaleGhent.NINA.PrometheusExporter.Interfaces;
using DaleGhent.NINA.PrometheusExporter.Prometheus;
using NINA.Core.Interfaces;
using NINA.Core.Utility;
using NINA.Equipment.Equipment.MyGuider;
using NINA.Equipment.Interfaces.Mediator;
using System;
using System.Threading.Tasks;

namespace DaleGhent.NINA.PrometheusExporter.Stream {

    public partial class GuidingData : IDisposable, IGuiderConsumer {
        private readonly IPrometheusExporterOptions options;
        private readonly IGuiderMediator guiderMediator;

        public GuidingData(IPrometheusExporterOptions options, IGuiderMediator guiderMediator) {
            this.options = options;
            this.guiderMediator = guiderMediator;

            this.guiderMediator.RegisterConsumer(this);

            this.guiderMediator.Connected += OnConnected;
            this.guiderMediator.Disconnected += OnDisconnected;

            this.guiderMediator.GuideEvent += OnGuideEvent;
            this.guiderMediator.GuidingStarted += OnGuidingStarted;
            this.guiderMediator.GuidingStopped += OnGuidingStopped;
            this.guiderMediator.AfterDither += OnAfterDither;
        }

        private void SendGuideData(IGuideStep guideStep) {
            if (!Utilities.Utilities.ConfigCheck(this.options)) return;
            if (!GuiderInfo.Connected) { return; }

            try {
                var labels = GetLabels(GuiderInfo.Name);

                // RMS metrics - arcseconds
                double valueDouble = double.IsNaN(GuiderInfo.RMSError.Dec.Arcseconds) ? 0d : GuiderInfo.RMSError.Dec.Arcseconds;
                MetricsRegistry.GuiderRmsDecArcsec.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(GuiderInfo.RMSError.RA.Arcseconds) ? 0d : GuiderInfo.RMSError.RA.Arcseconds;
                MetricsRegistry.GuiderRmsRaArcsec.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(GuiderInfo.RMSError.Total.Arcseconds) ? 0d : GuiderInfo.RMSError.Total.Arcseconds;
                MetricsRegistry.GuiderRmsArcsec.WithLabels(labels).Set(valueDouble);

                // RMS metrics - pixels
                valueDouble = double.IsNaN(GuiderInfo.RMSError.Dec.Pixel) ? 0d : GuiderInfo.RMSError.Dec.Pixel;
                MetricsRegistry.GuiderRmsDecPixel.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(GuiderInfo.RMSError.RA.Pixel) ? 0d : GuiderInfo.RMSError.RA.Pixel;
                MetricsRegistry.GuiderRmsRaPixel.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(GuiderInfo.RMSError.Total.Pixel) ? 0d : GuiderInfo.RMSError.Total.Pixel;
                MetricsRegistry.GuiderRmsPixel.WithLabels(labels).Set(valueDouble);

                // Peak RMS metrics - arcseconds
                double rmsPeakRA = 0d;
                double rmsPeakDec = 0d;
                double rmsPeakTotal = 0d;

                if (!double.IsNaN(GuiderInfo.RMSError.PeakRA.Arcseconds) && !double.IsNaN(GuiderInfo.RMSError.PeakDec.Arcseconds)) {
                    rmsPeakRA = GuiderInfo.RMSError.PeakRA.Arcseconds;
                    rmsPeakDec = GuiderInfo.RMSError.PeakDec.Arcseconds;
                    rmsPeakTotal = Math.Sqrt(Math.Pow(rmsPeakRA, 2) + Math.Pow(rmsPeakDec, 2));
                }

                MetricsRegistry.GuiderRmsPeakRaArcsec.WithLabels(labels).Set(rmsPeakRA);
                MetricsRegistry.GuiderRmsPeakDecArcsec.WithLabels(labels).Set(rmsPeakDec);
                MetricsRegistry.GuiderRmsPeakArcsec.WithLabels(labels).Set(rmsPeakTotal);

                // Peak RMS metrics - pixels
                rmsPeakRA = 0d;
                rmsPeakDec = 0d;
                rmsPeakTotal = 0d;

                if (!double.IsNaN(GuiderInfo.RMSError.PeakRA.Pixel) && !double.IsNaN(GuiderInfo.RMSError.PeakDec.Pixel)) {
                    rmsPeakRA = GuiderInfo.RMSError.PeakRA.Pixel;
                    rmsPeakDec = GuiderInfo.RMSError.PeakDec.Pixel;
                    rmsPeakTotal = Math.Sqrt(Math.Pow(rmsPeakRA, 2) + Math.Pow(rmsPeakDec, 2));
                }

                MetricsRegistry.GuiderRmsPeakRaPixel.WithLabels(labels).Set(rmsPeakRA);
                MetricsRegistry.GuiderRmsPeakDecPixel.WithLabels(labels).Set(rmsPeakDec);
                MetricsRegistry.GuiderRmsPeakPixel.WithLabels(labels).Set(rmsPeakTotal);

            } catch (Exception ex) {
                Logger.Error($"Failed to update guider metrics: {ex.Message}");
            }
        }

        private string[] GetLabels(string deviceName) {
            return new[] {
                options.TagEquipmentName ? deviceName : "",
                options.TagProfileName ? options.ProfileName : "",
                options.TagHostname ? options.Hostname : ""
            };
        }

        public void OnGuideEvent(object sender, IGuideStep guideStep) {
            SendGuideData(guideStep);
        }

        private Task OnConnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "guider_connected",
                    "guider",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record guider connected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDisconnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "guider_disconnected",
                    "guider",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record guider disconnected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnAfterDither(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "guider_dither",
                    "guider",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record guider dither event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnGuidingStarted(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "guider_guiding_started",
                    "guider",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record guiding started event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnGuidingStopped(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "guider_guiding_stopped",
                    "guider",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record guiding stopped event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private GuiderInfo GuiderInfo { get; set; }

        public void UpdateDeviceInfo(GuiderInfo deviceInfo) {
            GuiderInfo = deviceInfo;
        }

        public void Dispose() {
            guiderMediator.Connected -= OnConnected;
            guiderMediator.Disconnected -= OnDisconnected;

            guiderMediator.GuideEvent -= OnGuideEvent;
            guiderMediator.GuidingStarted -= OnGuidingStarted;
            guiderMediator.GuidingStopped -= OnGuidingStopped;
            guiderMediator.AfterDither -= OnAfterDither;

            guiderMediator.RemoveConsumer(this);
            GC.SuppressFinalize(this);
        }
    }
}
