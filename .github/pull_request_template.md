## What
<!-- One or two sentences: what this PR changes and why. -->

## Type
- [ ] feat  - [ ] fix  - [ ] test  - [ ] refactor  - [ ] chore  - [ ] docs

## Checklist
- [ ] `dotnet build --configuration Release --warnaserror` passes
- [ ] All unit and integration tests pass
- [ ] `./scripts/coverage.ps1` passes (line coverage ≥ 70%)
- [ ] Tests ship in the same commit as the code they cover
- [ ] No secrets committed (`appsettings.Development.json`, `.env`)
- [ ] Frontend builds (`npm run build`) if `ECommerce.Web` changed