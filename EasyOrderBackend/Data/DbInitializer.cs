using EasyOrderBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace EasyOrderBackend.Data;

public static class DbInitializer
{
    public static void Initialize(EasyOrderDbContext context, IConfiguration configuration)
    {
        context.Database.Migrate();
        SeedMenuIfNeeded(context);
        SeedCouponsIfNeeded(context);
        SeedAdminIfConfigured(context, configuration);
    }

    private static void SeedMenuIfNeeded(EasyOrderDbContext context)
    {
        if (context.Categories.Any()) return;

        var categories = new[]
        {
            new Category { Name = "热销推荐", Description = "最受欢迎的菜品", Icon = "🔥", SortOrder = 1, IsActive = true },
            new Category { Name = "主食", Description = "美味主食", Icon = "🍚", SortOrder = 2, IsActive = true },
            new Category { Name = "小吃", Description = "精致小吃", Icon = "🍢", SortOrder = 3, IsActive = true },
            new Category { Name = "饮品", Description = "清爽饮品", Icon = "🥤", SortOrder = 4, IsActive = true },
            new Category { Name = "甜品", Description = "美味甜品", Icon = "🍰", SortOrder = 5, IsActive = true },
            new Category { Name = "时蔬汤煲", Description = "当季蔬菜与暖胃煲仔", Icon = "🥬", SortOrder = 3, IsActive = true }
        };
        context.Categories.AddRange(categories);
        context.SaveChanges();

        var items = new (string Name, string Description, decimal Price, int Category, bool Recommended, bool Spicy)[]
        {
            ("招牌红烧肉", "精选五花肉，慢火炖煮，肥而不腻", 68m, 0, true, false),
            ("麻辣香锅", "多种食材搭配，麻辣鲜香", 58m, 0, true, true),
            ("宫保鸡丁", "鸡肉嫩滑，花生香脆", 48m, 0, true, true),
            ("扬州炒饭", "粒粒分明，配料丰富", 32m, 1, false, false),
            ("牛肉面", "手工拉面，汤底浓郁", 38m, 1, false, false),
            ("炸鸡翅", "外酥里嫩，香辣可口", 28m, 2, false, true),
            ("薯条", "金黄酥脆", 18m, 2, false, false),
            ("珍珠奶茶", "香浓奶茶，Q弹珍珠", 22m, 3, true, false),
            ("冰柠檬茶", "清爽解腻", 18m, 3, false, false),
            ("草莓蛋糕", "新鲜草莓，松软蛋糕", 35m, 4, true, false),
            ("巧克力慕斯", "浓郁巧克力，入口即化", 38m, 4, false, false),
            ("黑椒牛肉粒", "嫩煎牛肉粒搭配彩椒，黑胡椒辛香浓郁", 66m, 0, true, false),
            ("蒜蓉粉丝虾", "鲜虾铺陈粉丝，蒜香入味，鲜甜弹嫩", 72m, 0, true, false),
            ("金汤酸菜鱼", "鱼片滑嫩，金汤酸香开胃，可选微辣或中辣", 78m, 0, true, true),
            ("荷塘小炒", "莲藕、荷兰豆与木耳清脆爽口，低油现炒", 32m, 5, true, false),
            ("菌菇豆腐煲", "多种菌菇与煎豆腐慢煨，鲜香暖胃", 42m, 5, true, false),
            ("桂花冰豆花", "手作嫩豆花淋桂花蜜，清甜顺滑", 18m, 4, true, false),
            ("青提柠檬茶", "鲜青提与柠檬冷泡，果香清爽解腻", 24m, 3, true, false),
            ("芋泥麻薯卷", "绵密芋泥包裹软糯麻薯，甜而不腻", 28m, 4, true, false)
        };

        var generatedImages = new Dictionary<string, string>
        {
            ["招牌红烧肉"] = "/uploads/menu/braised-pork.jpg",
            ["麻辣香锅"] = "/uploads/menu/mala-hotpot.jpg",
            ["宫保鸡丁"] = "/uploads/menu/kung-pao-chicken.jpg",
            ["扬州炒饭"] = "/uploads/menu/yangzhou-fried-rice.jpg",
            ["牛肉面"] = "/uploads/menu/beef-noodles.jpg",
            ["炸鸡翅"] = "/uploads/menu/fried-chicken-wings.jpg",
            ["薯条"] = "/uploads/menu/french-fries.jpg",
            ["珍珠奶茶"] = "/uploads/menu/bubble-milk-tea.jpg",
            ["冰柠檬茶"] = "/uploads/menu/iced-lemon-tea.jpg",
            ["草莓蛋糕"] = "/uploads/menu/strawberry-cake.jpg",
            ["巧克力慕斯"] = "/uploads/menu/chocolate-mousse.jpg",
            ["黑椒牛肉粒"] = "/uploads/menu/black-pepper-beef.jpg",
            ["蒜蓉粉丝虾"] = "/uploads/menu/garlic-vermicelli-shrimp.jpg",
            ["金汤酸菜鱼"] = "/uploads/menu/golden-sauerkraut-fish.jpg",
            ["荷塘小炒"] = "/uploads/menu/lotus-vegetable-stirfry.jpg",
            ["菌菇豆腐煲"] = "/uploads/menu/mushroom-tofu-pot.jpg",
            ["桂花冰豆花"] = "/uploads/menu/osmanthus-tofu-pudding.jpg",
            ["青提柠檬茶"] = "/uploads/menu/grape-lemon-tea.jpg",
            ["芋泥麻薯卷"] = "/uploads/menu/taro-mochi-roll.jpg"
        };

        context.MenuItems.AddRange(items.Select((item, index) => new MenuItem
        {
            Name = item.Name,
            Description = item.Description,
            ImageUrl = generatedImages.GetValueOrDefault(item.Name, $"/static/menu/{index + 1}.jpg"),
            Price = item.Price,
            CategoryId = categories[item.Category].Id,
            IsAvailable = true,
            IsRecommended = item.Recommended,
            IsSpicy = item.Spicy,
            SortOrder = index + 1
        }));
        context.SaveChanges();
    }

    private static void SeedCouponsIfNeeded(EasyOrderDbContext context)
    {
        if (context.Coupons.Any()) return;
        context.Coupons.AddRange(
            new Coupon { Title = "新客立减", Amount = 5m, MinSpend = 0m, ExpireDays = 30, ExpireAt = DateTime.UtcNow.AddYears(1) },
            new Coupon { Title = "满减券", Amount = 10m, MinSpend = 50m, ExpireDays = 30, ExpireAt = DateTime.UtcNow.AddYears(1) });
        context.SaveChanges();
    }

    private static void SeedAdminIfConfigured(EasyOrderDbContext context, IConfiguration configuration)
    {
        var username = configuration["Seed:AdminUsername"]?.Trim();
        var password = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)) return;
        if (password.Length < 12)
            throw new InvalidOperationException("Seed:AdminPassword 至少需要 12 个字符");

        var existing = context.Users.FirstOrDefault(u => u.Username == username);
        if (existing != null)
        {
            if (existing.Role != "Admin")
            {
                existing.Role = "Admin";
                context.SaveChanges();
            }
            return;
        }

        context.Users.Add(new User
        {
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = "Admin",
            IsActive = true
        });
        context.SaveChanges();
    }
}
