# Autotrader price tracker

When I was looking for a car, I couldn't tell whether the prices on Autotrader were fair, or whether sellers dropped them the longer a car sat unsold. So I built a tool that collects my saved search automatically, stores every car it sees in a database, and graphs the price history of any car that has been listed for a while.

I also built it to show I can take a real problem of my own and solve it using several languages working together.

<!-- Add a screenshot of the app and a real price-history graph here -->

## How it works

```
 C# app (Windows Forms)              MySQL                    Python (inside the C# app)
 ─────────────────────               ─────                    ──────────────────────────
 Selenium drives Firefox    ──SQL──▶ one row per car,  ──SQL──▶ reads one car's prices
 through the search pages            per run, with a           and plots them over time
 (+ JavaScript in the page)          timestamp                 with matplotlib
```

| Button | What it does |
|---|---|
| **AutoRun** | Opens Firefox in the background, loads my saved search, accepts the cookie banner and reads 14 cars per page across the following 10 pages. It saves each car's model, engine, spec, reg, mileage, fuel, gearbox, seller, distance and price to MySQL with the time. |
| **ReadDB** | Lists every car that has been seen in more than one run, matched on model, seller, reg and mileage. |
| **Pthyon** | Plots the price history of the car selected in the list. |
| **Mainpage** | Opens Autotrader in a normal Firefox window and searches my postcode. |

## Which language does what

| Language | Where | Job |
|---|---|---|
| **C#** | `Form1.cs` | The desktop app, plus Selenium automating Firefox to read the search results |
| **JavaScript** | `movepagedown()` | Runs inside the Autotrader page to scroll the "next page" link into view, because Selenium can only click what's on screen |
| **SQL** | `SQLupdate()`, `button1_Click_1()`, and the Python script | Stores every car seen, and finds the same car across runs (`GROUP BY … HAVING COUNT(*) > 1`) |
| **Python** | `Python_view()` | Started inside the C# app with pythonnet. It reads the selected car's prices from MySQL and graphs them with matplotlib |

## Running it

You need Windows, Visual Studio, Firefox, a MySQL server with an `autotrader` table, and Python 3.8 with `mysqlclient` and `matplotlib` installed.

Before running, set:
- **The MySQL connection details** in `Form1.cs` and in the Python script. I removed my password before publishing.
- **The path to your `python38.dll`** in `Python_view()`.

## What I learnt

- **Autotrader's CSS class names are auto-generated** (like `bhYWPt`) and change whenever the site is updated. My first version used them and kept breaking, so I moved to XPaths. They last longer but still need updating when the page layout changes, and the commit history shows several of those fixes.
- **The cookie banner is inside an iframe** whose id keeps changing, so the code matches on the start of the id.
- **Getting C# and Python to share data** with pythonnet took several attempts: passing the selected car from C# into the Python script, then splitting it back into fields.

## What I'd do differently now

- Use parameterised SQL queries instead of building the SQL from strings.
- Move the Python into its own `.py` file instead of a string inside the C#.
- Read Autotrader's underlying JSON data instead of the page layout, which would be much more robust than XPaths.
- Run it on a schedule and send an alert when a car I'm watching drops in price.

> This was a small personal project for my own car search. Automated scraping is against Autotrader's terms of use.
