
using System;
using System.Collections.Generic;
using System.Linq;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AppForSEII.API.Data;

public class SeedData
{
    public static void Initialize(
        ApplicationDbContext dbContext,
        IServiceProvider serviceProvider,
        ILogger logger)
    {
        var roleManager =
            serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        var userManager =
            serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var roles = new List<string>
        {
            "Administrator",
            "Employee",
            "Customer"
        };

        SeedRoles(roleManager, roles);
        SeedUsers(userManager, roles);
        SeedSports(dbContext);
        SeedInterests(dbContext, userManager);
        SeedTeams(dbContext, userManager);
        SeedGame(dbContext);
        SeedReferees(dbContext, userManager);
        SeedItems(dbContext);
        SeedPurchases(dbContext);

        logger.LogInformation("Seed data initialized successfully.");
    }

    private static void SeedRoles(
        RoleManager<IdentityRole> roleManager,
        List<string> roles)
    {
        foreach (string roleName in roles)
        {
            bool roleExists = roleManager
                .RoleExistsAsync(roleName)
                .GetAwaiter()
                .GetResult();

            if (!roleExists)
            {
                var result = roleManager
                    .CreateAsync(new IdentityRole(roleName))
                    .GetAwaiter()
                    .GetResult();

                EnsureSucceeded(result, $"Create role {roleName}");
            }
        }
    }

    private static void SeedUsers(
        UserManager<ApplicationUser> userManager,
        List<string> roles)
    {
        var users = new[]
        {
            (
                Id: "1",
                Name: "Petra",
                Surname: "Peric",
                Email: "petra@alu.uclm.es",
                BirthDate: new DateOnly(1990, 5, 15),
                Age: 36,
                Gender: Gender.Female,
                Role: roles[0],
                Password: "Password1234%"
            ),
            (
                Id: "2",
                Name: "Peter",
                Surname: "Jackson",
                Email: "peter@alu.uclm.es",
                BirthDate: new DateOnly(2001, 3, 10),
                Age: 25,
                Gender: Gender.Male,
                Role: roles[2],
                Password: "OtherPass12$"
            ),
            (
                Id: "3",
                Name: "Ana",
                Surname: "Horvat",
                Email: "ana@alu.uclm.es",
                BirthDate: new DateOnly(2002, 6, 20),
                Age: 24,
                Gender: Gender.Female,
                Role: roles[2],
                Password: "OtherPass12$"
            ),
            (
                Id: "4",
                Name: "Luka",
                Surname: "Novak",
                Email: "luka@alu.uclm.es",
                BirthDate: new DateOnly(2000, 9, 5),
                Age: 26,
                Gender: Gender.Male,
                Role: roles[2],
                Password: "OtherPass12$"
            ),
            (
                Id: "5",
                Name: "Mia",
                Surname: "Kovač",
                Email: "mia@alu.uclm.es",
                BirthDate: new DateOnly(2003, 11, 12),
                Age: 22,
                Gender: Gender.Female,
                Role: roles[2],
                Password: "OtherPass12$"
            ),
            (
                Id: "6",
                Name: "Ivan",
                Surname: "Marić",
                Email: "ivan@alu.uclm.es",
                BirthDate: new DateOnly(1999, 1, 25),
                Age: 27,
                Gender: Gender.Male,
                Role: roles[2],
                Password: "OtherPass12$"
            )
        };

        foreach (var data in users)
        {
            ApplicationUser? user = userManager
                .FindByNameAsync(data.Email)
                .GetAwaiter()
                .GetResult();

            if (user == null)
            {
                user = new ApplicationUser(
                    data.Id,
                    data.Name,
                    data.Surname,
                    data.Email)
                {
                    BirthDate = data.BirthDate,
                    Age = data.Age,
                    Gender = data.Gender,
                    EmailConfirmed = true
                };

                IdentityResult createResult = userManager
                    .CreateAsync(user, data.Password)
                    .GetAwaiter()
                    .GetResult();

                EnsureSucceeded(createResult, $"Create user {data.Email}");
            }
            else
            {
                user.Name = data.Name;
                user.Surname = data.Surname;
                user.BirthDate = data.BirthDate;
                user.Age = data.Age;
                user.Gender = data.Gender;

                IdentityResult updateResult = userManager
                    .UpdateAsync(user)
                    .GetAwaiter()
                    .GetResult();

                EnsureSucceeded(updateResult, $"Update user {data.Email}");
            }

            bool alreadyHasRole = userManager
                .IsInRoleAsync(user, data.Role)
                .GetAwaiter()
                .GetResult();

            if (!alreadyHasRole)
            {
                IdentityResult roleResult = userManager
                    .AddToRoleAsync(user, data.Role)
                    .GetAwaiter()
                    .GetResult();

                EnsureSucceeded(roleResult, $"Assign role to {data.Email}");
            }
        }
    }


public static void SeedSports(ApplicationDbContext dbContext)
{
    var sportsToSeed = new[]
    {
        new Sport(
            "Football",
            11,
            2,
            1,
            "Football is a team sport played between two teams.",
            "Two teams compete to score goals."
        ),
        new Sport(
            "Basketball",
            5,
            2,
            2,
            "Basketball is a team sport played on a court.",
            "Two teams compete to score points by shooting the ball into the basket."
        ),
        new Sport(
            "Futsal",
            5,
            2,
            2,
            "Futsal is an indoor version of football.",
            "Two teams of five players compete to score goals."
        )
    };

    foreach (var sport in sportsToSeed)
    {
        var existingSport = dbContext.Sports
            .SingleOrDefault(s => s.Name == sport.Name);

        if (existingSport == null)
        {
            dbContext.Sports.Add(sport);
        }
        else
        {
            existingSport.MinimumNumberOfPlayers =
                sport.MinimumNumberOfPlayers;

            existingSport.MinimumNumberOfTeams =
                sport.MinimumNumberOfTeams;

            existingSport.NumberOfReferees =
                sport.NumberOfReferees;

            existingSport.Description =
                sport.Description;

            existingSport.BasicRules =
                sport.BasicRules;
        }
    }

    dbContext.SaveChanges();
}


