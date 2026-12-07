# Changelog

All notable changes to this project will be documented in this file.

From 2.1.0 on, the package version matches the Terminal.Gui version it targets (see "Versioning" in the README).

## [2.6.0]

Targets **Terminal.Gui 2.6.0**.

### 🔧 Changed

- `Mappings.cs` regenerated from Terminal.Gui 2.6.0: `AssignHotKeys` is now `bool?` (was `bool`). XAML values are unchanged (`AssignHotKeys="True"`). No API added or removed.

## [2.5.0]

Targets **Terminal.Gui 2.5.0**.

### ✨ Added

- `Mappings.cs` regenerated from Terminal.Gui 2.5.0. New members: `TextChanging` (event, all views), `CanEdit` (property). No API removed.

## [2.4.17]

Targets **Terminal.Gui 2.4.17**. No public API change in Terminal.Gui, mappings unchanged.

## [2.4.16]

Targets **Terminal.Gui 2.4.16**. No public API change in Terminal.Gui, mappings unchanged.

## [2.4.15]

Targets **Terminal.Gui 2.4.15**. No public API change in Terminal.Gui, mappings unchanged.

## [2.4.13]

Targets **Terminal.Gui 2.4.13**. No public API change in Terminal.Gui, mappings unchanged.

## [2.4.12]

Targets **Terminal.Gui 2.4.12**. No public API change in Terminal.Gui, mappings unchanged.

## [2.4.11]

Targets **Terminal.Gui 2.4.11**. No public API change in Terminal.Gui, mappings unchanged.

## [2.4.10]

Targets **Terminal.Gui 2.4.10**. No public API change in Terminal.Gui, mappings unchanged.

## [2.4.9]

Targets **Terminal.Gui 2.4.9**. No public API change in Terminal.Gui, mappings unchanged.

## [2.4.8]

Targets **Terminal.Gui 2.4.8**.

### ✨ Added

- `Mappings.cs` regenerated from Terminal.Gui 2.4.8. New members: `ZoomLevelChanged` (event). No API removed.

## [2.4.7]

Targets **Terminal.Gui 2.4.7**.

### ✨ Added

- `Mappings.cs` regenerated from Terminal.Gui 2.4.7. New members: `UseRasterGraphics` (property). No API removed.

## [2.4.6]

Targets **Terminal.Gui 2.4.6**. No public API change in Terminal.Gui, mappings unchanged.

## [2.4.5]

Targets **Terminal.Gui 2.4.5**. No public API change in Terminal.Gui, mappings unchanged.

## [2.4.4]

Targets **Terminal.Gui 2.4.4**.

### ✨ Added

- `Mappings.cs` regenerated from Terminal.Gui 2.4.4. New members: `AllowSixelUpscaling` (property), `MaxSixelPaletteColors` (property), `UseBackgroundRendering` (property), `ZoomLevel` (property). No API removed.

## [2.4.3]

Targets **Terminal.Gui 2.4.3**.

### ✨ Added

- `Mappings.cs` regenerated from Terminal.Gui 2.4.3. New members: `CheckedChanged` (event), `CheckboxMode` (property). No API removed.

## [2.4.2]

Targets **Terminal.Gui 2.4.2**. No public API change in Terminal.Gui, mappings unchanged.

## [2.4.1]

Targets **Terminal.Gui 2.4.1**. No public API change in Terminal.Gui, mappings unchanged.

## [2.4.0]

Targets **Terminal.Gui 2.4.0** (there is no Terminal.Gui 2.3). No public API change compared to 2.2.3, mappings unchanged.

## [2.2.3]

Targets **Terminal.Gui 2.2.3**. No public API change in Terminal.Gui, mappings unchanged.

## [2.2.2]

Targets **Terminal.Gui 2.2.2**. No public API change in Terminal.Gui, mappings unchanged.

## [2.2.1]

Targets **Terminal.Gui 2.2.1**.

### ✨ Added

- `Mappings.cs` regenerated from Terminal.Gui 2.2.1: new `Pasting` / `Pasted` events on all views. No API removed.

## [2.2.0]

Targets **Terminal.Gui 2.2.0**.

