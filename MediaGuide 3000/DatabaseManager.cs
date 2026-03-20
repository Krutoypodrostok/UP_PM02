using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using MediaGuide_3000.Models;

namespace MediaGuide_3000
{
    public class DatabaseManager
    {
        private string connectionString;

        public DatabaseManager()
        {
            SQLiteConnectionStringBuilder builder = new SQLiteConnectionStringBuilder
            {
                DataSource = "mediaguide.db",
                Version = 3,
                DefaultTimeout = 30,
                JournalMode = SQLiteJournalModeEnum.Wal,
                Pooling = true
            };
            connectionString = builder.ToString();

            CreateDatabase();
        }

        private void CreateDatabase()
        {
            if (!File.Exists("mediaguide.db"))
            {
                SQLiteConnection.CreateFile("mediaguide.db");
                CreateTables();
                InsertTestData();
            }
        }

        private void CreateTables()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS Channels (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Logo TEXT,
                        Description TEXT,
                        Country TEXT,
                        Language TEXT,
                        IsActive BOOLEAN DEFAULT 1
                    );";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();

                sql = @"
                    CREATE TABLE IF NOT EXISTS Genres (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Description TEXT
                    );";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();

                sql = @"
                    CREATE TABLE IF NOT EXISTS Programs (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT NOT NULL,
                        OriginalTitle TEXT,
                        Description TEXT,
                        Year INTEGER,
                        Duration INTEGER,
                        Rating REAL,
                        PosterUrl TEXT,
                        TrailerUrl TEXT,
                        AgeRating TEXT,
                        IsMovie BOOLEAN,
                        ChannelId INTEGER,
                        FOREIGN KEY (ChannelId) REFERENCES Channels(Id)
                    );";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();

                sql = @"
                    CREATE TABLE IF NOT EXISTS ProgramGenres (
                        ProgramId INTEGER,
                        GenreId INTEGER,
                        FOREIGN KEY (ProgramId) REFERENCES Programs(Id) ON DELETE CASCADE,
                        FOREIGN KEY (GenreId) REFERENCES Genres(Id) ON DELETE CASCADE,
                        PRIMARY KEY (ProgramId, GenreId)
                    );";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();

                sql = @"
                    CREATE TABLE IF NOT EXISTS Schedule (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ProgramId INTEGER NOT NULL,
                        ChannelId INTEGER NOT NULL,
                        StartTime DATETIME NOT NULL,
                        EndTime DATETIME NOT NULL,
                        EpisodeNumber INTEGER,
                        SeasonNumber INTEGER,
                        IsLive BOOLEAN DEFAULT 0,
                        FOREIGN KEY (ProgramId) REFERENCES Programs(Id) ON DELETE CASCADE,
                        FOREIGN KEY (ChannelId) REFERENCES Channels(Id) ON DELETE CASCADE
                    );";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();

                sql = @"
                    CREATE TABLE IF NOT EXISTS Favorites (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ProgramId INTEGER NOT NULL,
                        AddedDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                        Notes TEXT,
                        Category TEXT,
                        FOREIGN KEY (ProgramId) REFERENCES Programs(Id) ON DELETE CASCADE
                    );";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();

