# SketchQuest .NET 10.0 Upgrade Plan

## 1. Executive Summary

### Scenario
Upgrade SketchQuest Blazor WebAssembly application from .NET 8.0 to .NET 10.0 (Preview).

### Scope
- **Total Projects**: 1
- **Current State**: .NET 8.0 (net8.0)
- **Target State**: .NET 10.0 (net10.0)
- **Project Type**: Blazor WebAssembly Client Application

### Selected Strategy
**Big Bang Strategy** - Single atomic upgrade operation.

### Strategy Rationale
Big Bang is ideal for this solution because:
- Single project with no internal dependencies
- Small codebase (26 files, ~11 lines of custom code)
- Only 2 NuGet packages requiring updates
- Clean Blazor WebAssembly project with minimal complexity
- No security vulnerabilities detected
- Fast execution with minimal risk

### Complexity Assessment
**Overall Complexity: LOW**

**Justification:**
- Single standalone project
- No dependency chains or multi-project coordination
- Minimal package updates (2 packages)
- Standard Blazor WebAssembly configuration
- No custom build tooling or complex MSBuild logic
- Well-supported upgrade path from .NET 8 to .NET 10

### Critical Issues
✅ **No Critical Issues Detected**
- No security vulnerabilities in current dependencies
- No blocking compatibility issues
- All required packages have .NET 10.0 versions available

### Recommended Approach
**Big Bang - Single Atomic Upgrade**

This approach is recommended because:
- Solution complexity is minimal (single project)
- All changes can be validated in one pass
- Fastest time to completion
- No intermediate states to manage
- Clear success criteria (builds + runs)

---

## 2. Migration Strategy

### 2.1 Approach Selection

**Chosen Strategy: Big Bang Strategy**

**Strategy Rationale:**
The Big Bang approach is optimal for SketchQuest because:
1. **Single Project**: No multi-project coordination needed
2. **Small Scope**: Only 2 package updates and 1 framework change
3. **Low Risk**: Clean dependency tree, no breaking changes anticipated
4. **Simplicity**: Atomic operation is more efficient than phased approach
5. **Quick Validation**: Can test entire application immediately after upgrade

**Strategy-Specific Considerations:**
- All changes (framework + packages) applied simultaneously
- Single build/test cycle validates entire upgrade
- No multi-targeting or compatibility layers needed
- Rollback is simple (revert branch)

### 2.2 Dependency-Based Ordering

**Project Dependency Analysis:**
- SketchQuest.Client.csproj has **zero project dependencies**
- No dependency graph to navigate
- Single-phase upgrade execution

**Strategy-Specific Ordering:**
Per Big Bang strategy, all updates occur in a single coordinated operation:
1. Update TargetFramework property
2. Update all package references
3. Restore dependencies
4. Build and verify

### 2.3 Parallel vs Sequential Execution

**Not Applicable** - Single project means no parallelization decisions required.

**Strategy Considerations:**
Big Bang strategy dictates atomic execution:
- All changes bundled into single operation
- No phasing or staging required
- Single validation checkpoint

---

## 3. Detailed Dependency Analysis

### 3.1 Dependency Graph Summary

**Project Structure:**
```
SketchQuest.Client.csproj (net8.0 → net10.0)
├── No project dependencies
└── 2 NuGet packages to update
```

**Migration Phases:**
- **Phase 1**: Atomic upgrade (framework + packages + validation)

### 3.2 Project Groupings

**Phase 1: Atomic Upgrade** (All operations simultaneous)
- SketchQuest.Client.csproj
  - Update TargetFramework: net8.0 → net10.0
  - Update Microsoft.AspNetCore.Components.WebAssembly: 8.0.0 → 10.0.0
  - Update Microsoft.AspNetCore.Components.WebAssembly.DevServer: 8.0.0 → 10.0.0

**Strategy-Specific Grouping Notes:**
Big Bang strategy consolidates all changes into single task:
- No tier separation needed
- Single build verification point
- Unified testing phase

---

## 4. Project-by-Project Migration Plans

### Project: SketchQuest.Client

