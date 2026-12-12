# WinForms UI Redesign Playbook for AI Agents

**Zero-context guide to replicate a pastel, rounded, icon-based redesign in a legacy C# WinForms project with Visual Studio 2026.**

> Audience: Claude, GitHub Copilot, DeepSeek, or any coding agent that receives a repository and the instruction:
> *"Redesign this WinForms app; fix tab order, control placement, and button flows."*
>
> Reference implementation: **PymeSoft**, a .NET Framework 4.0 WinForms POS. The reference is useful but not required; the rules below are self-contained.

---

## 0. How to use this document

1. Read **Part I** if you are an English-first agent (Claude, Copilot).
2. Read **Part II** if you are DeepSeek or prefer Chinese; it is the same playbook, condensed for execution.
3. Use **Part III** for C# code templates. Adapt namespaces and names; do not paste blindly.
4. Do **not** skip Sections 2, 3, and 10. Most failures in this kind of migration are process failures, not drawing failures.

**Reading order for a zero-context agent:**

```
Part I §2 (hard rules)
  → Part I §3 (discovery + baseline)
  → Part I §4–§8 (architecture + implementation)
  → Part III (code templates)
  → Part I §10 (verification)
  → Part I §11 (failure modes) when something breaks
```

---

## Quick start (5 minutes)

If you are about to start, do this first:

1. Run `git status`, build the untouched project, and capture one screenshot per form.
2. Read the hard rules in Part I §2. Do not write to the database.
3. Add `Theme`, `Ui`, `UiPage`, and the custom controls. Build before touching any form.
4. Migrate in this order: login → menu/dashboard → one CRUD form → the other catalogs → POS → reports/config.
5. For each form: `TableLayoutPanel` layout, explicit `TabIndex`, state machine, build, screenshot.
6. Verify with a clean clone, then commit in small steps.

**Do not attempt a full-app redesign in one pass.** The sequence is the safety mechanism.

## Contents

- **Part I — English playbook:** scope, hard rules, discovery, architecture, design language, step-by-step migration, control contracts, tab/state rules, VS 2026, verification, failure modes, definition of done, agent prompt.
- **Part II — DeepSeek 中文执行手册:** the same playbook condensed for Chinese-first execution.
- **Part III — Shared C# code templates:** Theme, Ui helpers, UiButton, UiTextBox, UiPage, UiCheckBox, UiComboBox, Icons, preview harness, silent data layer, csproj entries, report template.

---

# Part I — English playbook (Claude / Copilot)

## 1. Scope and non-goals
### In scope

- Existing C# WinForms desktop applications.
- Usually .NET Framework 4.x, possibly .NET 6/8 WinForms.
- Legacy absolute-positioned layouts, `Microsoft Sans Serif`, flat gray controls.
- Requests such as: modern visual identity, rounded controls, icons, consistent spacing, logical tab order, explicit button states, dashboard/menu redesign, better CRUD and POS flows.
- Visual Studio 2022/2026 users who still build the old project.

> This playbook is specifically for **WinForms**. If the project is WPF, MAUI, Avalonia, or web, stop and use a platform-specific approach; the layout and control rules do not transfer directly.

### Out of scope unless explicitly requested

- Migrating the app to WPF, MAUI, Avalonia, or a web frontend.
- Changing database schema, authentication, or business rules.
- Rewriting the data layer or adding an ORM.
- Replacing the whole application architecture.
- Running real sales, backups, deletes, or migrations for "testing".

### 1.1 Questions to ask before coding

Ask only what is necessary; if the user says "you decide", write down the assumptions you chose. For a zero-context handoff, the minimum questions are:

1. **Framework and platform:** .NET Framework 4.0/4.8 or .NET 8? x86 or AnyCPU? What is the exact build command?
2. **Visual identity:** required colors, logo, light/dark preference, accessible contrast, brand constraints. Do not impose the pastel palette if the project has a brand.
3. **Scope and priority:** which forms are in scope; which can stay legacy; is it acceptable to close the old menu when opening a module?
4. **Dependencies:** are third-party UI libraries/NuGet allowed, or must the project stay dependency-free?
5. **Data safety:** is there a test database? Can the agent run read-only queries? Is a "silent" flag acceptable in the data layer?
6. **Behavior preservation:** must control names, event handler names, constructors, and public methods remain unchanged? Are there external automations that depend on them?
7. **Designer policy:** is code-first layout acceptable, or must the Visual Studio designer remain the source of truth?
8. **Critical flows:** which flows must not regress (login, sale, credit, ticket printing, backup, deletion)?
9. **Accessibility:** keyboard-only operation, screen readers, high contrast, 125%/150% DPI.
10. **Git policy:** branch, commit granularity, whether the agent may push.

If the user cannot answer, use conservative defaults: preserve behavior, no new dependencies, no database writes, x86 if the current build is x86, and leave the framework untouched.

## 2. Non-negotiable rules

These rules protect the user's data and the existing behavior.

1. **Never run destructive database operations.** No `INSERT`, `UPDATE`, `DELETE`, `DROP`, `TRUNCATE`, sales, backups, or password changes during UI work unless the user explicitly asks.
2. **Never test by completing a real sale or deleting a real record.** Test enable/disable states, not the final commit action.
3. **Do not change the database schema, credentials, or connection strings** as part of a visual redesign.
4. **Preserve behavior first.** Keep event handler names, control names, SQL semantics, and public method signatures unless you update every reference.
5. **Build after every meaningful change.** A visual redesign that no longer compiles is not a redesign.
6. **Work one form at a time.** Do not rewrite ten designers in one unreviewable step.
7. **Commit at safe checkpoints.** Use a feature branch or at least clear commits. Do not push unless asked.
8. **Never silently retarget the framework.** Visual Studio 2026 may offer .NET 10/4.8; retargeting can break legacy references and deployment. Ask first.
9. **Do not rely on the WinForms designer after hand-writing layout code.** It can rewrite your code. Build and run instead.
10. **Do not use C# syntax newer than the project supports.** This playbook targets C# 4 / .NET Framework 4.0 in legacy projects.

## 3. Discovery: establish context before touching UI

### 3.1 Repository sanity check

Run and record:

```powershell
pwd
git status --short
git log --oneline -5
Get-ChildItem -Filter *.csproj
Get-ChildItem -Filter *.sln
```

If `git status` is not clean, read `git diff` before editing. Preserve the user's uncommitted work. Do not run `git reset`, `git checkout -- .`, or `git clean`. If the baseline is mixed with user changes, create a branch/commit only with the user's agreement.

Check the project file for:

- `<TargetFrameworkVersion>` (e.g., `v4.0`, `v4.7.2`, `net8.0-windows`).
- `<TargetFrameworkProfile>` (e.g., `Client`). The Client Profile can reject assemblies.
- `<PlatformTarget>` and solution platform (`x86` is common for legacy MySQL/third-party DLLs).
- `<Reference>` with absolute `HintPath` values pointing to another machine.
- `<Compile Include>` entries. Old-style projects do **not** auto-include new files; SDK-style projects do.
- `<Content>` / `<None>` items with `CopyToOutputDirectory`.
- `packages.config`, NuGet references, or vendored DLLs in `lib/`.

### 3.2 Build the untouched baseline

Find a working build command. For .NET Framework 4.0, the most reliable is often:

```powershell
& "C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe" .\App.sln /p:Configuration=Debug /p:Platform=x86
```

If that fails:

- Try the VS 2026 MSBuild path (`MSBuild\Current\Bin\MSBuild.exe`).
- Try `dotnet build` only for SDK-style projects; it usually cannot build old non-SDK .NET Framework projects.
- Do not "fix" the build by retargeting until you understand the references.

**Baseline acceptance:** the app builds, or you have a precise list of pre-existing errors. Never blame your redesign for errors that already existed.

### 3.3 Form and control inventory

List every form, designer, and event handler:

```powershell
Get-ChildItem -Recurse -Filter *.Designer.cs |
  Select-Object FullName, Length

Select-String -Path *.Designer.cs -Pattern '\+= new .*EventHandler' |
  ForEach-Object { "$($_.Filename):$($_.LineNumber): $($_.Line.Trim())" }
```

For each form, record:

- Form class name and constructor parameters.
- All controls and their names.
- Event handlers and which controls they are attached to.
- Data queries and write operations.
- Which buttons are enabled/disabled initially.
- Which fields are read-only.
- What happens on close (some apps reopen a menu from `FormClosing`).
- Any custom libraries (`MySql.Data`, reporting DLLs, barcode DLLs).

**Critical checks that often reveal pre-existing bugs:**

- Designer references a file that no longer exists (`Form1.cs` while the real form is `frmAcceso.cs`).
- Designer event points to a handler that reads the wrong grid column.
- SQL aliases do not match the column names used in code.
- Date format does not fit the database column.
- A control is declared after it is first used in `InitializeComponent`.

Fix only what is necessary to make the redesign safe. Note the rest as technical debt.

### 3.4 Data safety

Before any UI run:

- Point the app at a **copy** of the database, or use read-only screens, or add a `Silencioso` flag to the data layer that suppresses `MessageBox` and uses no writes.
- Never click `Cobrar`, `Guardar`, `Eliminar`, `Respaldar`, or equivalent during screenshot/smoke tests.
- If the app auto-saves on close, test with empty forms.
- Confirm no triggers or "demo mode" writes on `Form.Load`.

### 3.5 Baseline screenshots

Create an off-screen WinForms harness (code in Part III §A6):

- Instantiate each form.
- Place it off-screen.
- Show it, process events, `DrawToBitmap`, save PNG.
- Close it with no pending edits.

Capture before/after screenshots. This is the only reliable way for an agent to "see" WinForms.

## 4. Architecture

### 4.1 Why a static `Estilos` class is not enough

A class like this is a useful prototype:

```csharp
public class Estilos {
    public static Color Fondo = Color.FromArgb(30, 30, 46);
    public static void EstilizarBoton(Button btn, ...) {
        btn.MouseEnter += (s, e) => btn.BackColor = hover;
        btn.MouseLeave += (s, e) => btn.BackColor = color;
    }
}
```

Problems:

- Public mutable static state.
- Event handlers cannot be removed; repeated styling stacks handlers.
- No disabled, pressed, selected, active, or focus states.
- Standard WinForms buttons/combos are not truly rounded; `FlatStyle` only approximates.
- No layout, spacing, hierarchy, or tab order.
- Styles are reapplied per form with arbitrary variations.
- Fonts are created once and never disposed; DPI behavior is undefined.

### 4.2 Target architecture

```
Theme (immutable tokens)
   ↓
Custom controls (own drawing + own states)
   ↓
UiPage / layout containers (position + hierarchy)
   ↓
Form state machine (Ver / Nuevo / Editar, cart state, etc.)
   ↓
Explicit TabIndex + TabStop rules
```

This separation is the key idea. A static token class is fine; a static "do everything" styling class is not.

### 4.3 Reference file tree

