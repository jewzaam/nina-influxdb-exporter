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

    public partial class DomeData : IDisposable {
        private readonly IPrometheusExporterOptions options;
        private readonly IDomeMediator domeMediator;

        public DomeData(IPrometheusExporterOptions options, IDomeMediator domeMediator) {
            this.options = options;
            this.domeMediator = domeMediator;

            this.domeMediator.Connected += OnConnected;
            this.domeMediator.Disconnected += OnDisconnected;

            this.domeMediator.Opened += OnDomeShutterOpen;
            this.domeMediator.Closed += OnDomeShutterClose;
            this.domeMediator.Homed += OnDomeHomed;
            this.domeMediator.Parked += OnDomeParked;
            this.domeMediator.Slewed += OnDomeSlewed;
        }

        private Task OnConnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "dome_connected",
                    "dome",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record dome connected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDisconnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "dome_disconnected",
                    "dome",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record dome disconnected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDomeHomed(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "dome_homed",
                    "dome",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record dome homed event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDomeParked(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "dome_parked",
                    "dome",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record dome parked event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDomeShutterOpen(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "dome_shutter_open",
                    "dome",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record dome shutter open event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDomeShutterClose(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "dome_shutter_close",
                    "dome",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record dome shutter close event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDomeSlewed(object sender, DomeEventArgs e) {
            try {
                var labels = new[] {
                    "dome_slewed",
                    "dome",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
                Logger.Info($"Dome slewed azimuth to {e.To:F2}°");
            } catch (Exception ex) {
                Logger.Error($"Failed to record dome slewed event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        public void Dispose() {
            domeMediator.Connected -= OnConnected;
            domeMediator.Disconnected -= OnDisconnected;

            domeMediator.Opened -= OnDomeShutterOpen;
            domeMediator.Closed -= OnDomeShutterClose;
            domeMediator.Homed -= OnDomeHomed;
            domeMediator.Parked -= OnDomeParked;
            domeMediator.Slewed -= OnDomeSlewed;

            GC.SuppressFinalize(this);
        }
    }
}