    private static void SeedItems(ApplicationDbContext dbContext)
    {
        Sport football = dbContext.Sports
            .Single(sport => sport.Name == "Football");

        Sport basketball = dbContext.Sports
            .Single(sport => sport.Name == "Basketball");

        var itemsToSeed = new[]
        {new Item("Football", "Adidas", 39.99m, recommendedAge: null, gender: Gender.Male, size: "5", quantityAvailableForPurchase: 100, sport: football),
         new Item("Basketball Shoes", "Nike", 79.99m, recommendedAge: 16, gender: Gender.Female, size: "M", quantityAvailableForPurchase: 100, sport: basketball)};

        foreach (Item item in itemsToSeed)
        {
            // Item.Name is unique, so skip rows that are already in the database.
            if (!dbContext.Items.Any(existing => existing.Name == item.Name))
            {
                dbContext.Items.Add(item);
            }
        }

        dbContext.SaveChanges();
    }


    private static void SeedPurchases(ApplicationDbContext dbContext)
    {
        const string customerEmail = "peter@alu.uclm.es";
        const string purchaseDescription = "Seed purchase for GetPurchase";

        var customer = dbContext.Users.SingleOrDefault(
            user => user.Email == customerEmail)
            ?? throw new InvalidOperationException(
                $"Seed user {customerEmail} was not found.");

        // Make startup seeding repeatable: don't add the same purchase again.
        if (dbContext.Purchases.Any(purchase => purchase.UserId == customer.Id && purchase.PurchaseDescription == purchaseDescription))
            {
                return;
            }

            var football = dbContext.Items.SingleOrDefault(item => item.Name == "Football") ?? 
            throw new InvalidOperationException("Seed item Football was not found.");

            const int quantity = 2;

            if (football.QuantityAvailableForPurchase < quantity)
            {
                throw new InvalidOperationException(
                    "There is not enough Football stock for the seed purchase.");
            }

        var purchase = new Purchase(
            customer,
            "123 University Street",
            "Albacete",
            "Albacete",
            "4111111111111111", // Test card number; do not use real card data.
            "123",
            "12/30",
            purchaseDescription)
        {
            PurchaseDate = new DateTime(2026, 11, 9, 12, 0, 0, DateTimeKind.Utc)
        };

        purchase.PurchaseItems.Add(new PurchaseItem(purchase, football, quantity));

        purchase.TotalPrice = purchase.PurchaseItems.Sum(purchaseItem => purchaseItem.Price * purchaseItem.Quantity);

        // Match CreatePurchase's inventory behavior.
        football.QuantityAvailableForPurchase -= quantity;

        dbContext.Purchases.Add(purchase);
        dbContext.SaveChanges();
    }