```
UI/
  Theme.cs                 // colors, fonts, spacing, radii
  Icons.cs                 // Segoe MDL2 glyph constants
  Ui.cs                    // rounded paths, factories, grid styling
  UiPage.cs                // standard form shell: header, back, content
  Controls/
    UiButton.cs            // rounded, icon, hover/pressed/disabled
    UiTextBox.cs           // rounded field + cue banner + inner TextBox
    UiComboBox.cs          // custom dropdown, no native arrow/border
    UiCard.cs              // rounded surface
    UiBadge.cs             // pill/status label
    UiCheckBox.cs          // themed checkbox
```

### 4.4 Custom controls vs a library

| Option | Pros | Cons | When to choose |
|---|---|---|---|
| Custom controls | Zero dependencies, full control, matches any palette, .NET Framework 4.0 friendly | More code, you own accessibility/DPI/edge cases | Legacy app, no NuGet, strong custom identity |
| Krypton Toolkit | Mature, free/BSD, theme engine | Older visual language, theme API learning curve | Large internal WinForms app that wants standard components |
| ReaLTaiizor | Modern open-source controls, rounded look | Third-party dependency, design consistency work | Quick modernization with some dependency tolerance |
| Guna UI / Bunifu | Polished commercial controls | License cost, vendor lock-in | Commercial app with budget |
| DevExpress / Telerik | Full suite, support | Expensive, heavy | Enterprise app |
| WPF + MahApps/MaterialDesign | Best long-term UI, XAML, DPI | Rewrite, new architecture | New version of the product |

**Recommendation for a legacy WinForms app:** custom design system for the shell and core controls; evaluate a library only if the team explicitly accepts the dependency. For a new product, WPF/.NET 8 or web is usually a better long-term bet.

## 5. Design language

### 5.1 Palette (pastel blue / yellow identity)

| Token | Hex | Use |
|---|---|---|
| Background | `#F5F9FD` | Form background |
| Surface | `#FFFFFF` | Cards, fields |
| Surface blue | `#EEF7FE` | Selected nav, info panels |
| Surface yellow | `#FFF9E6` | Editing badges, highlights |
| Primary blue | `#A8D8F5` | Primary button, focus |
| Blue hover | `#69B2E2` | Hover |
| Blue pressed | `#58A3D6` | Pressed |
| Blue border | `#BEDCF2` | Input borders |
| Accent yellow | `#FFE29A` | Secondary action |
| Yellow hover | `#FFC84B` | Hover |
| Text | `#20304A` | Primary text |
| Text secondary | `#64748B` | Labels, help |
| Text muted | `#94A3B8` | Disabled |
| Border | `#DDE9F3` | Card/input border |
| Danger | `#F3A7A7` | Destructive actions |
| Success | `#A7E3C4` | Change, success |

Rules:

- Use pastel fills; reserve saturated colors for small accents.
- Body text must keep strong contrast: `#20304A` on `#FFFFFF` or `#F5F9FD`.
- Do not use pure black; use navy text.
- Primary actions: pastel blue with dark navy text.
- Secondary actions: pastel yellow.
- Destructive actions: pastel coral.
- Focus ring: blue, 1.5–2 px.
- Cards: 18 px radius; buttons: 12 px; fields: 11 px.

### 5.2 Typography and spacing

- Font: `Segoe UI` (fallback `Microsoft Sans Serif` if the OS lacks it).
- Icons: `Segoe MDL2 Assets` on Windows 10/11.
- Body: 9.75 pt; labels: 9 pt bold uppercase; section: 11 pt bold; page title: 18 pt bold; brand: 22–26 pt; total: 24 pt.
- Spacing scale: 8, 12, 16, 20, 24 px. Be consistent; do not mix 7, 13, 17.
- Minimum control height: 40–42 px for fields and buttons; 38–40 px for table rows.
- Use `Padding` on cards (18–24 px), not manual offsets for every child.

### 5.3 Layout patterns

**Login:** split screen. Left brand panel (pastel blue, logo, tagline), right white card with title, two fields, primary button, inline error label.

**Dashboard/menu:** fixed left sidebar (brand, nav buttons with icons, bottom utilities) + top bar (greeting, date, user chip) + content area (hero card, quick-access cards, summary cards). Sidebar width 240–260 px.

**Master-detail CRUD:** two columns. Left 380–420 px card with labeled fields and action grid (Nuevo/Guardar/Cancelar, Editar/Eliminar). Right card with search, count, and `DataGridView`.

**POS:** top client card; left column with product capture card and cart `DataGridView`; right 330–350 px summary card with totals, IVA checkbox, payment, charge/credit/cancel buttons.

**Reports/config:** filter card at top, result grid or info cards below.

Use `TableLayoutPanel` with explicit row/column styles. Use `Dock=Fill` for the main surface and `Anchor` for header actions. Avoid absolute `Location` except inside a fixed-size card.

## 6. Implementation sequence

Do this in order. Do not start with the biggest form.

### Step 1 — Create a safe baseline

- Read Sections 2–3.
- Build.
- Capture screenshots.
- Commit or create a branch.

### Step 2 — Add the design system

- Add `UI/` files.
- Add them to the project (`Compile Include` for old-style csproj).
- Build with no forms changed yet. Fix compile errors only in the new files.
- Do not add NuGet packages unless the user approves.

### Step 3 — Redesign the login form

Why first: it has no data grid, no complex state, and validates the visual language immediately.

- Wrap the form in a split layout.
- Replace textboxes with the custom field control.
- Add inline error label; remove message boxes for credential errors.
- Disable the submit button until both fields are non-empty.
- Set `AcceptButton`; ensure Enter on password submits.
- Ensure initial focus goes to the inner textbox, not the wrapper.
- Test tab: user → password → button.

### Step 4 — Redesign the main menu/dashboard

- Replace `MenuStrip` with a sidebar + content cards **or** restyle the existing menu if the user wants minimal change.
- Keep role-based visibility logic.
- If the app opens each module as a separate form and hides the menu, close the old menu when opening a module to avoid hidden form accumulation.
- Add a dashboard summary only if the data layer is safe to query read-only. If not, use static navigation cards.

### Step 5 — Choose one CRUD form as the template

- Implement the full state machine (`Ver`, `Nuevo`, `Editar`).
- Then replicate to the other catalogs with a script or careful copy, replacing table/column/entity names.
- Do not use blind global replacements without checking `UPDATE proveedors` style artifacts.

### Step 6 — Redesign the POS/sales form

- Replace parallel `ListBox` controls with a `DataGridView` bound to a `DataTable` cart.
- Do not decrement stock on "add to cart"; decrement on confirmed sale.
- Compute subtotal/IVA/total/payment/change in one `Recalcular()` method.
- Enable `Cobrar` only when payment >= total.
- Enable `Crédito` only when the client is not "public general" and payment < total.
- Confirm credit explicitly.
- Print the ticket from the cart rows, not from list controls.
- On close with a non-empty cart, confirm discard; no stock restore is needed if stock is decremented at sale.

### Step 7 — Redesign reports and configuration

- Reports: filter card + `DataGridView` + CSV export. Do not leave empty shells.
- Config: read-only connection values + "Test connection" button + status label. Do not fake a save.
- If a feature is not implemented, show an honest "coming soon" state, not a broken button.

### Step 8 — Cleanup and verification

- Remove unused test harnesses, dead labels, empty handlers.
- Build.
- Run all forms off-screen.
- Test tab order in edit/new modes.
- Verify no database writes occurred.
- Commit.

### Per-form migration checklist

- [ ] Read the form, designer, and event handlers.
- [ ] Capture a before screenshot.
- [ ] List controls, read-only fields, write operations, and close behavior.
- [ ] Wrap in `UiPage` or a `TableLayoutPanel` root.
- [ ] Replace standard buttons/fields with the custom controls.
- [ ] Rebuild the layout with rows/columns, not absolute positions.
- [ ] Set explicit `TabIndex`; skip read-only fields.
- [ ] Implement the state machine (`Ver`/`Nuevo`/`Editar`, cart, etc.).
- [ ] Preserve validation and database semantics.
- [ ] Build immediately.
- [ ] Capture an after screenshot.
- [ ] Run a non-destructive state smoke test.
- [ ] Commit the form.

### Commit strategy

Use small, reviewable commits:

1. `chore: baseline build and screenshots`
2. `feat(ui): add theme, shell and custom controls`
3. `feat(ui): redesign login`
4. `feat(ui): redesign dashboard`
5. `feat(ui): redesign <catalog> form`
6. `feat(ui): redesign point of sale`
7. `feat(ui): functional reports and configuration`
8. `docs: document UI system and flows`
9. `chore: verify clean clone build`

Do not squash everything into one commit if the change touched most of the app; the user needs to review behavior changes separately from visual changes.

## 7. Control contracts

### 7.1 `UiButton`

States: normal, hover, pressed, focused, disabled, active (nav).

Properties: `Kind` (Primary/Accent/Outline/Ghost/Danger/Nav/Icon), `IconGlyph`, `Active`, `AlinearIzquierda`, `IconoGrande`, `CornerRadius`.

Implementation notes:

- Derive from `Button`.
- `SetStyle(UserPaint | AllPaintingInWmPaint | OptimizedDoubleBuffer | ResizeRedraw | SupportsTransparentBackColor, true)`.
- `FlatStyle = Flat`, `FlatAppearance.BorderSize = 0`.
- Do not call `base.OnPaint`; draw a rounded path, border, icon, text.
- Use `TextRenderer.DrawText` for text and MDL2 glyphs.
- Disabled state must change fill, text, and border (not only opacity).
- `Cursor = Cursors.Hand`.
- Draw focus ring when `Focused` and `ShowFocusCues`.

### 7.2 `UiTextBox`

Composition, not a subclass of `TextBox`:

- Outer `Control` draws the rounded border, optional icon, focus ring.
- Inner `TextBox` with `BorderStyle=None` handles editing.
- Use `EM_SETCUEBANNER` (`0x1501`) for placeholder text:
  `SendMessage(inner.Handle, 0x1501, (IntPtr)1, placeholder)`.
- Expose `Text`, `Clear()`, `Focus()`, `PasswordChar`, `ReadOnly`, `MaxLength`, `SelectAll()`.
- Forward `TextChanged`, `KeyPress`, `KeyDown`, `KeyUp` from the inner textbox.
- Skip read-only fields in tab order by setting `inner.TabStop = false`.
- Do not create a transparent label over the textbox for placeholders; it hides the control or fails to paint.

### 7.3 `UiComboBox`

The native `ComboBox` inside a rounded border looks broken: double border, native arrow, gray rectangle. Recommended approach:

- Hidden `ComboBox` as item/Data source store.
- Custom drawn outer control: rounded border, selected text, chevron.
- `ToolStripDropDown` + `ListBox` for the popup; theme the list.
- Forward `SelectedIndexChanged`, `TextChanged`, `Items`, `DataSource`, `DisplayMember`, `ValueMember`, `SelectedItem`, `SelectedIndex`.
- `TabStop=true` on the outer control; hidden combo `TabStop=false`.
- Open on click, Enter, Space, or Down; close on Escape.
- If time is short, a native `ComboBox` with `FlatStyle.Flat` and a surrounding card is acceptable, but does not match the rest of the design.

### 7.4 `UiCard`, `UiBadge`, `UiCheckBox`

