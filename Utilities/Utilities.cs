#region "copyright"

/*
    Copyright 2023 Dale Ghent <daleg@elemental.org>

    This Source Code Form is subject to the terms of the Mozilla Public
    License, v. 2.0. If a copy of the MPL was not distributed with this
    file, You can obtain one at http://mozilla.org/MPL/2.0/
*/

#endregion "copyright"

using DaleGhent.NINA.PrometheusExporter.Interfaces;
using System;

namespace DaleGhent.NINA.PrometheusExporter.Utilities {

    public class Utilities {

        public static bool ConfigCheck(IPrometheusExporterOptions options) {
            if (options == null) { return false; }
            if (options.HttpPort <= 0 || options.HttpPort > 65535) { return false; }

            return true;
        }

        internal static long UnixEpoch(DateTime dateTime) {
            return (long)dateTime.ToUniversalTime().Subtract(DateTime.UnixEpoch).TotalSeconds;
        }
    }
}