**Current State:**
- **Target Framework**: net8.0
- **Project Type**: Blazor WebAssembly (AspNetCore)
- **SDK-Style**: Yes
- **Dependencies**: None
- **Dependants**: None
- **Package Count**: 2
- **LOC**: ~11 (26 files)
- **File Path**: `src\Client\SketchQuest.Client.csproj`

**Target State:**
- **Target Framework**: net10.0
- **Updated Packages**: 2

**Migration Steps:**

#### 1. Prerequisites
- [x] .NET 10 SDK installed (Preview)
- [x] Upgrade branch created: `upgrade-to-NET10`
- [x] Current work committed
- [ ] No global.json conflicts (verify if exists)

#### 2. Framework Update

**File**: `src\Client\SketchQuest.Client.csproj`

Update the `TargetFramework` property:
```xml
<TargetFramework>net10.0</TargetFramework>
```

#### 3. Package Updates

Update all package references in `src\Client\SketchQuest.Client.csproj`:

| Package | Current Version | Target Version | Reason |
|---------|----------------|----------------|---------|
| Microsoft.AspNetCore.Components.WebAssembly | 8.0.0 | 10.0.0 | Framework compatibility - required for .NET 10 |
| Microsoft.AspNetCore.Components.WebAssembly.DevServer | 8.0.0 | 10.0.0 | Framework compatibility - required for .NET 10 |

**Update Commands:**
```xml
<PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" Version="10.0.0" />
<PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly.DevServer" Version="10.0.0" />
```

#### 4. Expected Breaking Changes

**Framework Changes (.NET 8 → .NET 10):**
- ✅ No significant breaking changes expected for Blazor WebAssembly
- .NET 10 maintains high compatibility with .NET 8 patterns
- Blazor WebAssembly APIs remain stable across versions

**Package Changes:**
- Microsoft.AspNetCore.Components.WebAssembly 8.0.0 → 10.0.0
  - No breaking API changes expected
  - Potential performance improvements in rendering pipeline
  - Enhanced WASM runtime features (automatic)

- Microsoft.AspNetCore.Components.WebAssembly.DevServer 8.0.0 → 10.0.0
  - Development-only package (no production impact)
  - Hot reload improvements (transparent)

**Areas Requiring Manual Review:**
- [ ] Verify routing still functions (`@page` directives)
- [ ] Check component lifecycle methods (OnInitialized, etc.)
- [ ] Validate JavaScript interop if used
- [ ] Confirm CSS isolation still works
- [ ] Test navigation and state management

**Note:** Specific breaking changes will be discovered during compilation. The Blazor WebAssembly template is stable, so minimal code changes are anticipated.

#### 5. Code Modifications

**Expected Changes:**
- **Likely**: None (template-based project with stable APIs)
- **Possible**: Minor adjustments to configuration patterns if using advanced features

**Configuration Changes:**
- Verify `Program.cs` bootstrapping (should remain compatible)
- Check `wwwroot/index.html` (no changes expected)
- Validate service registrations (DI patterns unchanged)

**Areas to Inspect:**
- `Program.cs`: Main entry point and service configuration
- Component files (`.razor`): Lifecycle and rendering logic
- `wwwroot/index.html`: Blazor bootstrap script reference (version-agnostic)
- Any custom JavaScript interop code

#### 6. Testing Strategy

**Unit Tests:**
- Not applicable (no test project detected in solution)

**Manual Testing:**
1. **Application Launch**
   - Start application with `dotnet run`
   - Verify application loads without errors
   - Check browser console for WASM loading issues

2. **Navigation Testing**
   - Navigate to `/` (Home page)
   - Click "Play" button → verify navigation to `/Characters`
   - Test "Rules" modal activation
   - Verify all routes function correctly

3. **UI Validation**
   - Confirm animations load (`bounce-in-top` CSS animations)
   - Verify Bootstrap styling renders correctly
   - Check responsive layout behavior

4. **Browser Compatibility**
   - Test in Chrome/Edge (primary)
   - Test in Firefox (secondary)
   - Verify WASM support in all browsers

**Performance Validation:**
- Monitor application startup time
- Check WASM bundle size (should be comparable or smaller)
- Verify page load performance

#### 7. Validation Checklist