    private static void SeedGame(ApplicationDbContext dbContext)
{
    var football = dbContext.Sports
        .SingleOrDefault(s => s.Name == "Football")
        ?? throw new InvalidOperationException(
            "Football sport was not found.");

    var basketball = dbContext.Sports
        .SingleOrDefault(s => s.Name == "Basketball")
        ?? throw new InvalidOperationException(
            "Basketball sport was not found.");

    var futsal = dbContext.Sports
        .SingleOrDefault(s => s.Name == "Futsal")
        ?? throw new InvalidOperationException(
            "Futsal sport was not found.");

    var responsible = dbContext.Users
        .SingleOrDefault(u => u.Email == "petra@alu.uclm.es")
        ?? throw new InvalidOperationException(
            "Responsible user was not found.");

    var gamesToSeed = new[]
    {
        new Game
        {
            Name = "Football Friendly Match",
            Date = DateTime.Today.AddDays(7).AddHours(16),
            Place = "Albacete Stadium",
            Description = "Friendly football match between local teams.",
            SportId = football.Id,
            ResponsibleId = responsible.Id
        },
        new Game
        {
            Name = "Basketball Tournament",
            Date = DateTime.Today.AddDays(10).AddHours(18),
            Place = "University Sports Center",
            Description = "Basketball tournament for university teams.",
            SportId = basketball.Id,
            ResponsibleId = responsible.Id
        },
        new Game
        {
            Name = "Futsal League Match",
            Date = DateTime.Today.AddDays(14).AddHours(17),
            Place = "Albacete Sports Hall",
            Description = "Futsal league match between local teams.",
            SportId = futsal.Id,
            ResponsibleId = responsible.Id
        }
    };

    foreach (var game in gamesToSeed)
    {
        var existingGame = dbContext.Set<Game>()
            .SingleOrDefault(g => g.Name == game.Name);

        if (existingGame == null)
        {
            dbContext.Set<Game>().Add(game);
        }
        else if (existingGame.Date <= DateTime.Now)
        {
            existingGame.Date = game.Date;
        }
    }

    dbContext.SaveChanges();
}

