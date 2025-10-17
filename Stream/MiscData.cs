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
using NINA.Profile.Interfaces;
using System;
using System.Threading;

namespace DaleGhent.NINA.PrometheusExporter.Stream {

    public class MiscData : IDisposable {
        private readonly IPrometheusExporterOptions options;
        private readonly IProfileService profileService;

        private PeriodicTimer timer;

        public MiscData(IPrometheusExporterOptions options, IProfileService profileService) {
            this.options = options;
            this.profileService = profileService;
        }

        public async void Run(CancellationToken ct) {
            try {
                timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

                MiscItems();

                while (await timer.WaitForNextTickAsync(ct)) {
                    MiscItems();
                }
            } catch (OperationCanceledException) {
                // do nothing
            }
        }

        public void Dispose() {
            timer?.Dispose();
            GC.SuppressFinalize(this);
        }

        private void MiscItems() {
            if (!Utilities.Utilities.ConfigCheck(this.options)) return;

            try {
                var observerInfo = new ObserverInfo() {
                    Latitude = profileService.ActiveProfile.AstrometrySettings.Latitude,
                    Longitude = profileService.ActiveProfile.AstrometrySettings.Longitude,
                    Elevation = profileService.ActiveProfile.AstrometrySettings.Elevation
                };

                var timeStamp = DateTime.UtcNow;

                var sunAltitude = AstroUtil.GetSunAltitude(timeStamp, observerInfo);
                var moonAltitude = AstroUtil.GetMoonAltitude(timeStamp, observerInfo);

                MetricsRegistry.AstroSunAltitude.Set(sunAltitude);
                MetricsRegistry.AstroMoonAltitude.Set(moonAltitude);
            } catch (Exception ex) {
                Logger.Error($"Failed to update astronomical metrics: {ex.Message}");
            }
        }
    }
}