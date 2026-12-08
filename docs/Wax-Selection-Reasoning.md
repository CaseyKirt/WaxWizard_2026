# Wax selection reasoning

How the Wax Wizard decides whether to stay with the wax for the temperature, go harder (colder) or go softer (warmer), and why.

The logic lives in `WaxWizardService/Wax Wizard Class/Wax Logic/WaxScorecard.cs` (`ProcessResults`). The two-steps-colder split is in the series classes (`Wax Logic/Wax/Series00Wax.cs` to `Series40Wax.cs`). Tests are in `WaxWizardService.Tests`, mainly `ScorecardVoteTests.cs`, `SnowAmountTests.cs`, `SkyCategoryTests.cs` and `TwoStepsColderTests.cs`.

## Core principles

1. **The colder the snow, the harder the wax.** Each wax covers the number in its name ±10°F, except HS 00, the coldest, which reaches down to −25°F. That is the one range customers see, everywhere:

   | Wax | Range (°F) | Picked at the start temperature (°F) |
   |---|---|---|
   | HS 00 | −25 to 10 | below 5 |
   | HS 10 | 0 to 20 | 5 to 14 |
   | HS 20 | 10 to 30 | 15 to 24 |
   | HS 30 | 20 to 40 | 25 to 34 |
   | HS 40 | 30 to 50 | 35 and up |

   Neighbouring ranges overlap by 10°F. Where they do, the Wizard picks the wax whose name is nearest the temperature, so the recommended wax's range always contains the start temperature. Below −25°F HS 00 is still the coldest wax, and above 50°F HS 40 is still the warmest. Everything else nudges that choice colder or warmer.

2. **New snow needs harder wax, until it transforms.** Fresh crystals are sharp and abrasive. They round off ("transform") through warmth, sun (UV), wind, time and skier traffic. Near freezing that takes hours. Below about 15°F it can take days.

3. **Grooming matters as much as the time the snow fell.**
   - Snow from 8 to 48 hours before the start gets milled and packed into the trail by the groomer, so it loses most of its bite. The actual grooming time isn't known, so 8 hours before the start is used as a typical grooming time.
   - Snow that falls after grooming (the last 8 hours) or during the race sits loose on top of the hard pack, sharp and untouched.

4. **Man-made snow is dense, icy and sharp,** and it stays that way longer than natural snow.

5. **Humidity shifts the snow's behaviour.** Moist air (80% or more) puts a thin film of water on the crystals, so the snow behaves warmer than the thermometer says. Dry air (under 50%) keeps the crystals sharp, so the snow behaves colder.

6. **Sun warms the snow surface above the air temperature.** In the mid-20s °F, strong sun can loosen the snow even below freezing. It only matters if:
   - the sky is clear enough;
   - the course isn't shaded;
   - the race runs while the sun is high;
   - it's late enough in the season for the sun to be strong.

7. **Wind works on the snow mechanically, not by chilling it.** Wind chill only affects things warmer than the air, so wind can't cool snow below the air temperature. What wind does is break loose snow into fine, packed, abrasive particles and drift it across the track. That only matters when there's loose new snow to move. Otherwise wind just blows needles, twigs and dirt onto the track.

8. **Contaminants are a dirt problem, not a hardness problem.** Road crossings, sap, pine needles and pollen are handled with an additive or a dirt-resistant wax, not by changing the series.

9. **The risk is asymmetric, so lean cold.** A cold wax on warm snow is just slower. A warm wax on cold snow is a disaster: soft wax gets abraded and drags. There are also more reasons to go colder than warmer. So the scoring takes less evidence to go colder than to go warmer.

## Why banded scoring instead of fine-grained ratings

The inputs are coarse: forecast snowfall to the nearest eighth of an inch, a three-way temperature trend (falling, steady, rising), sky categories and yes/no flags. Precise per-factor weights or percentages would suggest more accuracy than the data has. Instead, each influence casts a small weighted **vote**, and the total is mapped to a few **bands**. This is simple enough to explain line by line in the Reasons table and honest about the data's resolution.

## The votes

Negative votes mean harder (colder) wax; positive votes mean softer (warmer) wax.

### Has the new snow transformed?

This is checked first, because it decides how much new snow counts. The snow counts as transforming if either of these holds and deep cold doesn't outweigh it:

- the warmest temperature in the last 72 hours reached 34°F or more;
- there is sun on the snow (partly cloudy or clearer, course not shaded) at 20°F or warmer.

A coldest temperature of −10°F or lower in the 8 hours before the start counts against transformation.

### New snow

Only the strongest window counts; the windows don't add up.

