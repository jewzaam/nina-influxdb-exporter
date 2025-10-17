using System.Reflection;
using System.Runtime.InteropServices;

// [MANDATORY] The following GUID is used as a unique identifier of the plugin
[assembly: Guid("3f820a89-a858-47f2-a56d-4e2b296f2364")]

// [MANDATORY] The assembly versioning
//Should be incremented for each new release build of a plugin
[assembly: AssemblyVersion("1.0.0.901")]
[assembly: AssemblyFileVersion("1.0.0.901")]

// [MANDATORY] The name of your plugin
[assembly: AssemblyTitle("Prometheus Exporter")]
// [MANDATORY] A short description of your plugin
[assembly: AssemblyDescription("Exposes N.I.N.A. metrics in Prometheus format for scraping")]

// The following attributes are not required for the plugin per se, but are required by the official manifest meta data

// Your name
[assembly: AssemblyCompany("Dale Ghent")]
// The product name that this plugin is part of
[assembly: AssemblyProduct("Prometheus Exporter")]
[assembly: AssemblyCopyright("Copyright © 2022-2025 Dale Ghent")]

// The minimum Version of N.I.N.A. that this plugin is compatible with
[assembly: AssemblyMetadata("MinimumApplicationVersion", "3.2.0.1000")]

// The license your plugin code is using
[assembly: AssemblyMetadata("License", "MPL-2.0")]
// The url to the license
[assembly: AssemblyMetadata("LicenseURL", "https://www.mozilla.org/en-US/MPL/2.0/")]
// The repository where your pluggin is hosted
[assembly: AssemblyMetadata("Repository", "https://github.com/daleghent/nina-prometheus-exporter")]

// The following attributes are optional for the official manifest meta data

//[Optional] Your plugin homepage - omit if not applicaple
[assembly: AssemblyMetadata("Homepage", "https://daleghent.com/prometheus-exporter")]

//[Optional] Common tags that quickly describe your plugin
[assembly: AssemblyMetadata("Tags", "prometheus, metrics, monitoring, observability")]

//[Optional] A link that will show a log of all changes in between your plugin's versions
[assembly: AssemblyMetadata("ChangelogURL", "https://github.com/daleghent/nina-prometheus-exporter/blob/main/CHANGELOG.md")]

//[Optional] The url to a featured logo that will be displayed in the plugin list next to the name
[assembly: AssemblyMetadata("FeaturedImageURL", "https://daleghent.github.io/nina-plugins/assets/images/prometheus-logo.png")]
//[Optional] A url to an example screenshot of your plugin in action
[assembly: AssemblyMetadata("ScreenshotURL", "")]
//[Optional] An additional url to an example example screenshot of your plugin in action
[assembly: AssemblyMetadata("AltScreenshotURL", "")]
//[Optional] An in-depth description of your plugin
[assembly: AssemblyMetadata("LongDescription", @"
Prometheus Exporter is a NINA plugin that exposes periodic hardware, guiding, and image metrics in Prometheus format via an HTTP endpoint. These metrics can be scraped by Prometheus and visualized using tools such as Grafana.

Unlike push-based systems, this plugin exposes metrics via an HTTP endpoint that Prometheus scrapes at regular intervals, following the standard Prometheus pull model.

# Examples #
* [Example Grafana dashboard](https://raw.githubusercontent.com/daleghent/nina-prometheus-exporter/refs/heads/main/Examples/Example%20NINA%20Dashboard.json)

# Getting help #

Help for this plugin may be found in the **#plugin-discussions** channel on the NINA project [Discord chat server](https://discord.gg/nighttime-imaging) or by filing an issue report at this plugin's [Github repository](https://github.com/daleghent/nina-prometheus-exporter/issues).")]

// Setting ComVisible to false makes the types in this assembly not visible
// to COM components.  If you need to access a type in this assembly from
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]
// [Unused]
[assembly: AssemblyConfiguration("")]
// [Unused]
[assembly: AssemblyTrademark("")]
// [Unused]
[assembly: AssemblyCulture("")]