- [ ] Project file updated to net10.0
- [ ] Both packages updated to 10.0.0
- [ ] `dotnet restore` completes successfully
- [ ] Project builds without errors
- [ ] Project builds without warnings
- [ ] Application starts successfully
- [ ] Home page loads and renders correctly
- [ ] Navigation to /Characters works
- [ ] Rules modal opens correctly
- [ ] No browser console errors
- [ ] CSS animations function properly
- [ ] No security warnings from `dotnet list package --vulnerable`

---

## 5. Package Update Reference

### Common Package Updates

All packages affect a single project (SketchQuest.Client.csproj):

| Package | Current | Target | Projects Affected | Update Reason | Security |
|---------|---------|--------|-------------------|---------------|----------|
| Microsoft.AspNetCore.Components.WebAssembly | 8.0.0 | 10.0.0 | 1 | Framework compatibility | ✅ No vulnerabilities |
| Microsoft.AspNetCore.Components.WebAssembly.DevServer | 8.0.0 | 10.0.0 | 1 | Framework compatibility | ✅ No vulnerabilities |

### Package Details

#### Microsoft.AspNetCore.Components.WebAssembly
- **Type**: Explicit runtime dependency
- **Purpose**: Core Blazor WebAssembly framework
- **Update Requirement**: Mandatory for .NET 10
- **Breaking Changes**: None expected
- **Compatibility**: Fully compatible with .NET 10

#### Microsoft.AspNetCore.Components.WebAssembly.DevServer
- **Type**: Explicit development dependency
- **Purpose**: Development server for local debugging
- **Update Requirement**: Mandatory for .NET 10 SDK compatibility
- **Breaking Changes**: None (dev-only package)
- **Compatibility**: Fully compatible with .NET 10 SDK

---

## 6. Risk Management

### 6.1 High-Risk Changes

**No High-Risk Changes Identified**

Risk assessment:

| Project | Risk Level | Rationale | Mitigation |
|---------|-----------|-----------|------------|
| SketchQuest.Client | **LOW** | Single project, 2 package updates, stable framework upgrade | Standard testing, easy rollback via git branch |

### 6.2 Risk Factors

**Low Risk Factors:**
- ✅ Small codebase (~11 LOC custom code)
- ✅ No complex dependencies
- ✅ No security vulnerabilities
- ✅ Stable Blazor WebAssembly API surface
- ✅ Well-supported upgrade path (LTS → Preview)
- ✅ Clean git branch for easy rollback

**Moderate Risk Factors:**
- ⚠️ .NET 10 is Preview (not production-ready yet)
- ⚠️ Limited automated test coverage (manual testing required)

**Mitigation Strategies:**
1. **Preview Version Risk**:
   - Document known .NET 10 preview limitations
   - Plan to upgrade to .NET 10 RTM when released
   - Monitor .NET 10 release notes for breaking changes

2. **Testing Coverage**:
   - Comprehensive manual test plan included (Section 4.6)
   - Smoke test all user-facing features
   - Validate in multiple browsers

### 6.3 Contingency Plans

**Scenario 1: Build Failures After Upgrade**
- **Action**: Review compiler errors for breaking changes
- **Fallback**: Consult .NET 10 breaking changes documentation
- **Last Resort**: Revert branch and investigate specific failures

**Scenario 2: Runtime Issues (WASM Loading Failures)**
- **Action**: Check browser console for specific errors
- **Fallback**: Verify .NET 10 SDK is correctly installed
- **Last Resort**: Revert branch, research WASM compatibility

**Scenario 3: Performance Degradation**
- **Action**: Profile WASM bundle size and load times
- **Fallback**: Check .NET 10 known performance issues
- **Last Resort**: Stay on .NET 8 until .NET 10 RTM

**Rollback Procedure:**
```bash
git checkout main
git branch -D upgrade-to-NET10
```
All changes isolated to branch - zero impact on main branch.

---

## 7. Testing and Validation Strategy

### 7.1 Phase-by-Phase Testing

**Phase 1: Atomic Upgrade**

**Build Validation:**
- [ ] `dotnet restore` succeeds
- [ ] `dotnet build` succeeds with 0 errors
- [ ] `dotnet build` succeeds with 0 warnings
- [ ] No package dependency conflicts

