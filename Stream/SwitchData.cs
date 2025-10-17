#region "copyright"

/*
    Copyright Dale Ghent <daleg@elemental.org>

    This Source Code Form is subject to the terms of the Mozilla Public
    License, v. 2.0. If a copy of the MPL was not distributed with this
    file, You can obtain one at http://mozilla.org/MPL/2.0/
*/

#endregion "copyright"

using DaleGhent.NINA.PrometheusExporter.Interfaces;
using NINA.Core.Utility;
using NINA.Equipment.Equipment.MySwitch;
using NINA.Equipment.Interfaces.Mediator;
using Prometheus;
using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace DaleGhent.NINA.PrometheusExporter.Stream {

    public partial class SwitchData : IDisposable, ISwitchConsumer {
        private readonly IPrometheusExporterOptions options;
        private readonly ISwitchMediator switchMediator;

        // Cache for dynamically created gauge metrics per switch
        private readonly ConcurrentDictionary<string, Gauge> switchGauges = new();

        public SwitchData(IPrometheusExporterOptions options, ISwitchMediator switchMediator) {
            this.options = options;
            this.switchMediator = switchMediator;
            this.switchMediator.RegisterConsumer(this);

            this.switchMediator.Connected += OnConnected;
            this.switchMediator.Disconnected += OnDisconnected;
        }

        private void SendSwitchData() {
            if (!Utilities.Utilities.ConfigCheck(this.options)) return;
            if (!SwitchInfo.Connected) return;
            if (SwitchInfo.ReadonlySwitches == null) return;
            if (SwitchInfo.ReadonlySwitches.Count < 1) return;

            try {
                foreach (var roSwitch in SwitchInfo.ReadonlySwitches) {
                    if (!double.IsNaN(roSwitch.Value)) {
                        // Get or create gauge for this specific switch
                        var gauge = switchGauges.GetOrAdd($"switch_ro_sw{roSwitch.Id}", 
                            key => Metrics.CreateGauge(
                                $"nina_{key}",
                                $"Switch value for {roSwitch.Name}",
                                new GaugeConfiguration { 
                                    LabelNames = new[] { "switch_name", "switch_id", "device_name", "profile_name", "host_name" } 
                                }
                            ));

                        var labels = new[] {
                            roSwitch.Name,
                            roSwitch.Id.ToString(),
                            options.TagEquipmentName ? SwitchInfo.Name : "",
                            options.TagProfileName ? options.ProfileName : "",
                            options.TagHostname ? options.Hostname : ""
                        };

                        gauge.WithLabels(labels).Set(roSwitch.Value);
                    }
                }
            } catch (Exception ex) {
                Logger.Error($"Failed to update switch metrics: {ex.Message}");
            }
        }

        private SwitchInfo SwitchInfo { get; set; }

        public void UpdateDeviceInfo(SwitchInfo deviceInfo) {
            SwitchInfo = deviceInfo;
            SendSwitchData();
        }

        private Task OnConnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "switch_connected",
                    "switch",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record switch connected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDisconnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "switch_disconnected",
                    "switch",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record switch disconnected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        public void Dispose() {
            switchMediator.Connected -= OnConnected;
            switchMediator.Disconnected -= OnDisconnected;

            switchMediator.RemoveConsumer(this);
            GC.SuppressFinalize(this);
        }
    }
}
