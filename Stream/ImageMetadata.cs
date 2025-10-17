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
using Namotion.Reflection;
using NINA.Core.Utility;
using NINA.Image.Interfaces;
using NINA.WPF.Base.Interfaces.Mediator;
using System;
using System.IO;

namespace DaleGhent.NINA.PrometheusExporter.Stream {

    public class ImageMetadata : IDisposable {
        private readonly IImageSaveMediator imageSaveMediator;
        private readonly IPrometheusExporterOptions options;

        public ImageMetadata(IPrometheusExporterOptions options, IImageSaveMediator imageSaveMediator) {
            this.options = options;
            this.imageSaveMediator = imageSaveMediator;

            this.imageSaveMediator.ImageSaved += OnImageSaved;
        }

        private void OnImageSaved(object sender, ImageSavedEventArgs args) {
            try {
                if (!Utilities.Utilities.ConfigCheck(this.options)) return;

                // Build label array
                string imgFileName = "";
                if (options.TagImageFileName) {
                    imgFileName = args.PathToImage.LocalPath;
                    if (!options.TagFullImagePath) {
                        imgFileName = Path.GetFileName(imgFileName);
                    }
                }

                var labels = new[] {
                    imgFileName,
                    args.MetaData.Target.Name ?? "",
                    args.MetaData.Sequence.Title ?? "",
                    args.MetaData.Camera.Name ?? "",
                    args.MetaData.Camera.ReadoutModeName ?? "",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };

                // Statistics metrics
                double valueDouble;
                long valueLong;

                valueDouble = double.IsNaN(args.Statistics?.Mean ?? 0d) ? 0d : args.Statistics.Mean;
                MetricsRegistry.ImageMean.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(args.Statistics?.Median ?? 0d) ? 0d : args.Statistics.Median;
                MetricsRegistry.ImageMedian.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(args.Statistics?.StDev ?? 0d) ? 0d : args.Statistics.StDev;
                MetricsRegistry.ImageStdDeviation.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(args.Statistics?.MedianAbsoluteDeviation ?? 0d) ? 0d : args.Statistics.MedianAbsoluteDeviation;
                MetricsRegistry.ImageMad.WithLabels(labels).Set(valueDouble);

                valueLong = (args.Statistics?.Min < 0) ? 0 : args.Statistics.Min;
                MetricsRegistry.ImageMinAdu.WithLabels(labels).Set(valueLong);

                valueLong = (args.Statistics?.MinOccurrences < 0) ? 0 : args.Statistics.MinOccurrences;
                MetricsRegistry.ImageMinAduCount.WithLabels(labels).Set(valueLong);

                valueLong = (args.Statistics?.Max < 0) ? 0 : args.Statistics.Max;
                MetricsRegistry.ImageMaxAdu.WithLabels(labels).Set(valueLong);

                valueLong = (args.Statistics?.MaxOccurrences < 0) ? 0 : args.Statistics.MaxOccurrences;
                MetricsRegistry.ImageMaxAduCount.WithLabels(labels).Set(valueLong);

                // Star detection metrics
                valueDouble = double.IsNaN(args.StarDetectionAnalysis?.HFR ?? 0d) ? 0d : args.StarDetectionAnalysis.HFR;
                MetricsRegistry.ImageHfr.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(args.StarDetectionAnalysis?.HFRStDev ?? 0d) ? 0d : args.StarDetectionAnalysis.HFRStDev;
                MetricsRegistry.ImageHfrStdDeviation.WithLabels(labels).Set(valueDouble);

                valueLong = (args.StarDetectionAnalysis?.DetectedStars < 0) ? 0 : args.StarDetectionAnalysis.DetectedStars;
                MetricsRegistry.ImageStarCount.WithLabels(labels).Set(valueLong);

                // Hocus Focus metrics
                if (!double.IsNaN(valueDouble = GetHocusFocusMetric(args.StarDetectionAnalysis, "FWHM"))) {
                    MetricsRegistry.ImageFwhm.WithLabels(labels).Set(valueDouble);
                }

                if (!double.IsNaN(valueDouble = GetHocusFocusMetric(args.StarDetectionAnalysis, "Eccentricity"))) {
                    MetricsRegistry.ImageEccentricity.WithLabels(labels).Set(valueDouble);
                }

                // RMS metrics
                double rmsAvgRA = 0d;
                double rmsAvgDec = 0d;
                double rmsAvgTotal = 0d;

                if (!double.IsNaN(args.MetaData.Image.RecordedRMS?.RA ?? 0d) && !double.IsNaN(args.MetaData.Image.RecordedRMS?.Dec ?? 0d)) {
                    rmsAvgRA = args.MetaData.Image.RecordedRMS.RA;
                    rmsAvgDec = args.MetaData.Image.RecordedRMS.Dec;
                    rmsAvgTotal = Math.Sqrt(Math.Pow(rmsAvgRA, 2) + Math.Pow(rmsAvgDec, 2));
                }

                MetricsRegistry.ImageRmsAvgRaArcsec.WithLabels(labels).Set(rmsAvgRA);
                MetricsRegistry.ImageRmsAvgDecArcsec.WithLabels(labels).Set(rmsAvgDec);
                MetricsRegistry.ImageRmsAvgArcsec.WithLabels(labels).Set(rmsAvgTotal);

                valueDouble = double.IsNaN(args.MetaData.Image.RecordedRMS?.PeakRA ?? 0d) ? 0d : args.MetaData.Image.RecordedRMS.PeakRA;
                MetricsRegistry.ImageRmsPeakRaArcsec.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(args.MetaData.Image.RecordedRMS?.PeakDec ?? 0d) ? 0d : args.MetaData.Image.RecordedRMS.PeakDec;
                MetricsRegistry.ImageRmsPeakDecArcsec.WithLabels(labels).Set(valueDouble);

                valueDouble = double.IsNaN(args.MetaData.Image.RecordedRMS?.Total ?? 0d) ? 0d : args.MetaData.Image.RecordedRMS.Total;
                MetricsRegistry.ImageRmsPeakArcsec.WithLabels(labels).Set(valueDouble);

                // Record event in status counter
                var statusLabels = new[] {
                    "image_saved",
                    "image",
                    options.TagProfileName ? options.ProfileName : "",
                    options.TagHostname ? options.Hostname : ""
                };
                MetricsRegistry.StatusCount.WithLabels(statusLabels).Inc();

                Logger.Debug($"Updated image metrics for {Path.GetFileName(args.PathToImage.LocalPath)}");
            } catch (Exception ex) {
                Logger.Error($"Failed to update image metrics: {ex.Message}");
            }
        }

        public void Dispose() {
            imageSaveMediator.ImageSaved -= OnImageSaved;
            GC.SuppressFinalize(this);
        }

        private static double GetHocusFocusMetric(IStarDetectionAnalysis starDetectionAnalysis, string propertyName) {
            return starDetectionAnalysis.HasProperty(propertyName) ?
                (double)starDetectionAnalysis.GetType().GetProperty(propertyName).GetValue(starDetectionAnalysis) : double.NaN;
        }
    }
}
