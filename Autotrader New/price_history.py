"""
price_history.py - the Python part of the Autotrader price tracker.

Given one car (model, seller, registration year and mileage), this reads every
time the scraper saw it from MySQL and plots its advertised price over time.

How it's called:
  * From the C# app: the "Price history (Python)" button starts Python inside
    the app with pythonnet and calls plot_price_history() directly.
  * On its own, for testing:
        python price_history.py HOST PORT USER PASSWORD DATABASE "MODEL" "SELLER" "REG" "MILEAGE"

Needs: mysqlclient (MySQLdb) and matplotlib  ->  pip install mysqlclient matplotlib
"""

import re
import sys
from datetime import datetime

import MySQLdb
from matplotlib import pyplot as plt


def fetch_price_history(conn, car_model, seller, reg, mileage):
    """Return [(time, price_text), ...] for one car, oldest first."""
    cur = conn.cursor()
    # %s placeholders: MySQLdb sends the values separately from the SQL,
    # so this is safe against SQL injection.
    cur.execute(
        """
        SELECT `Time`, `Price`
        FROM `autotrader`.`autotrader`
        WHERE `Car model` = %s AND `Seller` = %s AND `Reg` = %s AND `Milage` = %s
        ORDER BY `Time`
        """,
        (car_model, seller, reg, mileage),
    )
    return cur.fetchall()


def parse_price(price_text):
    """Turn the scraped price text (e.g. '£8,995' or '£8,995\\r\\n£500') into 8995.

    The price block can also contain a 'Save £500' badge, so take the first
    £ amount only. Returns None if there's no price in the text.
    """
    match = re.search(r"£\s*([\d,]+)", str(price_text))
    return int(match.group(1).replace(",", "")) if match else None


def parse_time(value):
    """The Time column may come back as a datetime or as text - handle both."""
    if isinstance(value, datetime):
        return value
    return datetime.fromisoformat(str(value).strip())


def plot_price_history(host, port, user, password, database,
                       car_model, seller, reg, mileage):
    """Read the price history for one car and show it on a graph."""
    conn = MySQLdb.connect(host=host, port=int(port), user=user,
                           password=password, db=database)
    try:
        rows = fetch_price_history(conn, car_model, seller, reg, mileage)
    finally:
        conn.close()

    points = [(parse_time(t), parse_price(p)) for t, p in rows]
    points = [(t, p) for t, p in points if p is not None]
    if not points:
        print("No prices found for", car_model, seller, reg, mileage)
        return

    times, prices = zip(*points)

    plt.figure(figsize=(9, 5))
    # Step line: the price stays the same until the next time it was seen.
    plt.plot(times, prices, marker="o", drawstyle="steps-post")
    plt.title(f"{car_model} - {seller}\n{reg}, {mileage}")
    plt.xlabel("Date seen")
    plt.ylabel("Advertised price (£)")
    plt.grid(True, alpha=0.3)
    plt.gcf().autofmt_xdate()   # tilt the dates so they don't overlap
    plt.tight_layout()
    plt.show()                  # blocks until the graph window is closed


if __name__ == "__main__":
    if len(sys.argv) != 10:
        print(__doc__)
        sys.exit(1)
    plot_price_history(*sys.argv[1:])
