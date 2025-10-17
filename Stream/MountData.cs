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
using NINA.Astrometry;
using NINA.Core.Utility;
using NINA.Equipment.Equipment.MyTelescope;
using NINA.Equipment.Interfaces.Mediator;
using System;
using System.Threading.Tasks;

namespace DaleGhent.NINA.PrometheusExporter.Stream {

    public partial class MountData : IDisposable, ITelescopeConsumer {
        private readonly IPrometheusExporterOptions options;
        private readonly ITelescopeMediator telescopeMediator;

        public MountData(IPrometheusExporterOptions options, ITelescopeMediator telescopeMediator) {
            this.options = options;
            this.telescopeMediator = telescopeMediator;
            this.telescopeMediator.RegisterConsumer(this);

            this.telescopeMediator.Connected += OnConnected;
            this.telescopeMediator.Disconnected += OnDisconnected;

            this.telescopeMediator.Parked += OnMountParked;
            this.telescopeMediator.Unparked += OnMountUnparked;
            this.telescopeMediator.Homed += OnMountHomed;
            this.telescopeMediator.Slewed += OnMountSlewed;
        }

        public void SendMountInfo() {
            if (!Utilities.Utilities.ConfigCheck(this.options)) return;
            if (!TelescopeInfo.Connected) return;

            try {
                var labels = GetLabels(TelescopeInfo.Name);

                double valueDouble = double.IsNaN(TelescopeInfo.Altitude) ? 0d : TelescopeInfo.Altitude;
                MetricsRegistry.MountAltitude.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(TelescopeInfo.Azimuth) ? 0d : TelescopeInfo.Azimuth;
                MetricsRegistry.MountAzimuth.WithLabels(labels).Set(valueDouble);
            } catch (Exception ex) {
                Logger.Error($"Failed to update mount metrics: {ex.Message}");
            }
        }

        private string[] GetLabels(string deviceName) {
            return new[] {
                options.TagEquipmentName ? deviceName : "",
                options.TagProfileName ? options.ProfileName : "",
                options.TagHostname ? options.Hostname : ""
            };
        }

        private TelescopeInfo TelescopeInfo { get; set; }

        public void UpdateDeviceInfo(TelescopeInfo deviceInfo) {
            TelescopeInfo = deviceInfo;
            SendMountInfo();
        }

        private Task OnConnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "mount_connected",
                    "mount",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record mount connected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDisconnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "mount_disconnected",
                    "mount",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record mount disconnected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnMountParked(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "mount_parked",
                    "mount",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record mount parked event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnMountUnparked(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "mount_unparked",
                    "mount",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record mount unparked event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnMountHomed(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "mount_homed",
                    "mount",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record mount homed event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnMountSlewed(object sender, MountSlewedEventArgs e) {
            try {
                var toCoords = e.To.Transform(Epoch.J2000);
                var labels = new[] {
                    "mount_slewed",
                    "mount",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
                Logger.Info($"Mount slewed to {toCoords.RAString}, {toCoords.DecString} ({toCoords.Epoch})");
            } catch (Exception ex) {
                Logger.Error($"Failed to record mount slewed event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        public void Dispose() {
            telescopeMediator.Connected -= OnConnected;
            telescopeMediator.Disconnected -= OnDisconnected;

            telescopeMediator.Parked -= OnMountParked;
            telescopeMediator.Unparked -= OnMountUnparked;
            telescopeMediator.Homed -= OnMountHomed;
            telescopeMediator.Slewed -= OnMountSlewed;

            telescopeMediator.RemoveConsumer(this);
            GC.SuppressFinalize(this);
        }
    }
}
