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
using NINA.Equipment.Equipment.MyFilterWheel;
using NINA.Equipment.Interfaces.Mediator;
using System;
using System.Threading.Tasks;

namespace DaleGhent.NINA.PrometheusExporter.Stream {

    public partial class FilterWheelData : IDisposable, IFilterWheelConsumer {
        private readonly IPrometheusExporterOptions options;
        private readonly IFilterWheelMediator filterWheelMediator;

        private readonly TimeSpan updateInterval = TimeSpan.FromSeconds(60);

        public FilterWheelData(IPrometheusExporterOptions options, IFilterWheelMediator filterWheelMediator) {
            this.options = options;
            this.filterWheelMediator = filterWheelMediator;
            this.filterWheelMediator.RegisterConsumer(this);

            this.filterWheelMediator.Connected += OnConnected;
            this.filterWheelMediator.Disconnected += OnDisconnected;

            this.filterWheelMediator.FilterChanged += OnFilterChanged;
        }

        private void SendFilterWheelInfo() {
            if (!Utilities.Utilities.ConfigCheck(this.options)) return;
            if (!FilterWheelInfo.Connected) return;

            if (DateTime.Now - LastUpdate < updateInterval) return;
            if (FilterWheelInfo.IsMoving) return;

            try {
                var labels = new[] {
                    options.TagEquipmentName ? FilterWheelInfo.Name : "",
                    FilterWheelInfo.SelectedFilter?.Name ?? "",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };

                MetricsRegistry.FilterWheelPosition.WithLabels(labels).Set(FilterWheelInfo.SelectedFilter?.Position ?? -1);
                LastUpdate = DateTime.Now;
            } catch (Exception ex) {
                Logger.Error($"Failed to update filter wheel metrics: {ex.Message}");
            }
        }

        private FilterWheelInfo FilterWheelInfo { get; set; }
        private DateTime LastUpdate { get; set; } = DateTime.MinValue;

        public void UpdateDeviceInfo(FilterWheelInfo info) {
            FilterWheelInfo = info;
            SendFilterWheelInfo();
        }

        private Task OnConnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "fwheel_connected",
                    "filter_wheel",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record filter wheel connected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDisconnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "fwheel_disconnected",
                    "filter_wheel",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record filter wheel disconnected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnFilterChanged(object sender, FilterChangedEventArgs e) {
            try {
                var labels = new[] {
                    "filter_change",
                    "filter_wheel",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
                Logger.Info($"Filter changed from {e.From.Name} to {e.To.Name}");
            } catch (Exception ex) {
                Logger.Error($"Failed to record filter change event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        public void Dispose() {
            filterWheelMediator.Connected -= OnConnected;
            filterWheelMediator.Disconnected -= OnDisconnected;

            filterWheelMediator.FilterChanged -= OnFilterChanged;

            filterWheelMediator.RemoveConsumer(this);
            GC.SuppressFinalize(this);
        }
    }
}
