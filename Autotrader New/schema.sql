-- =============================================================================
--  schema.sql - the MySQL table the tracker writes to
-- -----------------------------------------------------------------------------
--  Run this once on a fresh MySQL server to create the database and table.
--  Every run of the scraper adds one row per advert it sees, so the same car
--  appears many times with different timestamps - that's what gives the price
--  history.
--
--  Column names are kept exactly as the app uses them (including the
--  "Milage" and "Tranmission" spellings), so the code and existing data still
--  match. Price, mileage etc. are stored as the text shown on Autotrader;
--  price_history.py turns the price text into a number when plotting.
-- =============================================================================

CREATE DATABASE IF NOT EXISTS `autotrader`;

CREATE TABLE IF NOT EXISTS `autotrader`.`autotrader` (
    `id`          INT UNSIGNED NOT NULL AUTO_INCREMENT,
    `Time`        DATETIME(3)  NOT NULL,   -- when the scraper saw the advert
    `Car model`   VARCHAR(255),            -- e.g. "KIA RIO"
    `Car engine`  VARCHAR(255),            -- e.g. "1.25 2 5dr"
    `Car Details` TEXT,                    -- the extra line under the title
    `Car Spec`    TEXT,                    -- the full spec list, one item per line
    `Distance`    VARCHAR(64),             -- distance from my postcode
    `Seller`      VARCHAR(255),
    `Price`       VARCHAR(64),             -- e.g. "£8,995"
    `Milage`      VARCHAR(64),             -- e.g. "45,210 miles"
    `Reg`         VARCHAR(64),             -- e.g. "2019 (19 reg)"
    `Fuel type`   VARCHAR(64),
    `Tranmission` VARCHAR(64),
    PRIMARY KEY (`id`),
    -- Speeds up the "same car" lookups used by ReadDB and the price history.
    INDEX `same_car` (`Car model`, `Seller`, `Reg`, `Milage`)
);

-- -----------------------------------------------------------------------------
--  Useful queries
-- -----------------------------------------------------------------------------

-- Cars seen in more than one run (what the ReadDB button shows):
--   SELECT `Car model`, `Seller`, `Reg`, `Milage`, COUNT(*) AS `Times seen`
--   FROM `autotrader`.`autotrader`
--   GROUP BY `Car model`, `Seller`, `Reg`, `Milage`
--   HAVING COUNT(*) > 1;

-- Price history for one car (what price_history.py runs):
--   SELECT `Time`, `Price` FROM `autotrader`.`autotrader`
--   WHERE `Car model` = 'KIA RIO' AND `Seller` = '...' AND `Reg` = '...' AND `Milage` = '...'
--   ORDER BY `Time`;