- `UiCard`: `Panel` with rounded fill/border, `ResizeRedraw | OptimizedDoubleBuffer`; set `BackColor` to the parent surface to avoid ugly corners. Use `Padding` for content.
- `UiBadge`: `Control` with pill fill and centered text; `TabStop=false` so it never receives focus.
- `UiCheckBox`: `CheckBox` with owner-draw; rounded 18 px box, check glyph, text; `AutoSize=false`.

**Do not use `Control.Region` for rounded corners.** It clips the control and produces jagged edges. Draw a `GraphicsPath` in `OnPaint` with `SmoothingMode.AntiAlias`.

### 7.5 `UiPage`

Base form for all pages except login/menu:

- Header panel (86 px): Back button, title, subtitle, right-side actions.
- Content panel: `Dock=Fill`, padding 24.
- `SetHeader(title, subtitle)`.
- `KeyPreview=true`.
- Global Esc behavior in derived forms.
- Do not let the base form call `InitializeComponent` of the derived form; the derived constructor does that and adds content to `Content`.

## 8. State machines and tab order

### 8.1 CRUD state machine

```csharp
private enum Modo { Ver, Nuevo, Editar }
private Modo _modo = Modo.Ver;
private int _id;

private void ActualizarEstado() {
    bool editando = _modo != Modo.Ver;
    txtNombre.Enabled = editando;
    // ...
    btnNuevo.Enabled = !editando;
    btnGuardar.Enabled = editando;
    btnCancelar.Enabled = editando;
    btnEditar.Enabled = !editando && _id > 0;
    btnEliminar.Enabled = !editando && _id > 0;
    dgDatos.Enabled = !editando;
    txtBuscar.Enabled = !editando;
}
```

Flow:

- **Ver:** fields disabled; Nuevo enabled; Editar/Eliminar only with selection; Guardar/Cancelar disabled.
- **Nuevo:** clear fields; fields enabled; Guardar/Cancelar enabled; Nuevo/Editar/Eliminar disabled; focus first field.
- **Editar:** fields enabled; Guardar/Cancelar enabled; primary key disabled; focus first editable field.
- **Guardar:** validate, write, reload, return to Ver, reselect saved row.
- **Cancelar:** return to Ver, clear/refresh selection.
- **Eliminar:** confirm; block if referenced; reload; return to Ver.

### 8.2 Tab order rules

- Set `TabIndex` explicitly, in visual/logical order.
- `TabStop=false` for labels, cards, badges, panels, and read-only wrapper fields.
- Do not put read-only fields in the Tab path (`inner.TabStop=false`).
- Container order matters: the form's content card and grid card are containers; their child `TabIndex` values order controls inside them.
- After the last field, the first action should be Guardar/Cobrar, not a random toolbar button.
- For POS: client → code → quantity → add → cart → IVA → payment → charge → credit → cancel.
- Test in edit mode, not only in view mode: disabled fields are skipped, so the sequence looks different.

### 8.3 Keyboard conventions

- Enter in a field moves to the next logical field; Enter in the last field triggers the primary action if enabled.
- Ctrl+S saves when applicable.
- F2 starts a new record when applicable.
- Esc cancels the current edit; if not editing, closes the form.
- In POS, Enter on the payment field triggers Cobrar only if enabled.
- Avoid a form-wide `AcceptButton` that fires the primary action from any field; it causes premature saves.

## 9. Visual Studio 2026 specifics

### 9.1 Project and build

- VS 2026 opens old non-SDK `.csproj` files, but may offer to retarget. **Do not accept without explicit user approval.**
- For .NET Framework 4.0, the Framework MSBuild (`v4.0.30319`) is often the only reliable builder. VS 2026's MSBuild may lack the 4.0 targeting pack.
- If retargeting to 4.8:
  - Change `<TargetFrameworkVersion>`.
  - Remove `<TargetFrameworkProfile>Client` if present (4.8 has no Client Profile).
  - Rebuild and re-test `MySql.Data`, report DLLs, and any COM/third-party references.
  - Check deployment/ClickOnce prerequisites.
- Keep `PlatformTarget=x86` if any dependency is x86 (legacy MySQL connector, barcode DLL, report DLL).
- `AnyCPU` + x86 DLLs → `BadImageFormatException`.
- Add new `.cs` files to `<Compile Include="...">` in old-style projects.
- Add images/logos as `<Content Include="..."><CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory></Content>`.
- Set `<Private>True</Private>` on references that are installed in the GAC but must be copied locally (classic `MySql.Data` problem).
- Delete stale `obj/` when you see `MSB3088: Could not read state file ... GenerateResource.Cache`.

### 9.2 Designer and custom controls

- Build the project once so custom controls appear in the toolbox.
- Custom controls in the designer can be fragile; hand-written `InitializeComponent` with explicit construction is valid C#.
- If you hand-write layout code, avoid reopening the designer; it can rewrite or lose code.
- Keep `InitializeComponent` conventional enough to compile; do not call virtual methods from it.
- For complex forms, code-first layout is often more reliable than patching generated designer coordinates.

### 9.3 DPI and fonts

- `Application.SetHighDpiMode` is not available in .NET Framework 4.0.
- Use `AutoScaleMode = AutoScaleMode.Dpi` and `AutoScaleDimensions = new SizeF(96F, 96F)` for new forms, or keep the existing mode if the app must preserve behavior.
- Test at 100% and 125% scaling. If the app is not DPI-aware, Windows bitmap-scales it; it will work but look softer.
- `Segoe MDL2 Assets` exists on Windows 10/11. If targeting Windows 7, add a fallback or draw vector icons.
- Do not create a new `Font` on every paint; use static readonly fonts in `Theme`.

### 9.4 C# language constraints

For C# 4 / .NET Framework 4.0, avoid:

- `nameof`
- `?.` and `?[]`
- String interpolation `$"{x}"`
- Expression-bodied members
- Auto-property initializers
- `using static`
- Tuples / deconstruction
- Local functions
- Pattern matching
- `record`
- `init` / required properties
- `Span<T>` / `Memory<T>` (not available)

Use:

- `delegate` / lambda expressions.
- Object initializers.
- `var`.
- `using` blocks.
- `List<T>`, `DataTable`, classic events.

If the project is SDK-style/.NET 8, the language rules relax, but keep the WinForms design principles.

## 10. Verification without side effects

### 10.1 Off-screen screenshot harness

Compile a tiny WinForms EXE against the built app:

```powershell
& "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe" `
  /nologo /target:winexe /platform:x86 `
  /out:"bin\Debug\Preview.exe" `
  /r:System.Windows.Forms.dll /r:System.Drawing.dll `
  /r:"bin\Debug\YourApp.exe" `
  "bin\Debug\Preview.cs"
```

The harness:

- Sets a `Silencioso` flag in the data layer via reflection (if available) to suppress `MessageBox`.
- Instantiates the form.
- Sets `StartPosition=Manual`, `Location=(-4000,-4000)`, `ShowInTaskbar=false`.
- Shows, calls `Application.DoEvents()`, sleeps briefly, calls `DoEvents` again.
- `DrawToBitmap` → PNG.
- Closes only when no unsaved state exists.

**Do not call `Close()` on a form with a non-empty cart or unsaved edits.** Its `FormClosing` confirmation dialog will block the harness forever. In that case, call the form's private `NuevaVenta()` via reflection first, or dispose without showing.

### 10.2 State smoke tests

Use reflection to call `PerformClick` on buttons and assert states, not writes:

- CRUD: click Nuevo → assert Guardar/Cancelar enabled and fields enabled → click Cancelar → assert Ver state.
- POS: set product code → click Agregar → assert cart rows = 1 → select row → click remove → assert rows = 0.
- Login: set user/password → click login → assert menu opens (this is a read-only login; no writes).
- Filters: set search text → assert grid row count changes.

### 10.3 Build from a clean clone

```powershell
git clone . ..\verify
& "C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe" ..\verify\App.sln /p:Configuration=Debug /p:Platform=x86
```

This catches files that were accidentally left untracked, missing `Compile Include`, missing DLLs, and missing copied content.

### 10.4 Final acceptance

- Build succeeds in the target configuration/platform.
- Clean clone builds.
- Every form loads without an exception.
- Tab order is correct in both view and edit modes.
- Button states match the intended flow.
- No database writes occurred during testing.
- `git status` is clean.
- Screenshots captured for each form.

## 11. Common failure modes and fixes

| Symptom | Likely cause | Fix |
|---|---|---|
| `NullReferenceException` in `InitializeComponent` | Control used before `new` | Move the `TabIndex`/property assignment after instantiation |
| Missing fields at the bottom of a card | Nested `TableLayoutPanel` defaults to Height=100; rows overflow | Set `AutoSize=true`, `AutoSizeMode=GrowAndShrink`, explicit row heights; `RowStyles.Clear()` when changing `RowCount` |
| Percent row becomes negative | Content exceeds available height | Reduce field heights, margins, or action row height; or add scrolling |
| Empty-state label invisible over a grid | Transparent `Label` is below the grid's window | Draw the message in `DataGridView.Paint` instead |
| Native combo shows double border/arrow | Wrapper draws a border but the native combo draws its own | Use a fully custom dropdown or hide/cover the native arrow |
| Tab skips fields | Read-only wrapper field has `inner.TabStop=true`; wrapper `TabStop=false` does not affect the child | Set `inner.TabStop=false` for read-only fields |
| Focus lands on the wrapper, typing does nothing | Calling `Control.Focus()` on an outer wrapper | Call the typed `UiTextBox.Focus()` or `inner.Focus()`; fix initial focus with `BeginInvoke` |
| Badge receives Tab focus | `Control` defaults to `TabStop=true` | Set `TabStop=false` in the badge constructor |
| Buttons look enabled but do nothing | `Enabled` state not linked to the state machine | Centralize in `ActualizarEstado()`; never toggle random buttons in handlers |
| `MSB3088` resource cache error | Stale `obj` from a previous project layout | Delete `obj/` and rebuild |
| `BadImageFormatException` | AnyCPU preview with x86 app/DLLs | Compile harness and app as x86 |
| `Could not load file or assembly` at runtime | Reference resolved from GAC or not copied | Set `<Private>True</Private>`, use local `HintPath`, verify `bin\Debug` |
| Designer rewrote layout | Hand-edited designer reopened | Reapply layout; prefer code-first; use version control |
| Spanish accents become mojibake | File saved in ANSI or csc code page mismatch | Save `.cs` as UTF-8 with BOM; verify strings in a screenshot |
| German/English text clipped | Fixed label width, `AutoSize=false` | Use `AutoSize=true` or explicit sufficient width; test at 100%/125% |
| Form closes and app exits unexpectedly | Base menu closes with `Application.Exit` while navigating | Add a `_navegando` flag; close old menu only when opening a module |
| Hidden forms accumulate | Menu uses `Hide()` and each child creates a new menu | Close/dispose the old menu on navigation; add a nav flag |

## 12. Definition of done

A redesign is done when all of these are true:

- [ ] The app builds in the intended configuration/platform.
- [ ] A clean clone builds.
- [ ] The design system is centralized (`Theme`, controls, `UiPage`), not duplicated per form.
- [ ] Every form uses the same spacing, typography, palette, and corner language.
- [ ] Every form has a logical tab order; read-only fields are skipped.
- [ ] CRUD forms have explicit Ver/Nuevo/Editar states.
- [ ] POS has explicit cart/payment/credit states.
- [ ] Destructive actions confirm and are blocked when referenced data exists.
- [ ] Reports/config are functional or clearly marked as not implemented.
- [ ] No database writes occurred during verification.
- [ ] Screenshots exist for each form.
- [ ] `git status` is clean and the change is committed.
- [ ] The user's README/docs describe the new UI and flows.

## 13. Copy-paste prompt for a new agent

Use this as the first message to Claude/Copilot/DeepSeek. Replace the bracketed parts.

```text
You are a senior C# WinForms UI engineer.

