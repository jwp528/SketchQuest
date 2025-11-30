# SketchQuest .NET 10.0 Upgrade - Execution Tasks

**Solution**: C:\Code\SketchQuest\SketchQuest.sln  
**Target Framework**: .NET 10.0 (net10.0)  
**Strategy**: Big Bang (Atomic Upgrade)  
**Branch**: upgrade-to-NET10

---

**Progress**: 3/3 tasks complete (100%) ![100%](https://progress-bar.xyz/100)

| Task | Status | Description |
|------|--------|-------------|
| TASK-001 | [?] | Prerequisites and environment validation |
| TASK-002 | [?] | Atomic upgrade (framework + packages + build) |
| TASK-003 | [?] | Automated validation and security checks |

**Legend**: `[ ]` = Not Started, `[?]` = In Progress, `[?]` = Complete, `[?]` = Failed, `[?]` = Skipped

---

### [?] TASK-001: Prerequisites and environment validation *(Completed: 2025-11-30 09:21)*
**References**: Plan §4.1 (Prerequisites), Plan §11 (Timeline), Plan §8.3 (Resource Requirements)

- [?] (1) Verify .NET 10 SDK is installed:
        - Run `dotnet --list-sdks` and confirm 10.0.x SDK is present (**Verify**)
- [?] (2) Check for global.json file in solution root or parent directories:
        - If exists, verify SDK version is compatible with .NET 10 or remove/update it (**Verify**)
        - Run `dotnet --version` in solution directory to confirm correct SDK selected
- [?] (3) Confirm current branch is `upgrade-to-NET10` and working directory is clean:
        - Run `git status` (**Verify** no unexpected changes)
- [?] (4) Review Plan ?4 (Project-by-Project Migration Plans) to understand changes needed
- [?] (5) Mark TASK-001 complete and proceed to TASK-002

---

### [?] TASK-002: Atomic upgrade (framework + packages + build) *(Completed: 2025-11-30 09:30)*
**References**: Plan §4.2 (Framework Update), Plan §4.3 (Package Updates), Plan §9.3 (Commit Strategy)

**Scope**: Single atomic operation updating framework and packages simultaneously per Big Bang strategy.

- [?] (1) Update `src\Client\SketchQuest.Client.csproj`:
        - Change `<TargetFramework>net8.0</TargetFramework>` to `<TargetFramework>net10.0</TargetFramework>`
        - Update `Microsoft.AspNetCore.Components.WebAssembly` Version from `8.0.0` to `10.0.0`
        - Update `Microsoft.AspNetCore.Components.WebAssembly.DevServer` Version from `8.0.0` to `10.0.0`
        (**Verify** all 3 changes applied correctly)
- [?] (2) Run `dotnet restore` and confirm successful package resolution (**Verify** no errors)
- [?] (3) Run `dotnet build` and confirm successful build (**Verify** 0 errors, check warnings)
- [ ] (4) If build fails with compilation errors:
        - Review errors and consult Plan §4.4 (Expected Breaking Changes)
        - Apply minimal code fixes as needed
        - Re-run build until successful
        - Document fixes made
- [?] (5) Commit all changes atomically using Plan ?9.3 commit message format:
        ```
        git add src/Client/SketchQuest.Client.csproj
        git commit -m "chore: upgrade to .NET 10.0 and update packages to 10.0.0

- Update TargetFramework from net8.0 to net10.0
- Update Microsoft.AspNetCore.Components.WebAssembly 8.0.0 ? 10.0.0
- Update Microsoft.AspNetCore.Components.WebAssembly.DevServer 8.0.0 ? 10.0.0

Part of Big Bang upgrade strategy - all changes applied atomically."
        ```
        (**Verify** commit succeeds and contains only intended changes)

---

### [?] TASK-003: Automated validation and security checks (smoke/build/security) *(Completed: 2025-11-30 09:41)*
**References**: Plan §7 (Testing & Validation Strategy), Plan §10 (Success Criteria), Plan §5 (Package Update Reference)

- [?] (1) Run release smoke build:
        - `dotnet clean`
        - `dotnet restore`
        - `dotnet build --configuration Release`
        Expected: 0 errors, 0 warnings (**Verify**)
- [?] (2) Start the application process to verify runtime startup (automated):  
        - `dotnet run --project src/Client/SketchQuest.Client.csproj`
        - Confirm the process starts and no startup exceptions are emitted to console logs within startup timeframe (**Verify**).
- [?] (3) Run `dotnet list package --vulnerable` and confirm no vulnerabilities reported (**Verify**).
- [?] (4) Run `dotnet list package --outdated` or inspect package graph to confirm targeted packages are at `10.0.0` (**Verify**).
- [?] (5) If any build/runtime/package issues remain, apply minimal fix commits (focused changes) and commit using Plan ?9.3 guidance: `fix: address .NET 10 breaking changes` ? include test/verification steps in the commit message (**Verify** fixes and re-run checks).

---

## Manual Testing Checklist (Perform after automated tasks)

Per Plan §4.6 and §7, perform these manual validation steps **outside** of automated task execution:

**Application Launch & Navigation**:
- [ ] Start application and verify it loads in browser (https://localhost:5001)
- [ ] Home page renders correctly (splash screen with buttons)
- [ ] Click "Play" button ? verify navigation to /Characters route
- [ ] Click "Rules" button ? verify modal opens correctly
- [ ] Test all application routes and verify functionality

**UI/UX Validation**:
- [ ] CSS animations play correctly (`bounce-in-top` animations)
- [ ] Bootstrap styling renders correctly
- [ ] No visual regressions compared to .NET 8 version
- [ ] No JavaScript errors in browser console
- [ ] No 404 errors for assets

**Browser Compatibility**:
- [ ] Test in Chrome/Edge
- [ ] Test in Firefox  
- [ ] Test in Safari (if applicable)
- [ ] Verify WASM loads correctly in all browsers

**Performance**:
- [ ] Initial load time comparable to .NET 8 version
- [ ] WASM bundle size not significantly larger
- [ ] Page navigation remains responsive

---

## Success Criteria Summary

Per Plan §10, upgrade is complete when:

? **Technical Criteria**:
- [ ] SketchQuest.Client.csproj targets net10.0
- [ ] Both packages updated to 10.0.0
- [ ] Solution builds with 0 errors and 0 warnings
- [ ] No security vulnerabilities detected
- [ ] Application starts without exceptions

? **Functional Criteria**:
- [ ] All routes accessible
- [ ] All interactive elements functional
- [ ] No visual regressions
- [ ] Manual testing checklist complete

? **Process Criteria**:
- [ ] All changes committed to `upgrade-to-NET10` branch
- [ ] Commit messages follow format (Plan §9.3)
- [ ] Main branch remains stable and unaffected

---

## Notes

- **Big Bang Strategy**: Tasks follow atomic upgrade approach - all framework and package changes applied simultaneously (TASK-002)
- **Verification Required**: Every action with (**Verify**) marker requires explicit outcome validation before proceeding
- **Fail-Fast**: On any verification failure, STOP execution, document issue, and await resolution
- **Manual Testing**: UI/browser testing must be performed manually by human after automated tasks complete
- **Rollback**: If needed, execute: `git checkout main && git branch -D upgrade-to-NET10`

---

**Status**: Ready for Execution  
**Last Updated**: 2024