    private static void SeedTeams(
    ApplicationDbContext dbContext,
    UserManager<ApplicationUser> userManager)
    {
        var teams = new[]
        {
            (Name: "Lions", CaptainEmail: "petra@alu.uclm.es", SportName: "Futsal",
                MaxMembers: 5, MinAge: 18, MaxAge: 40, Description: "Futsal team for weekend games",
                Invited: new[]
                {
                    (Email: "peter@alu.uclm.es", Message: "Join the Lions, we play every Saturday!", Accepted: true),
                    (Email: "ivan@alu.uclm.es", Message: "We need a good player like you", Accepted: false)
                }),
            (Name: "Eagles", CaptainEmail: "ana@alu.uclm.es", SportName: "Basketball",
                MaxMembers: 6, MinAge: 20, MaxAge: 30, Description: "Basketball team of the university",
                Invited: new[]
                {
                    (Email: "mia@alu.uclm.es", Message: "Want to play basketball with us?", Accepted: true),
                    (Email: "luka@alu.uclm.es", Message: "Join the Eagles!", Accepted: false)
                }),
            (Name: "Sharks", CaptainEmail: "luka@alu.uclm.es", SportName: "Futsal",
                MaxMembers: 5, MinAge: 18, MaxAge: 40, Description: "Futsal team that trains on Tuesdays",
                Invited: new[]
                {
                    (Email: "mia@alu.uclm.es", Message: "Join the Sharks for futsal!", Accepted: true),
                    (Email: "ana@alu.uclm.es", Message: "We would love you in our team", Accepted: false)
                }),
            (Name: "Bulls", CaptainEmail: "peter@alu.uclm.es", SportName: "Basketball",
                MaxMembers: 6, MinAge: 20, MaxAge: 35, Description: "Basketball team for evening games",
                Invited: new[]
                {
                    (Email: "petra@alu.uclm.es", Message: "Play basketball with the Bulls!", Accepted: true),
                    (Email: "ivan@alu.uclm.es", Message: "Join the Bulls!", Accepted: false)
                })
        };

        foreach (var data in teams)
        {
            if (dbContext.Teams.Any(team => team.Name == data.Name))
            {
                continue;
            }

            ApplicationUser captain = userManager
                .FindByNameAsync(data.CaptainEmail)
                .GetAwaiter()
                .GetResult()
                ?? throw new InvalidOperationException(
                    $"Seed user {data.CaptainEmail} was not found.");

            Sport sport = dbContext.Sports.Single(
                item => item.Name == data.SportName);

            var newTeam = new Team(data.Name, data.MaxMembers, data.MinAge, data.MaxAge,
                captain, sport, data.Description);
            dbContext.Teams.Add(newTeam);
            dbContext.SaveChanges();

            foreach (var invitation in data.Invited)
            {
                ApplicationUser user = userManager
                    .FindByNameAsync(invitation.Email)
                    .GetAwaiter()
                    .GetResult()
                    ?? throw new InvalidOperationException(
                        $"Seed user {invitation.Email} was not found.");

                dbContext.TeamInvitations.Add(
                    new TeamInvitation(user.Id, newTeam.Id, invitation.Message)
                    {
                        InvitationAccepted = invitation.Accepted
                    });
            }

            dbContext.SaveChanges();
        }
    }

    private static void SeedInterests(
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager)
    {
        var interests = new[]
        {
            (Email: "petra@alu.uclm.es", SportName: "Futsal", Skill: 4),
            (Email: "petra@alu.uclm.es", SportName: "Basketball", Skill: 3),

            (Email: "peter@alu.uclm.es", SportName: "Futsal", Skill: 5),
            (Email: "peter@alu.uclm.es", SportName: "Basketball", Skill: 4),
            (Email: "peter@alu.uclm.es", SportName: "Football", Skill: 3),

            (Email: "ana@alu.uclm.es", SportName: "Futsal", Skill: 3),
            (Email: "ana@alu.uclm.es", SportName: "Basketball", Skill: 5),
            (Email: "ana@alu.uclm.es", SportName: "Football", Skill: 4),

            (Email: "luka@alu.uclm.es", SportName: "Futsal", Skill: 4),
            (Email: "luka@alu.uclm.es", SportName: "Basketball", Skill: 2),

            (Email: "mia@alu.uclm.es", SportName: "Futsal", Skill: 2),
            (Email: "mia@alu.uclm.es", SportName: "Basketball", Skill: 4),

            (Email: "ivan@alu.uclm.es", SportName: "Futsal", Skill: 5),
            (Email: "ivan@alu.uclm.es", SportName: "Basketball", Skill: 3),
            (Email: "ivan@alu.uclm.es", SportName: "Football", Skill: 2)
        };

        foreach (var data in interests)
        {
            ApplicationUser user = userManager
                .FindByNameAsync(data.Email)
                .GetAwaiter()
                .GetResult()
                ?? throw new InvalidOperationException(
                    $"Seed user {data.Email} was not found.");

            Sport sport = dbContext.Sports.Single(
                item => item.Name == data.SportName);

            InterestedIn? interest = dbContext.InterestedIns
                .SingleOrDefault(item =>
                    item.UserId == user.Id &&
                    item.SportId == sport.Id);

            if (interest == null)
            {
                dbContext.InterestedIns.Add(new InterestedIn(
                    user.Id,
                    sport.Id,
                    data.Skill));
            }
            else
            {
                interest.Skill = data.Skill;
            }

            dbContext.SaveChanges();
        }

        dbContext.SaveChanges();
    }