Repository: [path or URL]
Goal: redesign the WinForms UI with a pastel blue/yellow identity, rounded controls,
icons, consistent spacing, logical tab order, and explicit button states.

Hard constraints:
- Target: [.NET Framework 4.0 / 4.8 / .NET 8], [x86/AnyCPU].
- Do not change the database schema, credentials, or business rules.
- Do not run INSERT/UPDATE/DELETE/sales/backups during testing.
- Preserve event handler names and behavior unless you update all references.
- Build after every meaningful change.
- Do not use C# syntax newer than [C# 4 / C# 12].
- Do not push to git.

First:
1. Inspect the repo, project file, forms, designers, and references.
2. Build the untouched baseline. Record any pre-existing errors.
3. Capture off-screen screenshots of every form.
4. Identify controls, events, data queries, close behavior, read-only fields.

Then:
1. Add a design system: Theme tokens, UiPage shell, UiButton, UiTextBox, UiComboBox,
   UiCard, UiBadge, UiCheckBox.
2. Migrate login first; then menu/dashboard; then one CRUD form as template;
   then the other catalogs; then POS; then reports/config.
3. For each form: replace absolute positioning with TableLayoutPanel/FlowLayoutPanel,
   set explicit TabIndex, skip read-only fields, implement the state machine.
4. Use the reference patterns in [UI_REDESIGN_PLAYBOOK.md].
5. Verify with off-screen screenshots, state smoke tests, and a clean-clone build.
6. Commit in small checkpoints and report the final diff.

Deliverable:
- Working build.
- Before/after screenshots.
- Summary of tab order and button states per form.
- List of remaining technical debt.
```

---

# Part II — DeepSeek 中文执行手册

> 给 DeepSeek 的零上下文执行版。先读“硬性规则”，再按“执行顺序”做。代码模板在 **Part III**，不要凭空发明 API。

## 1. 适用范围

- 现有 C# WinForms 项目，通常是 .NET Framework 4.x，也可能是 .NET 6/8 WinForms。
- 任务：把旧界面改成“浅色背景 + 蓝黄马卡龙色 + 圆角 + 图标 + 统一间距 + 明确 Tab 顺序 + 明确按钮状态”的现代风格。
- 不涉及：WPF/Web 重写、数据库结构、登录逻辑、业务规则、ORM 迁移。

### 1.1 开始前要问用户的问题

只问必要的；如果用户说“你决定”，把假设写下来。零上下文接手时，至少确认：

1. **框架与平台：** .NET Framework 4.0/4.8 还是 .NET 8？x86 还是 AnyCPU？构建命令是什么？
2. **视觉识别：** 必须使用的颜色、logo、明/暗偏好、对比度要求。不要强行套蓝黄马卡龙色。
3. **范围与优先级：** 哪些窗体在范围内；哪些可以保持旧样式；打开模块时关闭旧主菜单是否可接受。
4. **依赖：** 是否允许第三方 UI 库/NuGet，还是必须零依赖。
5. **数据安全：** 是否有测试数据库；能否只读查询；数据层能否加“静默”标志。
6. **行为保持：** 控件名、事件名、构造函数、公共方法是否必须保持不变；是否有外部自动化依赖它们。
7. **设计器策略：** 允许代码化布局，还是必须以 Visual Studio 设计器为准。
8. **关键流程：** 登录、销售、赊账、小票、备份、删除中哪些绝对不能回归。
9. **可访问性：** 是否要求纯键盘操作、屏幕阅读器、高对比度、125%/150% DPI。
10. **Git 策略：** 分支、提交粒度、是否允许 push。

用户回答不了时用保守默认：保留行为、不加新依赖、测试不写库、原构建是 x86 就保持 x86、不升级目标框架。

## 2. 硬性规则（必须遵守）

1. **禁止写数据库。** 测试时不要点“保存/删除/收款/备份”，不要执行 `INSERT/UPDATE/DELETE/DROP/TRUNCATE`。
2. **不要用真实数据做端到端测试。** 只验证按钮启用/禁用、字段可编辑、Tab 顺序。
3. **不要改数据库结构、连接字符串、账号密码。**
4. **先保留行为，再改外观。** 控件名、事件名、SQL 语义尽量不变；如果改名，必须全局更新引用。
5. **每完成一个表单就编译。** 不能等十个表单全部改完才编译。
6. **一次只迁移一个表单。** 先登录页 → 主菜单 → 一个 CRUD 模板 → 其他 CRUD → 销售 → 报表/配置。
7. **不要自动升级目标框架。** Visual Studio 2026 可能提示升级到 .NET 10/4.8；未经用户同意不要接受。
8. **不要依赖 WinForms 设计器。** 手写布局后，设计器可能重写代码；用编译 + 截图验证。
9. **不要使用项目不支持的 C# 语法。** .NET Framework 4.0/C# 4 下不要用 `nameof`、`?.`、字符串插值、表达式体成员、元组、模式匹配、`record`。
10. **不要 push。** 除非用户明确要求。

## 3. 先做侦察（不要直接改 UI）

### 3.1 仓库与构建

```powershell
pwd
git status --short
git log --oneline -5
Get-ChildItem -Filter *.csproj
```

如果 `git status` 不干净，先读 `git diff`，保留用户未提交的修改；不要执行 `git reset`、`git checkout -- .` 或 `git clean`。基线里混有用户改动时，只有用户同意后才提交。

检查：

- `<TargetFrameworkVersion>`、`<TargetFrameworkProfile>`、`<PlatformTarget>`。
- 引用路径是否指向别人电脑（`C:\Users\...`）。
- 新文件是否需要手动加入 `<Compile Include>`（旧式 csproj 不会自动包含）。
- 图片是否需要 `<Content>` + `CopyToOutputDirectory`。
- `MySql.Data` 等 DLL 是否在 GAC 中导致没有复制到输出目录（加 `<Private>True</Private>`）。

构建基线：

```powershell
& "C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe" .\App.sln /p:Configuration=Debug /p:Platform=x86
```

如果失败，记录“原有错误”，不要把原有错误算到 redesign 头上。

### 3.2 表单/控件/事件清单

- 列出所有 `*.Designer.cs`。
- 找到每个窗体的事件绑定。
- 标注：初始启用状态、只读字段、关闭时是否重新打开菜单、是否有数据库写入。
- 找出原有 bug：设计器引用了不存在的文件、网格列索引错误、SQL 别名与代码不一致、日期格式与字段长度不一致。

### 3.3 数据安全

- 使用数据库副本，或只打开只读页面，或在数据层加 `Silencioso` 标志屏蔽 `MessageBox`。
- 测试时不要触发保存/删除/收款/备份。
- 关闭窗体前确认没有未保存内容，否则 `FormClosing` 的确认框会卡住自动化测试。

### 3.4 基线截图

用离屏 WinForms 测试程序：实例化窗体 → 移到屏幕外 → `Show()` → `DoEvents()` → `DrawToBitmap()` → 保存 PNG → 关闭。代码见 Part III §A6。

## 4. 目标架构

```
Theme（只放颜色/字体/间距等不可变 token）
  ↓
自定义控件（自己绘制 + 自己管理状态）
  ↓
UiPage / TableLayoutPanel / FlowLayoutPanel（位置与层级）
  ↓
窗体状态机（Ver/Nuevo/Editar，购物车状态）
  ↓
显式 TabIndex + TabStop
```

### 4.1 不要继续用 `Estilos` 静态类的原因

- 公共可变静态字段。
- 每个控件绑定匿名事件，无法解绑。
- 没有 disabled/pressed/focused/active 状态。
- 标准 WinForms 控件无法真正圆角。
- 不负责布局和 Tab 顺序。
- 每个窗体重复调用，风格不统一。

`Theme` 可以是静态类，但只放**不可变 token**；行为放到控件里。

### 4.2 用自定义控件还是第三方库？

| 方案 | 优点 | 缺点 | 建议 |
|---|---|---|---|
| 自定义控件 | 零依赖、完全可控、适配 .NET 4.0 | 代码多，自己处理 DPI/可访问性 | 旧项目首选 |
| Krypton Toolkit | 成熟、免费/BSD | 视觉偏旧 | 大型内部系统 |
| ReaLTaiizor | 现代、开源 | 第三方依赖 | 想快速现代化 |
| Guna/Bunifu | 精致、商业 | 收费/授权 | 有预算的商业项目 |
| DevExpress/Telerik | 全套、支持好 | 贵、重 | 企业项目 |
| WPF + MahApps/MaterialDesign | 长期最佳 | 需要重写 | 新产品 |

本项目建议：**自定义设计系统**，不引入 NuGet。

## 5. 视觉规范（直接照做）

### 5.1 色板

| Token | Hex | 用途 |
|---|---|---|
| 背景 | `#F5F9FD` | 窗体背景 |
| 卡片 | `#FFFFFF` | 卡片/输入框 |
| 浅蓝 | `#EEF7FE` | 选中导航、信息面板 |
| 浅黄 | `#FFF9E6` | 编辑状态、提示 |
| 主蓝 | `#A8D8F5` | 主按钮、焦点 |
| 蓝色 hover | `#69B2E2` | 悬停 |
| 蓝色 pressed | `#58A3D6` | 按下 |
| 蓝色边框 | `#BEDCF2` | 输入框边框 |
| 强调黄 | `#FFE29A` | 次按钮 |
| 黄色 hover | `#FFC84B` | 悬停 |
| 主文字 | `#20304A` | 标题/正文 |
| 次文字 | `#64748B` | 标签/说明 |
| 弱文字 | `#94A3B8` | 禁用 |
| 边框 | `#DDE9F3` | 卡片/输入框 |
| 危险 | `#F3A7A7` | 删除 |
| 成功 | `#A7E3C4` | 找零/成功 |

规则：

- 大面积用浅色，饱和色只做小面积强调。
- 主按钮：浅蓝底 + 深蓝字。
- 次按钮：浅黄底 + 深黄褐字。
- 删除：浅珊瑚底 + 深红字。
- 卡片圆角 18px，按钮 12px，输入框 11px。
- 字体 `Segoe UI`；图标 `Segoe MDL2 Assets`（Windows 10/11）。

### 5.2 字号/间距

- 正文 9.75pt；标签 9pt 粗体大写；栏目标题 11pt 粗体；页面标题 18pt 粗体；总额 24pt。
- 间距只用 8/12/16/20/24。
- 输入框/按钮高度 40–42px。
- 卡片 `Padding` 18–24px。

### 5.3 布局模式

