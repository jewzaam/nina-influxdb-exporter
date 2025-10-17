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
using NINA.Equipment.Equipment.MyCamera;
using NINA.Equipment.Interfaces.Mediator;
using System;
using System.Threading.Tasks;

namespace DaleGhent.NINA.PrometheusExporter.Stream {

    public partial class CameraData : IDisposable, ICameraConsumer {
        private readonly IPrometheusExporterOptions options;
        private readonly ICameraMediator cameraMediator;

        public CameraData(IPrometheusExporterOptions options, ICameraMediator cameraMediator) {
            this.options = options;
            this.cameraMediator = cameraMediator;
            this.cameraMediator.RegisterConsumer(this);

            this.cameraMediator.Connected += OnConnected;
            this.cameraMediator.Disconnected += OnDisconnected;
        }

        private void SendCameraInfo() {
            if (!Utilities.Utilities.ConfigCheck(this.options)) return;
            if (!CameraInfo.Connected) return;

            try {
                double valueDouble;

                // Camera sensor temperature
                valueDouble = double.IsNaN(CameraInfo.Temperature) ? 0d : CameraInfo.Temperature;
                var labels = GetLabels(CameraInfo.Name);
                MetricsRegistry.CameraSensorTemperature.WithLabels(labels).Set(valueDouble);

                // Cooler power
                valueDouble = double.IsNaN(CameraInfo.CoolerPower) ? 0d : CameraInfo.CoolerPower;
                MetricsRegistry.CameraCoolerPower.WithLabels(labels).Set(valueDouble);

                // Battery level
                var valueInt = (CameraInfo.Battery < 0) ? 0 : CameraInfo.Battery;
                MetricsRegistry.CameraBatteryLevel.WithLabels(labels).Set(valueInt);

                // QHY-specific metrics
                var camera = cameraMediator.GetDevice() is PersistSettingsCameraDecorator decorator
                    ? decorator.Camera
                    : cameraMediator.GetDevice();

                if (camera is QHYCamera qhyCamera) {
                    valueDouble = qhyCamera.QhySensorAirPressure;
                    if (!double.IsNaN(valueDouble)) {
                        MetricsRegistry.QhySensorAirPressure.WithLabels(labels).Set(valueDouble);
                    }

                    valueDouble = qhyCamera.QhySensorHumidity;
                    if (!double.IsNaN(valueDouble)) {
                        MetricsRegistry.QhySensorHumidity.WithLabels(labels).Set(valueDouble);
                    }
                }
            } catch (Exception ex) {
                Logger.Error($"Failed to update camera metrics: {ex.Message}");
            }
        }

        private string[] GetLabels(string deviceName) {
            return new[] {
                options.TagEquipmentName ? deviceName : "",
                options.TagProfileName ? options.ProfileName : "",
                options.TagHostname ? options.Hostname : ""
            };
        }

        private CameraInfo CameraInfo { get; set; }

        public void UpdateDeviceInfo(CameraInfo deviceInfo) {
            CameraInfo = deviceInfo;
            SendCameraInfo();
        }

        private Task OnConnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "camera_connected",
                    "camera",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
                Logger.Info("Camera connected event recorded");
            } catch (Exception ex) {
                Logger.Error($"Failed to record camera connected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDisconnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "camera_disconnected",
                    "camera",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
                Logger.Info("Camera disconnected event recorded");
            } catch (Exception ex) {
                Logger.Error($"Failed to record camera disconnected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        public void Dispose() {
            this.cameraMediator.Connected -= OnConnected;
            this.cameraMediator.Disconnected -= OnDisconnected;

            cameraMediator.RemoveConsumer(this);
            GC.SuppressFinalize(this);
        }
    }
}