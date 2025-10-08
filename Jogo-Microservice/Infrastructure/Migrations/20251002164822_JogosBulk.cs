using Domain.Entity.Enum;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class JogosBulk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
        table: "Jogos",
        columns: new[] { "Id", "Nome", "Empresa", "Preco", "Genero", "Classificacao", "CreateDate", "IsActive" },
        values: new object[,]
        {
            { Guid.Parse("11111111-1111-1111-1111-111111111111").ToString(), "Yakuza 0", "SEGA", 99.90, (int)EGenero.ActionRPG, (int)EClassificacao.A18, DateTime.UtcNow, true},
            { Guid.Parse("11111111-1111-1111-1111-111111111112").ToString(), "Yakuza Kiwami", "SEGA", 99.90, (int)EGenero.ActionRPG, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("11111111-1111-1111-1111-111111111113").ToString(), "Yakuza Kiwami 2", "SEGA", 129.90, (int)EGenero.ActionRPG, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("11111111-1111-1111-1111-111111111114").ToString(), "Yakuza 3 Remastered", "SEGA", 99.90, (int)EGenero.ActionRPG, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("11111111-1111-1111-1111-111111111115").ToString(), "Yakuza 4 Remastered", "SEGA", 99.90, (int)EGenero.ActionRPG, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("11111111-1111-1111-1111-111111111116").ToString(), "Yakuza 5 Remastered", "SEGA", 99.90, (int)EGenero.ActionRPG, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("11111111-1111-1111-1111-111111111117").ToString(), "Yakuza 6: The Song of Life", "SEGA", 149.90, (int)EGenero.ActionRPG, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("11111111-1111-1111-1111-111111111118").ToString(), "Yakuza: Like a Dragon", "SEGA", 199.90, (int)EGenero.RPG, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("11111111-1111-1111-1111-111111111119").ToString(), "Like a Dragon: Ishin!", "SEGA", 249.90, (int)EGenero.ActionRPG, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("11111111-1111-1111-1111-11111111111A").ToString(), "Like a Dragon Gaiden: The Man Who Erased His Name", "SEGA", 299.90, (int)EGenero.ActionRPG, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("11111111-1111-1111-1111-11111111111B").ToString(), "Like a Dragon: Infinite Wealth", "SEGA", 349.90, (int)EGenero.RPG, (int)EClassificacao.A18, DateTime.UtcNow, true },

            { Guid.Parse("22222222-2222-2222-2222-222222222221").ToString(), "The Legend of Zelda: Breath of the Wild", "Nintendo", 299.90, (int)EGenero.Adventure, (int)EClassificacao.A12, DateTime.UtcNow, true },
            { Guid.Parse("22222222-2222-2222-2222-222222222222").ToString(), "God of War Ragnarok", "Santa Monica Studio", 349.90, (int)EGenero.Action, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("22222222-2222-2222-2222-222222222223").ToString(), "Elden Ring", "FromSoftware", 299.90, (int)EGenero.RPG, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("22222222-2222-2222-2222-222222222224").ToString(), "Dark Souls III", "FromSoftware", 199.90, (int)EGenero.RPG, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("22222222-2222-2222-2222-222222222225").ToString(), "Counter-Strike 2", "Valve", 0.00, (int)EGenero.FPS, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("22222222-2222-2222-2222-222222222226").ToString(), "Valorant", "Riot Games", 0.00, (int)EGenero.FPS, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("22222222-2222-2222-2222-222222222227").ToString(), "League of Legends", "Riot Games", 0.00, (int)EGenero.MOBA, (int)EClassificacao.A12, DateTime.UtcNow, true },
            { Guid.Parse("22222222-2222-2222-2222-222222222228").ToString(), "Fortnite", "Epic Games", 0.00, (int)EGenero.BattleRoyale, (int)EClassificacao.A12, DateTime.UtcNow, true },
            { Guid.Parse("22222222-2222-2222-2222-222222222229").ToString(), "Minecraft", "Mojang", 129.90, (int)EGenero.Sandbox, (int)EClassificacao.Livre, DateTime.UtcNow, true },
            { Guid.Parse("22222222-2222-2222-2222-22222222222A").ToString(), "Grand Theft Auto V", "Rockstar Games", 99.90, (int)EGenero.OpenWorld, (int)EClassificacao.A18, DateTime.UtcNow, true },

            { Guid.Parse("33333333-3333-3333-3333-333333333331").ToString(), "Red Dead Redemption 2", "Rockstar Games", 249.90, (int)EGenero.OpenWorld, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333332").ToString(), "Cyberpunk 2077", "CD Projekt Red", 199.90, (int)EGenero.RPG, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333333").ToString(), "The Witcher 3: Wild Hunt", "CD Projekt Red", 149.90, (int)EGenero.RPG, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333334").ToString(), "Overwatch 2", "Blizzard", 0.00, (int)EGenero.FPS, (int)EClassificacao.A12, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333335").ToString(), "Diablo IV", "Blizzard", 299.90, (int)EGenero.ActionRPG, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333336").ToString(), "Starfield", "Bethesda", 349.90, (int)EGenero.RPG, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333337").ToString(), "Fallout 4", "Bethesda", 99.90, (int)EGenero.RPG, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333338").ToString(), "Skyrim Special Edition", "Bethesda", 149.90, (int)EGenero.RPG, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333339").ToString(), "Assassin's Creed Valhalla", "Ubisoft", 199.90, (int)EGenero.Action, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-33333333333A").ToString(), "Far Cry 6", "Ubisoft", 199.90, (int)EGenero.FPS, (int)EClassificacao.A18, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-33333333333B").ToString(), "Rainbow Six Siege", "Ubisoft", 99.90, (int)EGenero.FPS, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-33333333333C").ToString(), "Hollow Knight", "Team Cherry", 59.90, (int)EGenero.Metroidvania, (int)EClassificacao.A10, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-33333333333D").ToString(), "Celeste", "Maddy Makes Games", 39.90, (int)EGenero.Platform, (int)EClassificacao.A10, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-33333333333E").ToString(), "Stardew Valley", "ConcernedApe", 29.90, (int)EGenero.Simulation, (int)EClassificacao.Livre, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-33333333333F").ToString(), "Hades", "Supergiant Games", 79.90, (int)EGenero.Roguelike, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333340").ToString(), "Among Us", "Innersloth", 10.00, (int)EGenero.Party, (int)EClassificacao.Livre, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333341").ToString(), "Dota 2", "Valve", 0.00, (int)EGenero.MOBA, (int)EClassificacao.A12, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333342").ToString(), "PUBG: Battlegrounds", "Krafton", 0.00, (int)EGenero.BattleRoyale, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333343").ToString(), "Destiny 2", "Bungie", 0.00, (int)EGenero.FPS, (int)EClassificacao.A16, DateTime.UtcNow, true },
            { Guid.Parse("33333333-3333-3333-3333-333333333344").ToString(), "Monster Hunter: World", "Capcom", 149.90, (int)EGenero.ActionRPG, (int)EClassificacao.A16, DateTime.UtcNow, true }
        }
    );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