- 登录：左侧品牌蓝底 + 右侧白色卡片；两个输入框 + 主按钮 + 行内错误提示。
- 主菜单：左侧固定侧边栏（240–260px）+ 顶部栏 + 内容区（Hero 卡、快捷卡、今日摘要）。
- CRUD：左侧 380–420px 表单卡 + 右侧搜索/网格卡。
- 销售：顶部客户卡；左侧商品录入 + 购物车网格；右侧 330–350px 汇总卡。
- 报表/配置：顶部筛选卡 + 下方网格/信息卡。

使用 `TableLayoutPanel` 明确行/列；主区域 `Dock=Fill`；顶部操作 `Anchor`。不要到处写绝对坐标。

## 6. 执行顺序

### 第 1 步：安全基线

- 按第 2、3 节检查。
- 编译。
- 截图。
- 建分支或提交基线。

### 第 2 步：加入设计系统

- 新建 `UI/` 文件（Theme、Icons、Ui、UiPage、Controls）。
- 旧式 csproj 手动加 `<Compile Include>`。
- 先只编译设计系统，不改业务窗体。
- 不要擅自加 NuGet。

### 第 3 步：登录页

- 改成左右分栏。
- 输入框换成 `UiTextBox`。
- 错误提示改成行内 `Label`，不用 MessageBox。
- 两个字段都非空才启用“登录”。
- 设置 `AcceptButton`；密码框回车提交。
- 初始焦点必须在内部 `TextBox`，不是外层控件。
- Tab：用户 → 密码 → 登录。

### 第 4 步：主菜单/仪表盘

- 把 `MenuStrip` 换成侧边栏 + 内容卡（或按用户要求保留菜单但重绘）。
- 保留角色权限逻辑。
- 如果打开子窗体时 `Hide()` 主菜单，关闭主菜单避免隐藏窗体堆积。
- 仪表盘数字只做只读查询；不确定数据安全就不要显示假数据。

### 第 5 步：先做一个 CRUD 模板

- 完整实现 `Ver / Nuevo / Editar` 状态机。
- 再复制到其他目录窗体，替换表名/字段名。
- 不要无脑全局替换，避免出现 `UPDATE proveedors` 这种拼写错误。

### 第 6 步：销售/POS

- 用 `DataTable` + `DataGridView` 购物车替换并排的多个 `ListBox`。
- **加入购物车时不要扣库存**；确认收款时才扣库存。
- 用一个 `Recalcular()` 统一计算小计/IVA/总额/付款/找零。
- 付款 ≥ 总额才启用“收款”。
- 非“公众客户”且付款 < 总额才启用“赊账”。
- 赊账要二次确认。
- 小票从购物车行打印，不再从 ListBox 读。
- 关闭时购物车非空要确认；因为库存是收款时扣的，不需要恢复库存。

### 第 7 步：报表/配置

- 报表：筛选卡 + `DataGridView` + CSV 导出，不要留空壳。
- 配置：只读连接信息 + “测试连接”按钮 + 状态标签；不要伪造“保存”。
- 未实现的功能要明确显示“即将推出”，不要留坏按钮。

### 第 8 步：清理与验收

- 删除测试代码、死控件、空事件。
- 编译。
- 离屏运行所有窗体。
- 在“新建/编辑”模式下测试 Tab 顺序。
- 确认没有写数据库。
- 提交。

## 7. 控件约定

- `UiButton`：自绘圆角、图标、hover/pressed/disabled/focus；`Kind` 区分主/次/危险/幽灵/导航。
- `UiTextBox`：外层画圆角，内层 `TextBox` 编辑；用 `EM_SETCUEBANNER` 做占位符；转发 `TextChanged/KeyPress`；只读字段 `inner.TabStop=false`。
- `UiComboBox`：不要用原生 ComboBox 直接套圆角边框，会出现双边框/双箭头；用隐藏 ComboBox 存数据 + 自绘外层 + `ToolStripDropDown`/`ListBox` 弹层。
- `UiCard`：圆角面板；`BackColor` 设为父容器颜色，避免四角发黑。
- `UiBadge`：胶囊标签；`TabStop=false`。
- `UiCheckBox`：自绘方框 + 勾选图标。
- `UiPage`：统一页头（返回、标题、副标题、右侧操作）+ 内容区；登录/主菜单不用。

**不要用 `Control.Region` 做圆角。** 它会裁剪控件并产生锯齿；在 `OnPaint` 里用 `GraphicsPath` + `SmoothingMode.AntiAlias` 绘制。

## 8. 状态机与 Tab

### 8.1 CRUD 状态

```csharp
private enum Modo { Ver, Nuevo, Editar }
private Modo _modo = Modo.Ver;
private int _id;

private void ActualizarEstado() {
    bool editando = _modo != Modo.Ver;
    txtNombre.Enabled = editando;
    btnNuevo.Enabled = !editando;
    btnGuardar.Enabled = editando;
    btnCancelar.Enabled = editando;
    btnEditar.Enabled = !editando && _id > 0;
    btnEliminar.Enabled = !editando && _id > 0;
    dgDatos.Enabled = !editando;
    txtBuscar.Enabled = !editando;
}
```

- Ver：字段禁用；Nuevo 可用；选中行后 Editar/Eliminar 可用；Guardar/Cancelar 禁用。
- Nuevo：清空；字段启用；Guardar/Cancelar 可用；其他禁用；焦点到第一个字段。
- Editar：字段启用；主键禁用；焦点到第一个可编辑字段。
- Guardar：校验 → 写库 → 刷新 → 回到 Ver → 重新选中保存行。
- Cancelar：回到 Ver，清空/刷新。
- Eliminar：确认；有引用时禁止；刷新。

### 8.2 Tab 规则

- 明确设置 `TabIndex`。
- 标签、卡片、徽章、面板 `TabStop=false`。
- 只读字段不进入 Tab（`inner.TabStop=false`）。
- 容器顺序会影响 Tab：表单卡、网格卡是容器，内部再按 `TabIndex` 排。
- 最后一个字段之后应是主操作（保存/收款），不是随机工具按钮。
- 销售：客户 → 编码 → 数量 → 添加 → 购物车 → IVA → 付款 → 收款 → 赊账 → 取消。
- 必须在“编辑模式”下测试；查看模式下禁用字段会被跳过，Tab 顺序看起来不同。

### 8.3 键盘

- 字段回车移到下一个逻辑字段；最后一个字段回车触发主操作（如果启用）。
- Ctrl+S 保存；F2 新建；Esc 取消编辑，否则关闭。
- 销售付款框回车只在“收款”启用时触发。
- 不要设置全局 `AcceptButton`，否则任何字段回车都会提前保存。

### 8.4 每个窗体验收清单

- [ ] 读窗体、Designer、事件处理器。
- [ ] 保存改动前截图。
- [ ] 列出控件、只读字段、写库操作、关闭行为。
- [ ] 用 `UiPage` 或 `TableLayoutPanel` 重建根布局。
- [ ] 替换成自定义控件。
- [ ] 明确 `TabIndex`，只读字段跳过。
- [ ] 实现状态机（Ver/Nuevo/Editar、购物车）。
- [ ] 保留校验和数据库语义。
- [ ] 立即编译。
- [ ] 保存改动后截图。
- [ ] 做非破坏性状态冒烟测试。
- [ ] 单独提交该窗体。

### 8.5 提交策略

1. `chore: baseline build and screenshots`
2. `feat(ui): add theme, shell and custom controls`
3. `feat(ui): redesign login`
4. `feat(ui): redesign dashboard`
5. `feat(ui): redesign <catalog> form`
6. `feat(ui): redesign point of sale`
7. `feat(ui): functional reports and configuration`
8. `docs: document UI system and flows`
9. `chore: verify clean clone build`

不要把整个应用塞进一个 commit；用户需要把行为改动和视觉改动分开审查。

## 9. Visual Studio 2026 注意事项

- VS 2026 能打开旧式 csproj，但可能提示升级目标框架；**未经同意不要升级**。
- .NET Framework 4.0 用 `C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe` 最稳；VS 2026 的 MSBuild 可能没有 4.0 targeting pack。
- 如果用户同意升级到 4.8：
  - 改 `<TargetFrameworkVersion>`。
  - 移除 `<TargetFrameworkProfile>Client`。
  - 重新验证 `MySql.Data`、报表 DLL、COM/第三方引用。
- 依赖是 x86 时保持 `PlatformTarget=x86`；AnyCPU 可能 `BadImageFormatException`。
- 旧式 csproj 新文件要手动加 `<Compile Include>`。
- 图片/logo 用 `<Content>` + `CopyToOutputDirectory`。
- 引用了 GAC 中的 DLL 时加 `<Private>True</Private>`。
- `MSB3088` 资源缓存错误：删除 `obj/` 重新编译。
- 设计器可能重写手写布局；手写后不要反复打开设计器。
- .NET 4.0 不支持 `Application.SetHighDpiMode`；用 `AutoScaleMode.Dpi` + 96 DPI 设计尺寸，并在 100%/125% 下检查。
- C# 4 不要用新语法：`nameof`、`?.`、`$""`、表达式体、元组、模式匹配、`record`、`init`。

## 10. 验证（不能写数据）

### 10.1 离屏截图

- 用 `csc.exe` 编译一个 x86 的 `Preview.exe`，引用主程序。
- 用反射设置数据层 `Silencioso=true`，屏蔽 MessageBox。
- 窗体移到屏幕外，`Show()` → `DoEvents()` → `DrawToBitmap()` → PNG。
- **不要在购物车非空/有未保存编辑时 `Close()`**，否则确认框会卡死；先调用私有 `NuevaVenta()` 或只 `Dispose()`。

### 10.2 状态冒烟测试

- CRUD：点 Nuevo → 断言字段/按钮状态 → 点 Cancelar → 断言 Ver 状态。
- 销售：填编码 → 点添加 → 断言购物车行数=1 → 选中行 → 删除 → 断言行数=0。
- 登录：填账号密码 → 点登录 → 断言主菜单出现（只读登录，不写库）。
- 筛选：输入搜索词 → 断言网格行数变化。

### 10.3 干净克隆构建

```powershell
git clone . ..\verify
& "C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe" ..\verify\App.sln /p:Configuration=Debug /p:Platform=x86
```

防止漏提交文件、漏 `Compile Include`、漏 DLL、漏复制图片。

### 10.4 验收

- 编译通过。
- 干净克隆编译通过。
- 所有窗体可打开。
- 查看/编辑模式 Tab 正确。
- 按钮状态符合流程。
- 测试期间没有写数据库。
- `git status` 干净。
- 每个窗体有截图。

### 10.5 测试用“静默数据层”开关

给数据层加一个只用于测试的开关，避免截图/冒烟测试被 MessageBox 卡住：

```csharp
public static bool Silencioso = false;

try
{
    // 打开连接、执行只读查询
}
catch (Exception ex)
{
    if (!Silencioso)
        MessageBox.Show(ex.Message);
}
```

测试程序用反射在创建窗体前设为 `true`。生产默认必须是 `false`；不要用它掩盖正常运行中的错误，也不能代替测试数据库。

## 11. 常见坑

