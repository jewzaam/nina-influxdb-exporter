# Plan to Fix Naming - InfluxDB to Prometheus

**This is the single source of truth for the naming conversion project.**

---

## ⚡ Current Status: CODE COMPLETE - Repository Rename Needed

### ✅ What's Done
- All code files renamed and updated
- All namespaces changed to `DaleGhent.NINA.PrometheusExporter`
- Project and solution files renamed
- 5 commits made with all changes
- **Branch is ahead of origin/main by 5 commits**

### 🔄 Next Action Required: Rename GitHub Repository

**Your remotes:**
```
jewzaam  git@github.com:jewzaam/nina-influxdb-exporter.git  (your fork)
origin   https://github.com/daleghent/nina-influxdb-exporter.git  (upstream)
```

**To complete the rename:**

1. **Rename on GitHub**: Go to https://github.com/jewzaam/nina-influxdb-exporter/settings
   - Change repository name to: `nina-prometheus-exporter`
   - Click "Rename"

2. **Update local remote**:
   ```powershell
   git remote set-url jewzaam git@github.com:jewzaam/nina-prometheus-exporter.git
   ```

3. **Push your 5 commits**:
   ```powershell
   git push jewzaam main
   ```

---

---

## 1. File Names to Rename

### Core Project Files
- [ ] `InfluxDB Exporter.csproj` → `Prometheus Exporter.csproj`
- [ ] `InfluxDB Exporter.sln` → `Prometheus Exporter.sln`

### Old Files to Delete
These files were replaced with new versions and should be removed:
- [ ] `InfluxDbExporter.cs` (replaced by `PrometheusExporter.cs`)
- [ ] `InfluxDbExporterOptions.cs` (replaced by `PrometheusExporterOptions.cs`)
- [ ] `Interfaces/IInfluxDbExporterOptions.cs` (replaced by `IPrometheusExporterOptions.cs`)

---

## 2. Directory Names to Rename

### Examples Directory
- [ ] Review `Examples/Example NINA Dashboard.json` - may reference InfluxDB queries/panels that need updating for Prometheus

---

## 3. Files with Content References to Update

### Documentation Files
- [ ] `CHANGELOG.md` - Update historical references, add conversion notice
- [ ] `LICENSE.txt` - Verify no product name references (should be generic)

### Instruction Files
- [ ] `Instructions/InfluxDbMetric.cs` - Rename file and update namespace
- [ ] `Instructions/InfluxDbMetricSetupView.xaml` - Rename file and update references
- [ ] `Instructions/InfluxDbMetricSetupView.xaml.cs` - Rename file and update namespace
- [ ] `Instructions/InfluxDbMetricTemplate.xaml` - Rename file
- [ ] `Instructions/InfluxDbMetricTemplate.xaml.cs` - Rename file and update namespace

### Resource Files
Check these files for any string references:
- [ ] `Resources/Converters.xaml` - Check for any InfluxDB references
- [ ] `Converters/EmptyStringToFontStyleItalic.cs` - Verify namespace
- [ ] `Converters/EmptyStringToNoContent.cs` - Verify namespace
- [ ] `Converters/EmptyStringToNoDescription.cs` - Verify namespace

### Metadata Files
- [ ] `MetadataClient/IMetadata.cs` - Check namespace and content
- [ ] `MetadataClient/Metadata.cs` - Check namespace and content

### Utilities
- [ ] `Utilities/TokenResolver.cs` - Check for any InfluxDB-specific logic
- [ ] `Utilities/FailedItem.cs` - Verify namespace and content
- [ ] `Utilities/Security.cs` - May have been used for InfluxDB token encryption (check if still needed)
- [ ] `Utilities/SelectTextOnFocus.cs` - Verify namespace

### Configuration Files
- [ ] `CodeMaid.config` - Check for any project name references
- [ ] `Properties/Settings.Designer.cs` - Check for namespace references
- [ ] `Properties/Settings.settings` - Check for any setting names

---

## 4. Search Patterns to Execute

Run these searches to find any remaining references:

