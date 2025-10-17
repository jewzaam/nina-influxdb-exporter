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
using NINA.Equipment.Equipment.MyFocuser;
using NINA.Equipment.Interfaces.Mediator;
using System;
using System.Threading.Tasks;

namespace DaleGhent.NINA.PrometheusExporter.Stream {

    public partial class FocuserData : IFocuserConsumer {
        private readonly IPrometheusExporterOptions options;
        private readonly IFocuserMediator focuserMediator;

        public FocuserData(IPrometheusExporterOptions options, IFocuserMediator focuserMediator) {
            this.options = options;
            this.focuserMediator = focuserMediator;
            this.focuserMediator.RegisterConsumer(this);

            this.focuserMediator.Connected += OnConnected;
            this.focuserMediator.Disconnected += OnDisconnected;
        }

        private void SendFocuserInfo() {
            if (!Utilities.Utilities.ConfigCheck(this.options)) return;
            if (!FocuserInfo.Connected) return;

            try {
                var labels = GetLabels(FocuserInfo.Name);

                double valueDouble = double.IsNaN(FocuserInfo.Temperature) ? 0d : FocuserInfo.Temperature;
                MetricsRegistry.FocuserTemperature.WithLabels(labels).Set(valueDouble);

                var valueInt = (FocuserInfo.Position < 0) ? 0 : FocuserInfo.Position;
                MetricsRegistry.FocuserPosition.WithLabels(labels).Set(valueInt);
            } catch (Exception ex) {
                Logger.Error($"Failed to update focuser metrics: {ex.Message}");
            }
        }

        private string[] GetLabels(string deviceName) {
            return new[] {
                options.TagEquipmentName ? deviceName : "",
                options.TagProfileName ? options.ProfileName : "",
                options.TagHostname ? options.Hostname : ""
            };
        }

        private FocuserInfo FocuserInfo { get; set; }

        public void UpdateDeviceInfo(FocuserInfo deviceInfo) {
            FocuserInfo = deviceInfo;
            SendFocuserInfo();
        }

        public void UpdateEndAutoFocusRun(AutoFocusInfo info) {
            try {
                var statusLabels = new[] {
                    "autofocus_completed",
                    "focuser",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(statusLabels).Inc();
                Logger.Info($"Autofocus completed on filter {info.Filter}, Position: {info.Position}, Temperature: {info.Temperature}");
            } catch (Exception ex) {
                Logger.Error($"Failed to record autofocus event: {ex.Message}");
            }
        }

        public void UpdateUserFocused(FocuserInfo info) {
        }

        private Task OnConnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "focuser_connected",
                    "focuser",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record focuser connected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDisconnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "focuser_disconnected",
                    "focuser",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record focuser disconnected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        public void Dispose() {
            focuserMediator.Connected -= OnConnected;
            focuserMediator.Disconnected -= OnDisconnected;

            focuserMediator.RemoveConsumer(this);
            GC.SuppressFinalize(this);
        }
    }
}