| 现象 | 原因 | 修复 |
|---|---|---|
| `InitializeComponent` 空引用 | 控件还没 `new` 就设置属性 | 属性赋值移到实例化之后 |
| 卡片底部字段被裁掉 | 嵌套 `TableLayoutPanel` 默认高度 100，行溢出 | 设 `AutoSize=true`、`GrowAndShrink`、明确行高；改 `RowCount` 时 `RowStyles.Clear()` |
| 百分比行负数 | 内容总高超过容器 | 缩小字段/间距/按钮行，或加滚动 |
| 空状态标签看不到 | 透明 Label 在 DataGridView 窗口下面 | 改为在 `DataGridView.Paint` 里画文字 |
| 原生 ComboBox 双边框/双箭头 | 外层画边框，原生控件又画自己的 | 自绘下拉或遮住原生箭头 |
| Tab 跳过字段 | 只读字段内部 `TextBox.TabStop=true` | 设 `inner.TabStop=false` |
| 焦点在外层，打字没反应 | 对 `Control` 调用 `Focus()` | 调用强类型 `UiTextBox.Focus()` 或 `inner.Focus()`；初始焦点用 `BeginInvoke` |
| 徽章被 Tab 选中 | `Control` 默认 `TabStop=true` | 构造函数设 `TabStop=false` |
| 按钮看起来可用但没反应 | 没有统一状态机 | 所有启用/禁用集中到 `ActualizarEstado()` |
| `MSB3088` | 旧 `obj` 缓存 | 删除 `obj/` 重编译 |
| `BadImageFormatException` | AnyCPU 预览程序加载 x86 主程序 | 预览程序也用 x86 |
| 运行时找不到 DLL | GAC 解析/未复制 | `<Private>True</Private>` + 本地 `HintPath` |
| 设计器重写布局 | 手写 designer 后又打开设计器 | 重新应用；尽量代码化布局 |
| 西语重音乱码 | 文件不是 UTF-8 BOM | 保存为 UTF-8 with BOM，截图验证 |
| 主菜单关闭导致程序退出 | 导航时 `Close()` 触发 `Application.Exit` | 加 `_navegando` 标志 |
| 隐藏窗体堆积 | `Hide()` 后子窗体又新建菜单 | 导航时关闭旧菜单 |

## 12. DeepSeek 提示词模板

```text
你是一名资深 C# WinForms UI 工程师。

仓库：[路径/URL]
目标：把现有 WinForms 界面改成浅色蓝黄马卡龙风格、圆角、图标、统一间距、
明确 Tab 顺序和按钮状态。

硬性约束：
- 目标框架：[.NET Framework 4.0 / 4.8 / .NET 8]，平台：[x86/AnyCPU]。
- 不要改数据库结构、连接字符串、账号密码或业务规则。
- 测试时不要执行 INSERT/UPDATE/DELETE/收款/备份。
- 保留控件名/事件名/行为；改名必须全局更新引用。
- 每次修改后编译。
- 不要用项目不支持的 C# 新语法。
- 不要 push。

第一步：检查仓库、项目文件、窗体、设计器、引用；编译基线；离屏截图；
列出控件、事件、SQL、关闭行为、只读字段。

第二步：按 UI_REDESIGN_PLAYBOOK.md 的架构加入 Theme、UiPage、UiButton、
UiTextBox、UiComboBox、UiCard、UiBadge、UiCheckBox。

第三步：按顺序迁移登录 → 主菜单 → 一个 CRUD 模板 → 其他 CRUD → 销售 → 报表/配置。
每个窗体重设 TableLayoutPanel 布局、显式 TabIndex、只读字段跳过 Tab、状态机。

第四步：离屏截图、状态冒烟测试、干净克隆构建；提交小步 commit。

交付：可编译版本、前后截图、每个窗体的 Tab/按钮状态说明、剩余技术债。
```

---

# Part III — Shared C# code templates

> These are reference templates for a .NET Framework 4.0/C# 4 WinForms project. Adapt namespaces and names. They are intentionally dependency-free. Do not assume they compile unchanged in every project.

## A1. `Theme.cs`

```csharp
using System.Drawing;

namespace YourApp.UI
{
    public static class Theme
    {
        public const string FontName = "Segoe UI";
        public const string IconFontName = "Segoe MDL2 Assets";

        public static readonly Color Fondo = Color.FromArgb(245, 249, 253);
        public static readonly Color Superficie = Color.White;
        public static readonly Color SuperficieAzul = Color.FromArgb(238, 247, 254);
        public static readonly Color SuperficieAmarilla = Color.FromArgb(255, 249, 230);

        public static readonly Color AzulPastel = Color.FromArgb(168, 216, 245);
        public static readonly Color Azul = Color.FromArgb(124, 190, 232);
        public static readonly Color AzulHover = Color.FromArgb(105, 178, 226);
        public static readonly Color AzulPresionado = Color.FromArgb(88, 163, 214);
        public static readonly Color AzulBorde = Color.FromArgb(190, 220, 242);
        public static readonly Color AzulTexto = Color.FromArgb(43, 96, 140);
        public static readonly Color AzulProfundo = Color.FromArgb(31, 78, 121);

        public static readonly Color AmarilloPastel = Color.FromArgb(255, 226, 154);
        public static readonly Color Amarillo = Color.FromArgb(255, 211, 102);
        public static readonly Color AmarilloHover = Color.FromArgb(255, 200, 75);
        public static readonly Color AmarilloTexto = Color.FromArgb(122, 85, 10);

        public static readonly Color Texto = Color.FromArgb(32, 48, 74);
        public static readonly Color TextoSecundario = Color.FromArgb(100, 116, 139);
        public static readonly Color TextoTenue = Color.FromArgb(148, 163, 184);

        public static readonly Color Borde = Color.FromArgb(221, 233, 243);
        public static readonly Color Peligro = Color.FromArgb(243, 167, 167);
        public static readonly Color PeligroTexto = Color.FromArgb(127, 42, 42);
        public static readonly Color Exito = Color.FromArgb(167, 227, 196);
        public static readonly Color ExitoTexto = Color.FromArgb(31, 107, 74);

        public static readonly Font Cuerpo = new Font(FontName, 9.75f);
        public static readonly Font CuerpoBold = new Font(FontName, 9.75f, FontStyle.Bold);
        public static readonly Font Pequena = new Font(FontName, 8.75f);
        public static readonly Font Etiqueta = new Font(FontName, 9f, FontStyle.Bold);
        public static readonly Font Seccion = new Font(FontName, 11f, FontStyle.Bold);
        public static readonly Font Titulo = new Font(FontName, 18f, FontStyle.Bold);
        public static readonly Font Total = new Font(FontName, 24f, FontStyle.Bold);
        public static readonly Font Icono = new Font(IconFontName, 12f);
        public static readonly Font IconoGrande = new Font(IconFontName, 18f);
        public static readonly Font IconoPequeno = new Font(IconFontName, 9f);

        public const int RadioTarjeta = 18;
        public const int RadioBoton = 12;
        public const int RadioCampo = 11;
        public const int Espacio = 12;
        public const int EspacioGrande = 20;
    }
}
```

## A2. `Ui.cs` (rounded geometry, grid, helpers)

```csharp
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace YourApp.UI
{
    public static class Ui
    {
        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0) { path.AddRectangle(bounds); return path; }

            int d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DoubleBuffer(Control c)
        {
            PropertyInfo p = typeof(Control).GetProperty(
                "DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (p != null) p.SetValue(c, true, null);
        }

        public static Label Texto(string text, Font font, Color color)
        {
            Label l = new Label();
            l.AutoSize = true;
            l.Text = text;
            l.Font = font;
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.Margin = new Padding(0);
            return l;
        }

        public static Label Titulo(string text) { return Texto(text, Theme.Titulo, Theme.Texto); }
        public static Label Subtitulo(string text) { return Texto(text, Theme.Cuerpo, Theme.TextoSecundario); }
        public static Label Etiqueta(string text) { return Texto(text, Theme.Etiqueta, Theme.TextoSecundario); }
        public static Label Seccion(string text) { return Texto(text, Theme.Seccion, Theme.Texto); }

        public static void EstilizarGrid(DataGridView g)
        {
            DoubleBuffer(g);
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Theme.Superficie;
            g.GridColor = Theme.Borde;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            g.ColumnHeadersDefaultCellStyle.BackColor = Theme.SuperficieAzul;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextoSecundario;
            g.ColumnHeadersDefaultCellStyle.Font = Theme.Etiqueta;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            g.DefaultCellStyle.BackColor = Theme.Superficie;
            g.DefaultCellStyle.ForeColor = Theme.Texto;
            g.DefaultCellStyle.Font = Theme.Cuerpo;
            g.DefaultCellStyle.SelectionBackColor = Theme.SuperficieAzul;
            g.DefaultCellStyle.SelectionForeColor = Theme.Texto;
            g.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = Theme.Fondo;
            g.AlternatingRowsDefaultCellStyle.ForeColor = Theme.Texto;
            g.RowHeadersVisible = false;
            g.RowTemplate.Height = 38;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.ReadOnly = true;
        }

        public static string Moneda(decimal v)
        {
            return v.ToString("$#,##0.00", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
```

## A3. `UiButton.cs` (core implementation)

```csharp
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using YourApp.UI;

namespace YourApp.UI.Controls
{
    public enum UiButtonKind { Primary, Accent, Outline, Ghost, Danger, Nav, Icon }

    public class UiButton : Button
    {
        private bool _hover, _pressed, _active;
        private UiButtonKind _kind = UiButtonKind.Primary;
        private string _icon = "";
        private bool _left, _bigIcon;
        private int _radius = Theme.RadioBoton;

        public UiButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Theme.CuerpoBold;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            Height = 40;
        }

        public UiButtonKind Kind { get { return _kind; } set { _kind = value; Invalidate(); } }
        public string IconGlyph { get { return _icon; } set { _icon = value ?? ""; Invalidate(); } }
        public bool Active { get { return _active; } set { _active = value; Invalidate(); } }
        public bool AlinearIzquierda { get { return _left; } set { _left = value; Invalidate(); } }
        public bool IconoGrande { get { return _bigIcon; } set { _bigIcon = value; Invalidate(); } }
        public int CornerRadius { get { return _radius; } set { _radius = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color fill, text, border;
            Resolver(out fill, out text, out border);

            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Ui.RoundedRect(r, _radius))
            {
                using (SolidBrush b = new SolidBrush(fill)) e.Graphics.FillPath(b, p);
                if (border != Color.Transparent)
                    using (Pen pen = new Pen(border)) e.Graphics.DrawPath(pen, p);
            }

            Font iconFont = _bigIcon ? Theme.IconoGrande : Theme.Icono;
            bool hasIcon = _icon.Length > 0;
            bool hasText = Text.Length > 0;
            Size isz = hasIcon ? TextRenderer.MeasureText(_icon, iconFont,
                new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding) : Size.Empty;
            Size tsz = hasText ? TextRenderer.MeasureText(Text, Font,
                new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding) : Size.Empty;
            int gap = hasIcon && hasText ? 9 : 0;
            int x = _left ? Padding.Left : (Width - (isz.Width + gap + tsz.Width)) / 2;

            if (hasIcon)
            {
                TextRenderer.DrawText(e.Graphics, _icon, iconFont,
                    new Point(x, (Height - isz.Height) / 2), text,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                x += isz.Width + gap;
            }
            if (hasText)
            {
                TextRenderer.DrawText(e.Graphics, Text, Font,
                    new Point(x, (Height - tsz.Height) / 2), text,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }

            if (Focused && ShowFocusCues)
            {
                Rectangle focusRect = new Rectangle(4, 4, Width - 9, Height - 9);
                using (GraphicsPath p = Ui.RoundedRect(focusRect, Math.Max(4, _radius - 4)))
                using (Pen pen = new Pen(Color.FromArgb(150, Theme.AzulProfundo), 1f))
                {
                    pen.DashStyle = DashStyle.Dot;
                    e.Graphics.DrawPath(pen, p);
                }
            }
        }

        private void Resolver(out Color fill, out Color text, out Color border)
        {
            border = Color.Transparent;
            switch (_kind)
            {
                case UiButtonKind.Accent:
                    fill = _pressed ? Theme.AmarilloHover : (_hover ? Theme.AmarilloHover : Theme.AmarilloPastel);
                    text = Theme.AmarilloTexto; break;
                case UiButtonKind.Outline:
                    fill = _pressed ? Theme.SuperficieAzul : (_hover ? Theme.SuperficieAzul : Theme.Superficie);
                    text = Theme.AzulTexto; border = Theme.AzulBorde; break;
                case UiButtonKind.Ghost:
                    fill = _hover ? Theme.SuperficieAzul : Color.Transparent;
                    text = Theme.TextoSecundario; break;
                case UiButtonKind.Danger:
                    fill = _hover ? Theme.Peligro : Theme.Peligro;
                    text = Theme.PeligroTexto; break;
                case UiButtonKind.Nav:
                    fill = _active ? Theme.SuperficieAzul : (_hover ? Theme.SuperficieAzul : Color.Transparent);
                    text = _active ? Theme.AzulProfundo : Theme.TextoSecundario; break;
                case UiButtonKind.Icon:
                    fill = _hover ? Theme.SuperficieAzul : Color.Transparent;
                    text = Theme.TextoSecundario; break;
                default:
                    fill = _pressed ? Theme.AzulPresionado : (_hover ? Theme.AzulHover : Theme.AzulPastel);
                    text = Theme.AzulProfundo; break;
            }
            if (!Enabled) { fill = Theme.Fondo; text = Theme.TextoTenue; border = Theme.Borde; }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    }
}
```

