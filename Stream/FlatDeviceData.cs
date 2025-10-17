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
using NINA.Core.Utility;
using NINA.Equipment.Interfaces.Mediator;
using System;
using System.Threading.Tasks;

namespace DaleGhent.NINA.PrometheusExporter.Stream {

    public partial class FlatDeviceData : IDisposable {
        private readonly IPrometheusExporterOptions options;
        private readonly IFlatDeviceMediator flatDeviceMediator;

        public FlatDeviceData(IPrometheusExporterOptions options, IFlatDeviceMediator flatDeviceMediator) {
            this.options = options;
            this.flatDeviceMediator = flatDeviceMediator;

            this.flatDeviceMediator.Connected += OnConnected;
            this.flatDeviceMediator.Disconnected += OnDisconnected;

            this.flatDeviceMediator.Opened += OnFlatCoverOpened;
            this.flatDeviceMediator.Closed += OnFlatCoverClosed;
            this.flatDeviceMediator.BrightnessChanged += OnBrightnessChanged;
            this.flatDeviceMediator.LightToggled += OnLightToggled;
        }

        private Task OnConnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "calibrator_connected",
                    "flat_device",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record flat device connected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDisconnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "calibrator_disconnected",
                    "flat_device",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record flat device disconnected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnFlatCoverOpened(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "calibrator_opened",
                    "flat_device",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record flat cover opened event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnFlatCoverClosed(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "calibrator_closed",
                    "flat_device",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record flat cover closed event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnBrightnessChanged(object sender, FlatDeviceBrightnessChangedEventArgs e) {
            try {
                var labels = new[] {
                    "calibrator_brightness",
                    "flat_device",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
                Logger.Info($"Calibrator brightness changed to {e.To}");

                // Update brightness gauge
                var deviceLabels = new[] {
                    "", // device name not readily available
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.FlatDeviceBrightness.WithLabels(deviceLabels).Set(e.To);
            } catch (Exception ex) {
                Logger.Error($"Failed to record flat device brightness change: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnLightToggled(object sender, EventArgs e) {
            try {
                var state = flatDeviceMediator.GetInfo().LocalizedLightOnState;

                var labels = new[] {
                    "calibrator_light_toggled",
                    "flat_device",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
                Logger.Info($"Calibrator light: {state}");
            } catch (Exception ex) {
                Logger.Error($"Failed to record flat device light toggle: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        public void Dispose() {
            this.flatDeviceMediator.Connected -= OnConnected;
            this.flatDeviceMediator.Disconnected -= OnDisconnected;

            this.flatDeviceMediator.Opened -= OnFlatCoverOpened;
            this.flatDeviceMediator.Closed -= OnFlatCoverClosed;
            this.flatDeviceMediator.BrightnessChanged -= OnBrightnessChanged;
            this.flatDeviceMediator.LightToggled -= OnLightToggled;

            GC.SuppressFinalize(this);
        }
    }
}
