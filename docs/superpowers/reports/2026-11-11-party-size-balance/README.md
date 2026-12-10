# #140: larger-party encounter balance

Seven roaming mobs and all four Hollow chambers have authored size-five/six profiles. Ashmaw gets an intermediate three-player profile; the existing four-player profile is unchanged. The original solo/duo bear remains. Size-six boars and slimes use three smaller enemies to supply action pressure rather than relying entirely on extra HP. No classes, XP, rewards, geometry, art, existing voices or audio change.

The paired small-party guard replays 483 roaming fights and 207 non-boss Hollow fights at sizes one through four: **all 690 battles are identical**, including outcome, rounds and complete measurements. The requested three-player bear adjustment is outside that guard; separate content/AI tests cover its stable identity and attack/phase behavior. Four-player Ashmaw keeps its original 240 HP, AC 14 and Maul profile.

The original diagnostic sweep covers 5,280 battles (all eleven encounters, levels one/two, sizes five/six). Another 240 establish Ashmaw's three/four baseline. The acceptance audit rejects that baseline with 23 failures. These are complete measurements, not selected successful seeds.

Acceptance bands: level-one mobs 85–95% wins and 4–8 mean rounds; intended-level-two Hollow chambers at sizes five/six use the existing report's 60–95% and 8–12 bands. Ashmaw's level-two adjacent-size win-rate difference must be at most 20 percentage points from three through six. Its existing four-player challenge remains a control; sizes three/four are not retuned to the chamber length band.

The final acceptance matrix passes **all 24 required cells**, with **600 battles per cell**: 14,400 acceptance battles plus 3,600 additional smaller-party Hollow diagnostics. [Acceptance table](acceptance.md), [unrounded measurements](acceptance.json). Ashmaw's size-three/four/five/six win rates are **80.7%, 71.5%, 81.7%, 88.2%**; the largest adjacent difference is **10.17 percentage points**. Mobs win 87.5–94.7% with 6.25–7.82 mean rounds. All size-five/six Hollow cells meet 60–95% and 8–12 rounds.

The 100-seed validation exposed three misses after initial tuning: five-player slime length, five-player bat wins and six-player Diggings wins. Those profiles were corrected and rerun completely. Their new 1–100 results replace the rejected cells; all 27 unchanged encounter/map/enemy cells (including six diagnostic cells) are verified against source commit `8d716ae5` by [the reuse proof](sample-reuse-proof.json) and its [reproduction script](verify-sample-reuse.py). Raw derived subsets state exactly which source rows they retain. Rejected complete source exports remain under `raw/final-mobs.json.gz` and `raw/final-hollow.json.gz`; they are not presented as the final acceptance matrix.

Seeds 21–100 are [reported separately](later-seeds.md) and all 24 cells pass, but this subset is **not an untouched holdout for the three corrected profiles**, whose validation misses informed the corrections. Those three also pass **720 untouched-seed battles (101–140)** after their final changes: [fresh validation](fresh-corrections.json). The repeated corrected-mob seeds 1–100 match their earlier corrected export exactly. Fixed-party Diggings exports use precisely the six compositions from the original Hollow size-six schedule. Unique final validation: **18,720 battles** including diagnostics and fresh corrected-profile seeds; derived subsets do not count as extra simulations.

Mobs use `--sizes 5,6`; Hollow uses `--sizes 3,4,5,6` so all four boss sizes share a published schedule. The sampler advances across sizes, so compositions for a size can differ between these configurations; paired comparisons use matched schedules only. The existing four-player Ashmaw profile remains an explicit control, including its longer 13.16-round mean; the issue's adjacent-size win-rate guard passes without changing that owner's profile.

Focused verification: 15 Hollow/phase cases, nine mob content cases, 28 preview cases, eight art-manifest checks, ten Python simulation-audit cases, 14 exact catalogue checks and 137 sound-bank checks, no skips, zero build warnings. The acceptance audit checks every required cell, complete seeds/parties, duplicates, exact unrounded win rates, mean rounds and the adjacent-size guard. Missing or failing cells fail the command.

