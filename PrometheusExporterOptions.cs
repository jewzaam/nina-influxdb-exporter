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
using NINA.Profile;
using NINA.Profile.Interfaces;
using System;
using System.ComponentModel;

namespace DaleGhent.NINA.PrometheusExporter {

    public partial class PrometheusExporterOptions : BaseINPC, IPrometheusExporterOptions {
        private readonly IProfileService profileService;
        private readonly PluginOptionsAccessor pluginOptionsAccessor;
        private readonly string hostname;
        private readonly Guid? guid;
        private readonly DateTime dateTime;

        public PrometheusExporterOptions(IProfileService profileService) {
            this.profileService = profileService;
            profileService.ProfileChanged += ProfileService_ProfileChanged;
            profileService.ActiveProfile.PluginSettings.PropertyChanged += ProfileService_PropertyChanged;

            guid = PluginOptionsAccessor.GetAssemblyGuid(typeof(PrometheusExporter));
            if (guid == null) {
                throw new Exception($"GUID was not found in assembly metadata");
            }

            this.pluginOptionsAccessor = new PluginOptionsAccessor(this.profileService, guid.Value);

            hostname = Environment.MachineName;
            dateTime = DateTime.Now;
        }

        public int HttpPort {
            get => pluginOptionsAccessor.GetValueInt32(nameof(HttpPort), 9999);
            set {
                pluginOptionsAccessor.SetValueInt32(nameof(HttpPort), value);
                RaisePropertyChanged();
            }
        }

        public bool TagImageFileName {
            get => pluginOptionsAccessor.GetValueBoolean(nameof(TagImageFileName), false);
            set {
                pluginOptionsAccessor.SetValueBoolean(nameof(TagImageFileName), value);
                RaisePropertyChanged();
            }
        }

        public bool TagFullImagePath {
            get => pluginOptionsAccessor.GetValueBoolean(nameof(TagFullImagePath), false);
            set {
                pluginOptionsAccessor.SetValueBoolean(nameof(TagFullImagePath), value);
                RaisePropertyChanged();
            }
        }

        public bool TagHostname {
            get => pluginOptionsAccessor.GetValueBoolean(nameof(TagHostname), true);
            set {
                pluginOptionsAccessor.SetValueBoolean(nameof(TagHostname), value);
                RaisePropertyChanged();
            }
        }

        public bool TagProfileName {
            get => pluginOptionsAccessor.GetValueBoolean(nameof(TagProfileName), true);
            set {
                pluginOptionsAccessor.SetValueBoolean(nameof(TagProfileName), value);
                RaisePropertyChanged();
            }
        }

        public bool TagEquipmentName {
            get => pluginOptionsAccessor.GetValueBoolean(nameof(TagEquipmentName), true);
            set {
                pluginOptionsAccessor.SetValueBoolean(nameof(TagEquipmentName), value);
                RaisePropertyChanged();
            }
        }

        public string Hostname => hostname;
        public string ProfileName => profileService.ActiveProfile?.Name;

        private void ProfileService_ProfileChanged(object sender, EventArgs e) {
            RaiseAllPropertiesChanged();
        }

        private void ProfileService_PropertyChanged(object sender, PropertyChangedEventArgs e) {
            if (e.PropertyName.Equals(guid + "-" + nameof(HttpPort))) {
                Logger.Trace($"Property changed: {e.PropertyName}");
                RaisePropertyChanged(nameof(HttpPort));
            }
        }

        internal void RemoveProfileHandler() {
            profileService.ProfileChanged -= ProfileService_ProfileChanged;
            profileService.ActiveProfile.PropertyChanged -= ProfileService_PropertyChanged;
        }

        public string TokenDate => dateTime.ToString("d");
        public string TokenTime => dateTime.ToString("T");
        public string TokenDateTime => dateTime.ToString("G");
        public string TokenDateUtc => dateTime.ToUniversalTime().ToString("d");
        public string TokenTimeUtc => dateTime.ToUniversalTime().ToString("T");
        public string TokenDateTimeUtc => dateTime.ToUniversalTime().ToString("G");
        public string TokenUnixEpoch => Utilities.Utilities.UnixEpoch(dateTime).ToString();
    }
}


