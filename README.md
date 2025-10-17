# Prometheus Exporter for N.I.N.A.

The **Prometheus Exporter** plugin exposes various equipment and image metrics from [N.I.N.A.](https://nighttime-imaging.eu) (Nighttime Imaging 'N' Astronomy) as Prometheus metrics that can be scraped by [Prometheus](https://prometheus.io/). These metrics can then be consumed for graphing, alerting, and analysis using tools such as [Grafana](https://grafana.com/).

## How It Works

This plugin exposes an HTTP endpoint at `http://localhost:9999/metrics` (configurable port) that Prometheus can scrape. Metrics are provided for each class of connected equipment and include statistics for each saved image.

Unlike push-based systems, Prometheus works by scraping (pulling) metrics from your application at regular intervals. The plugin keeps all metrics up-to-date in memory, and Prometheus retrieves them when it scrapes the endpoint.

## Configuration

### Plugin Settings

1. **HTTP Port**: The port number where metrics will be exposed (default: 9999)
2. **Tagging Options**:
   - Tag with hostname
   - Tag with Profile name  
   - Tag with equipment name
   - Tag image filename
   - Tag full image path

### Prometheus Configuration

Add the following to your `prometheus.yml` configuration file:

```yaml
scrape_configs:
  - job_name: 'nina'
    static_configs:
      - targets: ['localhost:9999']
    scrape_interval: 15s
```

If N.I.N.A. is running on a different machine, replace `localhost` with the appropriate hostname or IP address.

## Metrics

All metrics are prefixed with `nina_` and follow Prometheus naming conventions (snake_case with unit suffixes).

### Astrometric Metrics

| Metric | Description | Type | Labels |
| ------ | ----------- | ---- | ------ |
| `nina_astro_moon_altitude_degrees` | Moon's altitude in degrees | gauge | - |
| `nina_astro_sun_altitude_degrees` | Sun's altitude in degrees | gauge | - |

### Camera Metrics

| Metric | Description | Type | Labels |
| ------ | ----------- | ---- | ------ |
| `nina_camera_sensor_temperature_celsius` | Sensor temperature in °C | gauge | camera_name, profile_name, host_name |
| `nina_camera_cooler_power_percent` | Cooler power level in percent | gauge | camera_name, profile_name, host_name |
| `nina_camera_battery_level` | Camera battery charge level | gauge | camera_name, profile_name, host_name |

### QHY-Specific Camera Metrics

| Metric | Description | Type | Labels |
| ------ | ----------- | ---- | ------ |
| `nina_qhy_sensor_air_pressure` | Sensor chamber air pressure | gauge | camera_name, profile_name, host_name |
| `nina_qhy_sensor_humidity` | Sensor chamber humidity | gauge | camera_name, profile_name, host_name |

### Focuser Metrics

| Metric | Description | Type | Labels |
| ------ | ----------- | ---- | ------ |
| `nina_focuser_temperature_celsius` | Focuser's temperature sensor in °C | gauge | focuser_name, profile_name, host_name |
| `nina_focuser_position` | Step number/position reported by focuser | gauge | focuser_name, profile_name, host_name |

### Guider Metrics

| Metric | Description | Type | Labels |
| ------ | ----------- | ---- | ------ |
| `nina_guider_rms_ra_arcsec` | RA RMS in arcseconds | gauge | guider_name, profile_name, host_name |
| `nina_guider_rms_dec_arcsec` | Declination RMS in arcseconds | gauge | guider_name, profile_name, host_name |
| `nina_guider_rms_arcsec` | Combined RMS in arcseconds | gauge | guider_name, profile_name, host_name |
| `nina_guider_rms_ra_pixel` | RA RMS in pixels | gauge | guider_name, profile_name, host_name |
| `nina_guider_rms_dec_pixel` | Declination RMS in pixels | gauge | guider_name, profile_name, host_name |
| `nina_guider_rms_pixel` | Combined RMS in pixels | gauge | guider_name, profile_name, host_name |
| `nina_guider_rms_peak_ra_arcsec` | RA peak RMS in arcseconds | gauge | guider_name, profile_name, host_name |
| `nina_guider_rms_peak_dec_arcsec` | Declination peak RMS in arcseconds | gauge | guider_name, profile_name, host_name |
| `nina_guider_rms_peak_arcsec` | Combined peak RMS in arcseconds | gauge | guider_name, profile_name, host_name |
| `nina_guider_rms_peak_ra_pixel` | RA peak RMS in pixels | gauge | guider_name, profile_name, host_name |
| `nina_guider_rms_peak_dec_pixel` | Declination peak RMS in pixels | gauge | guider_name, profile_name, host_name |
| `nina_guider_rms_peak_pixel` | Combined peak RMS in pixels | gauge | guider_name, profile_name, host_name |

### Mount Metrics

| Metric | Description | Type | Labels |
| ------ | ----------- | ---- | ------ |
| `nina_mount_altitude_degrees` | Altitude in degrees | gauge | mount_name, profile_name, host_name |
| `nina_mount_azimuth_degrees` | Azimuth in degrees | gauge | mount_name, profile_name, host_name |

### Rotator Metrics

| Metric | Description | Type | Labels |
| ------ | ----------- | ---- | ------ |
| `nina_rotator_mechanical_angle_degrees` | Mechanical angle in degrees | gauge | rotator_name, profile_name, host_name |
| `nina_rotator_angle_degrees` | Sky angle in degrees | gauge | rotator_name, profile_name, host_name |

### Weather Metrics

| Metric | Description | Type | Labels |
| ------ | ----------- | ---- | ------ |
| `nina_wx_cloud_cover_percent` | Cloud cover in percent | gauge | wx_device_name, profile_name, host_name |
| `nina_wx_dewpoint_celsius` | Dewpoint in °C | gauge | wx_device_name, profile_name, host_name |
| `nina_wx_humidity_percent` | Relative humidity in percent | gauge | wx_device_name, profile_name, host_name |
| `nina_wx_pressure_hpa` | Air pressure in hectopascals | gauge | wx_device_name, profile_name, host_name |
| `nina_wx_rain_rate_mm_per_hour` | Rain rate in mm/hour | gauge | wx_device_name, profile_name, host_name |
| `nina_wx_sky_brightness_lux` | Sky brightness in lux | gauge | wx_device_name, profile_name, host_name |
| `nina_wx_sky_quality_mag_per_arcsec2` | Sky quality in magnitudes/arcsecond² | gauge | wx_device_name, profile_name, host_name |
| `nina_wx_sky_temperature_celsius` | Sky temperature in °C | gauge | wx_device_name, profile_name, host_name |
| `nina_wx_star_fwhm` | Measured star FWHM | gauge | wx_device_name, profile_name, host_name |
| `nina_wx_temperature_celsius` | Ambient air temperature in °C | gauge | wx_device_name, profile_name, host_name |
| `nina_wx_wind_direction_degrees` | Wind direction in azimuthal degrees | gauge | wx_device_name, profile_name, host_name |
| `nina_wx_wind_gust_m_per_sec` | Wind gust speed in meters/second | gauge | wx_device_name, profile_name, host_name |
| `nina_wx_wind_speed_m_per_sec` | Wind speed in meters/second | gauge | wx_device_name, profile_name, host_name |

### Image Statistics Metrics

Statistics are provided only for images of type `LIGHT`. Calibration frames and snapshots are not processed.

| Metric | Description | Type | Labels |
| ------ | ----------- | ---- | ------ |
| `nina_image_mean` | Pixel mean value | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_median` | Pixel median value | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_std_deviation` | Pixel value standard deviation | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_mad` | Pixel value mean average deviation | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_min_adu` | Minimum pixel ADU value | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_min_adu_count` | Number of occurrences of min. pixel ADU value | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_max_adu` | Maximum pixel ADU value | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_max_adu_count` | Number of occurrences of max. pixel ADU value | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_hfr` | Average star HFR | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_hfr_std_deviation` | Standard deviation of measured stars' HFR | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_star_count` | Count of stars in the image | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_fwhm` | Average star Full Width at Half Maximum (Hocus Focus only) | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_eccentricity` | Average star eccentricity (Hocus Focus only) | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_rms_avg_ra_arcsec` | Average guiding RMS of the RA axis during image exposure | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_rms_avg_dec_arcsec` | Average guiding RMS of the declination axis during image exposure | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_rms_avg_arcsec` | Combined average RMS during image exposure | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_rms_peak_ra_arcsec` | Peak guiding RMS of the RA axis during image exposure | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_rms_peak_dec_arcsec` | Peak guiding RMS of the declination axis during image exposure | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |
| `nina_image_rms_peak_arcsec` | Combined peak RMS during image exposure | gauge | image_file_name, target_name, sequence_title, camera_name, readout_mode, profile_name, host_name |

### Status Event Metrics

| Metric | Description | Type | Labels |
| ------ | ----------- | ---- | ------ |
| `nina_status_count_total` | Count of status events by type | counter | event_type, device_type, profile_name, host_name |

Event types include: `camera_connected`, `camera_disconnected`, `mount_slewed`, `guiding_started`, `image_saved`, etc.

### Plugin Information

| Metric | Description | Type | Labels |
| ------ | ----------- | ---- | ------ |
| `nina_prometheus_exporter_info` | Plugin version information | gauge | version |

## Grafana Dashboard

A sample Grafana dashboard is included in the `Examples/` directory. Import this JSON file into Grafana to get started with visualizing your N.I.N.A. metrics.

## Troubleshooting

### Metrics endpoint not accessible

- Verify the plugin is enabled in N.I.N.A.
- Check the configured port is not blocked by firewall
- Ensure no other application is using the configured port
- On Windows, you may need to reserve the URL with:
  ```
  netsh http add urlacl url=http://+:9999/ user=Everyone
  ```
  (Replace 9999 with your configured port)

### Prometheus not scraping metrics

- Verify Prometheus configuration includes the correct target
- Check Prometheus logs for scrape errors
- Ensure Prometheus can reach the N.I.N.A. machine on the network
- Test the endpoint manually: `http://localhost:9999/metrics`

## Getting Help

Help for this plugin may be found in the **#plugin-discussions** channel on the NINA project [Discord chat server](https://discord.gg/nighttime-imaging) or by filing an issue report at this plugin's [Github repository](https://github.com/daleghent/nina-prometheus-exporter/issues).