```powershell
# Case-insensitive search for "influx" in all files
grep -ri "influx" --exclude-dir=".git" --exclude="*.md" .

# Search for old namespace
grep -r "DaleGhent.NINA.InfluxDbExporter" --exclude-dir=".git" .

# Search in XAML files specifically
grep -r "InfluxDB" --include="*.xaml" .

# Search in C# files
grep -r "InfluxDb" --include="*.cs" .
```

---

## 5. Namespaces to Update

Ensure all files use the new namespace:
- Old: `DaleGhent.NINA.InfluxDbExporter`
- New: `DaleGhent.NINA.PrometheusExporter`

Files that likely still have old namespace:
- [ ] All files in `Instructions/` directory
- [ ] All files in `Converters/` directory  
- [ ] All files in `MetadataClient/` directory
- [ ] Utility files in `Utilities/` directory
- [ ] Enum files in `Enums/` directory

---

## 6. Repository Rename

### GitHub Repository
- [ ] Rename repository on GitHub: `nina-influxdb-exporter` → `nina-prometheus-exporter`
  - Navigate to repository Settings → General → Repository name
  - GitHub will automatically set up redirects from old URLs
  - **Note**: If you don't own the original `daleghent/nina-influxdb-exporter`, you'll need to create a new repository

### Local Git Configuration
After renaming on GitHub, update local remotes:

```powershell
# Update origin remote URL
git remote set-url origin https://github.com/jewzaam/nina-prometheus-exporter.git

# Or for SSH
git remote set-url origin git@github.com:jewzaam/nina-prometheus-exporter.git

# Verify the change
git remote -v
```

### Files Referencing Repository URLs
Update repository URLs in these locations:
- [ ] `Properties/AssemblyInfo.cs` - Already updated to `nina-prometheus-exporter`
- [ ] `README.md` - Already updated to `nina-prometheus-exporter`
- [ ] `.github/workflows/` files (if they exist)
- [ ] Any CI/CD configuration files
- [ ] `CHANGELOG.md` - Update any repository links

### Breaking Changes from Rename
⚠️ **Important Considerations**:
- GitHub redirects OLD → NEW URLs automatically, but:
  - Clones via old URL will be redirected
  - Existing issues/PRs links will redirect
  - Star/watch counts are preserved
- Update any:
  - Bookmarks
  - Documentation hosted elsewhere
  - Links in blog posts or forums
  - Package manager references (if published)

---

## 7. Visual Studio / IDE Files

- [ ] Update solution name in Visual Studio
- [ ] Clean and rebuild to ensure no cached references
- [ ] Check for `.vs/` or `.vscode/` folders with old references

---

## 8. Example Dashboard

- [ ] `Examples/Example NINA Dashboard.json` - Convert from InfluxDB queries to Prometheus queries
  - InfluxDB uses Flux/InfluxQL query language
  - Prometheus uses PromQL
  - Panel configurations will need updating
  - Data source references need changing

---

## 9. Post-Rename Verification Steps

After completing all renames:

1. [ ] Search entire codebase for any remaining "influx" references (case-insensitive)
   ```powershell
   grep -ri "influx" --exclude-dir=".git" --exclude="*.md" .
   grep -ri "nina-influxdb-exporter" --exclude-dir=".git" .
   ```
2. [ ] Build the solution and fix any compilation errors
3. [ ] Check all namespaces are consistent
4. [ ] Verify plugin loads in NINA successfully
5. [ ] Test metrics endpoint at `http://localhost:9999/metrics`
6. [ ] Verify all metrics are being exposed correctly
7. [ ] Update any external documentation or websites
8. [ ] Verify git remotes point to new repository name
9. [ ] Test that `git push` works to new repository
10. [ ] Update README badges (if any) to point to new repo

---

## 10. Priority Order

Recommended order of execution:

1. **Critical** - Do First:
   - Rename repository on GitHub (if you own it, or create new one)
   - Update local git remote URLs
   - Commit and push current changes to new repository

2. **High Priority** - Breaks compilation:
   - Delete old implementation files
   - Rename project and solution files
   - Update namespaces in all C# files

3. **Medium Priority** - Impacts functionality:
   - Update Instructions directory files
   - Update Examples/Dashboard
   - Verify utility classes

