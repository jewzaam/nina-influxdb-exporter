#nullable enable

#region "copyright"

/*
    Copyright (c) 2025 Dale Ghent <daleg@elemental.org>

    This Source Code Form is subject to the terms of the Mozilla Public
    License, v. 2.0. If a copy of the MPL was not distributed with this
    file, You can obtain one at http://mozilla.org/MPL/2.0/
*/

#endregion "copyright"

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DaleGhent.NINA.PrometheusExporter.Enums;
using DaleGhent.NINA.PrometheusExporter.MetadataClient;
using Newtonsoft.Json;
using NINA.Core.Model;
using NINA.Core.Utility;
using NINA.Core.Utility.WindowService;
using NINA.Equipment.Interfaces.Mediator;
using NINA.Sequencer.SequenceItem;
using NINA.Sequencer.Validations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace DaleGhent.NINA.PrometheusExporter.Instructions {

    [ExportMetadata("Name", "Prometheus Metric")]
    [ExportMetadata("Description", "Update a Prometheus metric")]
    [ExportMetadata("Icon", "Prometheus_Logo_SVG")]
    [ExportMetadata("Category", "Utility")]
    [Export(typeof(ISequenceItem))]
    [JsonObject(MemberSerialization.OptIn)]
    public partial class PrometheusMetric : SequenceItem, IValidatable {
        private readonly ICameraMediator cameraMediator;
        private readonly IDomeMediator domeMediator;
        private readonly IFilterWheelMediator filterWheelMediator;
        private readonly IFlatDeviceMediator flatDeviceMediator;
        private readonly IFocuserMediator focuserMediator;
        private readonly IGuiderMediator guiderMediator;
        private readonly IRotatorMediator rotatorMediator;
        private readonly ISafetyMonitorMediator safetyMonitorMediator;
        private readonly ISwitchMediator switchMediator;
        private readonly ITelescopeMediator telescopeMediator;
        private readonly IWeatherDataMediator weatherDataMediator;

        private readonly IMetadata metadata;
        private IWindowService? windowService = null;

        [ImportingConstructor]
        public PrometheusMetric(ICameraMediator cameraMediator,
                             IDomeMediator domeMediator,
                             IFilterWheelMediator filterWheelMediator,
                             IFlatDeviceMediator flatDeviceMediator,
                             IFocuserMediator focuserMediator,
                             IGuiderMediator guiderMediator,
                             IRotatorMediator rotatorMediator,
                             ISafetyMonitorMediator safetyMonitorMediator,
                             ISwitchMediator switchMediator,
                             ITelescopeMediator telescopeMediator,
                             IWeatherDataMediator weatherDataMediator) {
            this.cameraMediator = cameraMediator;
            this.domeMediator = domeMediator;
            this.guiderMediator = guiderMediator;
            this.filterWheelMediator = filterWheelMediator;
            this.flatDeviceMediator = flatDeviceMediator;
            this.focuserMediator = focuserMediator;
            this.guiderMediator = guiderMediator;
            this.rotatorMediator = rotatorMediator;
            this.safetyMonitorMediator = safetyMonitorMediator;
            this.switchMediator = switchMediator;
            this.telescopeMediator = telescopeMediator;
            this.weatherDataMediator = weatherDataMediator;

            metadata = new Metadata(cameraMediator,
                domeMediator, filterWheelMediator, flatDeviceMediator, focuserMediator,
                guiderMediator, rotatorMediator, safetyMonitorMediator, switchMediator,
                telescopeMediator, weatherDataMediator);

            MeasurementName = PrometheusExporter.PrometheusExporterOptions?.MeasurementName ?? "events";
        }

        private string measurementName = string.Empty;

        [JsonProperty]
        public string MeasurementName {
            get => measurementName;
            set {
                if (measurementName != value) {
                    measurementName = value;
                    RaisePropertyChanged();
                }
            }
        }

        private string measurementDescription = string.Empty;

        [JsonProperty]
        public string MeasurementDescription {
            get => measurementDescription;
            set {
                if (measurementDescription != value) {
                    measurementDescription = value;
                    RaisePropertyChanged();
                }
            }
        }

        private ObservableCollection<PrometheusMetricEntity> measurementEntities = [];

        [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
        public ObservableCollection<PrometheusMetricEntity> MeasurementEntities {
            get => measurementEntities;
            private set {
                ObservableCollection<PrometheusMetricEntity> newTags = [];

                foreach (var tag in value) {
                    if (tag.Name.Equals(string.Empty, StringComparison.OrdinalIgnoreCase) ||
                        tag.Value.Equals(string.Empty, StringComparison.OrdinalIgnoreCase)) {
                        continue;
                    }

                    newTags.Add(tag);
                }

                if (newTags.Count == 0) {
                    newTags.Add(new PrometheusMetricEntity());
                }

                measurementEntities = newTags;
                RaisePropertyChanged();
            }
        }

        private PrometheusMetricEntity? selectedEntity;

        public PrometheusMetricEntity? SelectedEntity {
            get => selectedEntity;
            set {
                if (selectedEntity != value) {
                    selectedEntity = value;
                    // Nudge WPF to requery command can-execute state.
                    System.Windows.Input.CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public override async Task Execute(IProgress<ApplicationStatus> progress, CancellationToken ct) {
            // TODO: Implement Prometheus metric update logic
            // This would need to update metrics in the MetricsRegistry instead of sending points
            Logger.Warning("Prometheus Metric instruction is not yet implemented for Prometheus export");
            await Task.CompletedTask;
        }

        public IList<string> Issues { get; set; } = [];

        public bool Validate() {
            var i = new List<string>();

            if (string.IsNullOrWhiteSpace(MeasurementName)) {
                i.Add("Measurement name must be set");
            }

            if (!Utilities.Utilities.ConfigCheck(PrometheusExporter.PrometheusExporterOptions)) {
                i.Add("Prometheus configuration is invalid, please check the plugin options");
            }

            if (MeasurementEntities.Count == 0) {
                i.Add("At least one measurement entity must be defined");
            } else {
                foreach (var entity in MeasurementEntities) {
                    if (string.IsNullOrWhiteSpace(entity.Name)) {
                        i.Add("All measurement entities must have a name");
                    }
                    if (string.IsNullOrWhiteSpace(entity.Value)) {
                        i.Add("All measurement entities must have a value");
                    }
                }
            }

            if (i != Issues) {
                Issues = i;
                RaisePropertyChanged(nameof(Issues));
            }

            return i.Count == 0;
        }

        public PrometheusMetric(PrometheusMetric copyMe) : this(
                                        cameraMediator: copyMe.cameraMediator,
                                        domeMediator: copyMe.domeMediator,
                                        filterWheelMediator: copyMe.filterWheelMediator,
                                        flatDeviceMediator: copyMe.flatDeviceMediator,
                                        focuserMediator: copyMe.focuserMediator,
                                        guiderMediator: copyMe.guiderMediator,
                                        rotatorMediator: copyMe.rotatorMediator,
                                        safetyMonitorMediator: copyMe.safetyMonitorMediator,
                                        switchMediator: copyMe.switchMediator,
                                        telescopeMediator: copyMe.telescopeMediator,
                                        weatherDataMediator: copyMe.weatherDataMediator) {
            CopyMetaData(copyMe);
        }

        public override object Clone() {
            return new PrometheusMetric(this) {
                MeasurementName = MeasurementName,
                MeasurementDescription = MeasurementDescription,
                MeasurementEntities = MeasurementEntities,
            };
        }

        public override string ToString() {
            return $"Category: {Category}, Item: {Name}, Description: {MeasurementDescription}";
        }

        public IWindowService WindowService {
            get {
                windowService ??= new WindowService();
                return windowService;
            }

            set => windowService = value;
        }

        // This attribute will auto generate a RelayCommand for the method. It is called <methodname>Command -> OpenConfigurationWindowCommand. The class has to be marked as partial for it to work.
        [RelayCommand]
        private async Task OpenConfigurationWindow(object o) {
            var conf = new PrometheusMetricSetup() {
                MeasurementName = measurementName,
                MeasurementDescription = measurementDescription,
                MeasurementEntities = measurementEntities,
            };

            await WindowService.ShowDialog(conf, "Prometheus Metric Setup", System.Windows.ResizeMode.CanResizeWithGrip, System.Windows.WindowStyle.SingleBorderWindow);

            MeasurementName = conf.MeasurementName;
            MeasurementDescription = conf.MeasurementDescription;
            MeasurementEntities = conf.MeasurementEntities;
        }
    }

    public partial class PrometheusMetricSetup : BaseINPC {

        //This will create a public property for the class with the same name but a starting capital letter
        //The generated property will have a getter and setter and the setter will automatically raise INotifyPropertyChanged so the UI can update automatically the value
        [ObservableProperty]
        private string measurementName = string.Empty;

        [ObservableProperty]
        private string measurementDescription = string.Empty;

        [ObservableProperty]
        private ObservableCollection<PrometheusMetricEntity> measurementEntities = [];

        [ObservableProperty]
        private PrometheusMetricEntity? selectedEntity = null;

        [RelayCommand]
        private void AddEntityRow(object o) {
            MeasurementEntities.Add(new PrometheusMetricEntity());
        }

        [RelayCommand]
        private void RemoveEntityRow(object o) {
            if (SelectedEntity != null) {
                if (MeasurementEntities.Count == 1) {
                    MeasurementEntities.Clear();
                    MeasurementEntities.Add(new PrometheusMetricEntity());
                    SelectedEntity = null;
                    return;
                }

                MeasurementEntities.Remove(SelectedEntity);
                SelectedEntity = null;
            }
        }
    }

    public class PrometheusMetricEntity : INotifyPropertyChanged {
        private MetricEntityTypes _type = MetricEntityTypes.Field;
        private string _name = string.Empty;
        private string _value = string.Empty;

        public MetricEntityTypes Type {
            get => _type;
            set { if (_type != value) { _type = value; OnPropertyChanged(); } }
        }

        public string Name {
            get => _name;
            set { if (_name != value) { _name = value; OnPropertyChanged(); } }
        }

        public string Value {
            get => _value;
            set { if (_value != value) { _value = value; OnPropertyChanged(); } }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}

#nullable disable