                sql = @"
                    CREATE TABLE IF NOT EXISTS ViewHistory (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ProgramId INTEGER NOT NULL,
                        ViewDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                        WatchDuration INTEGER,
                        IsCompleted BOOLEAN DEFAULT 0,
                        FOREIGN KEY (ProgramId) REFERENCES Programs(Id) ON DELETE CASCADE
                    );";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();
            }
        }

        private void InsertTestData()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                // Добавляем каналы
                string sql = @"
                    INSERT INTO Channels (Name, Country, Language, IsActive) VALUES
                    ('Первый канал', 'Россия', 'Русский', 1),
                    ('Россия 1', 'Россия', 'Русский', 1),
                    ('НТВ', 'Россия', 'Русский', 1),
                    ('ТНТ', 'Россия', 'Русский', 1),
                    ('СТС', 'Россия', 'Русский', 1),
                    ('Культура', 'Россия', 'Русский', 1);";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();

                // Добавляем жанры
                sql = @"
                    INSERT INTO Genres (Name) VALUES
                    ('Драма'), ('Комедия'), ('Триллер'), ('Ужасы'),
                    ('Фантастика'), ('Детектив'), ('Мелодрама'),
                    ('Приключения'), ('Документальный'), ('Новости'),
                    ('Развлекательное'), ('Познавательное'), ('Криминал'),
                    ('Боевик'), ('Вестерн'), ('Мюзикл'), ('Спорт');";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();

                // Добавляем программы с привязкой к каналам
                sql = @"
                    INSERT INTO Programs (Title, Year, Duration, Rating, IsMovie, ChannelId, Description, AgeRating) VALUES
                    ('Титаник', 1997, 194, 8.5, 1, 1, 'Молодые влюбленные Джек и Роза находят друг друга в первом и последнем плавании «непотопляемого» Титаника.', '16+'),
                    ('Аватар', 2009, 162, 8.9, 1, 2, 'Бывший морпех Джейк Салли прикован к инвалидному креслу. Неожиданно он соглашается участвовать в программе «Аватар».', '12+'),
                    ('Время', 2024, 30, 7.2, 0, 1, 'Информационная программа о событиях в стране и мире.', '0+'),
                    ('Игра престолов', 2011, 60, 9.4, 0, 2, 'Короли и королевы, рыцари и изгои — никто не избежит своей участи.', '18+'),
                    ('Comedy Club', 2024, 45, 8.5, 0, 4, 'Юмористическое шоу с участием популярных комиков.', '16+'),
                    ('Сериал Мент', 2023, 50, 8.2, 0, 3, 'Сериал о работе оперативников уголовного розыска.', '16+'),
                    ('Уральские пельмени', 2024, 45, 8.5, 0, 5, 'Юмористическое шоу от команды «Уральские пельмени».', '12+'),
                    ('Друзья', 2000, 25, 9.0, 0, 4, 'История о шестерых друзьях, живущих в Нью-Йорке.', '16+'),
                    ('Холоп', 2020, 110, 8.7, 1, 2, 'Богатый мажор Гриша попадает в прошлое и становится холопом.', '12+'),
                    ('Бригада', 2002, 50, 8.8, 0, 3, 'Сериал о четырех друзьях, создавших преступную группировку.', '18+');";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();

                // Добавляем связи программ с жанрами
                AddProgramGenre(conn, 1, 1); // Титаник - Драма
                AddProgramGenre(conn, 1, 7); // Титаник - Мелодрама
                AddProgramGenre(conn, 2, 5); // Аватар - Фантастика
                AddProgramGenre(conn, 2, 14); // Аватар - Боевик
                AddProgramGenre(conn, 3, 10); // Время - Новости
                AddProgramGenre(conn, 4, 1); // Игра престолов - Драма
                AddProgramGenre(conn, 4, 5); // Игра престолов - Фантастика
                AddProgramGenre(conn, 5, 11); // Comedy Club - Развлекательное
                AddProgramGenre(conn, 5, 2); // Comedy Club - Комедия
                AddProgramGenre(conn, 6, 6); // Мент - Детектив
                AddProgramGenre(conn, 6, 13); // Мент - Криминал
                AddProgramGenre(conn, 7, 11); // Уральские пельмени - Развлекательное
                AddProgramGenre(conn, 7, 2); // Уральские пельмени - Комедия
                AddProgramGenre(conn, 8, 2); // Друзья - Комедия
                AddProgramGenre(conn, 8, 7); // Друзья - Мелодрама
                AddProgramGenre(conn, 9, 2); // Холоп - Комедия
                AddProgramGenre(conn, 9, 8); // Холоп - Приключения
                AddProgramGenre(conn, 10, 1); // Бригада - Драма
                AddProgramGenre(conn, 10, 13); // Бригада - Криминал
            }
        }

        private void AddProgramGenre(SQLiteConnection conn, int programId, int genreId)
        {
            string sql = "INSERT INTO ProgramGenres (ProgramId, GenreId) VALUES (@programId, @genreId)";
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@programId", programId);
                cmd.Parameters.AddWithValue("@genreId", genreId);
                cmd.ExecuteNonQuery();
            }
        }

        // ========== МЕТОДЫ ДЛЯ РАБОТЫ С КАНАЛАМИ ==========

        public List<Channel> GetAllChannels()
        {
            var channels = new List<Channel>();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Channels WHERE IsActive = 1 ORDER BY Name";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        channels.Add(new Channel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Logo = reader["Logo"]?.ToString(),
                            Description = reader["Description"]?.ToString(),
                            Country = reader["Country"]?.ToString(),
                            Language = reader["Language"]?.ToString(),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        });
                    }
                }
            }
            return channels;
        }

        public Channel GetChannelById(int id)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Channels WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Channel
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString(),
                                Logo = reader["Logo"]?.ToString(),
                                Description = reader["Description"]?.ToString(),
                                Country = reader["Country"]?.ToString(),
                                Language = reader["Language"]?.ToString(),
                                IsActive = Convert.ToBoolean(reader["IsActive"])
                            };
                        }
                    }
                }
            }
            return null;
        }

        public int AddChannel(Channel channel)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    INSERT INTO Channels (Name, Logo, Description, Country, Language, IsActive)
                    VALUES (@Name, @Logo, @Description, @Country, @Language, @IsActive);
                    SELECT last_insert_rowid();";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", channel.Name);
                    cmd.Parameters.AddWithValue("@Logo", (object)channel.Logo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Description", (object)channel.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Country", (object)channel.Country ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Language", (object)channel.Language ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsActive", channel.IsActive);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void UpdateChannel(Channel channel)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    UPDATE Channels SET 
                        Name = @Name,
                        Logo = @Logo,
                        Description = @Description,
                        Country = @Country,
                        Language = @Language,
                        IsActive = @IsActive
                    WHERE Id = @Id";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", channel.Id);
                    cmd.Parameters.AddWithValue("@Name", channel.Name);
                    cmd.Parameters.AddWithValue("@Logo", (object)channel.Logo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Description", (object)channel.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Country", (object)channel.Country ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Language", (object)channel.Language ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsActive", channel.IsActive);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteChannel(int id)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Channels WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ========== МЕТОДЫ ДЛЯ РАБОТЫ С ЖАНРАМИ ==========

        public List<Genre> GetAllGenres()
        {
            var genres = new List<Genre>();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Genres ORDER BY Name";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        genres.Add(new Genre
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Description = reader["Description"]?.ToString()
                        });
                    }
                }
            }
            return genres;
        }

        // ========== МЕТОДЫ ДЛЯ РАБОТЫ С ПРОГРАММАМИ ==========

        public List<Models.Program> GetAllPrograms()
        {
            var programs = new List<Models.Program>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Programs ORDER BY Title";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        programs.Add(new Models.Program
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Title = reader["Title"].ToString(),
                            OriginalTitle = reader["OriginalTitle"]?.ToString(),
                            Description = reader["Description"]?.ToString(),
                            Year = Convert.ToInt32(reader["Year"]),
                            Duration = Convert.ToInt32(reader["Duration"]),
                            Rating = Convert.ToDouble(reader["Rating"]),
                            PosterUrl = reader["PosterUrl"]?.ToString(),
                            TrailerUrl = reader["TrailerUrl"]?.ToString(),
                            AgeRating = reader["AgeRating"]?.ToString(),
                            IsMovie = Convert.ToBoolean(reader["IsMovie"]),
                            ChannelId = reader["ChannelId"] != DBNull.Value ? Convert.ToInt32(reader["ChannelId"]) : (int?)null
                        });
                    }
                }
            }

            // Загружаем жанры для каждой программы
            foreach (var program in programs)
            {
                program.Genres = GetGenresForProgram(program.Id);

                // Загружаем канал для программы
                if (program.ChannelId.HasValue)
                {
                    program.Channel = GetChannelById(program.ChannelId.Value);
                }
            }

            return programs;
        }

        private List<Genre> GetGenresForProgram(int programId)
        {
            var genres = new List<Genre>();
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT g.* FROM Genres g
                    JOIN ProgramGenres pg ON g.Id = pg.GenreId
                    WHERE pg.ProgramId = @programId";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@programId", programId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            genres.Add(new Genre
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString(),
                                Description = reader["Description"]?.ToString()
                            });
                        }
                    }
                }
            }
            return genres;
        }

        public Models.Program GetProgramById(int id)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Programs WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var program = new Models.Program
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Title = reader["Title"].ToString(),
                                OriginalTitle = reader["OriginalTitle"]?.ToString(),
                                Description = reader["Description"]?.ToString(),
                                Year = Convert.ToInt32(reader["Year"]),
                                Duration = Convert.ToInt32(reader["Duration"]),
                                Rating = Convert.ToDouble(reader["Rating"]),
                                PosterUrl = reader["PosterUrl"]?.ToString(),
                                TrailerUrl = reader["TrailerUrl"]?.ToString(),
                                AgeRating = reader["AgeRating"]?.ToString(),
                                IsMovie = Convert.ToBoolean(reader["IsMovie"]),
                                ChannelId = reader["ChannelId"] != DBNull.Value ? Convert.ToInt32(reader["ChannelId"]) : (int?)null
                            };

                            program.Genres = GetGenresForProgram(program.Id);

                            if (program.ChannelId.HasValue)
                            {
                                program.Channel = GetChannelById(program.ChannelId.Value);
                            }

                            return program;
                        }
                    }
                }
            }
            return null;
        }

        public int AddProgram(Models.Program program)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    INSERT INTO Programs (Title, OriginalTitle, Description, Year, Duration, Rating, 
                                         PosterUrl, TrailerUrl, AgeRating, IsMovie, ChannelId)
                    VALUES (@Title, @OriginalTitle, @Description, @Year, @Duration, @Rating,
                           @PosterUrl, @TrailerUrl, @AgeRating, @IsMovie, @ChannelId);
                    SELECT last_insert_rowid();";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", program.Title);
                    cmd.Parameters.AddWithValue("@OriginalTitle", (object)program.OriginalTitle ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Description", (object)program.Description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Year", program.Year);
                    cmd.Parameters.AddWithValue("@Duration", program.Duration);
                    cmd.Parameters.AddWithValue("@Rating", program.Rating);
                    cmd.Parameters.AddWithValue("@PosterUrl", (object)program.PosterUrl ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TrailerUrl", (object)program.TrailerUrl ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@AgeRating", (object)program.AgeRating ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsMovie", program.IsMovie);
                    cmd.Parameters.AddWithValue("@ChannelId", program.ChannelId.HasValue ? (object)program.ChannelId.Value : DBNull.Value);

                    int programId = Convert.ToInt32(cmd.ExecuteScalar());

                    // Добавляем жанры
                    if (program.Genres != null)
                    {
                        foreach (var genre in program.Genres)
                        {
                            sql = "INSERT INTO ProgramGenres (ProgramId, GenreId) VALUES (@programId, @genreId)";
                            using (var genreCmd = new SQLiteCommand(sql, conn))
                            {
                                genreCmd.Parameters.AddWithValue("@programId", programId);
                                genreCmd.Parameters.AddWithValue("@genreId", genre.Id);
                                genreCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    return programId;
                }
            }
        }

        public void UpdateProgram(Models.Program program)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        // Обновляем программу
                        string sql = @"
                            UPDATE Programs SET 
                                Title = @Title,
                                OriginalTitle = @OriginalTitle,
                                Description = @Description,
                                Year = @Year,
                                Duration = @Duration,
                                Rating = @Rating,
                                PosterUrl = @PosterUrl,
                                TrailerUrl = @TrailerUrl,
                                AgeRating = @AgeRating,
                                IsMovie = @IsMovie,
                                ChannelId = @ChannelId
                            WHERE Id = @Id";

                        using (var cmd = new SQLiteCommand(sql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Id", program.Id);
                            cmd.Parameters.AddWithValue("@Title", program.Title);
                            cmd.Parameters.AddWithValue("@OriginalTitle", (object)program.OriginalTitle ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Description", (object)program.Description ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@Year", program.Year);
                            cmd.Parameters.AddWithValue("@Duration", program.Duration);
                            cmd.Parameters.AddWithValue("@Rating", program.Rating);
                            cmd.Parameters.AddWithValue("@PosterUrl", (object)program.PosterUrl ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@TrailerUrl", (object)program.TrailerUrl ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@AgeRating", (object)program.AgeRating ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@IsMovie", program.IsMovie);
                            cmd.Parameters.AddWithValue("@ChannelId", program.ChannelId.HasValue ? (object)program.ChannelId.Value : DBNull.Value);

                            cmd.ExecuteNonQuery();
                        }

                        // Удаляем старые жанры
                        sql = "DELETE FROM ProgramGenres WHERE ProgramId = @programId";
                        using (var cmd = new SQLiteCommand(sql, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@programId", program.Id);
                            cmd.ExecuteNonQuery();
                        }

                        // Добавляем новые жанры
                        if (program.Genres != null)
                        {
                            foreach (var genre in program.Genres)
                            {
                                sql = "INSERT INTO ProgramGenres (ProgramId, GenreId) VALUES (@programId, @genreId)";
                                using (var cmd = new SQLiteCommand(sql, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@programId", program.Id);
                                    cmd.Parameters.AddWithValue("@genreId", genre.Id);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                    }
                }
            }
            catch (SQLiteException ex) when (ex.Message.Contains("locked"))
            {
                System.Threading.Thread.Sleep(1000);
                UpdateProgram(program);
            }
        }

        public void DeleteProgram(int id)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Programs WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Models.Program> SearchPrograms(string searchText, string genre, int? yearFrom, int? yearTo, double? minRating)
        {
            var programs = new List<Models.Program>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT DISTINCT p.* FROM Programs p
                    LEFT JOIN ProgramGenres pg ON p.Id = pg.ProgramId
                    LEFT JOIN Genres g ON pg.GenreId = g.Id
                    WHERE 1=1";

                if (!string.IsNullOrEmpty(searchText))
                {
                    sql += " AND (p.Title LIKE @search OR p.OriginalTitle LIKE @search OR p.Description LIKE @search)";
                }

                if (!string.IsNullOrEmpty(genre) && genre != "Все жанры")
                {
                    sql += " AND g.Name = @genre";
                }

                if (yearFrom.HasValue)
                {
                    sql += " AND p.Year >= @yearFrom";
                }

                if (yearTo.HasValue)
                {
                    sql += " AND p.Year <= @yearTo";
                }

                if (minRating.HasValue)
                {
                    sql += " AND p.Rating >= @minRating";
                }

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    if (!string.IsNullOrEmpty(searchText))
                    {
                        cmd.Parameters.AddWithValue("@search", $"%{searchText}%");
                    }

                    if (!string.IsNullOrEmpty(genre) && genre != "Все жанры")
                    {
                        cmd.Parameters.AddWithValue("@genre", genre);
                    }

                    if (yearFrom.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@yearFrom", yearFrom.Value);
                    }

                    if (yearTo.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@yearTo", yearTo.Value);
                    }

                    if (minRating.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@minRating", minRating.Value);
                    }

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var program = new Models.Program
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Title = reader["Title"].ToString(),
                                OriginalTitle = reader["OriginalTitle"]?.ToString(),
                                Description = reader["Description"]?.ToString(),
                                Year = Convert.ToInt32(reader["Year"]),
                                Duration = Convert.ToInt32(reader["Duration"]),
                                Rating = Convert.ToDouble(reader["Rating"]),
                                PosterUrl = reader["PosterUrl"]?.ToString(),
                                TrailerUrl = reader["TrailerUrl"]?.ToString(),
                                AgeRating = reader["AgeRating"]?.ToString(),
                                IsMovie = Convert.ToBoolean(reader["IsMovie"]),
                                ChannelId = reader["ChannelId"] != DBNull.Value ? Convert.ToInt32(reader["ChannelId"]) : (int?)null
                            };
                            programs.Add(program);
                        }
                    }
                }
            }

            // Загружаем жанры и каналы для каждой программы
            foreach (var program in programs)
            {
                program.Genres = GetGenresForProgram(program.Id);

                if (program.ChannelId.HasValue)
                {
                    program.Channel = GetChannelById(program.ChannelId.Value);
                }
            }

            return programs;
        }

        // ========== МЕТОДЫ ДЛЯ РАБОТЫ С РАСПИСАНИЕМ ==========

        public List<Schedule> GetAllSchedule()
        {
            var schedules = new List<Schedule>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT s.*, p.*, c.* FROM Schedule s
                    JOIN Programs p ON s.ProgramId = p.Id
                    JOIN Channels c ON s.ChannelId = c.Id
                    ORDER BY s.StartTime";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var program = new Models.Program
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Title = reader["Title"].ToString(),
                            IsMovie = Convert.ToBoolean(reader["IsMovie"]),
                            Duration = Convert.ToInt32(reader["Duration"])
                        };

                        var channel = new Channel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString()
                        };

                        var schedule = new Schedule
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            ProgramId = Convert.ToInt32(reader["ProgramId"]),
                            ChannelId = Convert.ToInt32(reader["ChannelId"]),
                            StartTime = Convert.ToDateTime(reader["StartTime"]),
                            EndTime = Convert.ToDateTime(reader["EndTime"]),
                            EpisodeNumber = reader["EpisodeNumber"] != DBNull.Value ? Convert.ToInt32(reader["EpisodeNumber"]) : (int?)null,
                            SeasonNumber = reader["SeasonNumber"] != DBNull.Value ? Convert.ToInt32(reader["SeasonNumber"]) : (int?)null,
                            IsLive = Convert.ToBoolean(reader["IsLive"]),
                            Program = program,
                            Channel = channel
                        };
                        schedules.Add(schedule);
                    }
                }
            }

            // Загружаем жанры для каждой программы
            foreach (var schedule in schedules)
            {
                schedule.Program.Genres = GetGenresForProgram(schedule.ProgramId);
            }

            return schedules;
        }

        public List<Schedule> GetTodaySchedule()
        {
            var schedules = new List<Schedule>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT s.*, p.*, c.* FROM Schedule s
                    JOIN Programs p ON s.ProgramId = p.Id
                    JOIN Channels c ON s.ChannelId = c.Id
                    WHERE DATE(s.StartTime) = DATE('now')
                    ORDER BY s.StartTime";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var program = new Models.Program
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Title = reader["Title"].ToString(),
                            IsMovie = Convert.ToBoolean(reader["IsMovie"]),
                            Duration = Convert.ToInt32(reader["Duration"])
                        };

                        var channel = new Channel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString()
                        };

                        var schedule = new Schedule
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            ProgramId = Convert.ToInt32(reader["ProgramId"]),
                            ChannelId = Convert.ToInt32(reader["ChannelId"]),
                            StartTime = Convert.ToDateTime(reader["StartTime"]),
                            EndTime = Convert.ToDateTime(reader["EndTime"]),
                            EpisodeNumber = reader["EpisodeNumber"] != DBNull.Value ? Convert.ToInt32(reader["EpisodeNumber"]) : (int?)null,
                            SeasonNumber = reader["SeasonNumber"] != DBNull.Value ? Convert.ToInt32(reader["SeasonNumber"]) : (int?)null,
                            IsLive = Convert.ToBoolean(reader["IsLive"]),
                            Program = program,
                            Channel = channel
                        };
                        schedules.Add(schedule);
                    }
                }
            }

            // Загружаем жанры для каждой программы
            foreach (var schedule in schedules)
            {
                schedule.Program.Genres = GetGenresForProgram(schedule.ProgramId);
            }

            return schedules;
        }

        public List<Schedule> GetScheduleByChannel(int channelId, DateTime date)
        {
            var schedules = new List<Schedule>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT s.*, p.* FROM Schedule s
                    JOIN Programs p ON s.ProgramId = p.Id
                    WHERE s.ChannelId = @channelId AND DATE(s.StartTime) = DATE(@date)
                    ORDER BY s.StartTime";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@channelId", channelId);
                    cmd.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var program = new Models.Program
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Title = reader["Title"].ToString(),
                                IsMovie = Convert.ToBoolean(reader["IsMovie"]),
                                Duration = Convert.ToInt32(reader["Duration"])
                            };

                            var schedule = new Schedule
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                ProgramId = Convert.ToInt32(reader["ProgramId"]),
                                ChannelId = channelId,
                                StartTime = Convert.ToDateTime(reader["StartTime"]),
                                EndTime = Convert.ToDateTime(reader["EndTime"]),
                                EpisodeNumber = reader["EpisodeNumber"] != DBNull.Value ? Convert.ToInt32(reader["EpisodeNumber"]) : (int?)null,
                                SeasonNumber = reader["SeasonNumber"] != DBNull.Value ? Convert.ToInt32(reader["SeasonNumber"]) : (int?)null,
                                IsLive = Convert.ToBoolean(reader["IsLive"]),
                                Program = program
                            };
                            schedules.Add(schedule);
                        }
                    }
                }
            }

            // Загружаем жанры для каждой программы
            foreach (var schedule in schedules)
            {
                schedule.Program.Genres = GetGenresForProgram(schedule.ProgramId);
            }

            return schedules;
        }

        public void AddScheduleItem(int programId, int channelId, DateTime startTime, DateTime endTime)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    INSERT INTO Schedule (ProgramId, ChannelId, StartTime, EndTime)
                    VALUES (@programId, @channelId, @startTime, @endTime)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@programId", programId);
                    cmd.Parameters.AddWithValue("@channelId", channelId);
                    cmd.Parameters.AddWithValue("@startTime", startTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@endTime", endTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void GenerateSchedule()
        {
            var programs = GetAllPrograms();
            var channels = GetAllChannels();
            var random = new Random();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                // Очищаем старое расписание
                string sql = "DELETE FROM Schedule";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Генерируем новое расписание на неделю
                for (int day = 0; day < 7; day++)
                {
                    DateTime date = DateTime.Today.AddDays(day);
                    foreach (var channel in channels)
                    {
                        // Для каждого канала генерируем 8-10 передач в день
                        int programCount = random.Next(8, 11);
                        DateTime currentTime = date.Date.AddHours(6); // Начинаем с 6 утра

                        for (int i = 0; i < programCount; i++)
                        {
                            var program = programs[random.Next(programs.Count)];
                            int durationMinutes = program.Duration;
                            DateTime endTime = currentTime.AddMinutes(durationMinutes);

                            sql = @"
                                INSERT INTO Schedule (ProgramId, ChannelId, StartTime, EndTime)
                                VALUES (@programId, @channelId, @startTime, @endTime)";

                            using (var cmd = new SQLiteCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@programId", program.Id);
                                cmd.Parameters.AddWithValue("@channelId", channel.Id);
                                cmd.Parameters.AddWithValue("@startTime", currentTime.ToString("yyyy-MM-dd HH:mm:ss"));
                                cmd.Parameters.AddWithValue("@endTime", endTime.ToString("yyyy-MM-dd HH:mm:ss"));
                                cmd.ExecuteNonQuery();
                            }

                            currentTime = endTime.AddMinutes(30); // Перерыв 30 минут между передачами
                        }
                    }
                }
            }
        }

        // ========== МЕТОДЫ ДЛЯ РАБОТЫ С ИЗБРАННЫМ ==========

        public void AddToFavorites(int programId, string notes = "", string category = "Избранное")
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    INSERT INTO Favorites (ProgramId, Notes, Category)
                    VALUES (@programId, @notes, @category)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@programId", programId);
                    cmd.Parameters.AddWithValue("@notes", notes);
                    cmd.Parameters.AddWithValue("@category", category);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void RemoveFromFavorites(int programId)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                // Изменяем @programId на @id
                string sql = "DELETE FROM Favorites WHERE ProgramId = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", programId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Favorite> GetAllFavorites()
        {
            var favorites = new List<Favorite>();

            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT f.*, p.* FROM Favorites f
                    JOIN Programs p ON f.ProgramId = p.Id
                    ORDER BY f.AddedDate DESC";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var program = new Models.Program
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Title = reader["Title"].ToString(),
                            IsMovie = Convert.ToBoolean(reader["IsMovie"]),
                            Year = Convert.ToInt32(reader["Year"]),
                            Duration = Convert.ToInt32(reader["Duration"]),
                            Rating = Convert.ToDouble(reader["Rating"]),
                            ChannelId = reader["ChannelId"] != DBNull.Value ? Convert.ToInt32(reader["ChannelId"]) : (int?)null
                        };

                        var favorite = new Favorite
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            ProgramId = Convert.ToInt32(reader["ProgramId"]),
                            AddedDate = Convert.ToDateTime(reader["AddedDate"]),
                            Notes = reader["Notes"]?.ToString(),
                            Category = reader["Category"]?.ToString(),
                            Program = program
                        };
                        favorites.Add(favorite);
                    }
                }
            }

            // Загружаем каналы и жанры для программ
            foreach (var favorite in favorites)
            {
                if (favorite.Program.ChannelId.HasValue)
                {
                    favorite.Program.Channel = GetChannelById(favorite.Program.ChannelId.Value);
                }
                favorite.Program.Genres = GetGenresForProgram(favorite.ProgramId);
            }

            return favorites;
        }

        public void UpdateFavoriteNotes(int favoriteId, string notes)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE Favorites SET Notes = @notes WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", favoriteId);
                    cmd.Parameters.AddWithValue("@notes", notes);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ========== МЕТОДЫ ДЛЯ РАБОТЫ С ИСТОРИЕЙ ПРОСМОТРОВ ==========

        public void AddToHistory(int programId, int watchDuration, bool isCompleted)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = @"
                    INSERT INTO ViewHistory (ProgramId, WatchDuration, IsCompleted)
                    VALUES (@programId, @watchDuration, @isCompleted)";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@programId", programId);
                    cmd.Parameters.AddWithValue("@watchDuration", watchDuration);
                    cmd.Parameters.AddWithValue("@isCompleted", isCompleted);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public object GetViewStatistics()
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT COUNT(*) FROM ViewHistory";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    int totalViews = Convert.ToInt32(cmd.ExecuteScalar());

                    sql = "SELECT SUM(WatchDuration) FROM ViewHistory";
                    cmd.CommandText = sql;
                    var result = cmd.ExecuteScalar();
                    int totalMinutes = result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    int totalHours = totalMinutes / 60;

                    sql = @"
                        SELECT p.Title FROM ViewHistory vh
                        JOIN Programs p ON vh.ProgramId = p.Id
                        GROUP BY vh.ProgramId
                        ORDER BY COUNT(*) DESC
                        LIMIT 1";
                    cmd.CommandText = sql;
                    string mostWatched = cmd.ExecuteScalar()?.ToString() ?? "—";

                    return new { totalViews, totalHours, mostWatched };
                }
            }
        }
    }
}