    private static void EnsureSucceeded(
        IdentityResult result,
        string operation)
    {
        if (!result.Succeeded)
        {
            string errors = string.Join(
                "; ",
                result.Errors.Select(error => error.Description));

            throw new InvalidOperationException(
                $"{operation} failed: {errors}");
        }
    }

    private static void SeedReferees(
    ApplicationDbContext dbContext,
    UserManager<ApplicationUser> userManager)
    {
        Sport football = dbContext.Sports
            .Single(sport => sport.Name == "Football");

        Sport basketball = dbContext.Sports
            .Single(sport => sport.Name == "Basketball");

        Sport futsal = dbContext.Sports
            .Single(sport => sport.Name == "Futsal");

        SeedRefereeIfMissing(
            userManager,
            "referee1@alu.uclm.es",
            "seed-referee-1",
            "Alex",
            "Rivera",
            football.Id,
            4,
            5,
            Gender.Other);

        SeedRefereeIfMissing(
            userManager,
            "referee2@alu.uclm.es",
            "seed-referee-2",
            "Sam",
            "Lopez",
            football.Id,
            3,
            2,
            Gender.Other);

        SeedRefereeIfMissing(
            userManager,
            "referee3@alu.uclm.es",
            "seed-referee-3",
            "Maya",
            "Johnson",
            football.Id,
            2,
            1,
            Gender.Female);

        SeedRefereeIfMissing(
            userManager,
            "referee4@alu.uclm.es",
            "seed-referee-4",
            "Daniel",
            "Costa",
            football.Id,
            5,
            12,
            Gender.Male);

        SeedRefereeIfMissing(
            userManager,
            "referee5@alu.uclm.es",
            "seed-referee-5",
            "Jordan",
            "Lee",
            basketball.Id,
            4,
            6,
            Gender.Male);

        SeedRefereeIfMissing(
            userManager,
            "referee6@alu.uclm.es",
            "seed-referee-6",
            "Mina",
            "Patel",
            basketball.Id,
            3,
            2,
            Gender.Female);

        SeedRefereeIfMissing(
            userManager,
            "referee7@alu.uclm.es",
            "seed-referee-7",
            "Chris",
            "Morgan",
            basketball.Id,
            5,
            15,
            Gender.Other);

        SeedRefereeIfMissing(
            userManager,
            "referee8@alu.uclm.es",
            "seed-referee-8",
            "Aitana",
            "Ruiz",
            futsal.Id,
            4,
            3,
            Gender.Female);

        SeedRefereeIfMissing(
            userManager,
            "referee9@alu.uclm.es",
            "seed-referee-9",
            "Lucas",
            "Martin",
            futsal.Id,
            2,
            1,
            Gender.Male);

        SeedRefereeIfMissing(
            userManager,
            "referee10@alu.uclm.es",
            "seed-referee-10",
            "Sofia",
            "Navarro",
            futsal.Id,
            5,
            10,
            Gender.Female);
    }

    private static void SeedRefereeIfMissing(
        UserManager<ApplicationUser> userManager,
        string email,
        string id,
        string name,
        string surname,
        int sportId,
        int rating,
        int yearsRefereeing,
        Gender gender)
    {
        if (userManager.FindByNameAsync(email).GetAwaiter().GetResult() != null)
        {
            return;
        }

        var referee = new Referee(
            id,
            name,
            surname,
            email,
            sportId,
            rating,
            yearsRefereeing)
        {
            BirthDate = new DateOnly(1985, 1, 1),
            Gender = gender,
            EmailConfirmed = true
        };

        var result = userManager
            .CreateAsync(referee, "RefereePass123!")
            .GetAwaiter()
            .GetResult();

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Could not seed referee {email}: " +
                string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}