- **Trace snow is ignored.** 1/8 inch (0.125") or less in a window doesn't count; it's too little to change the wax.
- **Heavy snow during the race stays at −2.** With 2 inches or more falling during the race, new crystals keep landing on the track faster than sun or warmth can round them off. The skis also have to push and compact the snow as well as glide on it. No wax fixes that extra drag, so expect a slower track whatever you use.

| Window | Where the snow is | Vote | If transforming |
|---|---|---|---|
| During the race, last 4 h, 4–8 h | Loose on top of the groomed track | **−2** | −1 |
| 8–24 h, 24–48 h | Milled in by grooming | **−1** | 0 (noted only) |
| 48–72 h | Old and groomed | −1, only below 15°F | 0 |

### Other reasons to go colder

| Factor | Vote |
|---|---|
| Man-made snow | −2 |
| Icy track (rain or melt, then refreezing) | −2 |
| Temperature falling during the event | −1 |
| Wind (steady or gusts, counted once) moving loose new snow | −1 |
| Clear night before the event (radiational cooling) | −1 |
| Humidity under 50% | −1 |

Wind counts only when there's loose snow to move: fresh snow on top (the last 8 hours or during the race), or snow 8–48 hours old kept loose by temperatures below 15°F. Wind with no loose snow is a note in the Reasons table suggesting an additive for debris, not a vote.

The clear-night vote stands on its own. Calm air makes a clear night colder still at the surface, but the wind data covers the hours before the start, not the night, so the scoring doesn't try to combine them.

### Reasons to go warmer

Each of these is worth at most +1.

| Factor | Vote |
|---|---|
| Temperature rising during the event | +1 |
| Rain during the event | +1 |
| Humidity 80% or more | +1 |
| Full sun (see below) | +1 |
| Heavy skier traffic (500+ skiers) at 25°F or warmer | +1 |

The full-sun vote needs all of these:

- a clear or mostly clear sky (0–2/8 cloud cover);
- a start temperature of 22–31°F;
- a course that isn't shaded;
- at least 2 of the race's 4 hours between 10:00 and 15:00, which in practice means a start from 08:00 to 13:00.

Outside the strong-sun window, the Reasons table notes the sun but it doesn't vote.

### Season

The sun's strength depends on the time of year, so the sun rules change with the season (northern hemisphere):

| Season | Months | Sun rules |
|---|---|---|
| Early season | Nov–Dec | Sun is too low to matter: no warmer vote, and it doesn't count toward transforming new snow |
| Midwinter | Jan–Feb | The rules above |
| Spring | Mar–Apr | Stronger sun: partly sunny counts as full sun, and the warmer vote starts at 18°F instead of 22°F |

- **Live forecast:** the season comes from the event date (today if the event has none).
- **Simulation:** a simulation is a hypothetical race, so there's no date to enter. The race is assumed to be within two weeks of the day the simulation is run, and the season comes from that day. Two weeks barely changes the sun.
- **Off-season (May–Oct):** treated as midwinter, the most neutral setting, and the Reasons table says so.

### Sky cover categories

These are the standard meteorological categories, in eighths of the sky covered by cloud (oktas).

| Option | Cloud cover | Effect |
|---|---|---|
| Sunny / clear | 0/8 | Full sun and helps transform new snow |
| Mostly sunny | 1–2/8 | Full sun and helps transform new snow |
| Partly sunny | 3–4/8 | Helps transform new snow only |
| Mostly cloudy | 5–7/8 | None |
| Overcast | 8/8 | None (default) |

For live forecasts, the average forecast cloud cover over the race is rounded to eighths: 0–6% clear, 7–31% mostly sunny, 32–56% partly sunny, 57–93% mostly cloudy, and 94–100% overcast. If there is no sky data, the sky counts as overcast, so a missing forecast never adds a warmer vote.

## Banding the total

| Vote total | Result |
|---|---|
| −1 or lower | One step colder (−1) |
| 0 to +1 | Stay with the wax for the temperature (0) |
| +2 or higher | One step warmer (+1) |

A lone warmer reason (+1) is not enough to go warmer; it takes two. Any net colder vote goes colder. That is the asymmetric-risk rule in action.

### Two steps colder

Votes alone never go further than one step colder. Two steps colder is deliberately rare and needs all three of these:

1. **The start temperature is on the lower edge of a warmer series:** within 3°F of where the Wizard starts picking HS 20 (15°F), HS 30 (25°F) or HS 40 (35°F). HS 00 and HS 10 have nothing two steps below them.
2. **The temperature crashes by more than 19°F during the event.** In a simulation that's the start temperature minus the temperature 4 hours after the start. For a live forecast it's the start temperature minus the lowest forecast temperature during the race.
3. **At least one reason to go colder has nothing to do with temperature:** new snow, man-made snow, an icy track, wind or gusts, dry air, or environmental friction (dirt, debris). A falling temperature and a clear night don't count here, because they are temperature reasons.

When all three hold, the series two below the temperature's series leads (85), the series one below stays as the fallback (40), and the temperature's own series drops out. HS 00 is the floor.

Every vote appears in the Reasons table with its weight, for example "(−2) Loose, sharp crystals…", followed by a final row with the total and the verdict. Discipline, event type and the requested level (recreational or race) are recorded with the results but are not listed as reasons: none of them changes the pick, so showing them would only confuse the reader.

## Where the inputs come from

The Wax Wizard (live forecast) and the Simulation run the same scoring. Only the source of the inputs differs.

| Input | Simulation | Live forecast |
|---|---|---|
| Start temperature, humidity | Entered | Forecast at the start |
| Temperature trend and crash | Start vs. 4 hours after the start | Forecast trend; crash = start minus the lowest forecast temperature during the race |
| Start time | Entered (default 10:00) | The event's date and time; none means a midday race |
| Season (sun strength) | The day the simulation is run | The event date |
| Sky cover | Entered (five categories) | Average forecast cloud cover over the race, rounded to eighths |
| Shaded course, man-made snow | Entered | Not known; assumed off |
| Snow in the last 8 hours and during the race | Entered, in 1/8-inch steps | Hourly forecast snowfall, summed for each window from the event start (see below) |
| Snow 8–72 hours before | Entered | Daily forecast totals |
| Warmest temperature in the last 72 h | Entered | Highest forecast temperature over the last 72 hours |
| Wind, gusts, clear night, rain, icy track | Checkboxes | Calculated from the forecast |

### Live forecast snow

- **Units:** the weather service reports snowfall in millimetres. It's converted to inches (25.4 mm = 1 inch) before scoring.
- **Snow, not precipitation:** snow during the race comes from forecast snowfall, so rain isn't counted as snow.
- **Hourly windows:** each forecast snowfall amount covers a span of hours. It's spread evenly over those hours, keeping the total, then summed for each window:

  | Window | Hours summed |
  |---|---|
  | During the race | start to start + 4 h |
  | Last 4 h | start − 4 h to start |
  | 4–8 h before | start − 8 h to start − 4 h |

  A span that crosses a window edge is split by hour. That's the finest the forecast allows.
- **No start time or no hourly data:** the period totals are used instead, and the last 8 hours count once, as the 0–4 h window.

## Race-level certainty

The top tier is called **Race level** (it used to be "Professional level").

- The glide waxes share 100% certainty between them. The split uses largest-remainder rounding, so the shares always add to exactly 100.
- Base prep is a separate step and always shows 100%.
- The certainty percentages are a guide, not a guarantee.

## How the results are shown

**Page order:** the event, then the weather (conditions in a simulation), then Our Pick, then the race comments that back it up, then the wax tabs. The reader sees what the day looks like, then what to wax, then why.

The live results and the simulation results share one summary, "Our Pick":

1. **A verdict line.** It says how far the conditions moved the choice and why, for example "One step colder than the temperature alone suggests, mainly because of new snow and dry air." It names up to three reasons from the winning side. When nothing moves the wax, it says so, or that the colder and warmer reasons balance out.
2. **Both picks, each with its range.** The recreational wax (the single wax on the Recreational Level tab, for example HS 20) and the race wax (the glide wax with the highest race-level certainty, for example Thunderbolt Plus 20). Each shows "Best from …" under its name. The simulation fills in race-level waxes only, so it shows just the race pick.
3. **A range bar.** It shows the recommended series' stated range (the number in its name ±10°F; HS 0 reaches down to −25°F), with a black mark for the start temperature and a red mark for the end temperature, 4 hours after the start. Live, the end temperature is the forecast for the end of that window; in a simulation it is the "4 hours later" input. The legend lists both, for example "Start 30°F, End 22°F".

4. **A "Why?" pop-up** beside the race wax. It lists the reasons to go colder and to go warmer, each with its vote (for example −2 for new snow in the last 4 hours), then the total and what it decided. It uses the short plain labels, and opens on a tap so it works on phones. Notes that don't vote are left out: they didn't help the reader.

**Teaching the ranges:** every glide wax name, wherever it appears (Our Pick, both wax tabs, the simulation's wax table), has "Best from …" under it, using one rule: the number in the name ±10°F, except HS 0, the coldest wax, which reaches down to −25°F. Base prep and the additive have no temperature, so they get no range. The Recreational tab adds a tip explaining the rule, so customers can check a wax against their race temperature themselves.

| Wax | Best from |
|---|---|
| HS 0 / Thunderbolt 0 | −25°F to 10°F |
| HS 10 / Thunderbolt Plus 10 | 0°F to 20°F |
| HS 20 / Thunderbolt Plus 20 | 10°F to 30°F |
| HS 30 / Thunderbolt Plus 30 | 20°F to 40°F |
| HS 40 / Thunderbolt Plus 40 | 30°F to 50°F |

**Times:** start times show as hours and minutes. When a time comes from the server's clock (a quick search with no date, and the "Weather Forecast As Of" stamp), the page shows it in the visitor's own time zone. A scheduled event keeps its own start time, which is the time at the venue.

The simulation page also groups the reasons into two columns (go colder, go warmer), each with its weight, followed by the total and any notes.

**Cached results:** a live result is reused for one hour, and the newest saved result wins. Until December 2026 the one-hour limit was switched off, so the first result saved for a race kept being served. That hid newer scoring and page changes.

## Known limits and future work

- **Southern-hemisphere seasons aren't handled.** The months assume a northern-hemisphere ski season.
- **A quick search with no date uses the server's "now".** The forecast runs for the server's current time, which is only off if the server sits in a different time zone from the venue.
- **Live forecasts can't know the course.** Shaded sections and man-made snow are assumed off until there's a way to record them per venue.
- **Factors that aren't scored yet:**
  - event on a lake, which keeps the snow slightly warmer;
  - event competitiveness;
  - per-discipline adjustments.