The native review helper now accepts `--tactics-demo=encounter:<id>:<size>`, using real encounter setup. All existing sprite and animation paths are reused. Native review also exposed an existing card layout defect: zero-width automatic wrapping cached a minimum height that pushed the words off-screen. Cards now measure lines at their actual width and update only when the displayed unit changes. Long unspaced names break by Unicode rune. Four fixed native Godot 1920×1080 viewports were visually reviewed: [six-player boars](native-boars-six.png), [six-player slimes](native-slimes-six.png), [three-player Ashmaw](native-ashmaw-three.png), [six-player Ashmaw](native-ashmaw-six.png). All card fields remain on-screen; [the baseline defect](card-before.png) is retained for comparison. Actual Chromium [deuteranopia](deuteranopia.png) and [protanopia](protanopia.png) simulations were also visually reviewed. Four real Chromium phone fixture/viewport audits (turn/status at 320×844 and 390×844, reduced motion) have zero size, target, contrast or overflow failures. No human usability or physical-TV testing is claimed. The corrected full gate on source `4aaecc1c` completes **7,745/7,752 .NET tests** with only seven strict voice failures, zero skips and zero build warnings. All 601 phone tests plus production build, 24 Node tests, 106 Python tests (61 assets, nine audio, ten simulator audits, 26 lore), lore validation and documentation checks pass. [Totals](full-check-summary.json) · [Complete compressed log](full-check.txt.gz). That run retained all strict voice tests.

Sound metadata preserves the parent profiles: the new bandit gang remains explicitly documented as silent, while the new boar sounder keeps the existing borrowed bear family. No audio recordings are added, removed or altered. The catalogue regression still checks an exact inventory, including all twenty new size profiles.

Reproduce the acceptance audit from the retained exports (the full files explicitly include rejected control cells, so use their proven unchanged subsets):

```sh
python3 tools/tactics-sim/balance_audit.py \
  --samples docs/superpowers/reports/2026-11-11-party-size-balance/raw/final-mobs-unchanged.json.gz \
  --samples docs/superpowers/reports/2026-11-11-party-size-balance/raw/corrected-fresh.json.gz \
  --samples docs/superpowers/reports/2026-11-11-party-size-balance/raw/final-hollow-unchanged.json.gz \
  --samples docs/superpowers/reports/2026-11-11-party-size-balance/raw/diggings-correction.json.gz \
  --seed-max 100 --out /tmp/party-size-acceptance.json
```

The November run documented the [complete thirteen-line recording inventory](missing-recordings.json). The [caption-only proposal](caption-only-proposal.json) is not implemented and requires the owner's product-contract decision. No paid generation, mismatched restored recordings, skipped tests, or weakened voice coverage are used.

## December 10 integration

The draft was reconciled with the current rules, keeping the companion owner label when wrapping a TV unit card. A fresh [probe](dec10-probe.json) ran 1,800 battles, including 60 battles per required cell. All Hollow cells met their targets and the largest adjacent Ashmaw win-rate gap was 15 percentage points. Four roaming profiles exceeded the 95% ceiling in this small sample. The raw inputs for the audit are under [raw/](raw/), with names beginning `dec10-probe-`.

The reconciled rules restore nine profiles' signature moves and use the shipped Ashmaw and Grisk art keys. The final adjustments add one point of damage to the six-player boar tusk and six points to the two six-player scout weapons. Smaller-party profiles retain their existing combat values, apart from the planned three-player Ashmaw adjustment.

The [current acceptance table](dec10-acceptance.md) passes all **24 required cells** across **5,400 battles**, including six additional smaller-party Hollow diagnostic cells. Each cell uses 180 battles. Mobs win **86.7–95.0%** in **6.26–7.94 rounds**. Hollow chambers meet their size-five/six win and length bands. Ashmaw's level-two win rates at sizes three through six are **83.9%, 67.8%, 82.8%, 88.9%**, a maximum step of **16.11 percentage points**. The six-player scouts also passed the separate 31–60 seed range after the adjustment.

Repeat the current acceptance audit using `--seed-max 30` with `raw/dec10-current-mobs.json.gz`, `raw/dec10-current-scouts.json.gz` and `raw/dec10-current-hollow.json.gz`. The mobs export is the simulator sweep with the scouts removed. The separate scouts export replaces those battles and includes the additional seeds. Both sweeps use the same six sampled compositions per party size.

The current [paired guard](dec10-small-party-guard.json) found identical battle records for all **690** solo through four-player fights across the seven roaming encounters and three non-boss Hollow chambers. It used the same three seeds and six sampled parties per size as the November guard, with the December merge as the baseline.

The [environment audit](dec10-environment-coverage.json) still passes. Fresh 360-battle samples measured 1.972 reactions per battle at River Slimes, 2.094 at Rooting Boars and 11.694 at Hollow Diggings. The current audit combines these samples with the six unaffected encounter samples from the [environment policy report](../2026-11-11-environment-policy/README.md#december-10-integration).

The full December integration gate passed with zero build warnings and zero skips. It ran **8,898 .NET tests**, **717 phone tests** and the production build, **24 Node tests**, and all Python asset, audio, simulator, lore and documentation checks.
