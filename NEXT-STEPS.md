# Next Steps: Repository Rename

## ✅ Completed

All code has been successfully renamed from InfluxDB Exporter to Prometheus Exporter:

- ✅ Project files renamed (`Prometheus Exporter.csproj`, `Prometheus Exporter.sln`)
- ✅ All source files renamed (Instructions, Interfaces, etc.)
- ✅ All namespaces updated (`DaleGhent.NINA.PrometheusExporter`)
- ✅ All XAML references updated
- ✅ All using statements and internal references updated
- ✅ 4 commits made with all changes

## 🔄 Remaining: GitHub Repository Rename

Your current remotes:
```
jewzaam  git@github.com:jewzaam/nina-influxdb-exporter.git
origin   https://github.com/daleghent/nina-influxdb-exporter.git
```

### Option A: Rename Existing Repository (Recommended)

If you own `jewzaam/nina-influxdb-exporter`:

1. **On GitHub**: Go to your repository settings and rename it to `nina-prometheus-exporter`
   - Navigate to: https://github.com/jewzaam/nina-influxdb-exporter/settings
   - Under "Repository name", change to: `nina-prometheus-exporter`
   - Click "Rename"

2. **Update local remote**:
   ```powershell
   git remote set-url jewzaam git@github.com:jewzaam/nina-prometheus-exporter.git
   ```

3. **Push changes**:
   ```powershell
   git push jewzaam main
   ```

### Option B: Create New Repository

If you prefer to create a fresh repository:

1. **On GitHub**: Create new repository `nina-prometheus-exporter`

2. **Update local remote**:
   ```powershell
   git remote remove jewzaam
   git remote add jewzaam git@github.com:jewzaam/nina-prometheus-exporter.git
   ```

3. **Push changes**:
   ```powershell
   git push -u jewzaam main
   ```

## 📊 Current Branch Status

```
Branch: main
Ahead of origin/main by 4 commits:
- 36141be Update plan-to-fix-naming.md with completed items
- 0274095 Complete rename from InfluxDB to Prometheus Exporter
- 482594c Add plan to fix naming references
- 2862db8 Initial steps in converting to Prometheus exporter
```

## 🧪 Testing Checklist

After pushing, you should test:

- [ ] Solution builds successfully
- [ ] No compilation errors or warnings  
- [ ] Plugin loads in NINA
- [ ] Metrics endpoint accessible at `http://localhost:9999/metrics`
- [ ] Metrics are being exported correctly
- [ ] Labels are correct on metrics

## 📝 Documentation Updates Still Needed

- [ ] Update `CHANGELOG.md` with conversion notice
- [ ] Update or note that `Examples/Example NINA Dashboard.json` needs conversion to Prometheus queries

## ❓ Notes

- The original `origin` remote still points to `daleghent/nina-influxdb-exporter` (the upstream/original repo)
- You may want to keep this if you want to track the original project
- Or remove it with: `git remote remove origin`
- Historical references in `CHANGELOG.md` and example dashboard were intentionally left as-is

