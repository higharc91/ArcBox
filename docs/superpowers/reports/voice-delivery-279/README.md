# Wardenflame voice delivery repair

An offline transcript confirmed spoken directions in all 16 reported clips. Scenario rendered replacements using each line’s existing preset, pitch, and filter. Its model schema offers inline vocal cues. The new requests use a short pause cue in place of the prose directions that had leaked into the clips. The dry run and the completed jobs both totaled **21 creative units** for these final requests.

All 16 encoded replacements pass the delivery-length check. An offline speech-recognition pass matched the dialogue in each take, with occasional transcription errors on homophones and Vale names. It found no spoken delivery instructions. All 1,649 expected clips are present. The Scenario asset and job IDs are recorded in the voice asset inventory.

| Clip | Before | After |
|---|---:|---:|
| `town_goblin_cutthroat_1` | 12.80 s | 4.10 s |
| `town_goblin_cutthroat_2` | 11.80 s | 4.00 s |
| `sq_halden_varrow_007` | 16.80 s | 8.90 s |
| `sq_halden_varrow_008` | 16.00 s | 5.10 s |
| `sq_halden_varrow_009` | 17.40 s | 5.80 s |
| `sq_pip_ashdown_005` | 15.20 s | 5.50 s |
| `sq_corvin_ashby_004` | 19.50 s | 9.40 s |
| `sq_corvin_ashby_005` | 11.30 s | 5.00 s |
| `sq_rook_001` | 18.30 s | 9.10 s |
| `sq_rook_002` | 18.00 s | 7.00 s |
| `sq_rook_003` | 14.30 s | 4.00 s |
| `sq_rook_004` | 15.70 s | 4.80 s |
| `sq_narrator_005` | 15.20 s | 5.40 s |
| `sq_narrator_007` | 19.70 s | 8.30 s |
| `sq_narrator_008` | 15.60 s | 5.80 s |
| `sq_narrator_010` | 18.00 s | 8.00 s |

The duration screen also exposed a spoken direction in `say_warlord_bridge_2`. The actual command was intact at the end of the take. Trimming the prefix reduced the clip from **10.00 s to 1.48 s**, with the command still present in the offline transcript. This edit used the existing recording.

The four borderline clips listed in the issue were checked with offline transcripts and contain their intended dialogue. The 9.60-second `bark_old_maud_town_5` also contains its caption with Maud’s slow delivery. Its review is recorded against the audio’s SHA-256 so a replacement gets checked again.

The first import hit an FFmpeg filter-graph abort. The importer now uses its split-filter retry for that error and stages encoding before publishing the result. The same WAV then imported successfully.

The final pack-wide voice check passed with zero findings. The full repository run caught a portrait test that still required a separate image for every Hooded Stranger mood. The assertion now uses the portrait catalogue’s explicit idle fallback for single-mood speakers. All 1,672 Tactics logic tests passed on replay.

The repository build reported zero warnings. The full run recorded 8,897 of 8,898 .NET tests passing with zero skips, and the corrected logic-suite replay passed all 1,672 tests. The 717 phone tests, production build, 24 Node tests, 184 Python tests, lore validation, and documentation checks passed.
