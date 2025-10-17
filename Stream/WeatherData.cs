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
using NINA.Equipment.Equipment.MyWeatherData;
using NINA.Equipment.Interfaces.Mediator;
using System;
using System.Threading.Tasks;

namespace DaleGhent.NINA.PrometheusExporter.Stream {

    public partial class WeatherData : IDisposable, IWeatherDataConsumer {
        private readonly IPrometheusExporterOptions options;
        private readonly IWeatherDataMediator weatherDataMediator;

        public WeatherData(IPrometheusExporterOptions options, IWeatherDataMediator weatherDataMediator) {
            this.options = options;
            this.weatherDataMediator = weatherDataMediator;
            this.weatherDataMediator.RegisterConsumer(this);

            this.weatherDataMediator.Connected += OnConnected;
            this.weatherDataMediator.Disconnected += OnDisconnected;
        }

        private void SendWeatherData() {
            if (!Utilities.Utilities.ConfigCheck(this.options)) return;
            if (!WeatherDataInfo.Connected) return;

            try {
                var labels = GetLabels(WeatherDataInfo.Name);
                double valueDouble;

                valueDouble = double.IsNaN(WeatherDataInfo.CloudCover) ? 0d : WeatherDataInfo.CloudCover;
                MetricsRegistry.WeatherCloudCover.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(WeatherDataInfo.DewPoint) ? 0d : WeatherDataInfo.DewPoint;
                MetricsRegistry.WeatherDewpoint.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(WeatherDataInfo.Humidity) ? 0d : WeatherDataInfo.Humidity;
                MetricsRegistry.WeatherHumidity.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(WeatherDataInfo.Pressure) ? 0d : WeatherDataInfo.Pressure;
                MetricsRegistry.WeatherPressure.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(WeatherDataInfo.RainRate) ? 0d : WeatherDataInfo.RainRate;
                MetricsRegistry.WeatherRainRate.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(WeatherDataInfo.SkyBrightness) ? 0d : WeatherDataInfo.SkyBrightness;
                MetricsRegistry.WeatherSkyBrightness.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(WeatherDataInfo.SkyQuality) ? 0d : WeatherDataInfo.SkyQuality;
                MetricsRegistry.WeatherSkyQuality.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(WeatherDataInfo.SkyTemperature) ? 0d : WeatherDataInfo.SkyTemperature;
                MetricsRegistry.WeatherSkyTemperature.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(WeatherDataInfo.StarFWHM) ? 0d : WeatherDataInfo.StarFWHM;
                MetricsRegistry.WeatherStarFwhm.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(WeatherDataInfo.Temperature) ? 0d : WeatherDataInfo.Temperature;
                MetricsRegistry.WeatherTemperature.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(WeatherDataInfo.WindDirection) ? 0d : WeatherDataInfo.WindDirection;
                MetricsRegistry.WeatherWindDirection.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(WeatherDataInfo.WindGust) ? 0d : WeatherDataInfo.WindGust;
                MetricsRegistry.WeatherWindGust.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(WeatherDataInfo.WindSpeed) ? 0d : WeatherDataInfo.WindSpeed;
                MetricsRegistry.WeatherWindSpeed.WithLabels(labels).Set(valueDouble);
            } catch (Exception ex) {
                Logger.Error($"Failed to update weather metrics: {ex.Message}");
            }
        }

        private string[] GetLabels(string deviceName) {
            return new[] {
                options.TagEquipmentName ? deviceName : "",
                options.TagProfileName ? options.ProfileName : "",
                options.TagHostname ? options.Hostname : ""
            };
        }

        private WeatherDataInfo WeatherDataInfo { get; set; }

        public void UpdateDeviceInfo(WeatherDataInfo deviceInfo) {
            WeatherDataInfo = deviceInfo;
            SendWeatherData();
        }

        private Task OnConnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "wx_connected",
                    "weather",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record weather connected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        private Task OnDisconnected(object sender, EventArgs e) {
            try {
                var labels = new[] {
                    "wx_disconnected",
                    "weather",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(labels).Inc();
            } catch (Exception ex) {
                Logger.Error($"Failed to record weather disconnected event: {ex.Message}");
            }
            return Task.CompletedTask;
        }

        public void Dispose() {
            weatherDataMediator.Connected -= OnConnected;
            weatherDataMediator.Disconnected -= OnDisconnected;

            weatherDataMediator.RemoveConsumer(this);
            GC.SuppressFinalize(this);
        }
    }
}