## A4. `UiTextBox.cs` (composition + cue banner)

```csharp
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using YourApp.UI;

namespace YourApp.UI.Controls
{
    public class UiTextBox : Control
    {
        private const int EmSetCueBanner = 0x1501;
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly TextBox _inner;
        private bool _focused;
        private string _placeholder = "";
        private string _icon = "";

        public UiTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 42;
            Padding = new Padding(14, 0, 14, 0);
            TabStop = false;

            _inner = new TextBox();
            _inner.BorderStyle = BorderStyle.None;
            _inner.Font = Theme.Cuerpo;
            _inner.ForeColor = Theme.Texto;
            _inner.BackColor = Theme.Superficie;
            _inner.TabStop = true;
            _inner.GotFocus += delegate { _focused = true; Invalidate(); };
            _inner.LostFocus += delegate { _focused = false; Invalidate(); };
            _inner.TextChanged += delegate { OnTextChanged(EventArgs.Empty); Invalidate(); };
            _inner.KeyPress += delegate(object s, KeyPressEventArgs e) { OnKeyPress(e); };
            _inner.KeyDown += delegate(object s, KeyEventArgs e) { OnKeyDown(e); };
            _inner.KeyUp += delegate(object s, KeyEventArgs e) { OnKeyUp(e); };
            _inner.HandleCreated += delegate { AplicarPlaceholder(); };
            Controls.Add(_inner);
            LayoutInner();
        }

        public TextBox Inner { get { return _inner; } }
        public string PlaceholderText
        {
            get { return _placeholder; }
            set { _placeholder = value ?? ""; AplicarPlaceholder(); }
        }
        public string IconGlyph
        {
            get { return _icon; }
            set { _icon = value ?? ""; LayoutInner(); Invalidate(); }
        }
        public override string Text { get { return _inner.Text; } set { _inner.Text = value; } }
        public char PasswordChar { get { return _inner.PasswordChar; } set { _inner.PasswordChar = value; } }
        public bool ReadOnly
        {
            get { return _inner.ReadOnly; }
            set { _inner.ReadOnly = value; UpdateColors(); Invalidate(); }
        }
        public void Clear() { _inner.Clear(); }
        public void SelectAll() { _inner.SelectAll(); }
        public new bool Focus() { return _inner.Focus(); }

        protected override void OnResize(EventArgs e) { base.OnResize(e); LayoutInner(); }
        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (_inner != null) { _inner.Font = Font; LayoutInner(); }
        }
        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (_inner != null) _inner.Enabled = Enabled;
            UpdateColors(); Invalidate();
        }

        private void UpdateColors()
        {
            _inner.BackColor = (!Enabled || ReadOnly) ? Theme.Fondo : Theme.Superficie;
            _inner.ForeColor = (!Enabled || ReadOnly) ? Theme.TextoSecundario : Theme.Texto;
        }

        private void LayoutInner()
        {
            if (_inner == null) return;
            int left = Padding.Left + (_icon.Length > 0 ? 26 : 0);
            int width = Width - left - Padding.Right;
            if (width < 10) width = 10;
            _inner.SetBounds(left, (Height - _inner.PreferredHeight) / 2, width, _inner.PreferredHeight);
        }

        private void AplicarPlaceholder()
        {
            if (_inner != null && _inner.IsHandleCreated)
                SendMessage(_inner.Handle, EmSetCueBanner, new IntPtr(1), _placeholder);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color fill = (!Enabled || ReadOnly) ? Theme.Fondo : Theme.Superficie;
            Color border = _focused ? Theme.Azul : Theme.Borde;
            using (GraphicsPath p = Ui.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Theme.RadioCampo))
            {
                using (SolidBrush b = new SolidBrush(fill)) e.Graphics.FillPath(b, p);
                using (Pen pen = new Pen(border, _focused ? 1.6f : 1f)) e.Graphics.DrawPath(pen, p);
            }
            if (_icon.Length > 0)
                TextRenderer.DrawText(e.Graphics, _icon, Theme.Icono,
                    new Rectangle(12, 0, 20, Height), _focused ? Theme.AzulTexto : Theme.TextoTenue,
                    TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter);
        }
    }
}
```

## A5. `UiCard.cs` / `UiBadge.cs`

```csharp
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using YourApp.UI;

namespace YourApp.UI.Controls
{
    public class UiCard : Panel
    {
        public int CornerRadius { get; set; }
        public Color FillColor { get; set; }
        public Color BorderColor { get; set; }

        public UiCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            CornerRadius = Theme.RadioTarjeta;
            FillColor = Theme.Superficie;
            BorderColor = Theme.Borde;
            BackColor = Theme.Fondo;
            Padding = new Padding(20);
        }

        protected override void OnPaintBackground(PaintEventArgs e) { e.Graphics.Clear(BackColor); }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Ui.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), CornerRadius))
            {
                using (SolidBrush b = new SolidBrush(FillColor)) e.Graphics.FillPath(b, p);
                using (Pen pen = new Pen(BorderColor)) e.Graphics.DrawPath(pen, p);
            }
        }
    }

    public class UiBadge : Control
    {
        public Color FillColor { get; set; }
        public Color TextColor { get; set; }

        public UiBadge()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            FillColor = Theme.SuperficieAzul;
            TextColor = Theme.AzulTexto;
            Height = 26;
            TabStop = false;
            Font = Theme.Pequena;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Ui.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 10))
            using (SolidBrush b = new SolidBrush(FillColor))
                e.Graphics.FillPath(b, p);
            TextRenderer.DrawText(e.Graphics, Text, Font,
                new Rectangle(0, 0, Width, Height), TextColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
```

## A5.1. `UiPage.cs` (shell)

```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using YourApp.UI.Controls;

namespace YourApp.UI
{
    public class UiPage : Form
    {
        public Panel HeaderPanel { get; private set; }
        public Panel Content { get; private set; }
        public FlowLayoutPanel HeaderActions { get; private set; }
        public UiButton BackButton { get; private set; }
        public Label TitleLabel { get; private set; }
        public Label SubtitleLabel { get; private set; }

        public UiPage()
        {
            Text = "App";
            BackColor = Theme.Fondo;
            Font = Theme.Cuerpo;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1100, 700);
            MinimumSize = new Size(960, 620);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            KeyPreview = true;
            DoubleBuffered = true;

            HeaderPanel = new Panel();
            HeaderPanel.Dock = DockStyle.Top;
            HeaderPanel.Height = 86;
            HeaderPanel.BackColor = Theme.Fondo;
            HeaderPanel.Padding = new Padding(24, 14, 24, 8);

            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.BackColor = Color.Transparent;
            layout.ColumnCount = 3;
            layout.RowCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            BackButton = new UiButton();
            BackButton.Kind = UiButtonKind.Ghost;
            BackButton.Text = "Back";
            BackButton.IconGlyph = Icons.Volver;
            BackButton.Size = new Size(96, 38);
            BackButton.Margin = new Padding(0, 6, 16, 0);
            BackButton.Anchor = AnchorStyles.Left;
            BackButton.Click += delegate { Close(); };

            Panel titlePanel = new Panel();
            titlePanel.Dock = DockStyle.Fill;
            titlePanel.BackColor = Color.Transparent;

            TitleLabel = Ui.Texto("", Theme.Titulo, Theme.Texto);
            TitleLabel.Location = new Point(0, 5);
            SubtitleLabel = Ui.Texto("", Theme.Cuerpo, Theme.TextoSecundario);
            SubtitleLabel.Location = new Point(0, 38);
            titlePanel.Controls.Add(SubtitleLabel);
            titlePanel.Controls.Add(TitleLabel);

            HeaderActions = new FlowLayoutPanel();
            HeaderActions.Dock = DockStyle.Fill;
            HeaderActions.FlowDirection = FlowDirection.RightToLeft;
            HeaderActions.WrapContents = false;
            HeaderActions.AutoSize = true;
            HeaderActions.BackColor = Color.Transparent;

            layout.Controls.Add(BackButton, 0, 0);
            layout.Controls.Add(titlePanel, 1, 0);
            layout.Controls.Add(HeaderActions, 2, 0);
            HeaderPanel.Controls.Add(layout);

            Content = new Panel();
            Content.Dock = DockStyle.Fill;
            Content.BackColor = Theme.Fondo;
            Content.Padding = new Padding(24, 6, 24, 24);

            Controls.Add(Content);
            Controls.Add(HeaderPanel);
        }

        public void SetHeader(string title, string subtitle)
        {
            TitleLabel.Text = title;
            SubtitleLabel.Text = subtitle;
            Text = title;
        }
    }
}
```

## A5.2. `UiCheckBox.cs`

