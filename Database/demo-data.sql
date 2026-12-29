USE CarRentalDb;

DECLARE @today date = CAST(GETDATE() AS date);

-- every car visible in the catalog
UPDATE Cars SET IsActive = 1;

-- two more cars (Transmission: 0 Manual, 1 Automatic. Fuel: 0 Petrol, 1 Diesel, 2 Hybrid, 3 Electric)
INSERT INTO Cars (Brand, Model, Year, PricePerDay, Transmission, Fuel, Seats, IsActive, CategoryId)
SELECT v.Brand, v.Model, v.Year, v.Price, v.Trans, v.Fuel, v.Seats, 1, c.Id
FROM (VALUES
    (N'Citroën',       N'C3',       2024,  240, 0, 0, 5, N'Citadine'),
    (N'Mercedes-Benz', N'Classe C', 2024, 1100, 1, 2, 5, N'Berline')
) AS v(Brand, Model, Year, Price, Trans, Fuel, Seats, Category)
JOIN Categories c ON c.Name = v.Category
WHERE NOT EXISTS (SELECT 1 FROM Cars x WHERE x.Brand = v.Brand AND x.Model = v.Model);

-- photos stored in wwwroot/images/cars/ (1200x750, 16:10)
UPDATE c
SET c.ImagePath = v.ImagePath
FROM Cars c
JOIN (VALUES
    (N'Dacia',         N'Sandero',  N'/images/cars/dacia-sandero.jpg'),
    (N'Peugeot',       N'301',      N'/images/cars/peugeot-301.jpg'),
    (N'Hyundai',       N'Tucson',   N'/images/cars/hyundai-tucson.jpg'),
    (N'Renault',       N'Clio',     N'/images/cars/renault-clio.jpg'),
    (N'Toyota',        N'Yaris',    N'/images/cars/toyota-yaris.jpg'),
    (N'Volkswagen',    N'Golf',     N'/images/cars/volkswagen-golf.jpg'),
    (N'Kia',           N'Sportage', N'/images/cars/kia-sportage.jpg'),
    (N'Tesla',         N'Model 3',  N'/images/cars/tesla-model-3.jpg'),
    (N'Citroën',       N'C3',       N'/images/cars/citroen-c3.jpg'),
    (N'Mercedes-Benz', N'Classe C', N'/images/cars/mercedes-classe-c.jpg')
) AS v(Brand, Model, ImagePath) ON c.Brand = v.Brand AND c.Model = v.Model;

-- replaces all test reservations with a realistic set
-- dates are relative to today, so the demo always looks current
-- Status: 0 Pending, 1 Confirmed, 2 Cancelled, 3 Completed
DELETE FROM Reservations;

INSERT INTO Reservations (CarId, UserId, StartDate, EndDate, TotalPrice, Status, CreatedAt)
SELECT car.Id, u.Id,
       DATEADD(day, v.S, @today),
       DATEADD(day, v.E, @today),
       (v.E - v.S) * car.PricePerDay,
       v.Status,
       DATEADD(day, v.S - 7, GETDATE())
FROM (VALUES
    (N'client@test.ma',  N'Dacia',         N'Sandero',  -45, -41, 3),
    (N'client@test.ma',  N'Renault',       N'Clio',     -30, -25, 3),
    (N'client@test.ma',  N'Peugeot',       N'301',      -12,  -9, 3),
    (N'client@test.ma',  N'Hyundai',       N'Tucson',    -2,   3, 1),
    (N'client@test.ma',  N'Toyota',        N'Yaris',      5,   9, 1),
    (N'client@test.ma',  N'Kia',           N'Sportage',  14,  18, 0),
    (N'client@test.ma',  N'Dacia',         N'Sandero',   20,  23, 0),
    (N'client@test.ma',  N'Tesla',         N'Model 3',   25,  27, 2),
    (N'client2@test.ma', N'Volkswagen',    N'Golf',     -60, -55, 3),
    (N'client2@test.ma', N'Dacia',         N'Sandero',  -20, -17, 3),
    (N'client2@test.ma', N'Volkswagen',    N'Golf',       1,   6, 1),
    (N'client2@test.ma', N'Renault',       N'Clio',      10,  12, 1),
    (N'client2@test.ma', N'Peugeot',       N'301',       15,  20, 0),
    (N'client2@test.ma', N'Mercedes-Benz', N'Classe C',  30,  33, 1),
    (N'client2@test.ma', N'Hyundai',       N'Tucson',    40,  44, 0)
) AS v(Email, Brand, Model, S, E, Status)
JOIN AspNetUsers u ON u.Email = v.Email
JOIN Cars car ON car.Brand = v.Brand AND car.Model = v.Model;

SELECT Status, COUNT(*) AS Total FROM Reservations GROUP BY Status;

-- sample reviews for completed reservations (requires CarReviews table)
IF OBJECT_ID(N'dbo.CarReviews', N'U') IS NOT NULL
BEGIN
    DELETE FROM CarReviews;
    INSERT INTO CarReviews (CarId, UserId, Rating, Comment, CreatedAt)
    SELECT car.Id, u.Id, v.Rating, v.Comment, DATEADD(day, v.DaysAgo, GETDATE())
    FROM (VALUES
        (N'client@test.ma',  N'Dacia',      N'Sandero', 5, N'Très économique et confortable pour la ville. Service rapide et voiture impeccable.', -38),
        (N'client@test.ma',  N'Renault',    N'Clio',    4, N'Agréable à conduire et très propre. Petit délai lors de la remise des clés.', -22),
        (N'client@test.ma',  N'Peugeot',    N'301',     5, N'Grand coffre et faible consommation, parfaite pour un déplacement familial.', -7),
        (N'client2@test.ma', N'Volkswagen', N'Golf',    5, N'Excellente tenue de route et intérieur très soigné. Je recommande !', -52),
        (N'client2@test.ma', N'Dacia',      N'Sandero', 4, N'Bon rapport qualité/prix, idéale pour les trajets quotidiens.', -14)
    ) AS v(Email, Brand, Model, Rating, Comment, DaysAgo)
    JOIN AspNetUsers u ON u.Email = v.Email
    JOIN Cars car ON car.Brand = v.Brand AND car.Model = v.Model;
END