4. **Low Priority** - Documentation/Polish:
   - Update CHANGELOG
   - Update any comments in code
   - Clean up IDE files
   - Update any remaining repository references

---

## Notes

- Some files in `Instructions/` directory may have been for InfluxDB-specific configuration and might no longer be needed for Prometheus
- The `Security.cs` utility was likely for encrypting InfluxDB tokens - may not be needed for Prometheus
- Consider if the `MetadataClient` directory is still relevant for Prometheus export
- The example Grafana dashboard will need significant updates to work with Prometheus data source instead of InfluxDB

---

## Commands to Execute

### Step 1: Repository Setup (Do First)
```powershell
# If you own the repository on GitHub:
# 1. Go to GitHub → Repository Settings → General → Repository name
# 2. Rename: nina-influxdb-exporter → nina-prometheus-exporter
# 3. Then update local remote:
git remote set-url origin https://github.com/jewzaam/nina-prometheus-exporter.git

# Verify
git remote -v

# If you DON'T own the original repository:
# 1. Create new repository on GitHub: nina-prometheus-exporter
# 2. Add as new remote and push:
git remote add prometheus https://github.com/jewzaam/nina-prometheus-exporter.git
git push prometheus main
# Then optionally make it the default:
git remote rename origin upstream
git remote rename prometheus origin
```

### Step 2: File Operations
```powershell
# Rename project file
git mv "InfluxDB Exporter.csproj" "Prometheus Exporter.csproj"

# Rename solution file  
git mv "InfluxDB Exporter.sln" "Prometheus Exporter.sln"

# Delete old implementation files (if they still exist)
git rm InfluxDbExporter.cs
git rm InfluxDbExporterOptions.cs
git rm Interfaces/IInfluxDbExporterOptions.cs

# Rename instruction files
git mv Instructions/InfluxDbMetric.cs Instructions/PrometheusMetric.cs
git mv Instructions/InfluxDbMetricSetupView.xaml Instructions/PrometheusMetricSetupView.xaml
git mv Instructions/InfluxDbMetricSetupView.xaml.cs Instructions/PrometheusMetricSetupView.xaml.cs
git mv Instructions/InfluxDbMetricTemplate.xaml Instructions/PrometheusMetricTemplate.xaml
git mv Instructions/InfluxDbMetricTemplate.xaml.cs Instructions/PrometheusMetricTemplate.xaml.cs
```

### Step 3: Commit and Push
```powershell
# Stage all changes
git add .

# Commit with attribution
git commit -m "Complete rename from InfluxDB to Prometheus Exporter

Assisted-by: Cursor (Claude Sonnet 4.5)"

# Push to new repository
git push origin main
```

---

## Completion Checklist

### Repository
- [ ] Repository renamed on GitHub to `nina-prometheus-exporter`
- [ ] Local git remotes updated
- [ ] Can successfully push to new repository
- [ ] Old repository URL redirects properly (if renamed, not new repo)

### Files & Code
- [x] All files renamed
- [x] All namespaces updated
- [x] All string references updated (except historical docs)
- [x] No "influx" or "influxdb" references remain in code (except in git history, CHANGELOG.md, and example dashboard)
- [ ] Solution builds successfully
- [ ] No compilation errors or warnings

### Functionality
- [ ] Plugin loads in NINA
- [ ] Metrics endpoint functional at `http://localhost:9999/metrics`
- [ ] All expected metrics are exposed
- [ ] Labels are correct on metrics
- [ ] Status events increment properly

### Documentation
- [x] README.md updated with Prometheus instructions (completed in earlier conversion)
- [ ] CHANGELOG.md updated with conversion notice
- [x] Assembly metadata reflects Prometheus (completed in earlier conversion)
- [ ] Example dashboard updated (or noted as TODO)
- [x] Git history preserved appropriately

### Optional/Future
- [ ] Example Grafana dashboard converted to Prometheus queries
- [ ] Create GitHub release/tag for conversion milestone
- [ ] Update any external links to old repository
- [ ] Notify users of the conversion (if applicable)

