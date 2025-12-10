using System.Collections.Generic;
using System.Windows;

namespace ACCfuelcalc
{
    public partial class App : Application
    {
private readonly List<Car> _cars = new()
        {
            // GT3 Base Game & Model Years
            new Car { Name = "Aston Martin V8 Vantage GT3 (2019)" },
            new Car { Name = "Aston Martin V12 Vantage GT3 (2013)" },
            new Car { Name = "Audi R8 LMS GT3 (2015)" },
            new Car { Name = "Audi R8 LMS Evo GT3 (2019)" },
            new Car { Name = "Bentley Continental GT3 (2015)" },
            new Car { Name = "Bentley Continental GT3 (2018)" },
            new Car { Name = "BMW M6 GT3 (2017)" },
            new Car { Name = "BMW M4 GT3 (2021)" }, // 2023 GTWC Pack/V1.9
            new Car { Name = "Emil Frey Jaguar G3 (2012)" },
            new Car { Name = "Ferrari 488 GT3 (2018)" },
            new Car { Name = "Honda NSX GT3 (2017)" },
            new Car { Name = "Honda NSX GT3 Evo (2019)" },
            new Car { Name = "Lamborghini Huracan GT3 (2015)" },
            new Car { Name = "Lexus RC F GT3 (2016)" },
            new Car { Name = "McLaren 650S GT3 (2015)" },
            new Car { Name = "McLaren 720S GT3 (2019)" },
            new Car { Name = "Mercedes-AMG GT3 (2015)" },
            new Car { Name = "Nissan GT-R Nismo GT3 (2015)" },
            new Car { Name = "Nissan GT-R Nismo GT3 (2018)" },
            new Car { Name = "Porsche 911 GT3 R (991.2) (2018)" }, // Porsche 911 II GT3 R
            new Car { Name = "Reiter Engineering R-EX GT3 (2017)" },

            // GT3 DLC Cars
            new Car { Name = "Ferrari 488 GT3 Evo (2020)" }, // 2020 GTWC Pack
            new Car { Name = "Mercedes-AMG GT3 Evo (2020)" }, // 2020 GTWC Pack
            new Car { Name = "Audi R8 LMS GT3 Evo II (2022)" }, // Challengers Pack
            new Car { Name = "Ferrari 296 GT3 (2023)" }, // 2023 GTWC Pack
            new Car { Name = "Lamborghini Huracan GT3 Evo2 (2023)" }, // 2023 GTWC Pack
            new Car { Name = "McLaren 720S GT3 Evo (2023)" }, // 2023 GTWC Pack
            new Car { Name = "Porsche 911 GT3 R (992) (2023)" }, // 2023 GTWC Pack
            new Car { Name = "Ford Mustang GT3 (2024)" }, // Všechny aktuální GT3 vozy

            // Další třídy (GTE, GT4, Cup, ST - přidal jsem je pro úplnost, pokud je hra obsahuje)
            // new Car { Name = "BMW M8 GTE" }, // Již není v ACC, pouze v AC1
            // new Car { Name = "Porsche 911 RSR" }, // Již není v ACC, pouze v AC1
            // ... GT4 a CUP vozy jsou v samostatných třídách, ale lze je zde přidat, pokud je potřeba.
        };

                private readonly List<Track> _tracks = new()
        {
            // Base Game Tracks
            new Track { Name = "SPA Francorchamps", LapLength = 7.004, LapTimeSeconds = 136.0 }, // cca 2:16
            new Track { Name = "Silverstone", LapLength = 5.891, LapTimeSeconds = 118.0 },       // cca 1:58
            new Track { Name = "Monza", LapLength = 5.793, LapTimeSeconds = 107.0 },            // cca 1:47
            new Track { Name = "Nürburgring GP", LapLength = 5.148, LapTimeSeconds = 112.0 },   // cca 1:52
            new Track { Name = "Brands Hatch", LapLength = 3.916, LapTimeSeconds = 92.0 }, // cca 1:32
            new Track { Name = "Zandvoort", LapLength = 4.259, LapTimeSeconds = 95.0 }, // cca 1:35
            new Track { Name = "Circuit de Barcelona-Catalunya", LapLength = 4.655, LapTimeSeconds = 102.0 }, // cca 1:42
            new Track { Name = "Hungaroring", LapLength = 4.381, LapTimeSeconds = 102.0 }, // cca 1:42 (Doplněno)
            new Track { Name = "Misano World Circuit Marco Simoncelli", LapLength = 4.200, LapTimeSeconds = 95.0 }, // cca 1:35 (Doplněno)
            new Track { Name = "Circuit Paul Ricard", LapLength = 5.822, LapTimeSeconds = 120.0 }, // cca 2:00 (Doplněno)
            new Track { Name = "Circuit Zolder", LapLength = 4.011, LapTimeSeconds = 90.0 }, // cca 1:30 (Doplněno)

            // Intercontinental GT Pack DLC
            new Track { Name = "Kyalami Grand Prix Circuit", LapLength = 4.522, LapTimeSeconds = 100.0 }, // cca 1:40 (Opraveno z 80s)
            new Track { Name = "Suzuka Circuit", LapLength = 5.807, LapTimeSeconds = 120.0 }, // cca 2:00 (Doplněno)
            new Track { Name = "Laguna Seca", LapLength = 3.602, LapTimeSeconds = 85.0 }, // cca 1:25
            new Track { Name = "Bathurst (Mount Panorama)", LapLength = 6.213, LapTimeSeconds = 124.0 }, // cca 2:04

            // 2020 GT World Challenge Pack DLC
            new Track { Name = "Autodromo Internazionale Enzo e Dino Ferrari (Imola)", LapLength = 4.909, LapTimeSeconds = 108.0 }, // cca 1:48

            // British GT Pack DLC
            new Track { Name = "Donington Park Circuit", LapLength = 3.958, LapTimeSeconds = 88.0 }, // cca 1:28 (Doplněno)
            new Track { Name = "Oulton Park Circuit", LapLength = 4.316, LapTimeSeconds = 94.0 }, // cca 1:34 (Doplněno)
            new Track { Name = "Snetterton Circuit", LapLength = 4.779, LapTimeSeconds = 104.0 }, // cca 1:44 (Doplněno)

            // American Track Pack DLC
            new Track { Name = "Circuit of the Americas (COTA)", LapLength = 5.513, LapTimeSeconds = 125.0 }, // cca 2:05 (Doplněno)
            new Track { Name = "Indianapolis Motor Speedway GP", LapLength = 3.925, LapTimeSeconds = 85.0 }, // cca 1:25 (Doplněno)
            new Track { Name = "Watkins Glen International", LapLength = 5.541, LapTimeSeconds = 103.0 }, // cca 1:43 (Doplněno)

            // 2023 GT World Challenge Pack DLC
            new Track { Name = "Circuit Ricardo Tormo (Valencia)", LapLength = 4.005, LapTimeSeconds = 91.0 }, // cca 1:31 (Doplněno)

            // 24h Nürburgring Pack DLC
             new Track { Name = "Nürburgring Nordschleife + GP", LapLength = 25.378, LapTimeSeconds = 510.0 }, // cca 8:30 (závodní kolo)

            // Red Bull Ring (přes GT2 Pack DLC)
            new Track { Name = "Red Bull Ring", LapLength = 4.318, LapTimeSeconds = 88.0 }, // cca 1:28
        };

        public List<Car> GetCars() => _cars;
        public List<Track> GetTracks() => _tracks;
    }
}
