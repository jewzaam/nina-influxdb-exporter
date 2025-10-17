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
using NINA.Equipment.Equipment.MyRotator;
using NINA.Equipment.Interfaces.Mediator;
using System;
using System.Threading.Tasks;

namespace DaleGhent.NINA.PrometheusExporter.Stream {

    public partial class RotatorData : IDisposable, IRotatorConsumer {
        private readonly IPrometheusExporterOptions options;
        private readonly IRotatorMediator rotatorMediator;

        public RotatorData(IPrometheusExporterOptions options, IRotatorMediator rotatorMediator) {
            this.options = options;
            this.rotatorMediator = rotatorMediator;
            this.rotatorMediator.RegisterConsumer(this);

            this.rotatorMediator.Connected += OnConnected;
            this.rotatorMediator.Disconnected += OnDisconnected;

            this.rotatorMediator.Moved += OnRotatorMoved;
        }

        private void SendRotatorInfo() {
            if (!Utilities.Utilities.ConfigCheck(this.options)) return;
            if (!RotatorInfo.Connected) return;

            try {
                var labels = GetLabels(RotatorInfo.Name);
                float valueFloat;

                valueFloat = float.IsNaN(RotatorInfo.MechanicalPosition) ? 0f : RotatorInfo.MechanicalPosition;
                MetricsRegistry.RotatorMechanicalAngle.WithLabels(labels).Set(valueFloat);

                valueFloat = float.IsNaN(RotatorInfo.Position) ? 0f : RotatorInfo.Position;
                MetricsRegistry.RotatorAngle.WithLabels(labels).Set(valueFloat);
            } catch (Exception ex) {
                Logger.Error($"Failed to update rotator metrics: {ex.Message}");
            }
        }

        private string[] GetLabels(string deviceName) {
            return new[] {
                options.TagEquipmentName ? deviceName : "",
                options.TagProfileName ? options.ProfileName : "",
                options.TagHostname ? options.Hostname : ""
            };
        }

        private RotatorInfo RotatorInfo { get; set; }

        public void UpdateDeviceInfo(RotatorInfo deviceInfo) {
            RotatorInfo = deviceInfo;
            SendRotatorInfo();
        }

        private Task OnConnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "rotator_connected",
                    "rotator",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record rotator connected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDisconnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "rotator_disconnected",
                    "rotator",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record rotator disconnected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnRotatorMoved(object sender, RotatorEventArgs e) {
            try {
                var labels = new[] {
                    "rotator_moved",
                    "rotator",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
                Logger.Info($"Rotator moved to {e.To:F2}°");
            } catch (Exception ex) {
                Logger.Error($"Failed to record rotator moved event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        public void Dispose() {
            rotatorMediator.Connected -= OnConnected;
            rotatorMediator.Disconnected -= OnDisconnected;

            rotatorMediator.Moved -= OnRotatorMoved;

            rotatorMediator.RemoveConsumer(this);
            GC.SuppressFinalize(this);
        }
    }
}
