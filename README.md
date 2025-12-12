# SmartChess - Документация по проекту

## Содержание
1. [App.xaml](#appxaml)
2. [App.xaml.cs](#appxamlcs)
3. [AssemblyInfo.cs](#assemblyinfocs)
4. [SmartChess.csproj](#smartchesscsproj)
5. [Commands](#commands)
   1. [RelayCommand.cs](#relaycommandcs)
6. [Data](#data)
   1. [AppDbContext.cs](#appdbcontextcs)
7. [Data/Migrations](#data-migrations)
   1. [20251125113711_InitialCreate.Designer.cs](#20251125113711_initialcreatedesignercs)
   2. [20251125113711_InitialCreate.cs](#20251125113711_initialcreatecs)
   3. [AppDbContextModelSnapshot.cs](#appdbcontextmodelsnapshotcs)
8. [Data/Repository](#data-repository)
   1. [GameRepository.cs](#gamerepositorycs)
   2. [IGameRepository.cs](#igamerepositorycs)
   3. [IMoveRepository.cs](#imoverepositorycs)
   4. [IUserRepository.cs](#iuserrepositorycs)
   5. [MoveRepository.cs](#moverepositorycs)
   6. [UserRepository.cs](#userrepositorycs)
9. [Models/Chess](#models-chess)
   1. [Board.cs](#boardcs)
   2. [ChessPiece.cs](#chesspiececs)
   3. [Position.cs](#positioncs)
10. [Models/Chess/Enums](#models-chess-enums)
   1. [Colors.cs](#colorscs)
   2. [GameState.cs](#gamestatecs)
   3. [PieceType.cs](#piecetypecs)
11. [Models/Chess/Pieces](#models-chess-pieces)
   1. [Bishop.cs](#bishopcs)
   2. [King.cs](#kingcs)
   3. [Knight.cs](#knightcs)
   4. [Pawn.cs](#pawncs)
   5. [Queen.cs](#queencs)
   6. [Rook.cs](#rookcs)
12. [Models/Entities](#models-entities)
   1. [Game.cs](#gamecs)
   2. [Move.cs](#movecs)
   3. [User.cs](#usercs)
13. [Resources/Converters](#resources-converters)
   1. [BoolToVisibilityConverter.cs](#booltovisibilityconvertercs)
   2. [BoolToVisibilityInvertedConverter.cs](#booltovisibilityinvertedconvertercs)
   3. [DurationConverter.cs](#durationconvertercs)
   4. [PieceTypeToImageConverter.cs](#piecetypetoimageconvertercs)
   5. [StringToImageSourceConverter.cs](#stringtoimagesourceconvertercs)
14. [Resources/Styles](#resources-styles)
   1. [GlobalStyles.xaml](#globalstylesxaml)
15. [Services](#services)
   1. [AuthService.cs](#authservicecs)
   2. [ChessEngine.cs](#chessenginecs)
   3. [DatabaseService.cs](#databaseservicecs)
   4. [GameSessionService.cs](#gamesessionservicecs)
   5. [IChessEngine.cs](#ichessenginecs)
16. [Utilities](#utilities)
   1. [ChessNotationConverter.cs](#chessnotationconvertercs)
   2. [Config.cs](#configcs)
   3. [Extensions.cs](#extensionscs)
   4. [PasswordBoxAssistant.cs](#passwordboxassistantcs)
   5. [Validator.cs](#validatorcs)
17. [Viewmodels](#viewmodels)
   1. [AuthViewModel.cs](#authviewmodelcs)
   2. [ChessSquareViewModel.cs](#chesssquareviewmodelcs)
   3. [GameViewModel.cs](#gameviewmodelcs)
   4. [HistoryViewModel.cs](#historyviewmodelcs)
   5. [ILoadableViewModel.cs](#iloadableviewmodelcs)
   6. [MainViewModel.cs](#mainviewmodelcs)
   7. [ProfileViewModel.cs](#profileviewmodelcs)
18. [Views](#views)
   1. [MainWindow.xaml](#mainwindowxaml)
   2. [MainWindow.xaml.cs](#mainwindowxamlcs)
19. [Views/Components](#views-components)
   1. [ChessSquare.xaml](#chesssquarexaml)
   2. [ChessSquare.xaml.cs](#chesssquarexamlcs)
   3. [PieceVisual.xaml](#piecevisualxaml)
   4. [PieceVisual.xaml.cs](#piecevisualxamlcs)
   5. [PromotionPopup.xaml](#promotionpopupxaml)
   6. [PromotionPopup.xaml.cs](#promotionpopupxamlcs)
20. [Views/Usercontrols](#views-usercontrols)
   1. [ChessBoardView.xaml](#chessboardviewxaml)
   2. [ChessBoardView.xaml.cs](#chessboardviewxamlcs)
   3. [GameHistoryView.xaml](#gamehistoryviewxaml)
   4. [GameHistoryView.xaml.cs](#gamehistoryviewxamlcs)
   5. [LoginView.xaml](#loginviewxaml)
   6. [LoginView.xaml.cs](#loginviewxamlcs)
   7. [RegisterView.xaml](#registerviewxaml)
   8. [RegisterView.xaml.cs](#registerviewxamlcs)
   9. [UserProfileView.xaml](#userprofileviewxaml)
   10. [UserProfileView.xaml.cs](#userprofileviewxamlcs)

## FILE 1: App.xaml

<a id='appxaml'></a>

```xml
﻿<Application x:Class="SmartChess.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
             xmlns:local="clr-namespace:SmartChess"
             mc:Ignorable="d"
             Startup="Application_Startup">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ResourceDictionary Source="Resources/Styles/GlobalStyles.xaml"/>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

---

## FILE 2: App.xaml.cs

<a id='appxamlcs'></a>

```csharp
﻿using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SmartChess.Data;
using SmartChess.Data.Repository;
using SmartChess.Services;
using SmartChess.ViewModels;
using SmartChess.Views;
using System;
using System.Windows;
using System.Windows.Threading;

namespace SmartChess
{
    public partial class App : Application
    {
        private IHost? _host;

        private async void Application_Startup(object sender, StartupEventArgs e)
        {
            _host = Host.CreateDefaultBuilder(e.Args)
                .ConfigureServices((context, services) =>
                {
                    // Конфигурация
                    services.AddSingleton<IConfiguration>(context.Configuration);

                    // База данных
                    services.AddDbContext<AppDbContext>();
                    services.AddScoped<IUserRepository, UserRepository>();
                    services.AddScoped<IGameRepository, GameRepository>();
                    services.AddScoped<IMoveRepository, MoveRepository>();
                    services.AddScoped<DatabaseService>();

                    // Сервисы
                    services.AddScoped<AuthService>();
                    services.AddScoped<IChessEngine, ChessEngine>();
                    services.AddScoped<GameSessionService>();


                    // ViewModels
                    services.AddTransient<GameViewModel>();
                    services.AddTransient<HistoryViewModel>();
                    services.AddTransient<ProfileViewModel>();
                    services.AddTransient<AuthViewModel>();
                    services.AddTransient<MainViewModel>();

                    // Views
                    services.AddTransient<MainWindow>();
                })
                .Build();

            await EnsureAdminUserExists();

            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private async Task EnsureAdminUserExists()
        {
            using var scope = _host.Services.CreateScope();
            var dbService = scope.ServiceProvider.GetRequiredService<DatabaseService>();

            var existingAdmin = await dbService.GetUserByLoginAsync("admin");
            if (existingAdmin == null)
            {
                string passwordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
                var adminUser = new Models.Entities.User
                {
                    Login = "admin",
                    PasswordHash = passwordHash
                };

                await dbService.CreateUserAsync(adminUser);
                await dbService.SaveChangesAsync(); // Сохранить изменения в БД
                Console.WriteLine("Администратор 'admin' создан с паролем 'admin123'.");
            }
            else
            {
                Console.WriteLine("Администратор 'admin' уже существует.");
            }
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (_host is not null)
            {
                await _host.StopAsync();
            }
            base.OnExit(e);
        }
    }
}
```

---

## FILE 3: AssemblyInfo.cs

<a id='assemblyinfocs'></a>

```csharp
using System.Windows;

[assembly: ThemeInfo(
    ResourceDictionaryLocation.None,            //where theme specific resource dictionaries are located
                                                //(used if a resource is not found in the page,
                                                // or application resource dictionaries)
    ResourceDictionaryLocation.SourceAssembly   //where the generic resource dictionary is located
                                                //(used if a resource is not found in the page,
                                                // app, or any theme specific resource dictionaries)
)]
```

---

## FILE 4: RelayCommand.cs

<a id='relaycommandcs'></a>

```csharp
﻿using System;
using System.Windows.Input;

namespace SmartChess.Commands
{
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object? parameter) => _execute();
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool>? _canExecute;

        public RelayCommand(Action<T> execute, Func<T, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter) =>
            _canExecute?.Invoke((T)parameter!) ?? true;

        public void Execute(object? parameter) => _execute((T)parameter!);
    }
}
```

---

## FILE 5: AppDbContext.cs

<a id='appdbcontextcs'></a>

```csharp
﻿using Microsoft.EntityFrameworkCore;
using SmartChess.Models.Entities;
using System;

namespace SmartChess.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Move> Moves { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=.\SQLEXPRESS;Database=SmartChessDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Game>()
                .HasOne(g => g.User)
                .WithMany(u => u.Games)
                .HasForeignKey(g => g.UserId);

            modelBuilder.Entity<Move>()
                .HasOne(m => m.Game)
                .WithMany(g => g.Moves)
                .HasForeignKey(m => m.GameId);
        }
    }
}
```

---

## FILE 6: 20251125113711_InitialCreate.Designer.cs

<a id='20251125113711_initialcreatedesignercs'></a>

```csharp
﻿// <auto-generated />
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SmartChess.Data;

#nullable disable

namespace SmartChess.Data.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20251125113711_InitialCreate")]
    partial class InitialCreate
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("SmartChess.Models.Entities.Game", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime?>("EndTime")
                        .HasColumnType("datetime2");

                    b.Property<string>("InitialPosition")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<int>("MoveCount")
                        .HasColumnType("int");

                    b.Property<string>("Result")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<DateTime>("StartTime")
                        .HasColumnType("datetime2");

                    b.Property<int>("UserId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("UserId");

                    b.ToTable("Games");
                });

            modelBuilder.Entity("SmartChess.Models.Entities.Move", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("CapturedPiece")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Color")
                        .IsRequired()
                        .HasMaxLength(5)
                        .HasColumnType("nvarchar(5)");

                    b.Property<string>("FromPosition")
                        .IsRequired()
                        .HasMaxLength(2)
                        .HasColumnType("nvarchar(2)");

                    b.Property<int>("GameId")
                        .HasColumnType("int");

                    b.Property<bool>("IsCapture")
                        .HasColumnType("bit");

                    b.Property<bool>("IsCheck")
                        .HasColumnType("bit");

                    b.Property<bool>("IsCheckmate")
                        .HasColumnType("bit");

                    b.Property<int>("MoveNumber")
                        .HasColumnType("int");

                    b.Property<string>("PieceType")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");

                    b.Property<string>("Promotion")
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");

                    b.Property<string>("ToPosition")
                        .IsRequired()
                        .HasMaxLength(2)
                        .HasColumnType("nvarchar(2)");

                    b.HasKey("Id");

                    b.HasIndex("GameId");

                    b.ToTable("Moves");
                });

            modelBuilder.Entity("SmartChess.Models.Entities.User", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<DateTime?>("LastLogin")
                        .HasColumnType("datetime2");

                    b.Property<string>("Login")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.HasKey("Id");

                    b.ToTable("Users");
                });

            modelBuilder.Entity("SmartChess.Models.Entities.Game", b =>
                {
                    b.HasOne("SmartChess.Models.Entities.User", "User")
                        .WithMany("Games")
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("User");
                });

            modelBuilder.Entity("SmartChess.Models.Entities.Move", b =>
                {
                    b.HasOne("SmartChess.Models.Entities.Game", "Game")
                        .WithMany("Moves")
                        .HasForeignKey("GameId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Game");
                });

            modelBuilder.Entity("SmartChess.Models.Entities.Game", b =>
                {
                    b.Navigation("Moves");
                });

            modelBuilder.Entity("SmartChess.Models.Entities.User", b =>
                {
                    b.Navigation("Games");
                });
#pragma warning restore 612, 618
        }
    }
}
```

---

## FILE 7: 20251125113711_InitialCreate.cs

<a id='20251125113711_initialcreatecs'></a>

```csharp
﻿using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartChess.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Login = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastLogin = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    InitialPosition = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Result = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MoveCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Games_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Moves",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GameId = table.Column<int>(type: "int", nullable: false),
                    MoveNumber = table.Column<int>(type: "int", nullable: false),
                    FromPosition = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    ToPosition = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    PieceType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Promotion = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    IsCapture = table.Column<bool>(type: "bit", nullable: false),
                    IsCheck = table.Column<bool>(type: "bit", nullable: false),
                    IsCheckmate = table.Column<bool>(type: "bit", nullable: false),
                    CapturedPiece = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Moves", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Moves_Games_GameId",
                        column: x => x.GameId,
                        principalTable: "Games",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Games_UserId",
                table: "Games",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Moves_GameId",
                table: "Moves",
                column: "GameId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Moves");

            migrationBuilder.DropTable(
                name: "Games");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
```

---

## FILE 8: AppDbContextModelSnapshot.cs

<a id='appdbcontextmodelsnapshotcs'></a>

```csharp
﻿// <auto-generated />
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SmartChess.Data;

#nullable disable

namespace SmartChess.Data.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("SmartChess.Models.Entities.Game", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime?>("EndTime")
                        .HasColumnType("datetime2");

                    b.Property<string>("InitialPosition")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<int>("MoveCount")
                        .HasColumnType("int");

                    b.Property<string>("Result")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<DateTime>("StartTime")
                        .HasColumnType("datetime2");

                    b.Property<int>("UserId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("UserId");

                    b.ToTable("Games");
                });

            modelBuilder.Entity("SmartChess.Models.Entities.Move", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("CapturedPiece")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Color")
                        .IsRequired()
                        .HasMaxLength(5)
                        .HasColumnType("nvarchar(5)");

                    b.Property<string>("FromPosition")
                        .IsRequired()
                        .HasMaxLength(2)
                        .HasColumnType("nvarchar(2)");

                    b.Property<int>("GameId")
                        .HasColumnType("int");

                    b.Property<bool>("IsCapture")
                        .HasColumnType("bit");

                    b.Property<bool>("IsCheck")
                        .HasColumnType("bit");

                    b.Property<bool>("IsCheckmate")
                        .HasColumnType("bit");

                    b.Property<int>("MoveNumber")
                        .HasColumnType("int");

                    b.Property<string>("PieceType")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");

                    b.Property<string>("Promotion")
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");

                    b.Property<string>("ToPosition")
                        .IsRequired()
                        .HasMaxLength(2)
                        .HasColumnType("nvarchar(2)");

                    b.HasKey("Id");

                    b.HasIndex("GameId");

                    b.ToTable("Moves");
                });

            modelBuilder.Entity("SmartChess.Models.Entities.User", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<DateTime?>("LastLogin")
                        .HasColumnType("datetime2");

                    b.Property<string>("Login")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.HasKey("Id");

                    b.ToTable("Users");
                });

            modelBuilder.Entity("SmartChess.Models.Entities.Game", b =>
                {
                    b.HasOne("SmartChess.Models.Entities.User", "User")
                        .WithMany("Games")
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("User");
                });

            modelBuilder.Entity("SmartChess.Models.Entities.Move", b =>
                {
                    b.HasOne("SmartChess.Models.Entities.Game", "Game")
                        .WithMany("Moves")
                        .HasForeignKey("GameId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Game");
                });

            modelBuilder.Entity("SmartChess.Models.Entities.Game", b =>
                {
                    b.Navigation("Moves");
                });

            modelBuilder.Entity("SmartChess.Models.Entities.User", b =>
                {
                    b.Navigation("Games");
                });
#pragma warning restore 612, 618
        }
    }
}
```

---

## FILE 9: GameRepository.cs

<a id='gamerepositorycs'></a>

```csharp
﻿using Microsoft.EntityFrameworkCore;
using SmartChess.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartChess.Data.Repository
{
    public class GameRepository : IGameRepository
    {
        private readonly AppDbContext _context;

        public GameRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Game> CreateGameAsync(Game game)
        {
            _context.Games.Add(game);
            await _context.SaveChangesAsync();
            return game;
        }

        public async Task<Game?> GetGameByIdAsync(int id)
        {
            return await _context.Games.FindAsync(id);
        }

        public async Task<List<Game>> GetGamesByUserIdAsync(int userId)
        {
            return await _context.Games.Where(g => g.UserId == userId).ToListAsync();
        }
    }
}
```

---

## FILE 10: IGameRepository.cs

<a id='igamerepositorycs'></a>

```csharp
﻿using SmartChess.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartChess.Data.Repository
{
    public interface IGameRepository
    {
        Task<Game> CreateGameAsync(Game game);
        Task<Game?> GetGameByIdAsync(int id);
        Task<List<Game>> GetGamesByUserIdAsync(int userId);
    }
}
```

---

## FILE 11: IMoveRepository.cs

<a id='imoverepositorycs'></a>

```csharp
﻿using SmartChess.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartChess.Data.Repository
{
    public interface IMoveRepository
    {
        Task<Move> CreateMoveAsync(Move move);
        Task<List<Move>> GetMovesByGameIdAsync(int gameId);
    }
}
```

---

## FILE 12: IUserRepository.cs

<a id='iuserrepositorycs'></a>

```csharp
﻿using SmartChess.Models.Entities;
using System.Threading.Tasks;

namespace SmartChess.Data.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetUserByLoginAsync(string login);
        Task<User?> GetUserByIdAsync(int id);
        Task<User> CreateUserAsync(User user);
    }
}
```

---

## FILE 13: MoveRepository.cs

<a id='moverepositorycs'></a>

```csharp
﻿using Microsoft.EntityFrameworkCore;
using SmartChess.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartChess.Data.Repository
{
    public class MoveRepository : IMoveRepository
    {
        private readonly AppDbContext _context;

        public MoveRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Move> CreateMoveAsync(Move move)
        {
            _context.Moves.Add(move);
            await _context.SaveChangesAsync();
            return move;
        }

        public async Task<List<Move>> GetMovesByGameIdAsync(int gameId)
        {
            return await _context.Moves.Where(m => m.GameId == gameId).ToListAsync();
        }
    }
}
```

---

## FILE 14: UserRepository.cs

<a id='userrepositorycs'></a>

```csharp
﻿using Microsoft.EntityFrameworkCore;
using SmartChess.Models.Entities;
using System.Threading.Tasks;

namespace SmartChess.Data.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByLoginAsync(string login)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Login == login);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> CreateUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
```

---

## FILE 15: Board.cs

<a id='boardcs'></a>

```csharp
﻿using SmartChess.Models.Chess.Enums;
using SmartChess.Models.Chess.Pieces;
using System;
using System.Linq;

namespace SmartChess.Models.Chess
{
    public class Board
    {
        private readonly ChessPiece?[,] _squares = new ChessPiece?[8, 8];

        public ChessPiece? this[Position pos]
        {
            get => _squares[pos.X, pos.Y];
            set => _squares[pos.X, pos.Y] = value;
        }

        public ChessPiece? this[int x, int y]
        {
            get => _squares[x, y];
            set => _squares[x, y] = value;
        }

        public void InitializeStandardPosition()
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    _squares[x, y] = null;
                }
            }

            for (int x = 0; x < 8; x++)
            {
                _squares[x, 1] = new Pawn(Color.White, new Position(x, 1));
                _squares[x, 6] = new Pawn(Color.Black, new Position(x, 6));
            }

            _squares[0, 0] = new Rook(Color.White, new Position(0, 0));
            _squares[1, 0] = new Knight(Color.White, new Position(1, 0));
            _squares[2, 0] = new Bishop(Color.White, new Position(2, 0));
            _squares[3, 0] = new Queen(Color.White, new Position(3, 0));
            _squares[4, 0] = new King(Color.White, new Position(4, 0));
            _squares[5, 0] = new Bishop(Color.White, new Position(5, 0));
            _squares[6, 0] = new Knight(Color.White, new Position(6, 0));
            _squares[7, 0] = new Rook(Color.White, new Position(7, 0));

            _squares[0, 7] = new Rook(Color.Black, new Position(0, 7));
            _squares[1, 7] = new Knight(Color.Black, new Position(1, 7));
            _squares[2, 7] = new Bishop(Color.Black, new Position(2, 7));
            _squares[3, 7] = new Queen(Color.Black, new Position(3, 7));
            _squares[4, 7] = new King(Color.Black, new Position(4, 7));
            _squares[5, 7] = new Bishop(Color.Black, new Position(5, 7));
            _squares[6, 7] = new Knight(Color.Black, new Position(6, 7));
            _squares[7, 7] = new Rook(Color.Black, new Position(7, 7));
        }

        // Метод проверки атаки на клетку
        public bool IsSquareAttacked(Position position, Color attackerColor)
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = this[x, y];
                    if (piece != null && piece.Color == attackerColor)
                    {
                        // Для короля проверяем атаку по-особому (он бьет только соседние клетки)
                        if (piece.Type == PieceType.King)
                        {
                            var dx = Math.Abs(position.X - x);
                            var dy = Math.Abs(position.Y - y);
                            if (dx <= 1 && dy <= 1 && !(dx == 0 && dy == 0))
                            {
                                return true;
                            }
                        }
                        else if (piece.IsAttackingSquare(position, this))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public bool IsInCheck(Color color)
        {
            Position kingPos = default;
            bool found = false;
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = this[x, y];
                    if (piece is King king && king.Color == color)
                    {
                        kingPos = new Position(x, y);
                        found = true;
                        break;
                    }
                }
                if (found) break;
            }
            if (!found) return false;

            // Используем новый метод IsSquareAttacked
            return IsSquareAttacked(kingPos, color == Color.White ? Color.Black : Color.White);
        }

        public bool IsCheckmate(Color color)
        {
            if (!IsInCheck(color)) return false;

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = this[x, y];
                    if (piece != null && piece.Color == color)
                    {
                        var originalPosition = piece.Position;
                        var possibleMoves = piece.GetPossibleMoves(this);

                        foreach (var move in possibleMoves)
                        {
                            var capturedPiece = this[move];
                            this[move] = piece;
                            this[originalPosition] = null;
                            piece.MoveTo(move);

                            bool stillInCheck = IsInCheck(color);

                            // Восстановление
                            this[originalPosition] = piece;
                            piece.MoveTo(originalPosition);
                            this[move] = capturedPiece;

                            if (!stillInCheck) return false;
                        }
                    }
                }
            }
            return true;
        }

        public bool IsStalemate(Color color)
        {
            if (IsInCheck(color)) return false;

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = this[x, y];
                    if (piece != null && piece.Color == color)
                    {
                        var originalPosition = piece.Position;
                        var possibleMoves = piece.GetPossibleMoves(this);

                        foreach (var move in possibleMoves)
                        {
                            var capturedPiece = this[move];
                            this[move] = piece;
                            this[originalPosition] = null;
                            piece.MoveTo(move);

                            bool stillInCheck = IsInCheck(color);

                            this[originalPosition] = piece;
                            piece.MoveTo(originalPosition);
                            this[move] = capturedPiece;

                            if (!stillInCheck) return false;
                        }
                    }
                }
            }
            return true;
        }

        // Метод для выполнения рокировки
        public void PerformCastling(Position kingFrom, Position kingTo, Position rookFrom, Position rookTo)
        {
            var king = this[kingFrom] as King;
            var rook = this[rookFrom] as Rook;

            if (king == null || rook == null) return;

            // Перемещаем короля
            this[kingFrom] = null;
            this[kingTo] = king;
            king.MoveTo(kingTo);

            // Перемещаем ладью
            this[rookFrom] = null;
            this[rookTo] = rook;
            rook.MoveTo(rookTo);
        }
    }
}
```

---

## FILE 16: ChessPiece.cs

<a id='chesspiececs'></a>

```csharp
﻿using SmartChess.Models.Chess.Enums;
using System.Collections.Generic;

namespace SmartChess.Models.Chess
{
    public abstract class ChessPiece
    {
        public Color Color { get; }
        public Position Position { get; protected set; }
        public abstract PieceType Type { get; }
        public bool HasMoved { get; protected set; }

        public string ImagePath
        {
            get
            {
                string colorSuffix = Color == Color.White ? "W" : "B";
                return $"/Resources/Images/{Type}_{colorSuffix}.png";
            }
        }

        protected ChessPiece(Color color, Position position)
        {
            Color = color;
            Position = position;
            HasMoved = false;
        }

        public abstract IEnumerable<Position> GetPossibleMoves(Board board);
        public abstract bool IsValidMove(Position newPosition, Board board);

        public virtual void MoveTo(Position newPosition, bool isRealMove = false)
        {
            Position = newPosition;
            if (isRealMove)
            {
                HasMoved = true;
            }
        }

        protected virtual bool IsInBounds(Position pos) => pos.X >= 0 && pos.X < 8 && pos.Y >= 0 && pos.Y < 8;

        public virtual bool IsAttackingSquare(Position target, Board board)
        {
            return GetPossibleMoves(board).Contains(target);
        }
    }
}
```

---

## FILE 17: Colors.cs

<a id='colorscs'></a>

```csharp
﻿namespace SmartChess.Models.Chess.Enums
{
    public enum Color
    {
        White,
        Black
    }
}
```

---

## FILE 18: GameState.cs

<a id='gamestatecs'></a>

```csharp
﻿namespace SmartChess.Models.Chess.Enums
{
    public enum GameState
    {
        InProgress,
        Check,
        Checkmate,
        Stalemate,
        Draw
    }
}
```

---

## FILE 19: PieceType.cs

<a id='piecetypecs'></a>

```csharp
﻿namespace SmartChess.Models.Chess.Enums
{
    public enum PieceType
    {
        Pawn,
        Knight,
        Bishop,
        Rook,
        Queen,
        King
    }
}
```

---

## FILE 20: Bishop.cs

<a id='bishopcs'></a>

```csharp
﻿using SmartChess.Models.Chess.Enums;
using System.Collections.Generic;

namespace SmartChess.Models.Chess.Pieces
{
    public class Bishop : ChessPiece
    {
        public override PieceType Type => PieceType.Bishop;

        public Bishop(Color color, Position position) : base(color, position)
        {
            //ImagePath = color == Color.White ? "/Resources/Images/Bishop_W.png" : "/Resources/Images/Bishop_B.png";
        }

        public override IEnumerable<Position> GetPossibleMoves(Board board)
        {
            var moves = new List<Position>();
            int[] dx = { -1, -1, 1, 1 };
            int[] dy = { -1, 1, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int x = Position.X + dx[i];
                int y = Position.Y + dy[i];
                while (IsInBounds(new Position(x, y)))
                {
                    var currentPos = new Position(x, y);
                    var pieceAtPos = board[currentPos];
                    if (pieceAtPos == null)
                    {
                        moves.Add(currentPos);
                    }
                    else
                    {
                        if (pieceAtPos.Color != Color)
                        {
                            moves.Add(currentPos);
                        }
                        break;
                    }
                    x += dx[i];
                    y += dy[i];
                }
            }
            return moves;
        }

        public override bool IsValidMove(Position newPosition, Board board)
        {
            return GetPossibleMoves(board).Contains(newPosition);
        }

        public override bool IsAttackingSquare(Position target, Board board)
        {
            return GetPossibleMoves(board).Contains(target);
        }
    }
}
```

---

## FILE 21: King.cs

<a id='kingcs'></a>

```csharp
﻿using SmartChess.Models.Chess.Enums;
using System;
using System.Collections.Generic;

namespace SmartChess.Models.Chess.Pieces
{
    public class King : ChessPiece
    {
        public override PieceType Type => PieceType.King;

        public King(Color color, Position position) : base(color, position)
        {
        }

        public override IEnumerable<Position> GetPossibleMoves(Board board)
        {
            var moves = new List<Position>();

            // Обычные ходы короля
            int[] dx = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dy = { -1, 0, 1, -1, 1, -1, 0, 1 };

            for (int i = 0; i < 8; i++)
            {
                var newPos = new Position(Position.X + dx[i], Position.Y + dy[i]);
                if (IsInBounds(newPos) &&
                    (board[newPos] == null || board[newPos].Color != Color))
                {
                    // Проверяем, что ход не оставляет короля под шахом
                    if (!WouldBeInCheck(newPos, board))
                    {
                        moves.Add(newPos);
                    }
                }
            }

            // Добавляем рокировки
            moves.AddRange(GetCastlingMoves(board));

            return moves;
        }

        private IEnumerable<Position> GetCastlingMoves(Board board)
        {
            var moves = new List<Position>();

            System.Diagnostics.Trace.WriteLine($"=== GET CASTLING MOVES for {Color} king at {Position} ===");
            System.Diagnostics.Trace.WriteLine($"HasMoved: {HasMoved}, IsInCheck: {board.IsInCheck(Color)}");

            if (HasMoved || board.IsInCheck(Color))
            {
                System.Diagnostics.Trace.WriteLine("=== Cannot castle: king has moved or is in check ===");
                return moves;
            }

            int kingRow = Color == Color.White ? 0 : 7;

            System.Diagnostics.Trace.WriteLine($"King row: {kingRow}, Current position: {Position}");
            System.Diagnostics.Trace.WriteLine($"Position.Y = {Position.Y}, Position.X = {Position.X}");

            // Проверяем рокировку только если король на своей начальной позиции
            if (Position.Y != kingRow || Position.X != 4)
            {
                System.Diagnostics.Trace.WriteLine($"=== King not at starting position: expected (4,{kingRow}), got {Position} ===");
                return moves;
            }

            // Длинная рокировка (левая) - король на c
            if (CanCastleQueenside(board, kingRow))
            {
                var queensidePos = new Position(2, kingRow);
                moves.Add(queensidePos);
                System.Diagnostics.Trace.WriteLine($"=== Adding queenside castling to {queensidePos} ===");
            }

            // Короткая рокировка (правая) - король на g
            if (CanCastleKingside(board, kingRow))
            {
                var kingsidePos = new Position(6, kingRow);
                moves.Add(kingsidePos);
                System.Diagnostics.Trace.WriteLine($"=== Adding kingside castling to {kingsidePos} ===");
            }

            System.Diagnostics.Trace.WriteLine($"=== Total castling moves: {moves.Count} ===");
            return moves;
        }
        private bool CanCastleKingside(Board board, int kingRow)
        {
            // Проверяем ладью на h файле
            var kingsideRook = board[7, kingRow] as Rook;
            if (kingsideRook == null || kingsideRook.Color != Color || kingsideRook.HasMoved)
                return false;

            // Проверяем пустые клетки между королем и ладьей
            for (int x = 5; x <= 6; x++)
            {
                if (board[x, kingRow] != null)
                    return false;
            }

            // Проверяем, что клетки, через которые проходит король, не атакованы
            var enemyColor = Color == Color.White ? Color.Black : Color.White;

            // Клетка f (5) не должна быть атакована
            if (board.IsSquareAttacked(new Position(5, kingRow), enemyColor))
                return false;

            // Клетка g (6) не должна быть атакована
            if (board.IsSquareAttacked(new Position(6, kingRow), enemyColor))
                return false;

            return true;
        }

        private bool CanCastleQueenside(Board board, int kingRow)
        {
            System.Diagnostics.Trace.WriteLine($"=== CHECKING QUEENSIDE CASTLING for {Color} at row {kingRow} ===");

            // Проверяем ладью на a файле
            var queensideRook = board[0, kingRow] as Rook;
            if (queensideRook == null)
            {
                System.Diagnostics.Trace.WriteLine("=== FAIL: No rook at a-file ===");
                return false;
            }

            if (queensideRook.Color != Color)
            {
                System.Diagnostics.Trace.WriteLine("=== FAIL: Rook color mismatch ===");
                return false;
            }

            if (queensideRook.HasMoved)
            {
                System.Diagnostics.Trace.WriteLine("=== FAIL: Rook has moved ===");
                return false;
            }

            System.Diagnostics.Trace.WriteLine("=== Rook check passed ===");

            // Проверяем пустые клетки между королем и ладьей
            for (int x = 1; x <= 3; x++)
            {
                var pieceAtPos = board[x, kingRow];
                if (pieceAtPos != null)
                {
                    System.Diagnostics.Trace.WriteLine($"=== FAIL: Cell ({x}, {kingRow}) is occupied by {pieceAtPos.Type} ===");
                    return false;
                }
            }

            System.Diagnostics.Trace.WriteLine("=== Empty squares check passed ===");

            // Проверяем, что клетки, через которые проходит король, не атакованы
            var enemyColor = Color == Color.White ? Color.Black : Color.White;

            // Клетка d (3) не должна быть атакована
            var posD = new Position(3, kingRow);
            if (board.IsSquareAttacked(posD, enemyColor))
            {
                System.Diagnostics.Trace.WriteLine($"=== FAIL: Cell {posD} is attacked ===");
                return false;
            }

            System.Diagnostics.Trace.WriteLine($"=== Cell {posD} is safe ===");

            // Клетка c (2) не должна быть атакована
            var posC = new Position(2, kingRow);
            if (board.IsSquareAttacked(posC, enemyColor))
            {
                System.Diagnostics.Trace.WriteLine($"=== FAIL: Cell {posC} is attacked ===");
                return false;
            }

            System.Diagnostics.Trace.WriteLine($"=== Cell {posC} is safe ===");
            System.Diagnostics.Trace.WriteLine($"=== ALL QUEENSIDE CASTLING CONDITIONS MET ===");

            return true;
        }

        private bool WouldBeInCheck(Position newPosition, Board board)
        {
            var originalPosition = Position;
            var originalPiece = board[newPosition];

            board[newPosition] = this;
            board[originalPosition] = null;
            var tempPosition = Position;
            Position = newPosition;

            bool inCheck = board.IsInCheck(Color);

            board[originalPosition] = this;
            board[newPosition] = originalPiece;
            Position = tempPosition;

            return inCheck;
        }

        public override bool IsValidMove(Position newPosition, Board board)
        {
            return GetPossibleMoves(board).Contains(newPosition);
        }

        public override bool IsAttackingSquare(Position target, Board board)
        {
            int dx = Math.Abs(target.X - Position.X);
            int dy = Math.Abs(target.Y - Position.Y);
            return dx <= 1 && dy <= 1 && (dx != 0 || dy != 0);
        }

        // Переопределяем MoveTo для рокировки
        //public override void MoveTo(Position newPosition)
        //{
        //    // Если это рокировка, HasMoved уже будет true
        //    if (!HasMoved)
        //    {
        //        HasMoved = true;
        //    }
        //    Position = newPosition;
        //}
        public override void MoveTo(Position newPosition, bool isRealMove = false)
        {
            base.MoveTo(newPosition, isRealMove);
        }
    }
}
```

---

## FILE 22: Knight.cs

<a id='knightcs'></a>

```csharp
﻿using SmartChess.Models.Chess.Enums;
using System.Collections.Generic;

namespace SmartChess.Models.Chess.Pieces
{
    public class Knight : ChessPiece
    {
        public override PieceType Type => PieceType.Knight;

        public Knight(Color color, Position position) : base(color, position)
        {
            //ImagePath = color == Color.White ? "/Resources/Images/Knight_W.png" : "/Resources/Images/Knight_B.png";
        }

        public override IEnumerable<Position> GetPossibleMoves(Board board)
        {
            var moves = new List<Position>();
            int[] dx = { 2, 1, -1, -2, -2, -1, 1, 2 };
            int[] dy = { 1, 2, 2, 1, -1, -2, -2, -1 };

            for (int i = 0; i < 8; i++)
            {
                var newPos = new Position(Position.X + dx[i], Position.Y + dy[i]);
                if (IsInBounds(newPos) &&
                    (board[newPos] == null || board[newPos].Color != Color))
                {
                    moves.Add(newPos);
                }
            }
            return moves;
        }

        public override bool IsValidMove(Position newPosition, Board board)
        {
            return GetPossibleMoves(board).Contains(newPosition);
        }

        public override bool IsAttackingSquare(Position target, Board board)
        {
            return GetPossibleMoves(board).Contains(target);
        }
    }
}
```

---

## FILE 23: Pawn.cs

<a id='pawncs'></a>

```csharp
﻿using SmartChess.Models.Chess.Enums;
using System;
using System.Collections.Generic;

namespace SmartChess.Models.Chess.Pieces
{
    public class Pawn : ChessPiece
    {
        public override PieceType Type => PieceType.Pawn;
        public bool CanBeCapturedEnPassant { get; set; }

        public Pawn(Color color, Position position) : base(color, position)
        {
            //ImagePath = color == Color.White ? "/Resources/Images/Pawn_W.png" : "/Resources/Images/Pawn_B.png";
            CanBeCapturedEnPassant = false;
        }

        public override IEnumerable<Position> GetPossibleMoves(Board board)
        {
            var moves = new List<Position>();
            int direction = Color == Color.White ? 1 : -1;
            int startRow = Color == Color.White ? 1 : 6;
            Position currentPos = Position;

            var oneStep = new Position(currentPos.X, currentPos.Y + direction);
            if (IsInBounds(oneStep) && board[oneStep] == null)
            {
                moves.Add(oneStep);

                if (!HasMoved && currentPos.Y == startRow)
                {
                    var twoSteps = new Position(currentPos.X, currentPos.Y + 2 * direction);
                    if (IsInBounds(twoSteps) && board[twoSteps] == null)
                    {
                        moves.Add(twoSteps);
                    }
                }
            }
            for (int dx = -1; dx <= 1; dx += 2)
            {
                var attackPos = new Position(currentPos.X + dx, currentPos.Y + direction);
                if (IsInBounds(attackPos))
                {
                    var targetPiece = board[attackPos];
                    if (targetPiece != null && targetPiece.Color != Color)
                    {
                        moves.Add(attackPos);
                    }
                }
            }
            moves.AddRange(GetEnPassantMoves(board));

            return moves;
        }

        private IEnumerable<Position> GetEnPassantMoves(Board board)
        {
            var moves = new List<Position>();
            int direction = Color == Color.White ? 1 : -1;
            int enemyPawnRow = Color == Color.White ? 4 : 3;

            if (Position.Y == enemyPawnRow)
            {
                for (int dx = -1; dx <= 1; dx += 2)
                {
                    var sidePos = new Position(Position.X + dx, Position.Y);
                    if (IsInBounds(sidePos))
                    {
                        var sidePiece = board[sidePos];
                        if (sidePiece is Pawn enemyPawn && enemyPawn.Color != Color && enemyPawn.CanBeCapturedEnPassant)
                        {
                            moves.Add(new Position(Position.X + dx, Position.Y + direction));
                        }
                    }
                }
            }
            return moves;
        }

        public bool CanPromote()
        {
            int promotionRow = Color == Color.White ? 7 : 0;
            return Position.Y == promotionRow;
        }

        public override bool IsValidMove(Position newPosition, Board board)
        {
            return GetPossibleMoves(board).Contains(newPosition);
        }

        public override bool IsAttackingSquare(Position target, Board board)
        {
            int direction = Color == Color.White ? 1 : -1;
            var leftAttack = new Position(Position.X - 1, Position.Y + direction);
            var rightAttack = new Position(Position.X + 1, Position.Y + direction);
            return (leftAttack == target || rightAttack == target) && IsInBounds(target);
        }

        //public override void MoveTo(Position newPosition)
        //{
        //    var oldPosition = Position;
        //    base.MoveTo(newPosition);

        //    int startRow = Color == Color.White ? 1 : 6;
        //    if (Math.Abs(newPosition.Y - oldPosition.Y) == 2)
        //    {
        //        CanBeCapturedEnPassant = true;
        //    }
        //    else
        //    {
        //        CanBeCapturedEnPassant = false;
        //    }
        //}
        public override void MoveTo(Position newPosition, bool isRealMove = false)
        {
            var oldPosition = Position;
            base.MoveTo(newPosition, isRealMove);

            int startRow = Color == Color.White ? 1 : 6;
            if (Math.Abs(newPosition.Y - oldPosition.Y) == 2)
            {
                CanBeCapturedEnPassant = true;
            }
            else
            {
                CanBeCapturedEnPassant = false;
            }
        }
    }
}
```

---

## FILE 24: Queen.cs

<a id='queencs'></a>

```csharp
﻿using SmartChess.Models.Chess.Enums;
using System.Collections.Generic;

namespace SmartChess.Models.Chess.Pieces
{
    public class Queen : ChessPiece
    {
        public override PieceType Type => PieceType.Queen;

        public Queen(Color color, Position position) : base(color, position)
        {
            //ImagePath = color == Color.White ? "/Resources/Images/Queen_W.png" : "/Resources/Images/Queen_B.png";
        }

        public override IEnumerable<Position> GetPossibleMoves(Board board)
        {
            var moves = new List<Position>();
            int[] dx = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dy = { -1, 0, 1, -1, 1, -1, 0, 1 };

            for (int i = 0; i < 8; i++)
            {
                int x = Position.X + dx[i];
                int y = Position.Y + dy[i];
                while (IsInBounds(new Position(x, y)))
                {
                    var currentPos = new Position(x, y);
                    var pieceAtPos = board[currentPos];
                    if (pieceAtPos == null)
                    {
                        moves.Add(currentPos);
                    }
                    else
                    {
                        if (pieceAtPos.Color != Color)
                        {
                            moves.Add(currentPos);
                        }
                        break; 
                    }
                    x += dx[i];
                    y += dy[i];
                }
            }
            return moves;
        }

        public override bool IsValidMove(Position newPosition, Board board)
        {
            return GetPossibleMoves(board).Contains(newPosition);
        }

        public override bool IsAttackingSquare(Position target, Board board)
        {
            return GetPossibleMoves(board).Contains(target);
        }
    }
}
```

---

## FILE 25: Rook.cs

<a id='rookcs'></a>

```csharp
﻿using SmartChess.Models.Chess.Enums;
using System.Collections.Generic;

namespace SmartChess.Models.Chess.Pieces
{
    public class Rook : ChessPiece
    {
        public override PieceType Type => PieceType.Rook;

        public Rook(Color color, Position position) : base(color, position)
        {
        }

        public override IEnumerable<Position> GetPossibleMoves(Board board)
        {
            var moves = new List<Position>();
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int x = Position.X + dx[i];
                int y = Position.Y + dy[i];
                while (IsInBounds(new Position(x, y)))
                {
                    var currentPos = new Position(x, y);
                    var pieceAtPos = board[currentPos];
                    if (pieceAtPos == null)
                    {
                        moves.Add(currentPos);
                    }
                    else
                    {
                        if (pieceAtPos.Color != Color)
                        {
                            moves.Add(currentPos);
                        }
                        break;
                    }
                    x += dx[i];
                    y += dy[i];
                }
            }
            return moves;
        }

        public override bool IsValidMove(Position newPosition, Board board)
        {
            return GetPossibleMoves(board).Contains(newPosition);
        }

        public override bool IsAttackingSquare(Position target, Board board)
        {
            // Ладья атакует по вертикали или горизонтали
            return (target.X == Position.X || target.Y == Position.Y) &&
                   IsValidMove(target, board);
        }
    }
}
```

---

## FILE 26: Position.cs

<a id='positioncs'></a>

```csharp
﻿namespace SmartChess.Models.Chess
{
    public struct Position
    {
        public int X { get; }
        public int Y { get; }

        public Position(int x, int y)
        {
            X = x;
            Y = y;
        }

        public static Position FromChessNotation(string notation)
        {
            char file = notation[0];
            char rank = notation[1];
            int x = file - 'a';
            int y = rank - '1';
            return new Position(x, y);
        }

        public string ToChessNotation()
        {
            return $"{(char)('a' + X)}{(char)('1' + Y)}";
        }

        public bool Equals(Position other) => X == other.X && Y == other.Y;
        public override bool Equals(object? obj) => obj is Position other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(X, Y);

        public static bool operator ==(Position left, Position right) => left.Equals(right);
        public static bool operator !=(Position left, Position right) => !left.Equals(right);
        public override string ToString() => ToChessNotation();
    }
}
```

---

## FILE 27: Game.cs

<a id='gamecs'></a>

```csharp
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartChess.Models;

namespace SmartChess.Models.Entities
{
    [Table("Games")]
    public class Game
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string InitialPosition { get; set; } = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

        public DateTime StartTime { get; set; } = DateTime.Now;
        public DateTime? EndTime { get; set; }

        [MaxLength(20)]
        public string Result { get; set; } = "InProgress";

        public int MoveCount { get; set; } = 0;

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
        public virtual ICollection<Move> Moves { get; set; } = new List<Move>();
    }
}
```

---

## FILE 28: Move.cs

<a id='movecs'></a>

```csharp
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartChess.Models;

namespace SmartChess.Models.Entities
{
    [Table("Moves")]
    public class Move
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int GameId { get; set; }

        public int MoveNumber { get; set; }

        [Required]
        [MaxLength(2)]
        public string FromPosition { get; set; } = null!;

        [Required]
        [MaxLength(2)]
        public string ToPosition { get; set; } = null!;

        [Required]
        [MaxLength(10)]
        public string PieceType { get; set; } = null!;

        [Required]
        [MaxLength(5)]
        public string Color { get; set; } = null!;

        [MaxLength(10)]
        public string? Promotion { get; set; }

        public bool IsCapture { get; set; }
        public bool IsCheck { get; set; }
        public bool IsCheckmate { get; set; }
        public string? CapturedPiece { get; set; }

        [ForeignKey("GameId")]
        public virtual Game Game { get; set; } = null!;
    }
}
```

---

## FILE 29: User.cs

<a id='usercs'></a>

```csharp
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartChess.Models;


namespace SmartChess.Models.Entities
{
    [Table("Users")]
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Login { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? LastLogin { get; set; }

        public virtual ICollection<Game> Games { get; set; } = new List<Game>();
    }
}
```

---

## FILE 30: BoolToVisibilityConverter.cs

<a id='booltovisibilityconvertercs'></a>

```csharp
﻿using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SmartChess.Resources.Converters
{
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibilityValue)
            {
                return visibilityValue == Visibility.Visible;
            }
            return false;
        }
    }
}
```

---

## FILE 31: BoolToVisibilityInvertedConverter.cs

<a id='booltovisibilityinvertedconvertercs'></a>

```csharp
﻿using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace SmartChess.Resources.Converters
{
    public class BoolToVisibilityInvertedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? Visibility.Collapsed : Visibility.Visible;
            }
            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibilityValue)
            {
                return visibilityValue == Visibility.Collapsed;
            }
            return true;
        }
    }
}
```

---

## FILE 32: DurationConverter.cs

<a id='durationconvertercs'></a>

```csharp
﻿using System;
using System.Globalization;
using System.Windows.Data;

namespace SmartChess.Resources.Converters
{
    public class DurationConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime endTime)
            {
                var startTime = DateTime.Now.AddHours(-1);
                var duration = endTime - startTime;
                return $"{duration.Minutes} мин {duration.Seconds} сек";
            }
            return "Не завершена";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
```

---

## FILE 33: PieceTypeToImageConverter.cs

<a id='piecetypetoimageconvertercs'></a>

```csharp
﻿using SmartChess.Models.Chess;
using SmartChess.Models.Chess.Enums;
using System;
using System.Globalization;
using System.Windows.Data;

namespace SmartChess.Resources.Converters
{
    public class PieceTypeToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ChessPiece piece)
            {
                // Возвращает путь к изображению из свойства ImagePath фигуры
                return piece.ImagePath;
            }
            // Возвращаем путь к пустой клетке или null
            return null; // Или путь к изображению "пустой" клетки, если такое есть
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
```

---

## FILE 34: StringToImageSourceConverter.cs

<a id='stringtoimagesourceconvertercs'></a>

```csharp
﻿using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace SmartChess.Resources.Converters
{
    public class StringToImageSourceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string path && !string.IsNullOrEmpty(path))
            {
                try
                {
                    return new BitmapImage(new Uri(path, UriKind.RelativeOrAbsolute));
                }
                catch
                {
                    return null;
                }
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
```

---

## FILE 35: GlobalStyles.xaml

<a id='globalstylesxaml'></a>

```xml
﻿<!-- Resources/Styles/GlobalStyles.xaml -->
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">

    <!-- Пример: Общий стиль для всех Button -->
    <Style x:Key="ModernButtonStyle" TargetType="Button">
        <Setter Property="Background" Value="#4CAF50"/>
        <Setter Property="Foreground" Value="White"/>
        <Setter Property="FontWeight" Value="Bold"/>
        <Setter Property="Padding" Value="10,5"/>
        <Setter Property="Margin" Value="5"/>
        <Setter Property="Template">
            <Setter.Value>
                <ControlTemplate TargetType="Button">
                    <Border Background="{TemplateBinding Background}"
                            CornerRadius="5"
                            Padding="{TemplateBinding Padding}">
                        <ContentPresenter HorizontalAlignment="Center" VerticalAlignment="Center"/>
                    </Border>
                    <ControlTemplate.Triggers>
                        <Trigger Property="IsMouseOver" Value="True">
                            <Setter Property="Background" Value="#45A049"/>
                        </Trigger>
                        <Trigger Property="IsPressed" Value="True">
                            <Setter Property="Background" Value="#3D8B40"/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <!-- Пример: Общий стиль для всех TextBlock -->
    <Style x:Key="ModernTextStyle" TargetType="TextBlock">
        <Setter Property="FontFamily" Value="Segoe UI"/>
        <Setter Property="FontSize" Value="14"/>
        <Setter Property="Foreground" Value="#333333"/>
    </Style>

    <!-- Пример: Кисть для общего цвета фона -->
    <SolidColorBrush x:Key="AppBackgroundColor" Color="#F5F5F5"/>

    <!-- Или стиль без x:Key, который применяется ко ВСЕМ элементам указанного типа -->
    <Style TargetType="Button">
        <Setter Property="FontFamily" Value="Arial"/>
        <Setter Property="FontSize" Value="12"/>
    </Style>
    <DropShadowEffect x:Key="ShadowEffect" 
                  ShadowDepth="2" 
                  BlurRadius="10" 
                  Color="#33000000"
                  Opacity="0.3"/>

</ResourceDictionary>
```

---

## FILE 36: AuthService.cs

<a id='authservicecs'></a>

```csharp
﻿using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using SmartChess.Models.Entities;
using System.Threading.Tasks;

namespace SmartChess.Services
{
    public class AuthService
    {
        private readonly DatabaseService _databaseService;
        private readonly IConfiguration _configuration;

        public AuthService(DatabaseService databaseService, IConfiguration configuration)
        {
            _databaseService = databaseService;
            _configuration = configuration;
        }

        public async Task<bool> RegisterUserAsync(string login, string password)
        {
            var existingUser = await _databaseService.GetUserByLoginAsync(login);
            System.Diagnostics.Trace.WriteLine($"Existing user: {existingUser != null}");
            if (existingUser != null)
            {
                System.Diagnostics.Trace.WriteLine($"=== REGISTER ATTEMPT: {login} ===");
                return false;
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
            var newUser = new User
            {
                Login = login,
                PasswordHash = hashedPassword
            };

            await _databaseService.CreateUserAsync(newUser);
            System.Diagnostics.Trace.WriteLine("USER CREATED SUCCESSFULLY - RETURNING TRUE");
            return true;
        }

        public async Task<User?> AuthenticateUserAsync(string login, string password)
        {
            var user = await _databaseService.GetUserByLoginAsync(login);
            System.Diagnostics.Trace.WriteLine($"=== LOGIN ATTEMPT: {login} ===");
            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                user.LastLogin = System.DateTime.Now;
                System.Diagnostics.Trace.WriteLine("PASSWORD CORRECT - RETURNING USER");
                return user;
            }
            System.Diagnostics.Trace.WriteLine("AUTH FAILED - RETURNING NULL");
            return null;
        }
    }
}
```

---

## FILE 37: ChessEngine.cs

<a id='chessenginecs'></a>

```csharp
﻿using SmartChess.Models.Chess;
using SmartChess.Models.Chess.Enums;
using SmartChess.Models.Chess.Pieces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartChess.Services
{
    public class ChessEngine : IChessEngine
    {
        public Board CurrentBoard { get; private set; } = new Board();
        public Color CurrentPlayer { get; private set; } = Color.White;
        public GameState GameState { get; private set; } = GameState.InProgress;

        public void InitializeGame()
        {
            CurrentBoard.InitializeStandardPosition();
            CurrentPlayer = Color.White;
            GameState = GameState.InProgress;
        }

        public async Task<bool> MakeMoveAsync(Position from, Position to)
        {
            System.Diagnostics.Trace.WriteLine($"=== CHESS ENGINE MOVE: {from} -> {to} ===");

            var piece = CurrentBoard[from];
            if (piece == null)
            {
                System.Diagnostics.Trace.WriteLine("=== ERROR: No piece at from position ===");
                return false;
            }

            if (piece.Color != CurrentPlayer)
            {
                System.Diagnostics.Trace.WriteLine($"=== ERROR: Wrong color. Piece: {piece.Color}, Current: {CurrentPlayer} ===");
                return false;
            }

            if (!piece.IsValidMove(to, CurrentBoard))
            {
                System.Diagnostics.Trace.WriteLine("=== ERROR: Invalid move ===");
                return false;
            }

            System.Diagnostics.Trace.WriteLine("=== MOVE VALID - EXECUTING ===");

            // Проверяем, является ли ход рокировкой
            if (piece.Type == PieceType.King && Math.Abs(from.X - to.X) == 2)
            {
                return await PerformCastlingAsync(from, to);
            }

            // Обычный ход
            var capturedPiece = CurrentBoard[to];
            CurrentBoard[to] = piece;
            CurrentBoard[from] = null;
            piece.MoveTo(to, true); // isRealMove = true

            // !!! ИСПРАВЛЕНО: ПРОВЕРЯЕМ ШАХ ПОСЛЕ ХОДА (но НЕ меняем CurrentPlayer здесь) !!!
            bool inCheck = CurrentBoard.IsInCheck(CurrentPlayer);
            if (inCheck)
            {
                System.Diagnostics.Trace.WriteLine("=== ERROR: Move puts king in check ===");
                CurrentBoard[from] = piece;
                CurrentBoard[to] = capturedPiece;
                piece.MoveTo(from);
                return false;
            }

            // !!! ИСПРАВЛЕНО: ТЕПЕРЬ МЕНЯЕМ ИГРОКА !!!
            CurrentPlayer = CurrentPlayer == Color.White ? Color.Black : Color.White;
            System.Diagnostics.Trace.WriteLine($"=== MOVE SUCCESS! New player: {CurrentPlayer} ===");

            // Обновление состояния игры
            UpdateGameState();

            return true;
        }
        private void UpdateGameState()
        {
            // Проверяем шах, мат и пат для ТЕКУЩЕГО игрока (того, кто должен ходить)
            if (CurrentBoard.IsCheckmate(CurrentPlayer))
            {
                GameState = GameState.Checkmate;
            }
            else if (CurrentBoard.IsStalemate(CurrentPlayer))
            {
                GameState = GameState.Stalemate;
            }
            else if (CurrentBoard.IsInCheck(CurrentPlayer))
            {
                GameState = GameState.Check;
            }
            else
            {
                GameState = GameState.InProgress;
            }
        }
        private async Task<bool> PerformCastlingAsync(Position kingFrom, Position kingTo)
        {
            System.Diagnostics.Trace.WriteLine($"=== PERFORMING CASTLING: {kingFrom} -> {kingTo} ===");

            var king = CurrentBoard[kingFrom] as King;
            if (king == null) return false;

            int kingRow = king.Color == Color.White ? 0 : 7;
            Position rookFrom, rookTo;

            if (kingTo.X == 6) // Короткая рокировка (правая)
            {
                rookFrom = new Position(7, kingRow);
                rookTo = new Position(5, kingRow);
            }
            else if (kingTo.X == 2) // Длинная рокировка (левая)
            {
                rookFrom = new Position(0, kingRow);
                rookTo = new Position(3, kingRow);
            }
            else
            {
                System.Diagnostics.Trace.WriteLine($"=== ERROR: Invalid castling move to {kingTo} ===");
                return false;
            }

            // Выполняем рокировку
            CurrentBoard.PerformCastling(kingFrom, kingTo, rookFrom, rookTo);

            // !!! ИСПРАВЛЕНО: МЕНЯЕМ ИГРОКА ПОСЛЕ РОКИРОВКИ !!!
            CurrentPlayer = CurrentPlayer == Color.White ? Color.Black : Color.White;
            System.Diagnostics.Trace.WriteLine($"=== CASTLING SUCCESS! New player: {CurrentPlayer} ===");

            // Обновление состояния игры
            UpdateGameState();

            return true;
        }

        public async Task<List<Position>> GetPossibleMovesAsync(Position position)
        {
            var piece = CurrentBoard[position];
            if (piece == null || piece.Color != CurrentPlayer)
            {
                return new List<Position>();
            }

            var possibleMoves = piece.GetPossibleMoves(CurrentBoard);
            var filteredMoves = new List<Position>();

            foreach (var move in possibleMoves)
            {
                // Для рокировки проверяем особые условия
                if (piece.Type == PieceType.King && Math.Abs(position.X - move.X) == 2)
                {
                    // Рокировка - проверяем, не находится ли король под шахом
                    if (!CurrentBoard.IsInCheck(CurrentPlayer))
                    {
                        // Дополнительная проверка для рокировки
                        int kingRow = piece.Color == Color.White ? 0 : 7;

                        if (move.X == 6) // Короткая рокировка
                        {
                            // Проверяем, что клетки между королем и ладьей пусты
                            if (CurrentBoard[5, kingRow] == null && CurrentBoard[6, kingRow] == null)
                            {
                                filteredMoves.Add(move);
                            }
                        }
                        else if (move.X == 2) // Длинная рокировка
                        {
                            // Проверяем, что клетки между королем и ладьей пусты
                            if (CurrentBoard[1, kingRow] == null &&
                                CurrentBoard[2, kingRow] == null &&
                                CurrentBoard[3, kingRow] == null)
                            {
                                filteredMoves.Add(move);
                            }
                        }
                    }
                }
                else
                {
                    // Обычные ходы
                    var capturedPiece = CurrentBoard[move];
                    CurrentBoard[move] = piece;
                    CurrentBoard[piece.Position] = null;
                    piece.MoveTo(move);

                    if (!CurrentBoard.IsInCheck(CurrentPlayer))
                    {
                        filteredMoves.Add(move);
                    }

                    CurrentBoard[piece.Position] = piece;
                    piece.MoveTo(position);
                    CurrentBoard[move] = capturedPiece;
                }
            }

            return filteredMoves;
        }

        public async Task<GameState> GetGameStateAsync()
        {
            return GameState;
        }

        public async Task<Board> GetCurrentBoardStateAsync()
        {
            return CurrentBoard;
        }
    }
}
```

---

## FILE 38: DatabaseService.cs

<a id='databaseservicecs'></a>

```csharp
﻿using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SmartChess.Data;
using SmartChess.Data.Repository;
using SmartChess.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartChess.Services
{
    public class DatabaseService
    {
        private readonly AppDbContext _context;
        private readonly IUserRepository _userRepository;
        private readonly IGameRepository _gameRepository;
        private readonly IMoveRepository _moveRepository;

        public DatabaseService(AppDbContext context, IUserRepository userRepository, IGameRepository gameRepository, IMoveRepository moveRepository)
        {
            _context = context;
            _userRepository = userRepository;
            _gameRepository = gameRepository;
            _moveRepository = moveRepository;
        }

        // --- Добавленный метод ---
        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetUserByIdAsync(id);
        }
        // --- Конец добавленного метода ---

        public async Task<User?> GetUserByLoginAsync(string login)
        {
            return await _userRepository.GetUserByLoginAsync(login);
        }

        public async Task<User> CreateUserAsync(User user)
        {
            return await _userRepository.CreateUserAsync(user);
        }

        public async Task<Game> CreateGameAsync(Game game)
        {
            return await _gameRepository.CreateGameAsync(game);
        }

        public async Task<Game?> GetGameByIdAsync(int id)
        {
            return await _gameRepository.GetGameByIdAsync(id);
        }

        public async Task<List<Game>> GetGamesByUserIdAsync(int userId)
        {
            return await _gameRepository.GetGamesByUserIdAsync(userId);
        }

        public async Task<Move> CreateMoveAsync(Move move)
        {
            return await _moveRepository.CreateMoveAsync(move);
        }

        public async Task<List<Move>> GetMovesByGameIdAsync(int gameId)
        {
            return await _moveRepository.GetMovesByGameIdAsync(gameId);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
```

---

## FILE 39: GameSessionService.cs

<a id='gamesessionservicecs'></a>

```csharp
﻿using SmartChess.Models.Chess;
using SmartChess.Models.Chess.Enums;
using SmartChess.Models.Entities;
using System;
using System.Threading.Tasks;

namespace SmartChess.Services
{
    public class GameSessionService
    {
        public Board CurrentBoard { get; private set; } = new Board();
        public Models.Chess.Enums.Color CurrentPlayer { get; private set; } = Models.Chess.Enums.Color.White;
        public Models.Chess.Enums.GameState GameState { get; private set; } = Models.Chess.Enums.GameState.InProgress;

        private readonly IChessEngine _chessEngine;
        private readonly DatabaseService _databaseService;
        private User? _currentUser;
        private Game? _currentGame;

        public GameSessionService(IChessEngine chessEngine, DatabaseService databaseService)
        {
            _chessEngine = chessEngine;
            _databaseService = databaseService;
        }

        public async Task InitializeGame()
        {
            _chessEngine.InitializeGame();
            CurrentBoard = _chessEngine.CurrentBoard;
            CurrentPlayer = _chessEngine.CurrentPlayer;
            GameState = _chessEngine.GameState;

            if (_currentUser != null)
            {
                _currentGame = new Game { UserId = _currentUser.Id };
                _currentGame = await _databaseService.CreateGameAsync(_currentGame);
            }
        }

        public async Task StartNewGameAsync(User user)
        {
            _currentUser = user;

            // Завершаем предыдущую игру, если есть
            if (_currentGame != null && _currentGame.Result == "В процессе")
            {
                _currentGame.EndTime = DateTime.Now;
                _currentGame.Result = "Прервана";
                await _databaseService.SaveChangesAsync();
            }

            // Создаем новую игру в БД
            _currentGame = new Game
            {
                UserId = user.Id,
                StartTime = DateTime.Now,
                Result = "В процессе",
                MoveCount = 0
            };
            _currentGame = await _databaseService.CreateGameAsync(_currentGame);

            await InitializeGame();
        }

        // FILE 39: GameSessionService.cs - ИСПРАВЬТЕ метод MakeMoveAsync

        public async Task<bool> MakeMoveAsync(Position from, Position to)
        {
            System.Diagnostics.Trace.WriteLine($"=== GAME SESSION MAKE MOVE: {from} -> {to} ===");

            // Вызов метода из ChessEngine
            bool moveSuccess = await _chessEngine.MakeMoveAsync(from, to);
            System.Diagnostics.Trace.WriteLine($"ChessEngine move success: {moveSuccess}");

            if (moveSuccess)
            {
                // !!! ИСПРАВЛЕНО: ОБНОВЛЯЕМ состояние из ChessEngine (но НЕ меняем CurrentPlayer дважды) !!!
                CurrentBoard = _chessEngine.CurrentBoard;
                CurrentPlayer = _chessEngine.CurrentPlayer;  // ChessEngine уже сменил игрока
                GameState = _chessEngine.GameState;

                System.Diagnostics.Trace.WriteLine($"=== MOVE SUCCESS IN SESSION! CurrentPlayer: {CurrentPlayer} ===");

                // Запись хода в БД (если есть текущая игра)
                if (_currentGame != null && _currentUser != null)
                {
                    // Обновляем счетчик ходов
                    _currentGame.MoveCount++;

                    // Сохраняем ход в БД
                    var pieceAtDestination = _chessEngine.CurrentBoard[to];
                    var move = new Move
                    {
                        GameId = _currentGame.Id,
                        MoveNumber = _currentGame.MoveCount,
                        FromPosition = from.ToChessNotation(),
                        ToPosition = to.ToChessNotation(),
                        PieceType = pieceAtDestination?.Type.ToString() ?? "",
                        // !!! ИСПРАВЛЕНО: Цвет фигуры, которая сходила (противоположный CurrentPlayer) !!!
                        Color = (CurrentPlayer == Models.Chess.Enums.Color.White ?
                                Models.Chess.Enums.Color.Black :
                                Models.Chess.Enums.Color.White).ToString(),
                        IsCheck = _chessEngine.GameState == GameState.Check,
                        IsCheckmate = _chessEngine.GameState == GameState.Checkmate
                    };

                    await _databaseService.CreateMoveAsync(move);

                    // Если игра завершена, обновляем запись в БД
                    if (GameState != Models.Chess.Enums.GameState.InProgress &&
                        GameState != Models.Chess.Enums.GameState.Check)
                    {
                        _currentGame.EndTime = DateTime.Now;
                        _currentGame.Result = GameState switch
                        {
                            Models.Chess.Enums.GameState.Checkmate =>
                                CurrentPlayer == Models.Chess.Enums.Color.White ? "Победа черных" : "Победа белых",
                            Models.Chess.Enums.GameState.Stalemate => "Ничья",
                            Models.Chess.Enums.GameState.Draw => "Ничья",
                            _ => _currentGame.Result
                        };

                        await _databaseService.SaveChangesAsync();
                    }
                }
            }
            else
            {
                System.Diagnostics.Trace.WriteLine("=== MOVE FAILED IN SESSION ===");
            }

            return moveSuccess;
        }

        public async Task<Models.Chess.Enums.GameState> GetGameStateAsync()
        {
            return await _chessEngine.GetGameStateAsync();
        }
    }
}
```

---

## FILE 40: IChessEngine.cs

<a id='ichessenginecs'></a>

```csharp
﻿using SmartChess.Models.Chess;
using SmartChess.Models.Chess.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartChess.Services
{
    public interface IChessEngine
    {
        Board CurrentBoard { get; }
        Color CurrentPlayer { get; }
        GameState GameState { get; }

        void InitializeGame();
        Task<bool> MakeMoveAsync(Position from, Position to);
        Task<List<Position>> GetPossibleMovesAsync(Position position);
        Task<GameState> GetGameStateAsync();
        Task<Board> GetCurrentBoardStateAsync();
    }
}
```

---

## FILE 41: SmartChess.csproj

<a id='smartchesscsproj'></a>

```xml
﻿<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <UseWPF>true</UseWPF>
    <AssemblyName>SmartChess</AssemblyName>
    <RootNamespace>SmartChess</RootNamespace>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="Microsoft.Extensions.Hosting" Version="8.0.0" />
    <PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
  </ItemGroup>

  <ItemGroup>
    <None Remove="Resources\Images\Bishop_B.png" />
    <None Remove="Resources\Images\Bishop_W.png" />
    <None Remove="Resources\Images\King_B.png" />
    <None Remove="Resources\Images\King_W.png" />
    <None Remove="Resources\Images\Knight_B.png" />
    <None Remove="Resources\Images\Knight_W.png" />
    <None Remove="Resources\Images\Pawn_B.png" />
    <None Remove="Resources\Images\Pawn_W.png" />
    <None Remove="Resources\Images\Queen_B.png" />
    <None Remove="Resources\Images\Queen_W.png" />
    <None Remove="Resources\Images\Rook_B.png" />
    <None Remove="Resources\Images\Rook_W.png" />
  </ItemGroup>

  <ItemGroup>
    <Resource Include="Resources\Images\Bishop_B.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
    <Resource Include="Resources\Images\Bishop_W.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
    <Resource Include="Resources\Images\King_B.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
    <Resource Include="Resources\Images\King_W.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
    <Resource Include="Resources\Images\Knight_B.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
    <Resource Include="Resources\Images\Knight_W.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
    <Resource Include="Resources\Images\Pawn_B.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
    <Resource Include="Resources\Images\Pawn_W.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
    <Resource Include="Resources\Images\Queen_B.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
    <Resource Include="Resources\Images\Queen_W.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
    <Resource Include="Resources\Images\Rook_B.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
    <Resource Include="Resources\Images\Rook_W.png">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </Resource>
  </ItemGroup>

  <ItemGroup>
    <Folder Include="Data\Migrations\" />
  </ItemGroup>

</Project>
```

---

## FILE 42: ChessNotationConverter.cs

<a id='chessnotationconvertercs'></a>

```csharp
﻿using SmartChess.Models.Chess;
using System;

namespace SmartChess.Utilities
{
    public static class ChessNotationConverter
    {
        public static Position FromChessNotation(string notation)
        {
            if (string.IsNullOrEmpty(notation) || notation.Length != 2)
                throw new ArgumentException("Invalid chess notation string.", nameof(notation));

            char file = notation[0];
            char rank = notation[1];

            if (file < 'a' || file > 'h' || rank < '1' || rank > '8')
                throw new ArgumentException("Invalid chess notation characters.", nameof(notation));

            int x = file - 'a';
            int y = rank - '1';
            return new Position(x, y);
        }

        public static string ToChessNotation(Position position)
        {
            if (position.X < 0 || position.X > 7 || position.Y < 0 || position.Y > 7)
                throw new InvalidOperationException("Position is out of board bounds (0-7).");
            return $"{(char)('a' + position.X)}{(char)('1' + position.Y)}";
        }
    }
}
```

---

## FILE 43: Config.cs

<a id='configcs'></a>

```csharp
﻿using Microsoft.Extensions.Configuration;

namespace SmartChess.Utilities
{
    public static class Config
    {
        private static IConfiguration? _configuration;

        public static void Initialize(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public static string GetConnectionString()
        {
            return _configuration?.GetConnectionString("DefaultConnection") ?? "Server=(localdb)\\mssqllocaldb;Database=SmartChessDB;Trusted_Connection=true;MultipleActiveResultSets=true";
        }
    }
}
```

---

## FILE 44: Extensions.cs

<a id='extensionscs'></a>

```csharp
﻿using SmartChess.Models.Chess;
using SmartChess.Models.Chess.Enums;

namespace SmartChess.Utilities
{
    public static class Extensions
    {
        public static Color ColorAt(this Board board, Position pos)
        {
            var piece = board[pos];
            return piece?.Color ?? default;
        }

        public static bool IsInCheck(this Board board, Color color)
        {
            return board.IsInCheck(color);
        }

        public static bool IsCheckmate(this Board board, Color color)
        {
            return board.IsCheckmate(color);
        }

        public static bool IsStalemate(this Board board, Color color)
        {
            return board.IsStalemate(color);
        }
    }
}
```

---

## FILE 45: PasswordBoxAssistant.cs

<a id='passwordboxassistantcs'></a>

```csharp
﻿// Utilities/PasswordBoxAssistant.cs
using System.Windows;
using System.Windows.Controls;

namespace SmartChess.Utilities
{
    public static class PasswordBoxAssistant
    {
        public static readonly DependencyProperty BoundPasswordProperty =
            DependencyProperty.RegisterAttached("BoundPassword", typeof(string), typeof(PasswordBoxAssistant),
            new PropertyMetadata(string.Empty, OnBoundPasswordChanged));

        private static readonly DependencyProperty UpdatingPasswordProperty =
            DependencyProperty.RegisterAttached("UpdatingPassword", typeof(bool), typeof(PasswordBoxAssistant),
            new PropertyMetadata(false));

        public static string GetBoundPassword(PasswordBox passwordBox)
        {
            return (string)passwordBox.GetValue(BoundPasswordProperty);
        }

        public static void SetBoundPassword(PasswordBox passwordBox, string value)
        {
            passwordBox.SetValue(BoundPasswordProperty, value);
        }

        private static bool GetUpdatingPassword(PasswordBox passwordBox)
        {
            return (bool)passwordBox.GetValue(UpdatingPasswordProperty);
        }

        private static void SetUpdatingPassword(PasswordBox passwordBox, bool value)
        {
            passwordBox.SetValue(UpdatingPasswordProperty, value);
        }

        private static void OnBoundPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is PasswordBox passwordBox)
            {
                // Если мы уже обновляем пароль из кода, выходим чтобы избежать цикла
                if (GetUpdatingPassword(passwordBox))
                    return;

                // Отписываемся от события чтобы избежать рекурсии
                passwordBox.PasswordChanged -= HandlePasswordChanged;

                // Устанавливаем новый пароль
                passwordBox.Password = e.NewValue?.ToString() ?? string.Empty;

                // Снова подписываемся на событие
                passwordBox.PasswordChanged += HandlePasswordChanged;
            }
        }

        private static void HandlePasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox passwordBox)
            {
                // Устанавливаем флаг что мы обновляем пароль из UI
                SetUpdatingPassword(passwordBox, true);

                try
                {
                    // Обновляем BoundPassword свойство
                    SetBoundPassword(passwordBox, passwordBox.Password);
                }
                finally
                {
                    // Снимаем флаг
                    SetUpdatingPassword(passwordBox, false);
                }
            }
        }
    }
}
```

---

## FILE 46: Validator.cs

<a id='validatorcs'></a>

```csharp
﻿using System;

namespace SmartChess.Utilities
{
    public static class Validator
    {
        public static bool IsValidLogin(string login)
        {
            return !string.IsNullOrWhiteSpace(login) && login.Length >= 3 && login.Length <= 50;
        }

        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
        }

        public static bool ArePasswordsEqual(string password, string confirmPassword)
        {
            return password == confirmPassword;
        }
    }
}
```

---

## FILE 47: AuthViewModel.cs

<a id='authviewmodelcs'></a>

```csharp
﻿using SmartChess.Commands; // RelayCommand
using SmartChess.Models.Entities;
using SmartChess.Services;
using SmartChess.Utilities;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input; // Добавлено, если используется CommandManager

namespace SmartChess.ViewModels
{
    public class AuthViewModel : INotifyPropertyChanged
    {
        // УБРАНО: private readonly MainViewModel _mainViewModel;
        private readonly AuthService _authService; // Предполагается, что инжектится
        private string _login = "";
        private string _password = "";
        private string _confirmPassword = "";
        private string _message = "";
        private bool _isRegisterMode = false;

        // ИЗМЕНЁН конструктор - убран MainViewModel
        public AuthViewModel(AuthService authService) // Принимаем только AuthService
        {
            _authService = authService;

            // ДОБАВЛЕНО: Инициализация команд в конструкторе
            RegisterCommand = new RelayCommand(RegisterCommandExecute);
            LoginCommand = new RelayCommand(LoginCommandExecute);
            NavigateToRegisterCommand = new RelayCommand(NavigateToRegister);
            NavigateToLoginCommand = new RelayCommand(NavigateToLogin);
        }

        public string Login
        {
            get => _login;
            set
            {
                System.Diagnostics.Trace.WriteLine($"Setting Login to: '{value}'");
                _login = value;
                OnPropertyChanged(nameof(Login));
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                System.Diagnostics.Trace.WriteLine($"=== PASSWORD SETTER CALLED - length: {value?.Length} ===");
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                System.Diagnostics.Trace.WriteLine($"=== CONFIRM PASSWORD SETTER CALLED - length: {value?.Length} ===");
                _confirmPassword = value;
                OnPropertyChanged(nameof(ConfirmPassword));
            }
        }

        public string Message
        {
            get => _message;
            set
            {
                System.Diagnostics.Trace.WriteLine($"message DataContext:  (length: {value?.Length})");
                _message = value;
                OnPropertyChanged(nameof(Message));
            }
        }

        public bool HasMessage => !string.IsNullOrEmpty(Message);

        public bool IsRegisterMode
        {
            get => _isRegisterMode;
            set
            {
                System.Diagnostics.Trace.WriteLine($"VALUE isrigistermode DataContext:  (length: {value}) ");
                _isRegisterMode = value;
                OnPropertyChanged(nameof(IsRegisterMode));
                CommandManager.InvalidateRequerySuggested(); // Пересчитываем CanExecute для команд
            }
        }

        // --- ИСПРАВЛЕННЫЕ КОМАНДЫ: объявлены как свойства с инициализацией в конструкторе ---
        public RelayCommand RegisterCommand { get; }
        public RelayCommand LoginCommand { get; }
        public RelayCommand NavigateToRegisterCommand { get; }
        public RelayCommand NavigateToLoginCommand { get; }

        // --- Методы Execute: НЕ принимают object ---
        private async void RegisterCommandExecute() // Убран object parameter
        {
            System.Diagnostics.Trace.WriteLine("=== REGISTER COMMAND EXECUTED ===");
            System.Diagnostics.Trace.WriteLine($"DEBUG - Login: '{Login}'");
            System.Diagnostics.Trace.WriteLine($"DEBUG - Password: '{(string.IsNullOrEmpty(Password) ? "EMPTY" : "***" + Password.Length + " chars")}'");
            System.Diagnostics.Trace.WriteLine($"DEBUG - Password length: {Password?.Length}");
            System.Diagnostics.Trace.WriteLine($"DEBUG - ConfirmPassword: '{(string.IsNullOrEmpty(ConfirmPassword) ? "EMPTY" : "***" + ConfirmPassword.Length + " chars")}'");
            System.Diagnostics.Trace.WriteLine($"DEBUG - ConfirmPassword length: {ConfirmPassword?.Length}");

            if (!Validator.IsValidLogin(Login))
            {
                System.Diagnostics.Trace.WriteLine("VALIDATION FAILED: Invalid login");
                Message = "Логин должен быть от 3 до 50 символов.";
                return;
            }

            if (!Validator.IsValidPassword(Password))
            {
                System.Diagnostics.Trace.WriteLine($"VALIDATION FAILED: Invalid password - Length: {Password?.Length}");
                Message = "Пароль должен быть не менее 6 символов.";
                return;
            }

            if (!Validator.ArePasswordsEqual(Password, ConfirmPassword))
            {
                System.Diagnostics.Trace.WriteLine("VALIDATION FAILED: Passwords don't match");
                Message = "Пароли не совпадают.";
                return;
            }
            System.Diagnostics.Trace.WriteLine("VALIDATION PASSED - CALLING AUTH SERVICE");
            try
            {
                bool success = await _authService.RegisterUserAsync(Login, Password);
                System.Diagnostics.Trace.WriteLine($"AUTH SERVICE RESULT: {success}");
                if (success)
                {
                    Message = "Регистрация успешна!";
                    // NavigateToLoginCommand.Execute(null); // Нельзя вызвать так, потому что NavigateToLogin ожидает RelayCommand без параметров
                    NavigateToLogin(); // Вызовем метод напрямую
                }
                else
                {
                    Message = "Пользователь с таким логином уже существует.";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine($"AUTH SERVICE ERROR: {ex.Message}");
                Message = $"Ошибка регистрации: {ex.Message}";
            }
        }

        // --- Методы Execute: НЕ принимают object ---
        private async void LoginCommandExecute() // Убран object parameter
        {
            System.Diagnostics.Trace.WriteLine("=== LOGIN COMMAND EXECUTED ===");
            System.Diagnostics.Trace.WriteLine($"DEBUG - Login: '{Login}'");
            System.Diagnostics.Trace.WriteLine($"DEBUG - Password: '{(string.IsNullOrEmpty(Password) ? "EMPTY" : "***" + Password.Length + " chars")}'");
            System.Diagnostics.Trace.WriteLine($"DEBUG - Password length: {Password?.Length}");

            if (!Validator.IsValidLogin(Login))
            {
                Message = "Логин должен быть от 3 до 50 символов.";
                return;
            }

            if (!Validator.IsValidPassword(Password))
            {
                Message = "Пароль должен быть не менее 6 символов.";
                return;
            }

            var user = await _authService.AuthenticateUserAsync(Login, Password);
            if (user != null)
            {
                // Уведомляем MainViewModel об успешном входе через событие (если MainViewModel подписан)
                OnLoginSuccess(user);
            }
            else
            {
                Message = "Неверный логин или пароль.";
            }
        }

        // --- Методы Execute для навигации: НЕ принимают object ---
        private void NavigateToRegister() // Убран object parameter
        {
            IsRegisterMode = true;
        }

        private void NavigateToLogin() // Убран object parameter
        {
            IsRegisterMode = false;
        }

        // --- СОБЫТИЯ для уведомления MainViewModel (если MainViewModel подписан) ---
        public event Action<User>? LoginSuccess;
        public event Action? RegistrationSuccess;

        protected virtual void OnLoginSuccess(User user) => LoginSuccess?.Invoke(user);
        protected virtual void OnRegistrationSuccess() => RegistrationSuccess?.Invoke();
        // --- КОНЕЦ СОБЫТИЙ ---

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
```

---

## FILE 48: ChessSquareViewModel.cs

<a id='chesssquareviewmodelcs'></a>

```csharp
﻿//// Models/Chess/ChessSquareViewModel.cs
//using System.Windows.Media;
//using SmartChess.Models.Chess;

//namespace SmartChess.Models.Chess
//{
//    public class ChessSquareViewModel
//    {
//        public Position Position { get; set; }
//        public ChessPiece? Piece { get; set; }
//        public Brush BackgroundColor { get; set; }
//        //public string? PieceImagePath => Piece?.ImagePath;
//        public string? PieceImagePath
//        {
//            get
//            {
//                var path = Piece?.ImagePath;
//                System.Diagnostics.Trace.WriteLine($"=== IMAGE PATH for {Position}: {path} ===");
//                return path;
//            }
//        }
//    }
//}
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace SmartChess.Models.Chess
{
    public class ChessSquareViewModel : INotifyPropertyChanged
    {
        private Position _position;
        private ChessPiece? _piece;
        private Brush _backgroundColor;

        public Position Position
        {
            get => _position;
            set
            {
                _position = value;
                OnPropertyChanged();
            }
        }

        public ChessPiece? Piece
        {
            get => _piece;
            set
            {
                _piece = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PieceImagePath)); // Уведомляем об изменении ImagePath
            }
        }

        public Brush BackgroundColor
        {
            get => _backgroundColor;
            set
            {
                _backgroundColor = value;
                OnPropertyChanged();
            }
        }

        public string? PieceImagePath
        {
            get
            {
                var path = Piece?.ImagePath;
                System.Diagnostics.Trace.WriteLine($"=== IMAGE PATH for {Position}: {path} ===");
                return path;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
```

---

## FILE 49: GameViewModel.cs

<a id='gameviewmodelcs'></a>

```csharp
﻿using SmartChess.Commands;
using SmartChess.Models.Chess;
using SmartChess.Models.Chess.Enums;
using SmartChess.Models.Chess.Pieces;
using SmartChess.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows;

namespace SmartChess.ViewModels
{
    public class GameViewModel : INotifyPropertyChanged
    {
        private readonly GameSessionService _gameSessionService;
        private Board _currentBoard = new Board();
        private Models.Chess.Enums.Color _currentPlayer = Models.Chess.Enums.Color.White;
        private Models.Chess.Enums.GameState _gameState = Models.Chess.Enums.GameState.InProgress;
        private string _statusMessage = "Игра началась! Ход белых.";
        private Position? _selectedPosition;
        private Position? _pendingPromotionPosition;
        private Pawn? _pawnToPromote;
        private Window? _promotionWindow;

        public ObservableCollection<ChessSquareViewModel> BoardSquares { get; } = new ObservableCollection<ChessSquareViewModel>();
        public RelayCommand<Position> SelectPieceCommand { get; }
        public RelayCommand<Position> MovePieceCommand { get; }

        // УБИРАЕМ команды навигации из GameViewModel
        // public RelayCommand NavigateToHistoryCommand { get; }
        // public RelayCommand NavigateToProfileCommand { get; }

        // События для навигации
        public event Action? NavigateToHistoryRequested;
        public event Action? NavigateToProfileRequested;

        // ИЗМЕНЯЕМ конструктор - убираем MainViewModel
        public GameViewModel(GameSessionService gameSessionService)
        {
            _gameSessionService = gameSessionService;

            SelectPieceCommand = new RelayCommand<Position>(SelectPiece);
            MovePieceCommand = new RelayCommand<Position>(async (position) => await MovePiece(position));

            // Убираем зависимости от MainViewModel
            // NavigateToHistoryCommand = new RelayCommand(() => _mainViewModel.NavigateToHistoryCommand.Execute(null));
            // NavigateToProfileCommand = new RelayCommand(() => _mainViewModel.NavigateToProfileCommand.Execute(null));

            _gameSessionService.InitializeGame();
            _currentBoard = _gameSessionService.CurrentBoard;
            InitializeBoard();
        }

        private void InitializeBoard()
        {
            System.Diagnostics.Trace.WriteLine($"=== INIT BOARD - Squares count: {BoardSquares.Count} ===");

            BoardSquares.Clear();

            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    var position = new Position(x, y);
                    var piece = _currentBoard[position];

                    BoardSquares.Add(new ChessSquareViewModel
                    {
                        Position = position,
                        Piece = piece,
                        BackgroundColor = GetOriginalColor(position)
                    });
                }
            }

            OnPropertyChanged(nameof(BoardSquares));
            System.Diagnostics.Trace.WriteLine($"=== BOARD UPDATED - New squares: {BoardSquares.Count} ===");
        }

        public Board CurrentBoard
        {
            get => _currentBoard;
            set
            {
                _currentBoard = value;
                OnPropertyChanged(nameof(CurrentBoard));
            }
        }

        public Models.Chess.Enums.Color CurrentPlayer
        {
            get => _currentPlayer;
            set
            {
                _currentPlayer = value;
                OnPropertyChanged(nameof(CurrentPlayer));
            }
        }

        public Models.Chess.Enums.GameState GameState
        {
            get => _gameState;
            set
            {
                _gameState = value;
                OnPropertyChanged(nameof(GameState));
                UpdateStatusMessage();
            }
        }

        private void SelectPiece(Position position)
        {
            System.Diagnostics.Trace.WriteLine($"=== SELECT PIECE: {position} ===");

            if (_selectedPosition != null)
            {
                var piece = _currentBoard[_selectedPosition.Value];
                var possibleMoves = piece.GetPossibleMoves(_currentBoard);

                System.Diagnostics.Trace.WriteLine($"Selected position: {_selectedPosition}, Target: {position}");
                System.Diagnostics.Trace.WriteLine($"Possible moves count: {possibleMoves.Count()}");

                if (possibleMoves.Contains(position))
                {
                    System.Diagnostics.Trace.WriteLine("=== VALID MOVE - MAKING MOVE ===");
                    MovePieceCommand.Execute(position);
                }
                else
                {
                    System.Diagnostics.Trace.WriteLine("=== INVALID MOVE ===");
                }

                ClearSelection();
                return;
            }

            var clickedPiece = _currentBoard[position];
            if (clickedPiece != null && clickedPiece.Color == _currentPlayer)
            {
                System.Diagnostics.Trace.WriteLine($"=== SELECTING PIECE: {clickedPiece.Type} at {position} ===");
                _selectedPosition = position;
                HighlightPossibleMoves(position);
            }
            else
            {
                System.Diagnostics.Trace.WriteLine("=== NO PIECE OR WRONG COLOR ===");
            }
        }

        private void ClearSelection()
        {
            _selectedPosition = null;

            foreach (var square in BoardSquares)
            {
                square.BackgroundColor = GetOriginalColor(square.Position);
            }
        }

        private void HighlightPossibleMoves(Position position)
        {
            var piece = _currentBoard[position];
            var possibleMoves = piece.GetPossibleMoves(_currentBoard);

            foreach (var square in BoardSquares)
            {
                square.BackgroundColor = GetOriginalColor(square.Position);

                if (possibleMoves.Contains(square.Position))
                {
                    square.BackgroundColor = Brushes.LightGreen;
                }
            }

            var selectedSquare = BoardSquares.FirstOrDefault(s => s.Position == position);
            if (selectedSquare != null)
            {
                selectedSquare.BackgroundColor = Brushes.Yellow;
            }
        }

        private Brush GetOriginalColor(Position position)
        {
            return (position.X + position.Y) % 2 == 0 ? Brushes.White : Brushes.LightGray;
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }

        private async Task MovePiece(Position targetPosition)
        {
            if (_selectedPosition == null) return;

            var from = _selectedPosition.Value;
            var piece = _currentBoard[from];

            // Проверяем, не пешка ли дошла до последней горизонтали
            if (piece?.Type == PieceType.Pawn)
            {
                int promoRank = piece.Color == Models.Chess.Enums.Color.White ? 7 : 0;
                if (targetPosition.Y == promoRank)
                {
                    System.Diagnostics.Trace.WriteLine($"=== PAWN PROMOTION REQUIRED: {piece.Color} pawn at {targetPosition} ===");

                    // Сначала делаем ход пешкой
                    var success = await MakeMoveCommand(from, targetPosition);
                    if (!success) return;

                    // Сохраняем данные для превращения
                    _pendingPromotionPosition = targetPosition;
                    _pawnToPromote = piece as Pawn;

                    // Показываем окно выбора фигуры
                    ShowPromotionWindow(piece.Color, targetPosition);

                    ClearSelection();
                    return;
                }
            }

            await MakeMoveCommand(from, targetPosition);
            ClearSelection();
        }

        public async Task<bool> MakeMoveCommand(Position from, Position to)
        {
            System.Diagnostics.Trace.WriteLine($"=== MAKE MOVE COMMAND: {from} -> {to} ===");

            var success = await _gameSessionService.MakeMoveAsync(from, to);
            System.Diagnostics.Trace.WriteLine($"=== MOVE RESULT: {(success ? "SUCCESS" : "FAILED")} ===");

            if (success)
            {
                CurrentBoard = _gameSessionService.CurrentBoard;
                CurrentPlayer = _gameSessionService.CurrentPlayer;
                GameState = _gameSessionService.GameState;
                InitializeBoard();
            }

            return success;
        }

        private void ShowPromotionWindow(Models.Chess.Enums.Color color, Position position)
        {
            System.Diagnostics.Trace.WriteLine($"=== SHOWING PROMOTION WINDOW at {position} for {color} ===");

            // Создаем окно
            var window = new Window
            {
                Title = "Превращение пешки",
                Width = 350,
                Height = 150,
                WindowStyle = WindowStyle.ToolWindow,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Application.Current.MainWindow,
                Topmost = true,
                ShowInTaskbar = false
            };

            // Создаем компонент выбора фигуры
            var promotionControl = new Views.Components.PromotionPopup();
            string suffix = color == Models.Chess.Enums.Color.White ? "_W.png" : "_B.png";

            promotionControl.QueenImage = $"/Resources/Images/Queen{suffix}";
            promotionControl.RookImage = $"/Resources/Images/Rook{suffix}";
            promotionControl.BishopImage = $"/Resources/Images/Bishop{suffix}";
            promotionControl.KnightImage = $"/Resources/Images/Knight{suffix}";

            // Подписываемся на выбор фигуры
            promotionControl.PieceSelected += async (pieceType) =>
            {
                System.Diagnostics.Trace.WriteLine($"=== PROMOTION SELECTED: {pieceType} ===");
                await CompletePromotion(pieceType);
                window.Close();
            };

            window.Content = promotionControl;
            window.Closed += (s, e) =>
            {
                if (_promotionWindow == window)
                {
                    _promotionWindow = null;
                    _pendingPromotionPosition = null;
                    _pawnToPromote = null;
                }
            };

            _promotionWindow = window;
            window.ShowDialog();
        }

        private async Task CompletePromotion(PieceType pieceType)
        {
            if (_pendingPromotionPosition == null || _pawnToPromote == null)
            {
                System.Diagnostics.Trace.WriteLine("=== ERROR: No pending promotion ===");
                return;
            }

            System.Diagnostics.Trace.WriteLine($"=== COMPLETING PROMOTION TO {pieceType} ===");

            // Заменяем пешку на выбранную фигуру
            ChessPiece newPiece = pieceType switch
            {
                PieceType.Queen => new Queen(_pawnToPromote.Color, _pendingPromotionPosition.Value),
                PieceType.Rook => new Rook(_pawnToPromote.Color, _pendingPromotionPosition.Value),
                PieceType.Bishop => new Bishop(_pawnToPromote.Color, _pendingPromotionPosition.Value),
                PieceType.Knight => new Knight(_pawnToPromote.Color, _pendingPromotionPosition.Value),
                _ => new Queen(_pawnToPromote.Color, _pendingPromotionPosition.Value)
            };

            // Обновляем доску
            _currentBoard[_pendingPromotionPosition.Value] = newPiece;

            // Обновляем состояние игры
            GameState = _currentBoard.IsCheckmate(CurrentPlayer) ? Models.Chess.Enums.GameState.Checkmate :
                        _currentBoard.IsStalemate(CurrentPlayer) ? Models.Chess.Enums.GameState.Stalemate :
                        _currentBoard.IsInCheck(CurrentPlayer) ? Models.Chess.Enums.GameState.Check :
                        Models.Chess.Enums.GameState.InProgress;

            // Обновляем View
            InitializeBoard();
            UpdateStatusMessage();

            System.Diagnostics.Trace.WriteLine("=== PROMOTION COMPLETED SUCCESSFULLY ===");

            // Очищаем
            _pendingPromotionPosition = null;
            _pawnToPromote = null;
            _promotionWindow = null;
        }

        private void UpdateStatusMessage()
        {
            switch (GameState)
            {
                case Models.Chess.Enums.GameState.Check:
                    StatusMessage = $"Шах! Ход {_currentPlayer} игрока.";
                    break;
                case Models.Chess.Enums.GameState.Checkmate:
                    StatusMessage = $"Мат! Победил {(_currentPlayer == Models.Chess.Enums.Color.White ? "черный" : "белый")} игрок.";
                    break;
                case Models.Chess.Enums.GameState.Stalemate:
                    StatusMessage = "Пат! Ничья.";
                    break;
                case Models.Chess.Enums.GameState.Draw:
                    StatusMessage = "Ничья.";
                    break;
                default:
                    StatusMessage = $"Ход {_currentPlayer} игрока.";
                    break;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
```

---

## FILE 50: HistoryViewModel.cs

<a id='historyviewmodelcs'></a>

```csharp
﻿// FILE 50: HistoryViewModel.cs - ПОЛНЫЙ КОД
using SmartChess.Commands;
using SmartChess.Models.Entities;
using SmartChess.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace SmartChess.ViewModels
{
    public class HistoryViewModel : INotifyPropertyChanged, ILoadableViewModel
    {
        private readonly DatabaseService _databaseService;
        private ObservableCollection<Game> _games = new ObservableCollection<Game>();
        private bool _isLoading;
        private User? _currentUser;
        private string _statusMessage = "";

        public HistoryViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            LoadGamesCommand = new RelayCommand(async () => await LoadGamesForCurrentUserAsync());
        }

        public ObservableCollection<Game> Games
        {
            get => _games;
            set
            {
                _games = value;
                OnPropertyChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ShowLoading));
                OnPropertyChanged(nameof(ShowContent));
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        public bool ShowLoading => IsLoading;
        public bool ShowContent => !IsLoading;
        public bool HasGames => Games.Count > 0;
        public bool NoGames => !HasGames && !IsLoading;

        public RelayCommand LoadGamesCommand { get; }

        public async Task LoadAsync(User? user)
        {
            _currentUser = user;
            await LoadGamesForCurrentUserAsync();
        }

        private async Task LoadGamesForCurrentUserAsync()
        {
            if (_currentUser == null)
            {
                Games.Clear();
                StatusMessage = "Войдите в систему для просмотра истории игр";
                return;
            }

            IsLoading = true;
            StatusMessage = "Загрузка истории игр...";

            try
            {
                var games = await _databaseService.GetGamesByUserIdAsync(_currentUser.Id);
                Games = new ObservableCollection<Game>(games);

                StatusMessage = games.Count > 0
                    ? $"Загружено {games.Count} игр"
                    : "Игр не найдено";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки: {ex.Message}";
                Games.Clear();
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Метод для обновления списка игр после завершения новой игры
        public async Task RefreshGamesAsync()
        {
            await LoadGamesForCurrentUserAsync();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
```

---

## FILE 51: ILoadableViewModel.cs

<a id='iloadableviewmodelcs'></a>

```csharp
﻿// ViewModels/ILoadableViewModel.cs
using SmartChess.Models.Entities;
using System.Threading.Tasks;

namespace SmartChess.ViewModels
{
    public interface ILoadableViewModel
    {
        Task LoadAsync(User? user);
    }
}
```

---

## FILE 52: MainViewModel.cs

<a id='mainviewmodelcs'></a>

```csharp
﻿// FILE 51: MainViewModel.cs - ПОЛНЫЙ КОД
using SmartChess.Commands;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SmartChess.Models.Entities;
using System.Threading.Tasks;
using System.Windows;

namespace SmartChess.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private object _currentView;
        private User? _currentUser;
        private string _statusMessage = "";

        public MainViewModel(
            AuthViewModel authViewModel,
            GameViewModel gameViewModel,
            HistoryViewModel historyViewModel,
            ProfileViewModel profileViewModel)
        {
            AuthViewModel = authViewModel;
            GameViewModel = gameViewModel;
            HistoryViewModel = historyViewModel;
            ProfileViewModel = profileViewModel;

            // Команды навигации
            NavigateToGameCommand = new RelayCommand(async () =>
            {
                CurrentView = GameViewModel;
                await TryLoadCurrentViewAsync();
            });

            NavigateToHistoryCommand = new RelayCommand(async () =>
            {
                CurrentView = HistoryViewModel;
                await TryLoadCurrentViewAsync();
            });

            NavigateToProfileCommand = new RelayCommand(async () =>
            {
                CurrentView = ProfileViewModel;
                await TryLoadCurrentViewAsync();
            });

            NavigateToAuthCommand = new RelayCommand(() =>
            {
                CurrentView = AuthViewModel;
                AuthViewModel.IsRegisterMode = false;
                AuthViewModel.Login = "";
                AuthViewModel.Password = "";
                AuthViewModel.ConfirmPassword = "";
                AuthViewModel.Message = "";
            });

            LogoutCommand = new RelayCommand(Logout);

            // Подписываемся на события из AuthViewModel
            AuthViewModel.LoginSuccess += OnAuthLoginSuccess;
            AuthViewModel.RegistrationSuccess += OnAuthRegistrationSuccess;

            // Подписываемся на события из GameViewModel
            GameViewModel.NavigateToHistoryRequested += async () =>
            {
                CurrentView = HistoryViewModel;
                await TryLoadCurrentViewAsync();
            };

            GameViewModel.NavigateToProfileRequested += async () =>
            {
                CurrentView = ProfileViewModel;
                await TryLoadCurrentViewAsync();
            };

            // Начинаем с экрана авторизации
            CurrentView = AuthViewModel;
        }

        private async Task TryLoadCurrentViewAsync()
        {
            if (CurrentView is ILoadableViewModel loadableViewModel)
            {
                await loadableViewModel.LoadAsync(CurrentUser);
            }
        }

        private async void OnAuthLoginSuccess(User user)
        {
            CurrentUser = user;
            StatusMessage = $"Добро пожаловать, {user.Login}!";

            // Переходим к игре и загружаем данные
            CurrentView = GameViewModel;
            await TryLoadCurrentViewAsync();
        }

        private void OnAuthRegistrationSuccess()
        {
            StatusMessage = "Регистрация успешна! Теперь войдите в систему.";
            AuthViewModel.Message = StatusMessage;
            AuthViewModel.IsRegisterMode = false;
        }

        private void Logout()
        {
            CurrentUser = null;
            StatusMessage = "Вы вышли из системы.";
            NavigateToAuthCommand.Execute(null);
        }

        // Команды
        public RelayCommand NavigateToGameCommand { get; }
        public RelayCommand NavigateToHistoryCommand { get; }
        public RelayCommand NavigateToProfileCommand { get; }
        public RelayCommand NavigateToAuthCommand { get; }
        public RelayCommand LogoutCommand { get; }

        // Свойства
        public AuthViewModel AuthViewModel { get; }
        public GameViewModel GameViewModel { get; }
        public HistoryViewModel HistoryViewModel { get; }
        public ProfileViewModel ProfileViewModel { get; }

        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public User? CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentUserName));
                OnPropertyChanged(nameof(IsAuthenticated));
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        public string? CurrentUserName => CurrentUser?.Login;
        public bool IsAuthenticated => CurrentUser != null;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
```

---

## FILE 53: ProfileViewModel.cs

<a id='profileviewmodelcs'></a>

```csharp
﻿// FILE 52: ProfileViewModel.cs - ПОЛНЫЙ КОД
using SmartChess.Commands;
using SmartChess.Models.Entities;
using SmartChess.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace SmartChess.ViewModels
{
    public class ProfileViewModel : INotifyPropertyChanged, ILoadableViewModel
    {
        private readonly DatabaseService _databaseService;
        private User? _user;
        private bool _isLoading;
        private User? _currentUser;
        private string _statusMessage = "";

        public ProfileViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            RefreshProfileCommand = new RelayCommand(async () => await LoadProfileForCurrentUserAsync());
        }

        // FILE 52: ProfileViewModel.cs - исправленный сеттер свойства User

        public User? User
        {
            get => _user;
            set
            {
                _user = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(GamesCount));
                OnPropertyChanged(nameof(AccountAge));
                OnPropertyChanged(nameof(LastLoginFormatted));
                // ИСПРАВЛЕНО: удалили строку с ShowProfileData
                // Вместо этого добавляем уведомления для ShowContent и ShowNoData
                OnPropertyChanged(nameof(ShowContent));
                OnPropertyChanged(nameof(ShowNoData));
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ShowLoading));
                OnPropertyChanged(nameof(ShowContent));
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        public int GamesCount => User?.Games?.Count ?? 0;

        public string AccountAge => User?.CreatedAt.ToString("dd.MM.yyyy") ?? "Неизвестно";

        public string LastLoginFormatted => User?.LastLogin?.ToString("dd.MM.yyyy HH:mm") ?? "Никогда";

        public bool ShowLoading => IsLoading;
        public bool ShowContent => !IsLoading && User != null;
        public bool ShowNoData => !IsLoading && User == null;

        public RelayCommand RefreshProfileCommand { get; }

        public async Task LoadAsync(User? user)
        {
            _currentUser = user;
            await LoadProfileForCurrentUserAsync();
        }

        private async Task LoadProfileForCurrentUserAsync()
        {
            if (_currentUser == null)
            {
                User = null;
                StatusMessage = "Войдите в систему для просмотра профиля";
                return;
            }

            IsLoading = true;
            StatusMessage = "Загрузка профиля...";

            try
            {
                // Загружаем свежие данные пользователя из базы
                var freshUser = await _databaseService.GetUserByIdAsync(_currentUser.Id);
                if (freshUser != null)
                {
                    User = freshUser;
                    StatusMessage = "Профиль загружен";
                }
                else
                {
                    User = null;
                    StatusMessage = "Пользователь не найден";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки: {ex.Message}";
                User = null;
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Метод для обновления профиля после завершения игры
        public async Task RefreshProfileAsync()
        {
            await LoadProfileForCurrentUserAsync();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
```

---

## FILE 54: ChessSquare.xaml

<a id='chesssquarexaml'></a>

```xml
﻿<UserControl x:Class="SmartChess.Views.Components.ChessSquare"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
             xmlns:converters="clr-namespace:SmartChess.Resources.Converters"
             mc:Ignorable="d"
             d:DesignHeight="60" d:DesignWidth="60">

    <UserControl.Resources>
        <converters:StringToImageSourceConverter x:Key="StringToImageConverter"/>
    </UserControl.Resources>

    <Border x:Name="SquareBorder" 
            Background="{Binding BackgroundColor, RelativeSource={RelativeSource AncestorType=UserControl}}" 
            BorderBrush="Black" 
            BorderThickness="1">

        <Button Background="Transparent" 
                BorderThickness="0" 
                Command="{Binding Command, RelativeSource={RelativeSource AncestorType=UserControl}}"
                CommandParameter="{Binding CommandParameter, RelativeSource={RelativeSource AncestorType=UserControl}}">
            <Image Source="{Binding ImagePath, RelativeSource={RelativeSource AncestorType=UserControl}, 
                          Converter={StaticResource StringToImageConverter}, TargetNullValue={x:Null}}" 
                   Stretch="Uniform" Margin="5"/>
        </Button>
    </Border>
</UserControl>
```

---

## FILE 55: ChessSquare.xaml.cs

<a id='chesssquarexamlcs'></a>

```csharp
﻿using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SmartChess.Views.Components
{
    public partial class ChessSquare : UserControl
    {

        public static readonly DependencyProperty ImagePathProperty =
            DependencyProperty.Register("ImagePath", typeof(string), typeof(ChessSquare));

        public static readonly DependencyProperty BackgroundColorProperty =
            DependencyProperty.Register("BackgroundColor", typeof(Brush), typeof(ChessSquare));


        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.Register("Command", typeof(ICommand), typeof(ChessSquare), new PropertyMetadata(null));

        public static readonly DependencyProperty CommandParameterProperty =
            DependencyProperty.Register("CommandParameter", typeof(object), typeof(ChessSquare), new PropertyMetadata(null));


        public string ImagePath
        {
            get => (string)GetValue(ImagePathProperty);
            set => SetValue(ImagePathProperty, value);
        }

        public Brush BackgroundColor
        {
            get => (Brush)GetValue(BackgroundColorProperty);
            set => SetValue(BackgroundColorProperty, value);
        }

        public ICommand Command
        {
            get => (ICommand)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        public object CommandParameter
        {
            get => GetValue(CommandParameterProperty);
            set => SetValue(CommandParameterProperty, value);
        }

        public ChessSquare()
        {
            InitializeComponent();
        }
    }
}
```

---

## FILE 56: PieceVisual.xaml

<a id='piecevisualxaml'></a>

```xml
﻿<UserControl x:Class="SmartChess.Views.Components.PieceVisual"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
             mc:Ignorable="d" 
             d:DesignHeight="50" d:DesignWidth="50">

    <Image x:Name="PieceImage" Width="50" Height="50" 
           Source="{Binding ImagePath}"/>
</UserControl>
```

---

## FILE 57: PieceVisual.xaml.cs

<a id='piecevisualxamlcs'></a>

```csharp
﻿using System.Windows;
using System.Windows.Controls;

namespace SmartChess.Views.Components
{
    public partial class PieceVisual : UserControl
    {
        public PieceVisual()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty ImagePathProperty =
            DependencyProperty.Register("ImagePath", typeof(string), typeof(PieceVisual));

        public string ImagePath
        {
            get => (string)GetValue(ImagePathProperty);
            set => SetValue(ImagePathProperty, value);
        }
    }
}
```

---

## FILE 58: PromotionPopup.xaml

<a id='promotionpopupxaml'></a>

```xml
﻿<UserControl x:Class="SmartChess.Views.Components.PromotionPopup"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:converters="clr-namespace:SmartChess.Resources.Converters"
             Width="300" Height="100">

    <UserControl.Resources>
        <converters:StringToImageSourceConverter x:Key="StringToImageConverter"/>

        <Style TargetType="Button">
            <Setter Property="Background" Value="Transparent"/>
            <Setter Property="BorderThickness" Value="0"/>
            <Setter Property="Margin" Value="8"/>
            <Setter Property="Cursor" Value="Hand"/>
            <Setter Property="Template">
                <Setter.Value>
                    <ControlTemplate TargetType="Button">
                        <Border Background="Transparent" CornerRadius="6">
                            <ContentPresenter HorizontalAlignment="Center" VerticalAlignment="Center"/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property="IsMouseOver" Value="True">
                                <Setter Property="RenderTransform">
                                    <Setter.Value>
                                        <ScaleTransform ScaleX="1.1" ScaleY="1.1"/>
                                    </Setter.Value>
                                </Setter>
                                <Setter Property="RenderTransformOrigin" Value="0.5,0.5"/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
    </UserControl.Resources>

    <Border Background="#F8F8F8" CornerRadius="10" BorderBrush="#CCCCCC" BorderThickness="1" Padding="12">
        <StackPanel Orientation="Horizontal" HorizontalAlignment="Center" VerticalAlignment="Center">
            <Button Tag="Queen" Click="PieceButton_Click">
                <Image Source="{Binding QueenImage, RelativeSource={RelativeSource AncestorType=UserControl}, Converter={StaticResource StringToImageConverter}}" 
                       Width="45" Height="45" 
                       Stretch="Uniform" RenderOptions.BitmapScalingMode="HighQuality"/>
            </Button>
            <Button Tag="Rook" Click="PieceButton_Click">
                <Image Source="{Binding RookImage, RelativeSource={RelativeSource AncestorType=UserControl}, Converter={StaticResource StringToImageConverter}}" 
                       Width="45" Height="45" 
                       Stretch="Uniform" RenderOptions.BitmapScalingMode="HighQuality"/>
            </Button>
            <Button Tag="Bishop" Click="PieceButton_Click">
                <Image Source="{Binding BishopImage, RelativeSource={RelativeSource AncestorType=UserControl}, Converter={StaticResource StringToImageConverter}}" 
                       Width="45" Height="45" 
                       Stretch="Uniform" RenderOptions.BitmapScalingMode="HighQuality"/>
            </Button>
            <Button Tag="Knight" Click="PieceButton_Click">
                <Image Source="{Binding KnightImage, RelativeSource={RelativeSource AncestorType=UserControl}, Converter={StaticResource StringToImageConverter}}" 
                       Width="45" Height="45" 
                       Stretch="Uniform" RenderOptions.BitmapScalingMode="HighQuality"/>
            </Button>
        </StackPanel>
    </Border>
</UserControl>
```

---

## FILE 59: PromotionPopup.xaml.cs

<a id='promotionpopupxamlcs'></a>

```csharp
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using SmartChess.Models.Chess.Enums;

namespace SmartChess.Views.Components
{
    public partial class PromotionPopup : UserControl
    {
        public event Action<PieceType>? PieceSelected;

        public static readonly DependencyProperty QueenImageProperty =
            DependencyProperty.Register("QueenImage", typeof(string), typeof(PromotionPopup));
        public static readonly DependencyProperty RookImageProperty =
            DependencyProperty.Register("RookImage", typeof(string), typeof(PromotionPopup));
        public static readonly DependencyProperty BishopImageProperty =
            DependencyProperty.Register("BishopImage", typeof(string), typeof(PromotionPopup));
        public static readonly DependencyProperty KnightImageProperty =
            DependencyProperty.Register("KnightImage", typeof(string), typeof(PromotionPopup));

        public string QueenImage
        {
            get => (string)GetValue(QueenImageProperty);
            set => SetValue(QueenImageProperty, value);
        }

        public string RookImage
        {
            get => (string)GetValue(RookImageProperty);
            set => SetValue(RookImageProperty, value);
        }

        public string BishopImage
        {
            get => (string)GetValue(BishopImageProperty);
            set => SetValue(BishopImageProperty, value);
        }

        public string KnightImage
        {
            get => (string)GetValue(KnightImageProperty);
            set => SetValue(KnightImageProperty, value);
        }

        public PromotionPopup()
        {
            InitializeComponent();
        }

        private void PieceButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.Tag is string pieceTypeStr)
            {
                System.Diagnostics.Trace.WriteLine($"=== PROMOTION BUTTON CLICKED: {pieceTypeStr} ===");

                if (Enum.TryParse<PieceType>(pieceTypeStr, out var pieceType))
                {
                    PieceSelected?.Invoke(pieceType);
                }
            }
        }
    }
}
```

---

## FILE 60: MainWindow.xaml

<a id='mainwindowxaml'></a>

```xml
﻿<!-- FILE 59: MainWindow.xaml - ПОЛНЫЙ КОД -->
<Window x:Class="SmartChess.Views.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
        xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
        xmlns:local="clr-namespace:SmartChess.Views"
        xmlns:vm="clr-namespace:SmartChess.ViewModels"
        xmlns:uc="clr-namespace:SmartChess.Views.UserControls"
        xmlns:converters="clr-namespace:SmartChess.Resources.Converters"
        mc:Ignorable="d"
        Title="SmartChess"
        Height="750" Width="1000"
        MinHeight="600" MinWidth="800"
        WindowStartupLocation="CenterScreen">

    <Window.Resources>
        <converters:BoolToVisibilityConverter x:Key="BoolToVisibilityConverter" />
        <converters:BoolToVisibilityInvertedConverter x:Key="BoolToVisibilityInvertedConverter" />

        <!-- Стили -->
        <Style x:Key="NavButtonStyle" TargetType="Button">
            <Setter Property="Background" Value="Transparent"/>
            <Setter Property="Foreground" Value="White"/>
            <Setter Property="BorderThickness" Value="0"/>
            <Setter Property="FontSize" Value="14"/>
            <Setter Property="FontWeight" Value="SemiBold"/>
            <Setter Property="Padding" Value="15,8"/>
            <Setter Property="Cursor" Value="Hand"/>
            <Setter Property="Template">
                <Setter.Value>
                    <ControlTemplate TargetType="Button">
                        <Border Background="{TemplateBinding Background}"
                                CornerRadius="4">
                            <ContentPresenter HorizontalAlignment="Center" VerticalAlignment="Center"/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property="IsMouseOver" Value="True">
                                <Setter Property="Background" Value="#45A049"/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>

        <!-- DataTemplate для ViewModels -->
        <DataTemplate DataType="{x:Type vm:AuthViewModel}">
            <uc:LoginView />
        </DataTemplate>

        <DataTemplate DataType="{x:Type vm:GameViewModel}">
            <uc:ChessBoardView />
        </DataTemplate>

        <DataTemplate DataType="{x:Type vm:HistoryViewModel}">
            <uc:GameHistoryView />
        </DataTemplate>

        <DataTemplate DataType="{x:Type vm:ProfileViewModel}">
            <uc:UserProfileView />
        </DataTemplate>
    </Window.Resources>

    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>

        <!-- Заголовок приложения -->
        <Border Grid.Row="0" Background="#4CAF50" Padding="10">
            <StackPanel Orientation="Horizontal">
                <TextBlock Text="♔ SmartChess" 
                           Foreground="White" FontSize="24" FontWeight="Bold"
                           VerticalAlignment="Center"/>

                <TextBlock Text="{Binding CurrentUserName, StringFormat=' - {0}'}"
                           Foreground="White" FontSize="18" FontWeight="Medium"
                           VerticalAlignment="Center" Margin="10,0,0,0"
                           Visibility="{Binding IsAuthenticated, Converter={StaticResource BoolToVisibilityConverter}}"/>

                <TextBlock Text=" - Шахматный тренажер"
                           Foreground="White" FontSize="14"
                           VerticalAlignment="Center" Margin="5,0,0,0"/>
            </StackPanel>
        </Border>

        <!-- Панель навигации (только для авторизованных) -->
        <Border Grid.Row="1" Background="#333333" 
                Visibility="{Binding IsAuthenticated, Converter={StaticResource BoolToVisibilityConverter}}"
                Padding="10,5">
            <StackPanel Orientation="Horizontal" HorizontalAlignment="Center">
                <Button Content="🎮 Новая игра" 
                        Command="{Binding NavigateToGameCommand}" 
                        Style="{StaticResource NavButtonStyle}"
                        ToolTip="Начать новую шахматную партию"/>

                <Separator Width="1" Background="#666" Margin="5,0" Height="20"/>

                <Button Content="📜 История игр" 
                        Command="{Binding NavigateToHistoryCommand}" 
                        Style="{StaticResource NavButtonStyle}"
                        ToolTip="Просмотр истории сыгранных партий"/>

                <Separator Width="1" Background="#666" Margin="5,0" Height="20"/>

                <Button Content="👤 Профиль" 
                        Command="{Binding NavigateToProfileCommand}" 
                        Style="{StaticResource NavButtonStyle}"
                        ToolTip="Просмотр профиля пользователя"/>

                <Separator Width="1" Background="#666" Margin="5,0" Height="20"/>

                <Button Content="🚪 Выход" 
                        Command="{Binding LogoutCommand}" 
                        Background="#F44336"
                        Style="{StaticResource NavButtonStyle}"
                        ToolTip="Выйти из аккаунта">
                    <Button.Resources>
                        <Style TargetType="Border">
                            <Style.Triggers>
                                <Trigger Property="IsMouseOver" Value="True">
                                    <Setter Property="Background" Value="#D32F2F"/>
                                </Trigger>
                            </Style.Triggers>
                        </Style>
                    </Button.Resources>
                </Button>
            </StackPanel>
        </Border>

        <!-- Контент (авторизация/игра/история/профиль) -->
        <Border Grid.Row="2" Background="#F5F5F5">
            <ContentControl Content="{Binding CurrentView}" Margin="0"/>
        </Border>

        <!-- Статус бар -->
        <Border Grid.Row="2" VerticalAlignment="Bottom" HorizontalAlignment="Stretch"
                Background="#333" Height="25" Opacity="0.9">
            <TextBlock Text="{Binding StatusMessage}" 
                       Foreground="White" FontSize="11"
                       VerticalAlignment="Center" Margin="10,0"
                       TextTrimming="CharacterEllipsis"/>
        </Border>
    </Grid>
</Window>
```

---

## FILE 61: MainWindow.xaml.cs

<a id='mainwindowxamlcs'></a>

```csharp
﻿// Views/MainWindow.xaml.cs
using System.Windows;
using SmartChess.ViewModels;

namespace SmartChess.Views
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _mainViewModel; // Добавьте поле для хранения MainViewModel

        public MainWindow(MainViewModel mainViewModel)
        {
            InitializeComponent();
            _mainViewModel = mainViewModel;
            DataContext = _mainViewModel;
            //_mainViewModel.NavigateToAuth(); // Вызываем метод навигации
        }

        //public void NavigateToAuth()
        //{
        //    _mainViewModel.NavigateToAuth();
        //}
    }
}
```

---

## FILE 62: ChessBoardView.xaml

<a id='chessboardviewxaml'></a>

```xml
﻿<UserControl x:Class="SmartChess.Views.UserControls.ChessBoardView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
             xmlns:components="clr-namespace:SmartChess.Views.Components"
             xmlns:converters="clr-namespace:SmartChess.Resources.Converters"
             mc:Ignorable="d"
             d:DesignHeight="480" d:DesignWidth="480">

    <UserControl.Resources>
        <converters:StringToImageSourceConverter x:Key="StringToImageConverter"/>
        <Style x:Key="NotationLabelStyle" TargetType="TextBlock">
            <Setter Property="FontSize" Value="12"/>
            <Setter Property="FontWeight" Value="Bold"/>
            <Setter Property="Foreground" Value="Black"/>
            <Setter Property="HorizontalAlignment" Value="Center"/>
            <Setter Property="VerticalAlignment" Value="Center"/>
        </Style>
    </UserControl.Resources>

    <Grid Margin="10">
        
        <!-- Основной Grid с 10 строками и 10 столбцами: края — подписи, центр — доска -->
        <Grid>
            <Grid.RowDefinitions>
                <RowDefinition Height="Auto"/>
                <!-- Буквы сверху -->
                <RowDefinition Height="*"/>
                <RowDefinition Height="*"/>
                <RowDefinition Height="*"/>
                <RowDefinition Height="*"/>
                <RowDefinition Height="*"/>
                <RowDefinition Height="*"/>
                <RowDefinition Height="*"/>
                <RowDefinition Height="*"/>
                <RowDefinition Height="Auto"/>
                <!-- Буквы снизу -->
            </Grid.RowDefinitions>
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="Auto"/>
                <!-- Цифры слева -->
                <ColumnDefinition Width="*"/>
                <ColumnDefinition Width="*"/>
                <ColumnDefinition Width="*"/>
                <ColumnDefinition Width="*"/>
                <ColumnDefinition Width="*"/>
                <ColumnDefinition Width="*"/>
                <ColumnDefinition Width="*"/>
                <ColumnDefinition Width="*"/>
                <ColumnDefinition Width="Auto"/>
                <!-- Цифры справа -->
            </Grid.ColumnDefinitions>

            <!-- Верхние буквы: a b c d e f g h -->
            <TextBlock Grid.Row="0" Grid.Column="1" Text="a" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="0" Grid.Column="2" Text="b" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="0" Grid.Column="3" Text="c" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="0" Grid.Column="4" Text="d" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="0" Grid.Column="5" Text="e" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="0" Grid.Column="6" Text="f" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="0" Grid.Column="7" Text="g" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="0" Grid.Column="8" Text="h" Style="{StaticResource NotationLabelStyle}"/>

            <!-- Нижние буквы -->
            <TextBlock Grid.Row="9" Grid.Column="1" Text="a" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="9" Grid.Column="2" Text="b" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="9" Grid.Column="3" Text="c" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="9" Grid.Column="4" Text="d" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="9" Grid.Column="5" Text="e" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="9" Grid.Column="6" Text="f" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="9" Grid.Column="7" Text="g" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="9" Grid.Column="8" Text="h" Style="{StaticResource NotationLabelStyle}"/>

            <!-- Левые цифры: 8 7 6 5 4 3 2 1 -->
            <TextBlock Grid.Row="1" Grid.Column="0" Text="8" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="2" Grid.Column="0" Text="7" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="3" Grid.Column="0" Text="6" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="4" Grid.Column="0" Text="5" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="5" Grid.Column="0" Text="4" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="6" Grid.Column="0" Text="3" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="7" Grid.Column="0" Text="2" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="8" Grid.Column="0" Text="1" Style="{StaticResource NotationLabelStyle}"/>

            <!-- Правые цифры -->
            <TextBlock Grid.Row="1" Grid.Column="9" Text="8" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="2" Grid.Column="9" Text="7" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="3" Grid.Column="9" Text="6" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="4" Grid.Column="9" Text="5" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="5" Grid.Column="9" Text="4" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="6" Grid.Column="9" Text="3" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="7" Grid.Column="9" Text="2" Style="{StaticResource NotationLabelStyle}"/>
            <TextBlock Grid.Row="8" Grid.Column="9" Text="1" Style="{StaticResource NotationLabelStyle}"/>

            <!-- Сама доска -->
            <ItemsControl Grid.Row="1" Grid.RowSpan="8" Grid.Column="1" Grid.ColumnSpan="8"
                          ItemsSource="{Binding BoardSquares}">
                <ItemsControl.ItemsPanel>
                    <ItemsPanelTemplate>
                        <UniformGrid Columns="8" Rows="8"/>
                    </ItemsPanelTemplate>
                </ItemsControl.ItemsPanel>
                <ItemsControl.ItemTemplate>
                    <DataTemplate>
                        <components:ChessSquare
                            BackgroundColor="{Binding BackgroundColor}"
                            ImagePath="{Binding PieceImagePath, Converter={StaticResource StringToImageConverter}}"
                            Command="{Binding DataContext.SelectPieceCommand, RelativeSource={RelativeSource AncestorType=UserControl}}"
                            CommandParameter="{Binding Position}" />
                    </DataTemplate>
                </ItemsControl.ItemTemplate>
            </ItemsControl>
        </Grid>
    </Grid>
</UserControl>
```

---

## FILE 63: ChessBoardView.xaml.cs

<a id='chessboardviewxamlcs'></a>

```csharp
﻿using System.Windows.Controls;
using SmartChess.ViewModels;

namespace SmartChess.Views.UserControls
{
    public partial class ChessBoardView : UserControl
    {
        public ChessBoardView()
        {
            InitializeComponent();
            // Предположим, что GameViewModel передаётся как DataContext извне (например, из MainWindow)
            // DataContext = new GameViewModel(); // Не рекомендуется создавать VM внутри View
        }
    }
}
```

---

## FILE 64: GameHistoryView.xaml

<a id='gamehistoryviewxaml'></a>

```xml
﻿<!-- FILE 63: GameHistoryView.xaml - ПОЛНЫЙ КОД -->
<UserControl x:Class="SmartChess.Views.UserControls.GameHistoryView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
             xmlns:converters="clr-namespace:SmartChess.Resources.Converters"
             mc:Ignorable="d"
             d:DesignHeight="600" d:DesignWidth="900">

    <UserControl.Resources>
        <converters:DurationConverter x:Key="DurationConverter"/>
        <converters:BoolToVisibilityConverter x:Key="BoolToVisibilityConverter"/>
        <converters:BoolToVisibilityInvertedConverter x:Key="BoolToVisibilityInvertedConverter"/>

        <Style x:Key="CenterAlignedColumn" TargetType="DataGridCell">
            <Setter Property="HorizontalAlignment" Value="Center"/>
            <Setter Property="VerticalAlignment" Value="Center"/>
        </Style>

        <Style x:Key="ModernDataGridStyle" TargetType="DataGrid">
            <Setter Property="Background" Value="White"/>
            <Setter Property="BorderBrush" Value="#E0E0E0"/>
            <Setter Property="BorderThickness" Value="1"/>
            <Setter Property="RowBackground" Value="White"/>
            <Setter Property="AlternatingRowBackground" Value="#F9F9F9"/>
            <Setter Property="GridLinesVisibility" Value="None"/>
            <Setter Property="HeadersVisibility" Value="Column"/>
            <Setter Property="SelectionMode" Value="Single"/>
            <Setter Property="SelectionUnit" Value="FullRow"/>
            <Setter Property="CanUserAddRows" Value="False"/>
            <Setter Property="CanUserDeleteRows" Value="False"/>
            <Setter Property="CanUserReorderColumns" Value="False"/>
            <Setter Property="CanUserResizeRows" Value="False"/>
            <Setter Property="CanUserSortColumns" Value="True"/>
            <Setter Property="AutoGenerateColumns" Value="False"/>
            <Setter Property="IsReadOnly" Value="True"/>
            <Setter Property="ScrollViewer.CanContentScroll" Value="True"/>
            <Setter Property="ScrollViewer.VerticalScrollBarVisibility" Value="Auto"/>
            <Setter Property="ScrollViewer.HorizontalScrollBarVisibility" Value="Auto"/>
        </Style>
    </UserControl.Resources>

    <Grid Margin="15">
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>

        <!-- Заголовок и кнопка обновления -->
        <Grid Grid.Row="0" Margin="0,0,0,15">
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="*"/>
                <ColumnDefinition Width="Auto"/>
            </Grid.ColumnDefinitions>

            <StackPanel Grid.Column="0" Orientation="Vertical">
                <TextBlock Text="📜 История партий" 
                           FontSize="22" FontWeight="Bold" 
                           Foreground="#333"/>
                <TextBlock Text="{Binding StatusMessage}" 
                           FontSize="12" Foreground="#666"
                           Margin="0,5,0,0"/>
            </StackPanel>

            <Button Grid.Column="1" Content="🔄 Обновить" 
                    Command="{Binding LoadGamesCommand}"
                    Padding="15,8" Background="#4CAF50" 
                    Foreground="White" FontWeight="SemiBold"
                    BorderThickness="0" Cursor="Hand"
                    VerticalAlignment="Center">
                <Button.Resources>
                    <Style TargetType="Border">
                        <Setter Property="CornerRadius" Value="5"/>
                    </Style>
                </Button.Resources>
            </Button>
        </Grid>

        <!-- Индикатор загрузки -->
        <Border Grid.Row="1" Grid.RowSpan="2" 
                Background="#F5F5F5" CornerRadius="8"
                Visibility="{Binding ShowLoading, Converter={StaticResource BoolToVisibilityConverter}}"
                VerticalAlignment="Center" HorizontalAlignment="Center"
                Width="200" Height="100">
            <StackPanel Orientation="Vertical" 
                        HorizontalAlignment="Center" 
                        VerticalAlignment="Center">
                <ProgressBar IsIndeterminate="True" Width="100" Height="6" Margin="0,0,0,10"/>
                <TextBlock Text="Загрузка истории..." 
                           FontSize="14" Foreground="#666"
                           HorizontalAlignment="Center"/>
            </StackPanel>
        </Border>

        <!-- Таблица с играми -->
        <Border Grid.Row="2" 
                Visibility="{Binding ShowContent, Converter={StaticResource BoolToVisibilityConverter}}"
                Background="White" CornerRadius="8" 
                BorderBrush="#E0E0E0" BorderThickness="1"
                Padding="1">
            <Grid>
                <Grid.RowDefinitions>
                    <RowDefinition Height="*"/>
                    <RowDefinition Height="Auto"/>
                </Grid.RowDefinitions>

                <DataGrid Grid.Row="0" ItemsSource="{Binding Games}" 
                          Style="{StaticResource ModernDataGridStyle}">
                    <DataGrid.Columns>
                        <DataGridTextColumn Header="ID" Binding="{Binding Id}" 
                                            Width="60" CellStyle="{StaticResource CenterAlignedColumn}"/>

                        <DataGridTextColumn Header="Дата начала" 
                                            Binding="{Binding StartTime, StringFormat=dd.MM.yyyy HH:mm}"
                                            Width="140"/>

                        <DataGridTextColumn Header="Длительность" 
                                            Binding="{Binding EndTime, Converter={StaticResource DurationConverter}}"
                                            Width="100" CellStyle="{StaticResource CenterAlignedColumn}"/>

                        <DataGridTextColumn Header="Ходов" Binding="{Binding MoveCount}"
                                            Width="70" CellStyle="{StaticResource CenterAlignedColumn}"/>

                        <DataGridTextColumn Header="Результат" Binding="{Binding Result}"
                                            Width="120">
                            <DataGridTextColumn.ElementStyle>
                                <Style TargetType="TextBlock">
                                    <Setter Property="HorizontalAlignment" Value="Center"/>
                                    <Setter Property="FontWeight" Value="Bold"/>
                                    <Setter Property="Padding" Value="5,2"/>
                                    <Style.Triggers>
                                        <DataTrigger Binding="{Binding Result}" Value="Победа белых">
                                            <Setter Property="Background" Value="#E8F5E9"/>
                                            <Setter Property="Foreground" Value="#2E7D32"/>
                                        </DataTrigger>
                                        <DataTrigger Binding="{Binding Result}" Value="Победа черных">
                                            <Setter Property="Background" Value="#FFEBEE"/>
                                            <Setter Property="Foreground" Value="#C62828"/>
                                        </DataTrigger>
                                        <DataTrigger Binding="{Binding Result}" Value="Ничья">
                                            <Setter Property="Background" Value="#E3F2FD"/>
                                            <Setter Property="Foreground" Value="#1565C0"/>
                                        </DataTrigger>
                                        <DataTrigger Binding="{Binding Result}" Value="В процессе">
                                            <Setter Property="Background" Value="#FFF8E1"/>
                                            <Setter Property="Foreground" Value="#FF8F00"/>
                                        </DataTrigger>
                                    </Style.Triggers>
                                </Style>
                            </DataGridTextColumn.ElementStyle>
                        </DataGridTextColumn>
                    </DataGrid.Columns>
                </DataGrid>

                <!-- Статистика -->
                <Border Grid.Row="1" Background="#F5F5F5" Padding="10,8" 
                        BorderBrush="#E0E0E0" BorderThickness="0,1,0,0">
                    <TextBlock Text="{Binding Games.Count, StringFormat=Всего партий: {0}}"
                               FontSize="12" Foreground="#666"/>
                </Border>
            </Grid>
        </Border>

        <!-- Сообщение, если игр нет -->
        <Border Grid.Row="1" Grid.RowSpan="2" 
                Visibility="{Binding NoGames, Converter={StaticResource BoolToVisibilityConverter}}"
                VerticalAlignment="Center" HorizontalAlignment="Center">
            <StackPanel Orientation="Vertical" HorizontalAlignment="Center">
                <TextBlock Text="📭" FontSize="48" HorizontalAlignment="Center" 
                           Foreground="#CCCCCC" Margin="0,0,0,10"/>
                <TextBlock Text="Игр не найдено" FontSize="18" Foreground="#999"
                           HorizontalAlignment="Center" Margin="0,0,0,5"/>
                <TextBlock Text="Сыграйте свою первую партию!" FontSize="12" 
                           Foreground="#666" HorizontalAlignment="Center"/>
            </StackPanel>
        </Border>
    </Grid>
</UserControl>
```

---

## FILE 65: GameHistoryView.xaml.cs

<a id='gamehistoryviewxamlcs'></a>

```csharp
﻿using System.Windows.Controls;
using SmartChess.ViewModels;

namespace SmartChess.Views.UserControls
{
    public partial class GameHistoryView : UserControl
    {
        public GameHistoryView()
        {
            InitializeComponent();
            // Предположим, что HistoryViewModel передаётся как DataContext извне (например, из MainWindow)
            // DataContext = new HistoryViewModel(); // Не рекомендуется создавать VM внутри View
        }
    }
}
```

---

## FILE 66: LoginView.xaml

<a id='loginviewxaml'></a>

```xml
﻿<!-- Views/UserControls/LoginView.xaml -->
<UserControl x:Class="SmartChess.Views.UserControls.LoginView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
             xmlns:converters="clr-namespace:SmartChess.Resources.Converters"
             xmlns:utils="clr-namespace:SmartChess.Utilities"
             mc:Ignorable="d"
             d:DesignHeight="718.35" d:DesignWidth="1154.925"
             Background="White">
    <UserControl.Resources>
        <converters:BoolToVisibilityConverter x:Key="BoolToVisibilityConverter"/>
        <converters:BoolToVisibilityInvertedConverter x:Key="BoolToVisibilityInvertedConverter"/>

        <!-- Стиль для TextBox -->
        <Style x:Key="ModernTextBoxStyle" TargetType="TextBox">
            <Setter Property="Padding" Value="10"/>
            <Setter Property="Margin" Value="0,0,0,15"/>
            <Setter Property="BorderThickness" Value="1"/>
            <Setter Property="BorderBrush" Value="#ccc"/>
            <Setter Property="Background" Value="White"/>
            <Setter Property="FontSize" Value="14"/>
            <Setter Property="VerticalContentAlignment" Value="Center"/>
            <Setter Property="Template">
                <Setter.Value>
                    <ControlTemplate TargetType="TextBox">
                        <Border Background="{TemplateBinding Background}"
                                BorderBrush="{TemplateBinding BorderBrush}"
                                BorderThickness="{TemplateBinding BorderThickness}"
                                CornerRadius="5">
                            <ScrollViewer x:Name="PART_ContentHost" Focusable="false" HorizontalScrollBarVisibility="Hidden" VerticalScrollBarVisibility="Hidden"/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property="IsFocused" Value="True">
                                <Setter Property="BorderBrush" Value="#007ACC"/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>

        <!-- Стиль для PasswordBox -->
        <Style x:Key="ModernPasswordBoxStyle" TargetType="PasswordBox">
            <Setter Property="Padding" Value="10"/>
            <Setter Property="Margin" Value="0,0,0,15"/>
            <Setter Property="BorderThickness" Value="1"/>
            <Setter Property="BorderBrush" Value="#ccc"/>
            <Setter Property="Background" Value="White"/>
            <Setter Property="FontSize" Value="14"/>
            <Setter Property="VerticalContentAlignment" Value="Center"/>
            <Setter Property="Template">
                <Setter.Value>
                    <ControlTemplate TargetType="PasswordBox">
                        <Border Background="{TemplateBinding Background}"
                                BorderBrush="{TemplateBinding BorderBrush}"
                                BorderThickness="{TemplateBinding BorderThickness}"
                                CornerRadius="5">
                            <ScrollViewer x:Name="PART_ContentHost" Focusable="false" HorizontalScrollBarVisibility="Hidden" VerticalScrollBarVisibility="Hidden"/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property="IsFocused" Value="True">
                                <Setter Property="BorderBrush" Value="#007ACC"/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>

        <!-- Стиль для Button -->
        <Style x:Key="ModernButtonStyle" TargetType="Button">
            <Setter Property="Padding" Value="15,10"/>
            <Setter Property="Margin" Value="0,0,10,0"/>
            <Setter Property="Background" Value="#007ACC"/>
            <Setter Property="Foreground" Value="White"/>
            <Setter Property="FontSize" Value="14"/>
            <Setter Property="FontWeight" Value="SemiBold"/>
            <Setter Property="BorderThickness" Value="0"/>
            <Setter Property="Template">
                <Setter.Value>
                    <ControlTemplate TargetType="Button">
                        <Border Background="{TemplateBinding Background}"
                                CornerRadius="5"
                                Padding="{TemplateBinding Padding}">
                            <ContentPresenter HorizontalAlignment="Center" VerticalAlignment="Center"/>
                        </Border>
                        <ControlTemplate.Triggers>
                            <Trigger Property="IsMouseOver" Value="True">
                                <Setter Property="Background" Value="#005A9E"/>
                            </Trigger>
                            <Trigger Property="IsPressed" Value="True">
                                <Setter Property="Background" Value="#003C71"/>
                            </Trigger>
                            <Trigger Property="IsEnabled" Value="False">
                                <Setter Property="Background" Value="#CCCCCC"/>
                                <Setter Property="Foreground" Value="#666666"/>
                            </Trigger>
                        </ControlTemplate.Triggers>
                    </ControlTemplate>
                </Setter.Value>
            </Setter>
        </Style>
    </UserControl.Resources>

    <Grid Margin="20">
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <!-- Добавлена строка для кнопок -->
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>

        <TextBlock Grid.Row="0" Text="Вход" FontSize="24" FontWeight="Bold" HorizontalAlignment="Center" Margin="0,0,0,30"
                   Visibility="{Binding IsRegisterMode, Converter={StaticResource BoolToVisibilityInvertedConverter}}"/>

        <TextBlock Grid.Row="0" Text="Регистрация" FontSize="24" FontWeight="Bold" HorizontalAlignment="Center" Margin="0,0,0,30"
                   Visibility="{Binding IsRegisterMode, Converter={StaticResource BoolToVisibilityConverter}}"/>

        <Label Grid.Row="1" Content="Логин:" FontSize="14" Margin="0,0,0,5"/>
        <TextBox Grid.Row="2" Name="LoginBox" Text="{Binding Login, UpdateSourceTrigger=PropertyChanged}" Style="{StaticResource ModernTextBoxStyle}"/>

        <Label Grid.Row="3" Content="Пароль:" FontSize="14" Margin="0,0,0,5"/>
        <!-- ИСПРАВЛЕНО: Привязка Password через вспомогательный класс -->
        <PasswordBox Grid.Row="4" Name="PasswordBox" utils:PasswordBoxAssistant.BoundPassword="{Binding Password, UpdateSourceTrigger=PropertyChanged}" Style="{StaticResource ModernPasswordBoxStyle}"/>

        <Label Grid.Row="5" Content="Подтвердите пароль:" FontSize="14" Margin="0,0,0,5"
               Visibility="{Binding IsRegisterMode, Converter={StaticResource BoolToVisibilityConverter}}"/>
        <!-- ИСПРАВЛЕНО: Привязка Password через вспомогательный класс -->
        <PasswordBox Grid.Row="6" Name="ConfirmPasswordBox"
                     utils:PasswordBoxAssistant.BoundPassword="{Binding ConfirmPassword, UpdateSourceTrigger=PropertyChanged}"
                     Style="{StaticResource ModernPasswordBoxStyle}"
                     Visibility="{Binding IsRegisterMode, Converter={StaticResource BoolToVisibilityConverter}}" />

        <TextBlock Grid.Row="7" Text="{Binding Message}" Foreground="Red" FontSize="12"
                   Visibility="{Binding HasMessage, Converter={StaticResource BoolToVisibilityConverter}}"
                   Margin="0,0,0,10" HorizontalAlignment="Center"/>

        <!-- Вариант 2: Использование Grid для кнопок "Войти/Регистрация" -->
        <Grid Grid.Row="8"
               HorizontalAlignment="Center" VerticalAlignment="Center"
              Visibility="{Binding IsRegisterMode, Converter={StaticResource BoolToVisibilityInvertedConverter}}">
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="Auto"/>
                <ColumnDefinition Width="Auto"/>
            </Grid.ColumnDefinitions>
            <Button Grid.Column="0" Content="Войти" Command="{Binding LoginCommand}" Style="{StaticResource ModernButtonStyle}" Height="40" Width="290" Margin="0,0,10,0"/>
            <Button Grid.Column="1" Content="Регистрация" Command="{Binding NavigateToRegisterCommand}" Style="{StaticResource ModernButtonStyle}" Height="40" Width="290" Margin="0,0,0,0"/>
        </Grid>

        <!-- Вариант 2: Использование Grid для кнопок "Зарегистрироваться/Назад" -->
        <Grid Grid.Row="8" HorizontalAlignment="Center" VerticalAlignment="Center" 
              Visibility="{Binding IsRegisterMode, Converter={StaticResource BoolToVisibilityConverter}}">
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="Auto"/>
                <ColumnDefinition Width="Auto"/>
            </Grid.ColumnDefinitions>
            <Button Grid.Column="0" Content="Зарегистрироваться" Command="{Binding RegisterCommand}" Style="{StaticResource ModernButtonStyle}" Height="40" Width="290" Margin="0,0,10,0"/>
            <Button Grid.Column="1" Content="Назад" Command="{Binding NavigateToLoginCommand}" Style="{StaticResource ModernButtonStyle}" Height="40" Width="290" Margin="0,0,0,0"/>
        </Grid>
    </Grid>
</UserControl>
```

---

## FILE 67: LoginView.xaml.cs

<a id='loginviewxamlcs'></a>

```csharp
﻿using SmartChess.ViewModels;
using System.Diagnostics;
using System.Windows.Controls;

namespace SmartChess.Views.UserControls
{
    public partial class LoginView : UserControl
    {
        private readonly AuthViewModel? _viewModel;

        public LoginView()
        {
            InitializeComponent();
            System.Diagnostics.Trace.WriteLine($"LoginView DataContext: {DataContext?.GetType()}");

            this.Loaded += (s, e) =>
            {
                Debug.WriteLine($"LoginView DataContext: {DataContext}");
                Debug.WriteLine($"LoginView IsRegisterMode: {(DataContext as AuthViewModel)?.IsRegisterMode}");
            };

            PasswordBox.PasswordChanged += (s, e) =>
            {
                if (DataContext is AuthViewModel vm)
                    vm.Password = PasswordBox.Password;
            };

            ConfirmPasswordBox.PasswordChanged += (s, e) =>
            {
                if (DataContext is AuthViewModel vm)
                    vm.ConfirmPassword = ConfirmPasswordBox.Password;
            };
        }

        public LoginView(AuthViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;
        }
    }
}
```

---

## FILE 68: RegisterView.xaml

<a id='registerviewxaml'></a>

```xml
﻿<UserControl x:Class="SmartChess.Views.UserControls.RegisterView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
             xmlns:local="clr-namespace:SmartChess.Views.UserControls"
             xmlns:converters="clr-namespace:SmartChess.Resources.Converters"
             xmlns:utils="clr-namespace:SmartChess.Utilities"
             mc:Ignorable="d"
             d:DesignHeight="350" d:DesignWidth="400">
    <UserControl.Resources>
        <converters:BoolToVisibilityConverter x:Key="BoolToVisibilityConverter"/>
    </UserControl.Resources>
    <Grid Margin="20">
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>

        <TextBlock Grid.Row="0" Text="Регистрация" FontSize="24" HorizontalAlignment="Center" Margin="0,0,0,20"/>

        <Label Grid.Row="1" Content="Логин:"/>
        <TextBox Grid.Row="2" Name="LoginBox" Text="{Binding Login, UpdateSourceTrigger=PropertyChanged}" Margin="0,0,0,10"/>

        <Label Grid.Row="3" Content="Пароль:"/>
        <!-- ИСПРАВЛЕНО: Привязка Password через вспомогательный класс -->
        <PasswordBox Grid.Row="4" Name="PasswordBox" utils:PasswordBoxAssistant.BoundPassword="{Binding Password, UpdateSourceTrigger=PropertyChanged}" Margin="0,0,0,10"/>

        <Label Grid.Row="5" Content="Подтвердите пароль:"/>
        <!-- ИСПРАВЛЕНО: Привязка Password через вспомогательный класс -->
        <PasswordBox Grid.Row="6" Name="ConfirmPasswordBox" utils:PasswordBoxAssistant.BoundPassword="{Binding ConfirmPassword, UpdateSourceTrigger=PropertyChanged}" Margin="0,0,0,10"/>

        <TextBlock Grid.Row="7" Text="{Binding Message}" Foreground="Red" Visibility="{Binding HasMessage, Converter={StaticResource BoolToVisibilityConverter}}" Margin="0,5,0,10"/>

        <StackPanel Grid.Row="8" Orientation="Horizontal" HorizontalAlignment="Center">
            <Button Content="Зарегистрироваться" Command="{Binding RegisterCommand}" Margin="0,0,10,0"/>
            <Button Content="Назад" Command="{Binding NavigateToLoginCommand}" Margin="10,0,0,0"/>
        </StackPanel>
    </Grid>
</UserControl>
```

---

## FILE 69: RegisterView.xaml.cs

<a id='registerviewxamlcs'></a>

```csharp
﻿// Views/UserControls/RegisterView.xaml.cs
using System.Windows.Controls;
using SmartChess.ViewModels;

namespace SmartChess.Views.UserControls
{
    public partial class RegisterView : UserControl
    {
        private readonly AuthViewModel? _viewModel; // Сделаем поле nullable

        // Конструктор без параметров (для WPF)
        public RegisterView()
        {
            InitializeComponent();
            // В этом случае DataContext может быть установлен позже через DataTemplate
        }

        // Конструктор с параметром (для ручного создания)
        public RegisterView(AuthViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;
        }
    }
}
```

---

## FILE 70: UserProfileView.xaml

<a id='userprofileviewxaml'></a>

```xml
﻿<!-- FILE 69: UserProfileView.xaml - ПОЛНЫЙ КОД -->
<UserControl x:Class="SmartChess.Views.UserControls.UserProfileView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
             xmlns:converters="clr-namespace:SmartChess.Resources.Converters"
             mc:Ignorable="d"
             d:DesignHeight="600" d:DesignWidth="900">

    <UserControl.Resources>
        <converters:BoolToVisibilityConverter x:Key="BoolToVisibilityConverter"/>
        <converters:BoolToVisibilityInvertedConverter x:Key="BoolToVisibilityInvertedConverter"/>

        <Style x:Key="InfoLabelStyle" TargetType="TextBlock">
            <Setter Property="FontSize" Value="14"/>
            <Setter Property="FontWeight" Value="SemiBold"/>
            <Setter Property="Foreground" Value="#555"/>
            <Setter Property="VerticalAlignment" Value="Center"/>
        </Style>

        <Style x:Key="InfoValueStyle" TargetType="TextBlock">
            <Setter Property="FontSize" Value="14"/>
            <Setter Property="FontWeight" Value="Medium"/>
            <Setter Property="Foreground" Value="#333"/>
            <Setter Property="VerticalAlignment" Value="Center"/>
        </Style>
    </UserControl.Resources>

    <Grid Margin="15">
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>

        <!-- Заголовок и кнопка обновления -->
        <Grid Grid.Row="0" Margin="0,0,0,20">
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="*"/>
                <ColumnDefinition Width="Auto"/>
            </Grid.ColumnDefinitions>

            <StackPanel Grid.Column="0" Orientation="Vertical">
                <TextBlock Text="👤 Профиль пользователя" 
                           FontSize="22" FontWeight="Bold" 
                           Foreground="#333"/>
                <TextBlock Text="{Binding StatusMessage}" 
                           FontSize="12" Foreground="#666"
                           Margin="0,5,0,0"/>
            </StackPanel>

            <Button Grid.Column="1" Content="🔄 Обновить" 
                    Command="{Binding RefreshProfileCommand}"
                    Padding="15,8" Background="#4CAF50" 
                    Foreground="White" FontWeight="SemiBold"
                    BorderThickness="0" Cursor="Hand"
                    VerticalAlignment="Center">
                <Button.Resources>
                    <Style TargetType="Border">
                        <Setter Property="CornerRadius" Value="5"/>
                    </Style>
                </Button.Resources>
            </Button>
        </Grid>

        <!-- Индикатор загрузки -->
        <Border Grid.Row="1" 
                Visibility="{Binding ShowLoading, Converter={StaticResource BoolToVisibilityConverter}}"
                Background="#F5F5F5" CornerRadius="8"
                VerticalAlignment="Center" HorizontalAlignment="Center"
                Width="200" Height="100">
            <StackPanel Orientation="Vertical" 
                        HorizontalAlignment="Center" 
                        VerticalAlignment="Center">
                <ProgressBar IsIndeterminate="True" Width="100" Height="6" Margin="0,0,0,10"/>
                <TextBlock Text="Загрузка профиля..." 
                           FontSize="14" Foreground="#666"
                           HorizontalAlignment="Center"/>
            </StackPanel>
        </Border>

        <!-- Карточка профиля -->
        <Border Grid.Row="1" 
                Visibility="{Binding ShowContent, Converter={StaticResource BoolToVisibilityConverter}}"
                Background="White" CornerRadius="12" 
                BorderBrush="#E0E0E0" BorderThickness="1"
                Padding="25" MaxWidth="600" 
                HorizontalAlignment="Center" VerticalAlignment="Top">
            <Grid>
                <Grid.RowDefinitions>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="*"/>
                </Grid.RowDefinitions>

                <!-- Аватар и имя -->
                <Grid Grid.Row="0" Margin="0,0,0,25">
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="Auto"/>
                        <ColumnDefinition Width="*"/>
                    </Grid.ColumnDefinitions>

                    <Border Grid.Column="0" Width="80" Height="80" 
                            Background="#4CAF50" CornerRadius="40"
                            Margin="0,0,20,0">
                        <TextBlock Text="♔" FontSize="36" Foreground="White"
                                   HorizontalAlignment="Center" VerticalAlignment="Center"/>
                    </Border>

                    <StackPanel Grid.Column="1" VerticalAlignment="Center">
                        <TextBlock Text="{Binding User.Login}" 
                                   FontSize="24" FontWeight="Bold" 
                                   Foreground="#333"/>
                        <TextBlock Text="Игрок SmartChess" 
                                   FontSize="14" Foreground="#666"
                                   Margin="0,5,0,0"/>
                    </StackPanel>
                </Grid>

                <!-- Разделитель -->
                <Rectangle Grid.Row="1" Height="1" Fill="#E0E0E0" Margin="0,0,0,20"/>

                <!-- Информация о профиле -->
                <Grid Grid.Row="2" Margin="0,0,0,15">
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="160"/>
                        <ColumnDefinition Width="*"/>
                    </Grid.ColumnDefinitions>

                    <TextBlock Grid.Column="0" Text="Логин:" Style="{StaticResource InfoLabelStyle}"/>
                    <TextBlock Grid.Column="1" Text="{Binding User.Login}" Style="{StaticResource InfoValueStyle}"/>
                </Grid>

                <Grid Grid.Row="3" Margin="0,0,0,15">
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="160"/>
                        <ColumnDefinition Width="*"/>
                    </Grid.ColumnDefinitions>

                    <TextBlock Grid.Column="0" Text="Дата регистрации:" Style="{StaticResource InfoLabelStyle}"/>
                    <TextBlock Grid.Column="1" Text="{Binding AccountAge}" Style="{StaticResource InfoValueStyle}"/>
                </Grid>

                <Grid Grid.Row="4" Margin="0,0,0,15">
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="160"/>
                        <ColumnDefinition Width="*"/>
                    </Grid.ColumnDefinitions>

                    <TextBlock Grid.Column="0" Text="Последний вход:" Style="{StaticResource InfoLabelStyle}"/>
                    <TextBlock Grid.Column="1" Text="{Binding LastLoginFormatted}" Style="{StaticResource InfoValueStyle}"/>
                </Grid>

                <Grid Grid.Row="5" Margin="0,0,0,25">
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="160"/>
                        <ColumnDefinition Width="*"/>
                    </Grid.ColumnDefinitions>

                    <TextBlock Grid.Column="0" Text="Сыграно партий:" Style="{StaticResource InfoLabelStyle}"/>
                    <TextBlock Grid.Column="1" Text="{Binding GamesCount}" Style="{StaticResource InfoValueStyle}"/>
                </Grid>

                <!-- Разделитель -->
                <Rectangle Grid.Row="6" Height="1" Fill="#E0E0E0" Margin="0,0,0,20"/>

                <!-- Статистика -->
                <StackPanel Grid.Row="7" Orientation="Vertical">
                    <TextBlock Text="Статистика игр" FontSize="16" FontWeight="SemiBold"
                               Foreground="#333" Margin="0,0,0,15"/>

                    <WrapPanel>
                        <Border Background="#E3F2FD" CornerRadius="8" Padding="15,10" 
                                Margin="0,0,15,15" MinWidth="120">
                            <StackPanel Orientation="Vertical" HorizontalAlignment="Center">
                                <TextBlock Text="{Binding GamesCount}" FontSize="24" 
                                           FontWeight="Bold" Foreground="#1565C0"
                                           HorizontalAlignment="Center"/>
                                <TextBlock Text="Всего игр" FontSize="12" 
                                           Foreground="#1565C0" HorizontalAlignment="Center"/>
                            </StackPanel>
                        </Border>

                        <!-- Можно добавить больше статистики позже -->
                    </WrapPanel>
                </StackPanel>
            </Grid>
        </Border>

        <!-- Сообщение если нет данных -->
        <Border Grid.Row="1" 
                Visibility="{Binding ShowNoData, Converter={StaticResource BoolToVisibilityConverter}}"
                Background="#F5F5F5" CornerRadius="12" 
                BorderBrush="#E0E0E0" BorderThickness="1"
                Padding="40" MaxWidth="400" 
                HorizontalAlignment="Center" VerticalAlignment="Center">
            <StackPanel Orientation="Vertical" HorizontalAlignment="Center">
                <TextBlock Text="👤" FontSize="48" HorizontalAlignment="Center" 
                           Foreground="#CCCCCC" Margin="0,0,0,15"/>
                <TextBlock Text="Профиль не загружен" FontSize="18" 
                           Foreground="#999" HorizontalAlignment="Center"
                           Margin="0,0,0,10" FontWeight="SemiBold"/>
                <TextBlock Text="{Binding StatusMessage}" FontSize="12" 
                           Foreground="#666" HorizontalAlignment="Center"
                           TextWrapping="Wrap" TextAlignment="Center"/>
            </StackPanel>
        </Border>
    </Grid>
</UserControl>
```

---

## FILE 71: UserProfileView.xaml.cs

<a id='userprofileviewxamlcs'></a>

```csharp
﻿using System.Windows.Controls;
using SmartChess.ViewModels;

namespace SmartChess.Views.UserControls
{
    public partial class UserProfileView : UserControl
    {
        public UserProfileView()
        {
            InitializeComponent();
            // Предположим, что ProfileViewModel передаётся как DataContext извне (например, из MainWindow)
            // DataContext = new ProfileViewModel(); // Не рекомендуется создавать VM внутри View
        }
    }
}
```

---

