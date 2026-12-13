# Autotrader price tracker

When I was looking for a car, I couldn't tell whether the prices on Autotrader were fair, or whether sellers dropped them the longer a car sat unsold. So I built a tool that collects the search results automatically, stores every sighting in a database, and plots the price history of any car that has been listed for a while.

I also used it to show that I can pick up several languages and make them work together in one app.

<!-- Add a screenshot of the app and a real price-history graph here, e.g.
![Price history](docs/price-history.png) -->

## How it works

```
 ┌──────────────────────────┐     ┌──────────────┐     ┌──────────────────────┐
 │ C# desktop app (WinForms)│     │    MySQL     │     │  Python (pythonnet)  │
 │                          │     │              │     │                      │
 │ Selenium drives Firefox ─┼────▶│ one row per  │────▶│ price_history.py     │
 │ through the search pages │ SQL │ advert, per  │ SQL │ plots one car's      │
 │ (+ JavaScript in the     │     │ run          │     │ price over time      │
 │  page to scroll/click)   │     │              │     │ (matplotlib)         │
 └──────────────────────────┘     └──────────────┘     └──────────────────────┘
```

1. **AutoRun** opens Firefox in the background, loads my saved Autotrader search, accepts the cookie banner and reads up to 14 adverts per page across 11 pages. For each car it records the model, engine, spec, mileage, year, fuel, gearbox, seller, distance and price.
2. Each run is saved to MySQL with a timestamp, so the same car builds up a history.
3. **ReadDB** lists every car that has been seen in more than one run.
4. **Price history (Python)** takes the selected car, reads its history from MySQL and plots the price over time.

## Which language does what

| Language | Where | Why this language |
|---|---|---|
| **C#** | `Form1.cs` | The desktop app and the browser automation. Selenium's .NET library and WinForms made both quick to build. |
| **JavaScript** | Inside `GoToNextPage()` in `Form1.cs` | Run inside the Autotrader page by Selenium to scroll the "next page" link into view, because Selenium can only click what is on screen. |
| **SQL** | `schema.sql`, plus the queries in `Form1.cs` and `price_history.py` | Stores every advert, and finds the same car across runs (`GROUP BY … HAVING COUNT(*) > 1`). All queries are parameterised. |
| **Python** | `price_history.py` | Analysis and graphs. matplotlib is the standard tool for this. C# starts Python inside the same process with pythonnet and calls the function directly. The script also runs on its own from the command line for testing. |

## Setting it up

Requirements: Windows, Visual Studio (for .NET Framework 4.8), Firefox, MySQL, and Python 3.8 or later with `pip install mysqlclient matplotlib`.

1. Create the database by running `Autotrader New/schema.sql` on your MySQL server.
2. Copy `Autotrader New/local.example.config` to `local.config` in the same folder. Fill in your MySQL connection details and the path to your `python3x.dll`. `local.config` is in `.gitignore`, so your password never reaches GitHub.
3. Open `Autotrader New.sln` in Visual Studio. NuGet packages restore automatically when you build.
4. Optionally, change the search (make, postcode, year) through `SearchUrl` in `App.config`.

## What I learnt

- **Autotrader's CSS class names are generated** (for example `bhYWPt`) and change every time the site is redeployed. My first version relied on them and kept breaking. I moved to XPaths, which last longer but are still absolute paths, so the scraper needs updating when the page layout changes. The commit history shows several of those fixes.
- **The cookie banner is in an iframe** whose id changes, so the code matches on the start of the id (`contains(@id, 'sp_message_iframe')`) and then switches back to the main page.
- **Getting two runtimes to share data:** my first attempt built the Python code as one long string inside C#. Moving it into its own `.py` file and calling a function with proper arguments was much cleaner and easier to test.
- **Build SQL with parameters, not by joining strings.** A string-built query breaks on an apostrophe in a seller's name. My first fix was to escape quotes by hand. Parameters handle it properly and protect against SQL injection too.

## What I'd do differently now

- Autotrader's search page loads its listings from a background request that returns structured JSON. Reading that directly would be faster and much more robust than reading the page with XPaths.
- Use each advert's own ID to match the same car across runs, instead of model, seller, year and mileage.
- Run it on a schedule and send an alert when a car I'm watching drops in price.

> This was a personal, small-scale project for my own car search. Automated scraping is against Autotrader's terms of use, so don't run it at scale.
