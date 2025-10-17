#region "copyright"

/*
    Copyright Dale Ghent <daleg@elemental.org>

    This Source Code Form is subject to the terms of the Mozilla Public
    License, v. 2.0. If a copy of the MPL was not distributed with this
    file, You can obtain one at http://mozilla.org/MPL/2.0/
*/

#endregion "copyright"

namespace DaleGhent.NINA.PrometheusExporter.Interfaces {

    public interface IPrometheusExporterOptions {
        int HttpPort { get; set; }
        bool TagImageFileName { get; set; }
        bool TagFullImagePath { get; set; }
        bool TagHostname { get; set; }
        bool TagProfileName { get; set; }
        bool TagEquipmentName { get; set; }
        string Hostname { get; }
        string ProfileName { get; }
        string TokenDate { get; }
        string TokenTime { get; }
        string TokenDateTime { get; }
        string TokenDateUtc { get; }
        string TokenTimeUtc { get; }
        string TokenDateTimeUtc { get; }
        string TokenUnixEpoch { get; }
    }
}