```csharp
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using YourApp.UI;

namespace YourApp.UI.Controls
{
    public class UiCheckBox : CheckBox
    {
        private bool _hover;

        public UiCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Theme.Cuerpo;
            AutoSize = false;
            Height = 26;
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int box = 18;
            Rectangle r = new Rectangle(0, (Height - box) / 2, box, box);
            Color fill = Checked ? Theme.Azul : Theme.Superficie;
            if (_hover && !Checked) fill = Theme.SuperficieAzul;
            Color border = Checked ? Theme.Azul : Theme.Borde;

            using (GraphicsPath p = Ui.RoundedRect(r, 5))
            {
                using (SolidBrush b = new SolidBrush(fill)) e.Graphics.FillPath(b, p);
                using (Pen pen = new Pen(border, 1.2f)) e.Graphics.DrawPath(pen, p);
            }

            if (Checked)
                TextRenderer.DrawText(e.Graphics, Icons.Aceptar, Theme.IconoPequeno,
                    r, Theme.AzulProfundo,
                    TextFormatFlags.NoPadding | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            TextRenderer.DrawText(e.Graphics, Text, Font,
                new Rectangle(box + 8, 0, Width - box - 8, Height),
                Enabled ? ForeColor : Theme.TextoTenue,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        protected override void OnMouseEnter(System.EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(System.EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnCheckedChanged(System.EventArgs e) { Invalidate(); base.OnCheckedChanged(e); }
    }
}
```

## A5.3. `UiComboBox.cs` (minimal custom dropdown)

> This minimal version covers `Items`, `SelectedIndex`, `SelectedItem`, `Text`, and `SelectedIndexChanged`.
> If the original code uses `DataSource`, `DisplayMember`, or `ValueMember`, add pass-through properties to the hidden `ComboBox` exactly as described in Part I §7.3.

```csharp
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using YourApp.UI;

namespace YourApp.UI.Controls
{
    public class UiComboBox : Control
    {
        private readonly ComboBox _store;
        private readonly ToolStripDropDown _drop;
        private readonly ListBox _list;
        private bool _focused;
        private bool _open;

        public UiComboBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 42;
            TabStop = true;

            _store = new ComboBox();
            _store.DropDownStyle = ComboBoxStyle.DropDownList;
            _store.Visible = false;
            _store.TabStop = false;
            _store.SelectedIndexChanged += delegate
            {
                if (SelectedIndexChanged != null) SelectedIndexChanged(this, EventArgs.Empty);
                Invalidate();
            };
            _store.TextChanged += delegate { OnTextChanged(EventArgs.Empty); };

            _list = new ListBox();
            _list.BorderStyle = BorderStyle.None;
            _list.DrawMode = DrawMode.OwnerDrawFixed;
            _list.ItemHeight = 28;
            _list.IntegralHeight = false;
            _list.Font = Theme.Cuerpo;
            _list.DrawItem += delegate(object s, DrawItemEventArgs e)
            {
                if (e.Index < 0) return;
                bool selected = (e.State & DrawItemState.Selected) != 0;
                using (SolidBrush b = new SolidBrush(selected ? Theme.SuperficieAzul : Theme.Superficie))
                    e.Graphics.FillRectangle(b, e.Bounds);
                TextRenderer.DrawText(e.Graphics, Convert.ToString(_list.Items[e.Index]), Theme.Cuerpo,
                    new Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 20, e.Bounds.Height),
                    Theme.Texto, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            };
            _list.MouseClick += delegate(object s, MouseEventArgs e)
            {
                int index = _list.IndexFromPoint(e.Location);
                if (index >= 0) { _store.SelectedIndex = index; Cerrar(); }
            };

            ToolStripControlHost host = new ToolStripControlHost(_list);
            host.AutoSize = false;
            host.Margin = Padding.Empty;
            host.Padding = Padding.Empty;

            _drop = new ToolStripDropDown();
            _drop.AutoSize = false;
            _drop.Padding = Padding.Empty;
            _drop.BackColor = Theme.Superficie;
            _drop.Items.Add(host);
            _drop.Closed += delegate { _open = false; Invalidate(); };

            Controls.Add(_store);
        }

        public ComboBox.ObjectCollection Items { get { return _store.Items; } }
        public int SelectedIndex
        {
            get { return _store.SelectedIndex; }
            set { _store.SelectedIndex = value; Invalidate(); }
        }
        public object SelectedItem
        {
            get { return _store.SelectedItem; }
            set { _store.SelectedItem = value; Invalidate(); }
        }
        public override string Text
        {
            get { return _store.Text; }
            set { _store.Text = value; Invalidate(); }
        }
        public event EventHandler SelectedIndexChanged;

        protected override void OnGotFocus(EventArgs e) { _focused = true; Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { _focused = false; Invalidate(); base.OnLostFocus(e); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!Enabled) return;
            Focus();
            if (_open) Cerrar(); else Abrir();
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                if (!_open) Abrir();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape && _open)
            {
                Cerrar(); e.Handled = true;
            }
        }

        private void Abrir()
        {
            if (_store.Items.Count == 0) return;
            _list.BeginUpdate();
            _list.Items.Clear();
            for (int i = 0; i < _store.Items.Count; i++)
                _list.Items.Add(_store.GetItemText(_store.Items[i]));
            _list.EndUpdate();
            int height = Math.Min(280, _list.Items.Count * 28 + 4);
            _list.Width = Math.Max(80, Width - 2);
            _list.Height = height;
            _drop.Width = Width;
            _drop.Height = height;
            _list.SelectedIndex = _store.SelectedIndex;
            _open = true;
            _drop.Items[0].Size = new Size(Width, height);
            _drop.Show(this, new Point(0, Height + 2));
            _list.Focus();
            Invalidate();
        }

        private void Cerrar()
        {
            if (_drop.Visible) _drop.Close();
            _open = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color border = _focused || _open ? Theme.Azul : Theme.Borde;
            Color fill = Enabled ? Theme.Superficie : Theme.Fondo;

            using (GraphicsPath p = Ui.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Theme.RadioCampo))
            {
                using (SolidBrush b = new SolidBrush(fill)) e.Graphics.FillPath(b, p);
                using (Pen pen = new Pen(border, _focused ? 1.6f : 1f)) e.Graphics.DrawPath(pen, p);
            }

            TextRenderer.DrawText(e.Graphics, _store.Text, Font,
                new Rectangle(14, 0, Width - 46, Height), Enabled ? Theme.Texto : Theme.TextoTenue,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(e.Graphics, Icons.Abajo, Theme.IconoPequeno,
                new Rectangle(Width - 32, 0, 20, Height), Theme.TextoSecundario,
                TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _drop != null) _drop.Dispose();
            base.Dispose(disposing);
        }
    }
}
```

## A5.4. `Icons.cs` (common MDL2 glyphs)

```csharp
namespace YourApp.UI
{
    public static class Icons
    {
        public const string Volver = "\uE72B";
        public const string Agregar = "\uE710";
        public const string Guardar = "\uE74E";
        public const string Editar = "\uE70F";
        public const string Eliminar = "\uE74D";
        public const string Cancelar = "\uE711";
        public const string Aceptar = "\uE73E";
        public const string Buscar = "\uE721";
        public const string Abajo = "\uE70D";
        public const string Dinero = "\uE8C7";
        public const string Clientes = "\uE716";
        public const string Articulos = "\uE7B8";
        public const string Proveedores = "\uE7B7";
        public const string Reportes = "\uE9D2";
        public const string Configuracion = "\uE713";
        public const string Salir = "\uE7E8";
        public const string Actualizar = "\uE72C";
        public const string Advertencia = "\uE7BA";
        public const string Informacion = "\uE946";
    }
}
```

## A6. Off-screen preview harness

```csharp
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Windows.Forms;

namespace Preview
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Optional: silence the data layer
            Type data = typeof(YourApp.FrmLogin).Assembly.GetType("YourApp.DataLayer");
            if (data != null)
            {
                FieldInfo silent = data.GetField("Silencioso",
                    BindingFlags.Public | BindingFlags.Static);
                if (silent != null) silent.SetValue(null, true);
            }

            using (Form form = new YourApp.FrmLogin())
            {
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(-4000, -4000);
                form.ShowInTaskbar = false;
                form.Show();
                Application.DoEvents();
                System.Threading.Thread.Sleep(250);
                Application.DoEvents();

                using (Bitmap bmp = new Bitmap(form.Width, form.Height))
                {
                    form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
                    bmp.Save(args.Length > 0 ? args[0] : "preview.png", ImageFormat.Png);
                }
                form.Close();
            }
        }
    }
}
```

Compile:

```powershell
& "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe" `
  /nologo /target:winexe /platform:x86 `
  /out:"bin\Debug\Preview.exe" `
  /r:System.Windows.Forms.dll /r:System.Drawing.dll `
  /r:"bin\Debug\YourApp.exe" `
  "bin\Debug\Preview.cs"
```

## A7. Old-style `.csproj` additions

```xml
<ItemGroup>
  <Compile Include="UI\Theme.cs" />
  <Compile Include="UI\Icons.cs" />
  <Compile Include="UI\Ui.cs" />
  <Compile Include="UI\UiPage.cs" />
  <Compile Include="UI\Controls\UiButton.cs" />
  <Compile Include="UI\Controls\UiCard.cs" />
  <Compile Include="UI\Controls\UiTextBox.cs" />
  <Compile Include="UI\Controls\UiComboBox.cs" />
  <Compile Include="UI\Controls\UiBadge.cs" />
  <Compile Include="UI\Controls\UiCheckBox.cs" />
</ItemGroup>
<ItemGroup>
  <Content Include="Resources\logo.png">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </Content>
</ItemGroup>
```

For GAC-installed assemblies that must travel with the app:

```xml
<Reference Include="MySql.Data">
  <HintPath>lib\MySql.Data.dll</HintPath>
  <Private>True</Private>
</Reference>
```

---

## A8. Silent data layer for verification

Add a test-only switch to the data layer so read-only screenshots and smoke tests do not block on modal errors:

```csharp
public static bool Silencioso = false;

try
{
    // open connection / execute read query
}
catch (Exception ex)
{
    if (!Silencioso)
        MessageBox.Show(ex.Message);
}
```

In the preview harness, set it through reflection before creating the form:

```csharp
Type data = typeof(YourApp.FrmLogin).Assembly.GetType("YourApp.DataLayer");
if (data != null)
{
    FieldInfo silent = data.GetField("Silencioso",
        BindingFlags.Public | BindingFlags.Static);
    if (silent != null) silent.SetValue(null, true);
}
```

Rules:

- `Silencioso` must default to `false` in production.
- Use it only for verification and previews.
- Do not use it to hide errors during normal operation.
- Do not use it as a substitute for a test database.

## A9. Deliverable report template

Use this structure when you report back to the user:

```markdown
# UI redesign — summary

## What changed
- Design system: ...
- Forms migrated: ...
- Flows fixed: ...

## Tab order and button states
| Screen | Tab order | States |
|---|---|---|
| Login | ... | ... |
| ... | ... | ... |

## Verification
- Build: [command] → success
- Clean clone: success
- Screens tested: ...
- Screenshots: [paths]
- Database writes: none

## Commits
- `abc1234` ...
- `def5678` ...

## Remaining risks / technical debt
- ...
```

## Final note for the receiving agent

A redesign is successful only if the application still does the same business correctly and the user can operate it with the keyboard. The visual layer is the visible part; the state machine, tab order, data safety, and clean build are the parts that make it usable. When in doubt, preserve behavior, build, screenshot, and verify with read-only tests.