### ✨ Added

- `Mappings.cs` regenerated from Terminal.Gui 2.2.0: new views `Code` and `ImageView`. No API removed.

### ⚠️ Deprecated (Terminal.Gui 2.2.0)

- `TextView` is marked `[Obsolete]` by Terminal.Gui (superseded by gui-cs/Editor's `EditorView`): still supported, but it now raises warning CS0618.

## [2.1.0]

Targets **Terminal.Gui 2.1.0** (previously 2.0.0-develop.5264).

### 🔧 Changed

- Version scheme: package version = Terminal.Gui version, 4th number for fixes (`2.1.0.1`). Set in `Directory.Build.props` (`TerminalGuiVersion`).
- `Mappings.cs` regenerated from Terminal.Gui 2.1.0: new views (`LinearSelector`, `LinearMultiSelector`, `Markdown`, `MarkdownCodeBlock`, `MarkdownTable`…).

### ⚠️ Breaking (Terminal.Gui 2.1.0 API changes)

- `TableView`: `CellActivated`, `CellToggled`, `SelectedCellChanged`, `CellActivationKey`, `SelectedRow`, `SelectedColumn` removed. Use `ValueChanged` (`TableSelection.SelectedCell`) or `Accepted`.
- `TreeView`: `ObjectActivated`, `ObjectActivationKey`, `ObjectActivationButton` removed. Use `Accepted`.
- `TreeNode`: no more `TreeNode(string)` constructor; use `new TreeNode { Text = "…" }`.

## [Unreleased] - 2024-12-XX

### ✨ Added

- **Complete MVVM support** with data binding
  - `x:DataType` attribute to simplify bindings
  - `OneWay` binding support (default)
  - `TwoWay` binding support for `TextField`, `TextView`, `CheckBox`
  - Auto-detection of binding source (ViewModel or Self)

- **Automatic binding code generation**
  - `SetupBindings()` method generated automatically
  - `PropertyChanged` handling for updates
  - Computed properties support

- **Array properties support**
  - Automatic detection of array type properties

- **Numeric properties**
  - Support for `int` values in selectors
  - No quotes around numeric values

- **Complete documentation**
  - Complete XAML format guide (`docs/format.md`)
  - Detailed MVVM guide (`docs/mvvm-guide.md`)
  - Technical implementation documentation (`BINDING_IMPLEMENTATION.md`)
  - README with quick start

### 🔧 Fixed

- **Event duplication**: Events are no longer generated as properties AND events
  - Before: `TxtUserName.TextChanged = "OnUserNameChanged"; TxtUserName.TextChanged += OnUserNameChanged;`
  - After: `TxtUserName.TextChanged += OnUserNameChanged;`

- **Uninitialized Root field**: The `Root` field (root element with `x:Name`) is now initialized
  - Added `Root = this;` in `InitializeComponent()`

- **Non-existent SetNeedsDisplay()**: Removed call to this method that doesn't exist in Terminal.Gui v2

- **Duplicate binding errors**: Binding `switch case` statements no longer generate duplicates
  - Smart grouping by property name

### 🎨 Improved

- **Simplified binding syntax**
  - Before: `{Bind ViewModel.Status}`
  - After: `{Bind Status}` (with `x:DataType="ViewModel"`)

- **Property mappings**
  - Added `IsNumericProperty()` for `int` properties
  - Added `IsArrayProperty()` for `string[]` properties
  - Specific mappings for `RadioGroup`

### 📚 Examples

- **SimpleApp**: Demo without ViewModel (static values + events)
- **MvvmApp**: MVVM demo with custom ViewModels
- **CommunityMvvmApp**: Demo with CommunityToolkit.Mvvm

All examples now use:
- ✅ `x:DataType` for simplified syntax
- ✅ Bindings to ViewModel properties
- ✅ `TwoWay` binding for user input

## [0.1.0] - Initial (Date unknown)

### Added

- Basic XAML-like source generator
- Support for basic Terminal.Gui controls
- XML parsing and C# code generation
- Event support
- Basic XAML validation

---

**Format based on** [Keep a Changelog](https://keepachangelog.com/en/1.0.0/)