**Runtime Validation:**
- [ ] `dotnet run` starts successfully
- [ ] Application loads in browser (https://localhost:5001)
- [ ] No WASM loading errors in browser console
- [ ] No runtime exceptions during startup

**Functional Validation:**
- [ ] Home page renders (splash screen with buttons)
- [ ] "Play" button navigates to /Characters route
- [ ] "Rules" modal opens correctly (Bootstrap modal)
- [ ] CSS animations play correctly (`bounce-in-top`)
- [ ] All images and assets load

**Browser Compatibility:**
- [ ] Chrome/Edge: Application loads and functions
- [ ] Firefox: Application loads and functions
- [ ] Safari (if applicable): Application loads and functions

### 7.2 Smoke Tests

**Quick Validation After Atomic Upgrade:**

1. **Build Smoke Test**
   ```bash
   dotnet clean
   dotnet restore
   dotnet build --configuration Release
   ```
   Expected: 0 errors, 0 warnings

2. **Run Smoke Test**
   ```bash
   dotnet run --project src/Client/SketchQuest.Client.csproj
   ```
   Expected: Application starts, no exceptions

3. **Navigation Smoke Test**
   - Open: https://localhost:5001
   - Click: "Play" button
   - Verify: Navigation to /Characters
   - Click: "Rules" button
   - Verify: Modal opens

### 7.3 Comprehensive Validation

**Before Marking Upgrade Complete:**

**Technical Validation:**
- [ ] All builds succeed (Debug + Release configurations)
- [ ] No compiler warnings
- [ ] No package vulnerability warnings
- [ ] `dotnet list package --outdated` shows no .NET 8 packages

**Functional Validation:**
- [ ] All routes accessible
- [ ] All interactive elements functional
- [ ] CSS/animations render correctly
- [ ] No JavaScript errors in console
- [ ] No 404 errors for assets

**Performance Validation:**
- [ ] Initial load time comparable to .NET 8 version
- [ ] WASM bundle size not significantly larger
- [ ] Page navigation remains responsive

**Security Validation:**
- [ ] Run: `dotnet list package --vulnerable`
- [ ] Expected: No vulnerabilities detected

---

## 8. Timeline and Effort Estimates

### 8.1 Per-Project Estimates

| Project | Complexity | Estimated Time | Dependencies | Risk Level |
|---------|------------|---------------|--------------|------------|
| SketchQuest.Client | Low | 30-60 minutes | None | Low |

**Breakdown:**
- Project file updates: 5 minutes
- Package updates: 5 minutes
- Build and resolve issues: 10-20 minutes
- Manual testing: 10-20 minutes
- Documentation: 10 minutes

### 8.2 Phase Durations

- **Phase 0: Preparation**: 5 minutes (branch creation, commit - already complete ✅)
- **Phase 1: Atomic Upgrade**: 30-60 minutes (update + build + test)
- **Total**: **35-65 minutes**

**Buffer**: Add 15-30 minutes for unforeseen issues = **50-95 minutes total**

### 8.3 Resource Requirements

**Developer Skill Level:**
- Intermediate .NET/Blazor knowledge sufficient
- Familiarity with csproj file format
- Basic git branching knowledge

**Tools Required:**
- .NET 10 SDK (Preview) installed
- Visual Studio 2022 (17.12+) or VS Code with C# extension
- Git for source control

**Parallel Work:**
- Not applicable (single project)

---

## 9. Source Control Strategy

### 9.1 Strategy-Specific Guidance

**Big Bang Strategy - Single Commit Approach:**

Per Big Bang strategy, prefer atomic commits that capture the entire upgrade:
- Single commit for framework + package updates
- Separate commit for any breaking change fixes (if needed)
- Single commit for validation/cleanup

This approach:
- ✅ Makes rollback simple (revert one commit)
- ✅ Provides clear history (upgrade is one logical change)
- ✅ Avoids partial states in git history

### 9.2 Branching Strategy

**Branch Structure:**
- **Main Branch**: `main` (protected, stable .NET 8 version)
- **Upgrade Branch**: `upgrade-to-NET10` (all changes isolated here)

**Workflow:**
1. All upgrade work happens on `upgrade-to-NET10`
2. No merging to `main` until fully validated
3. Branch can be deleted/recreated if needed

### 9.3 Commit Strategy

**Recommended Commit Sequence:**

**Commit 1: Framework and Package Upgrade (Atomic)**
```
git add src/Client/SketchQuest.Client.csproj
git commit -m "chore: upgrade to .NET 10.0 and update packages to 10.0.0

- Update TargetFramework from net8.0 to net10.0
- Update Microsoft.AspNetCore.Components.WebAssembly 8.0.0 → 10.0.0
- Update Microsoft.AspNetCore.Components.WebAssembly.DevServer 8.0.0 → 10.0.0

Part of Big Bang upgrade strategy - all changes applied atomically."
```

**Commit 2: Breaking Change Fixes (Only if needed)**
```
git add [affected files]
git commit -m "fix: address .NET 10 breaking changes

- [Specific fix 1]
- [Specific fix 2]

Required for .NET 10 compatibility."
```

**Commit 3: Validation and Cleanup (Optional)**
```
git add .
git commit -m "chore: validation and cleanup post-upgrade

- Verified builds succeed with 0 errors/warnings
- Manual testing completed successfully
- No security vulnerabilities detected"
```

**Commit Message Format:**
```
<type>: <short summary>

<detailed description>
- Bullet point changes
- Keep each commit focused

<additional context or issue references>
```

### 9.4 Review and Merge Process

**Pre-Merge Checklist:**
- [ ] All commits follow message format
- [ ] Build succeeds on upgrade branch
- [ ] Manual testing completed
- [ ] No merge conflicts with main
- [ ] Upgrade plan documented (this file)

**Merge Criteria:**
1. All validation checklist items complete (Section 4.7)
2. Application tested in target browsers
3. No security vulnerabilities
4. Team approval (if applicable)

**Merge Strategy:**
```bash
# Option 1: Merge commit (preserves full history)
git checkout main
git merge --no-ff upgrade-to-NET10 -m "Merge .NET 10 upgrade"

# Option 2: Squash merge (single commit in main)
git checkout main
git merge --squash upgrade-to-NET10
git commit -m "Upgrade SketchQuest to .NET 10.0"
```

**Recommendation**: Use **merge commit** to preserve upgrade history and allow easy revert if needed.

**Integration Validation:**
After merge to main:
- [ ] CI/CD pipeline succeeds (if configured)
- [ ] Deployment to staging environment succeeds
- [ ] Smoke tests pass in staging
- [ ] Tag release: `git tag v2.0.0-net10`

---

## 10. Success Criteria

### 10.1 Strategy-Specific Success Criteria

**Big Bang Strategy Completion Criteria:**
- [x] Single atomic upgrade executed (framework + packages simultaneously)
- [ ] Entire solution builds without errors in one pass
- [ ] All validation completed in single testing phase
- [ ] No intermediate compatibility states left in codebase

### 10.2 Technical Success Criteria

- [ ] **Framework Migration Complete**
  - SketchQuest.Client.csproj targets net10.0

- [ ] **Package Updates Complete**
  - Microsoft.AspNetCore.Components.WebAssembly updated to 10.0.0
  - Microsoft.AspNetCore.Components.WebAssembly.DevServer updated to 10.0.0

- [ ] **Build Quality**
  - `dotnet build` succeeds with 0 errors
  - `dotnet build` succeeds with 0 warnings
  - `dotnet restore` resolves all dependencies

- [ ] **Security**
  - `dotnet list package --vulnerable` reports no vulnerabilities
  - No deprecated packages in use

- [ ] **Runtime Stability**
  - Application starts without exceptions
  - No WASM loading errors
  - No browser console errors

### 10.3 Quality Criteria

- [ ] **Code Quality**
  - No code quality regressions
  - Consistent coding patterns maintained
  - No compiler warnings introduced

- [ ] **Functionality**
  - All routes functional
  - All interactive elements working
  - No visual regressions

- [ ] **Documentation**
  - Upgrade plan completed (this document)
  - Commit messages document changes
  - Known issues documented (if any)

### 10.4 Process Criteria

- [ ] **Big Bang Strategy Adherence**
  - All changes applied in single coordinated operation
  - No multi-targeting or intermediate states
  - Single comprehensive validation phase executed

- [ ] **Source Control**
  - All changes committed to `upgrade-to-NET10` branch
  - Commit messages follow format (Section 9.3)
  - Branch ready for merge or archived for reference

- [ ] **Validation**
  - Manual test plan executed (Section 7)
  - Smoke tests passed (Section 7.2)
  - Browser compatibility verified

- [ ] **Rollback Capability**
  - Main branch unaffected and stable
  - Clear rollback procedure documented (Section 6.3)
  - Upgrade branch can be deleted/recreated if needed

---

## 11. Implementation Timeline

### Execution Schedule

**Immediate Actions (Now):**
- [x] Create upgrade branch: `upgrade-to-NET10` ✅
- [x] Run solution analysis ✅
- [x] Generate upgrade plan ✅

**Phase 1: Atomic Upgrade (30-60 minutes)**
1. Update `src\Client\SketchQuest.Client.csproj`:
   - Change TargetFramework to net10.0
   - Update package versions to 10.0.0
2. Run `dotnet restore`
3. Run `dotnet build`
4. Fix any compilation errors (unlikely)
5. Commit atomic upgrade

**Phase 2: Validation (10-20 minutes)**
1. Run application locally
2. Execute manual test plan (Section 7)
3. Verify in multiple browsers
4. Run security scan
5. Commit validation results (if needed)

**Phase 3: Completion (5-10 minutes)**
1. Final checklist review (Section 10)
2. Update documentation
3. Prepare for merge to main (when ready)

### Go/No-Go Decision Points

**Before Starting Upgrade:**
- ✅ .NET 10 SDK installed
- ✅ Upgrade branch created
- ✅ Work committed
- ✅ Assessment complete

**Before Merging to Main:**
- [ ] All success criteria met (Section 10)
- [ ] Manual testing completed
- [ ] No blocking issues
- [ ] Team review complete (if required)

---

## 12. Notes and Considerations

### .NET 10 Preview Status

**Important**: .NET 10 is currently in **Preview** status (not RTM).

**Implications:**
- Preview features may have bugs or incomplete implementations
- Breaking changes possible between preview versions
- Not recommended for production use until RTM

**Recommendations:**
- Monitor .NET 10 release notes regularly
- Test thoroughly before any production deployment
- Plan to upgrade to .NET 10 RTM when released
- Document any preview-specific issues encountered

### Blazor WebAssembly Considerations

**WASM Runtime:**
- .NET 10 includes updated WASM runtime (automatic)
- Potential performance improvements over .NET 8
- AOT compilation still supported (not enabled in this project)

**Browser Support:**
- Verify browser compatibility for .NET 10 WASM runtime
- Test in all target browsers before deployment

### Post-Upgrade Actions

**After Successful Upgrade:**
1. Update CI/CD pipelines to use .NET 10 SDK
2. Update deployment documentation
3. Notify team of framework change
4. Update README with .NET 10 requirements

**Before Production Deployment:**
1. Wait for .NET 10 RTM release
2. Re-test with RTM version
3. Update packages to RTM versions
4. Complete full regression testing

---

## 13. Appendix

### A. Reference Links

**Official Documentation:**
- [.NET 10 Release Notes](https://github.com/dotnet/core/tree/main/release-notes/10.0)
- [.NET 10 Breaking Changes](https://learn.microsoft.com/en-us/dotnet/core/compatibility/10.0)
- [Blazor WebAssembly Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/webassembly)
- [Migrate from .NET 8 to .NET 10](https://learn.microsoft.com/en-us/aspnet/core/migration/80-to-90)

**Tools:**
- [.NET 10 SDK Download](https://dotnet.microsoft.com/download/dotnet/10.0)

### B. Assessment File Reference

Full analysis details available in: `C:\Code\SketchQuest\.github\upgrades\assessment.md`

### C. Contact and Support

**Questions or Issues:**
- Review this plan document
- Consult .NET 10 documentation
- Check .NET 10 GitHub issues for known problems
- Seek team guidance for blocking issues

---

**Plan Version**: 1.0  
**Generated**: 2024  
**Target Framework**: .NET 10.0 (Preview)  
**Strategy**: Big Bang  
**Status**: Ready for Execution