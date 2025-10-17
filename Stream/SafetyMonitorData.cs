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
using NINA.Equipment.Interfaces.ViewModel;
using System;
using System.Threading.Tasks;

namespace DaleGhent.NINA.PrometheusExporter.Stream {

    public partial class SafetyMonitorData : IDisposable {
        private readonly IPrometheusExporterOptions options;
        private readonly ISafetyMonitorMediator safetyMonitorMediator;

        private const string safePeriodTag = "safety_safe_period";
        private const string unsafePeriodTag = "safety_unsafe_period";

        public SafetyMonitorData(IPrometheusExporterOptions options, ISafetyMonitorMediator safetyMonitorMediator) {
            this.options = options;
            this.safetyMonitorMediator = safetyMonitorMediator;

            this.safetyMonitorMediator.Connected += OnConnected;
            this.safetyMonitorMediator.Disconnected += OnDisconnected;

            this.safetyMonitorMediator.IsSafeChanged += OnIsSafeChanged;
        }

        private bool IsSafe { get; set; } = false;

        private DateTimeOffset BeganSafe { get; set; } = DateTimeOffset.MinValue;

        private DateTimeOffset BeganUnsafe { get; set; } = DateTimeOffset.MinValue;

        private void OnIsSafeChanged(object sender, IsSafeEventArgs e) {
            try {
                var timeStamp = DateTimeOffset.UtcNow;

                IsSafe = e.IsSafe;
                var safeStateText = e.IsSafe ? "SAFE" : "UNSAFE";

                var labels = new[] {
                    "safety_safe_state",
                    "safety",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();

                // Update gauge metric for safety status
                var deviceLabels = new[] {
                    "", // device name not available in event
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.SafetyMonitorIsSafe.WithLabels(deviceLabels).Set(e.IsSafe ? 1 : 0);

                // Just transitioned to SAFE
                if (IsSafe) {
                    BeganSafe = timeStamp;
                    Logger.Info("Safety state changed to SAFE");
                }

                // Just transitioned to UNSAFE
                if (!IsSafe) {
                    BeganUnsafe = timeStamp;
                    Logger.Info("Safety state changed to UNSAFE");
                }
            } catch (Exception ex) {
                Logger.Error($"Failed to update safety state: {ex.Message}");
            }
        }

        private Task OnConnected(object sender, EventArgs e) {
            try {
                var timeStamp = DateTimeOffset.UtcNow;

                IsSafe = safetyMonitorMediator.GetInfo().IsSafe;

                if (IsSafe) {
                    BeganSafe = timeStamp;
                } else {
                    BeganUnsafe = timeStamp;
                }

                var labels = new[] {
                    "safety_connected",
                    "safety",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record safety connected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDisconnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "safety_disconnected",
                    "safety",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();

                BeganSafe = DateTimeOffset.MinValue;
                BeganUnsafe = DateTimeOffset.MinValue;
                IsSafe = false;
            } catch (Exception ex) {
                Logger.Error($"Failed to record safety disconnected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        public void Dispose() {
            safetyMonitorMediator.Connected -= OnConnected;
            safetyMonitorMediator.Disconnected -= OnDisconnected;

            safetyMonitorMediator.IsSafeChanged -= OnIsSafeChanged;

            GC.SuppressFinalize(this);
        }
    }
}
