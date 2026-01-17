using Microsoft.EntityFrameworkCore;
using System.Data;
using EasyOrderBackend.Data;
using EasyOrderBackend.Models;

namespace EasyOrderBackend.Data
{
    public class DbInitializer
    {
        public static void Initialize(EasyOrderDbContext context)
        {
            context.Database.EnsureCreated();
            EnsureExtraTables(context);
            SeedCouponsIfNeeded(context);

            if (context.Categories.Any())
            {
                var itemsToFix = context.MenuItems
                    .Where(m => m.ImageUrl.Contains("unsplash.com") || m.ImageUrl.Contains("images.unsplash.com") || m.ImageUrl.Contains("picsum.photos") || m.ImageUrl.Contains("example.com"))
                    .ToList();

                if (itemsToFix.Count > 0)
                {
                    for (var i = 0; i < itemsToFix.Count; i++)
                    {
                        itemsToFix[i].ImageUrl = "";
                    }
                    context.SaveChanges();
                }

                return;
            }

            var categories = new List<Category>
            {
                new()
                {
                    Name = "热销推荐",
                    Description = "最受欢迎的菜品",
                    Icon = "🔥",
                    SortOrder = 1,
                    IsActive = true
                },
                new()
                {
                    Name = "主食",
                    Description = "美味主食",
                    Icon = "🍚",
                    SortOrder = 2,
                    IsActive = true
                },
                new()
                {
                    Name = "小吃",
                    Description = "精致小吃",
                    Icon = "🍢",
                    SortOrder = 3,
                    IsActive = true
                },
                new()
                {
                    Name = "饮品",
                    Description = "清爽饮品",
                    Icon = "🥤",
                    SortOrder = 4,
                    IsActive = true
                },
                new()
                {
                    Name = "甜品",
                    Description = "美味甜品",
                    Icon = "🍰",
                    SortOrder = 5,
                    IsActive = true
                }
            };

            context.Categories.AddRange(categories);
            context.SaveChanges();

            var menuItems = new List<MenuItem>
            {
                new()
                {
                    Name = "招牌红烧肉",
                    Description = "精选五花肉，慢火炖煮，肥而不腻，入口即化",
                    ImageUrl = "",
                    Price = 68,
                    CategoryId = 1,
                    IsAvailable = true,
                    IsRecommended = true,
                    IsSpicy = false,
                    SortOrder = 1
                },
                new()
                {
                    Name = "麻辣香锅",
                    Description = "多种食材搭配，麻辣鲜香，回味无穷",
                    ImageUrl = "",
                    Price = 58,
                    CategoryId = 1,
                    IsAvailable = true,
                    IsRecommended = true,
                    IsSpicy = true,
                    SortOrder = 2
                },
                new()
                {
                    Name = "宫保鸡丁",
                    Description = "经典川菜，鸡肉嫩滑，花生香脆，酸甜微辣",
                    ImageUrl = "",
                    Price = 48,
                    CategoryId = 1,
                    IsAvailable = true,
                    IsRecommended = true,
                    IsSpicy = true,
                    SortOrder = 3
                },
                new()
                {
                    Name = "扬州炒饭",
                    Description = "粒粒分明，配料丰富，香味扑鼻",
                    ImageUrl = "",
                    Price = 32,
                    CategoryId = 2,
                    IsAvailable = true,
                    IsRecommended = false,
                    IsSpicy = false,
                    SortOrder = 1
                },
                new()
                {
                    Name = "牛肉面",
                    Description = "手工拉面，牛肉鲜嫩，汤底浓郁",
                    ImageUrl = "",
                    Price = 38,
                    CategoryId = 2,
                    IsAvailable = true,
                    IsRecommended = false,
                    IsSpicy = false,
                    SortOrder = 2
                },
                new()
                {
                    Name = "炸鸡翅",
                    Description = "外酥里嫩，香辣可口",
                    ImageUrl = "",
                    Price = 28,
                    CategoryId = 3,
                    IsAvailable = true,
                    IsRecommended = false,
                    IsSpicy = true,
                    SortOrder = 1
                },
                new()
                {
                    Name = "薯条",
                    Description = "金黄酥脆，外焦里嫩",
                    ImageUrl = "",
                    Price = 18,
                    CategoryId = 3,
                    IsAvailable = true,
                    IsRecommended = false,
                    IsSpicy = false,
                    SortOrder = 2
                },
                new()
                {
                    Name = "珍珠奶茶",
                    Description = "香浓奶茶，Q弹珍珠，甜蜜享受",
                    ImageUrl = "",
                    Price = 22,
                    CategoryId = 4,
                    IsAvailable = true,
                    IsRecommended = true,
                    IsSpicy = false,
                    SortOrder = 1
                },
                new()
                {
                    Name = "冰柠檬茶",
                    Description = "清爽解腻，夏日必备",
                    ImageUrl = "",
                    Price = 18,
                    CategoryId = 4,
                    IsAvailable = true,
                    IsRecommended = false,
                    IsSpicy = false,
                    SortOrder = 2
                },
                new()
                {
                    Name = "草莓蛋糕",
                    Description = "新鲜草莓，松软蛋糕，甜蜜滋味",
                    ImageUrl = "",
                    Price = 35,
                    CategoryId = 5,
                    IsAvailable = true,
                    IsRecommended = true,
                    IsSpicy = false,
                    SortOrder = 1
                },
                new()
                {
                    Name = "巧克力慕斯",
                    Description = "浓郁巧克力，入口即化",
                    ImageUrl = "",
                    Price = 38,
                    CategoryId = 5,
                    IsAvailable = true,
                    IsRecommended = false,
                    IsSpicy = false,
                    SortOrder = 2
                }
            };

            context.MenuItems.AddRange(menuItems);
            context.SaveChanges();

            var user = new User
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                Email = "admin@easyorder.com",
                Phone = "13800138000",
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            context.Users.Add(user);
            context.SaveChanges();
        }

        private static void EnsureExtraTables(EasyOrderDbContext context)
        {
            context.Database.ExecuteSqlRaw(@"
CREATE TABLE IF NOT EXISTS `Coupons` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Title` varchar(200) NOT NULL,
  `Amount` decimal(10,2) NOT NULL,
  `MinSpend` decimal(10,2) NOT NULL,
  `ExpireAt` datetime(6) NOT NULL,
  `IsActive` tinyint(1) NOT NULL DEFAULT 1,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`)
) CHARACTER SET utf8mb4;");

            context.Database.ExecuteSqlRaw(@"
CREATE TABLE IF NOT EXISTS `InvoiceProfiles` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `Title` varchar(200) NOT NULL,
  `TaxNo` varchar(100) NOT NULL,
  `Email` varchar(200) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE INDEX `UX_InvoiceProfiles_UserId` (`UserId`),
  CONSTRAINT `FK_InvoiceProfiles_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE CASCADE
) CHARACTER SET utf8mb4;");

            context.Database.ExecuteSqlRaw(@"
CREATE TABLE IF NOT EXISTS `Addresses` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Phone` varchar(50) NOT NULL,
  `Detail` varchar(500) NOT NULL,
  `IsDefault` tinyint(1) NOT NULL DEFAULT 0,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  INDEX `IX_Addresses_UserId` (`UserId`),
  CONSTRAINT `FK_Addresses_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE CASCADE
) CHARACTER SET utf8mb4;");

            context.Database.ExecuteSqlRaw(@"
CREATE TABLE IF NOT EXISTS `Messages` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `Title` varchar(200) NOT NULL,
  `Body` varchar(2000) NOT NULL,
  `Category` varchar(20) NOT NULL DEFAULT 'System',
  `PeerUserId` int NULL,
  `SenderRole` varchar(10) NOT NULL DEFAULT '',
  `IsRead` tinyint(1) NOT NULL DEFAULT 0,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  INDEX `IX_Messages_UserId_IsRead_CreatedAt` (`UserId`, `IsRead`, `CreatedAt`),
  CONSTRAINT `FK_Messages_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE CASCADE
) CHARACTER SET utf8mb4;");

            context.Database.ExecuteSqlRaw(@"
CREATE TABLE IF NOT EXISTS `ChatMessages` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `SenderRole` varchar(10) NOT NULL DEFAULT 'User',
  `Content` varchar(2000) NOT NULL,
  `IsReadByUser` tinyint(1) NOT NULL DEFAULT 0,
  `IsReadByAdmin` tinyint(1) NOT NULL DEFAULT 0,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  INDEX `IX_ChatMessages_UserId_CreatedAt` (`UserId`, `CreatedAt`),
  INDEX `IX_ChatMessages_UserId_IsReadByAdmin_CreatedAt` (`UserId`, `IsReadByAdmin`, `CreatedAt`),
  INDEX `IX_ChatMessages_UserId_IsReadByUser_CreatedAt` (`UserId`, `IsReadByUser`, `CreatedAt`),
  CONSTRAINT `FK_ChatMessages_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE CASCADE
) CHARACTER SET utf8mb4;");

            context.Database.ExecuteSqlRaw(@"
CREATE TABLE IF NOT EXISTS `TableQrCodes` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `TableNumber` varchar(50) NOT NULL,
  `QrContent` varchar(500) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE INDEX `UX_TableQrCodes_TableNumber` (`TableNumber`)
) CHARACTER SET utf8mb4;");

            context.Database.ExecuteSqlRaw(@"
CREATE TABLE IF NOT EXISTS `UserCoupons` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `CouponId` int NOT NULL,
  `IsUsed` tinyint(1) NOT NULL DEFAULT 0,
  `UsedAt` datetime(6) NULL,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE INDEX `UX_UserCoupons_UserId_CouponId` (`UserId`, `CouponId`),
  INDEX `IX_UserCoupons_CouponId` (`CouponId`),
  CONSTRAINT `FK_UserCoupons_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_UserCoupons_Coupons_CouponId` FOREIGN KEY (`CouponId`) REFERENCES `Coupons` (`Id`) ON DELETE CASCADE
) CHARACTER SET utf8mb4;");

            context.Database.ExecuteSqlRaw(@"
CREATE TABLE IF NOT EXISTS `Reviews` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `Username` varchar(50) NOT NULL DEFAULT '',
  `MenuItemId` int NOT NULL,
  `OrderId` int NOT NULL,
  `Rating` int NOT NULL,
  `Comment` varchar(1000) NULL,
  `CreatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`Id`),
  INDEX `IX_Reviews_UserId` (`UserId`),
  INDEX `IX_Reviews_MenuItemId` (`MenuItemId`),
  INDEX `IX_Reviews_OrderId` (`OrderId`),
  CONSTRAINT `FK_Reviews_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE CASCADE,
  CONSTRAINT `FK_Reviews_MenuItems_MenuItemId` FOREIGN KEY (`MenuItemId`) REFERENCES `MenuItems` (`Id`) ON DELETE RESTRICT,
  CONSTRAINT `FK_Reviews_Orders_OrderId` FOREIGN KEY (`OrderId`) REFERENCES `Orders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET utf8mb4;");

            EnsureColumn(context, "MenuItems", "SpiceOptions", "varchar(200) NOT NULL DEFAULT ''");
            EnsureColumn(context, "OrderItems", "SpiceLevel", "varchar(50) NOT NULL DEFAULT ''");
            
            EnsureColumn(context, "Orders", "PeopleCount", "int NOT NULL DEFAULT 1");
            EnsureColumn(context, "Orders", "AppliedUserCouponId", "int NULL");
            EnsureColumn(context, "Orders", "AppliedCouponTitle", "varchar(200) NOT NULL DEFAULT ''");
            EnsureColumn(context, "Orders", "AddressName", "varchar(100) NOT NULL DEFAULT ''");
            EnsureColumn(context, "Orders", "AddressPhone", "varchar(50) NOT NULL DEFAULT ''");
            EnsureColumn(context, "Orders", "AddressDetail", "varchar(500) NOT NULL DEFAULT ''");
            EnsureColumn(context, "Orders", "InvoiceTitle", "varchar(200) NOT NULL DEFAULT ''");
            EnsureColumn(context, "Orders", "InvoiceTaxNo", "varchar(100) NOT NULL DEFAULT ''");
            EnsureColumn(context, "Orders", "InvoiceEmail", "varchar(200) NOT NULL DEFAULT ''");
            
            EnsureColumn(context, "Users", "Role", "varchar(20) NOT NULL DEFAULT 'User'");
            EnsureColumn(context, "Users", "IsActive", "tinyint(1) NOT NULL DEFAULT 1");
            
            TryExec(context, "UPDATE `Users` SET `Role` = 'Admin' WHERE `Username` = 'admin';");

            EnsureColumn(context, "Coupons", "ExpireDays", "int NOT NULL DEFAULT 30");
            EnsureColumn(context, "Orders", "OrderType", "varchar(20) NOT NULL DEFAULT 'DineIn'");
            EnsureColumn(context, "Users", "AvatarUrl", "varchar(500) NULL");
            EnsureColumn(context, "Messages", "Category", "varchar(20) NOT NULL DEFAULT 'System'");
            EnsureColumn(context, "Messages", "PeerUserId", "int NULL");
            EnsureColumn(context, "Messages", "SenderRole", "varchar(10) NOT NULL DEFAULT ''");
            TryExec(context, "UPDATE `Messages` SET `Category` = 'System' WHERE (`Category` IS NULL OR `Category` = '');");
            EnsureColumn(context, "TableQrCodes", "TableNumber", "varchar(50) NOT NULL");
            EnsureColumn(context, "TableQrCodes", "QrContent", "varchar(500) NOT NULL");
            EnsureColumn(context, "TableQrCodes", "CreatedAt", "datetime(6) NOT NULL");
            EnsureColumn(context, "TableQrCodes", "UpdatedAt", "datetime(6) NOT NULL");
            EnsureColumn(context, "Orders", "Username", "varchar(50) NOT NULL DEFAULT ''");
            TryExec(context, "UPDATE `Orders` o JOIN `Users` u ON u.`Id` = o.`UserId` SET o.`Username` = u.`Username` WHERE (o.`Username` IS NULL OR o.`Username` = '');");

            EnsureColumn(context, "Reviews", "Username", "varchar(50) NOT NULL DEFAULT ''");
            TryExec(context, "UPDATE `Reviews` r JOIN `Users` u ON u.`Id` = r.`UserId` SET r.`Username` = u.`Username` WHERE (r.`Username` IS NULL OR r.`Username` = '');");
            // Update existing items images to use /static/menu/ path for Miniprogram compatibility
            var items = context.MenuItems.ToList();
            foreach (var item in items)
            {
                if (item.Name == "招牌红烧肉") item.ImageUrl = "/static/menu/1.jpg";
                if (item.Name == "麻辣香锅") item.ImageUrl = "/static/menu/2.jpg";
                if (item.Name == "宫保鸡丁") item.ImageUrl = "/static/menu/3.jpg";
                if (item.Name == "扬州炒饭") item.ImageUrl = "/static/menu/4.jpg";
                if (item.Name == "牛肉面") item.ImageUrl = "/static/menu/5.jpg";
                if (item.Name == "炸鸡翅") item.ImageUrl = "/static/menu/6.jpg";
                if (item.Name == "薯条") item.ImageUrl = "/static/menu/7.jpg";
                if (item.Name == "珍珠奶茶") item.ImageUrl = "/static/menu/8.jpg";
                if (item.Name == "冰柠檬茶") item.ImageUrl = "/static/menu/9.jpg";
                if (item.Name == "草莓蛋糕") item.ImageUrl = "/static/menu/10.jpg";
                if (item.Name == "巧克力慕斯") item.ImageUrl = "/static/menu/11.jpg";
            }
            if (items.Count != 0) context.SaveChanges();
        }

        private static void EnsureColumn(EasyOrderDbContext context, string tableName, string columnName, string columnDef)
        {
            var connection = context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) connection.Open();

            try
            {
                using var command = connection.CreateCommand();
                command.CommandText = $@"
                    SELECT COUNT(*) 
                    FROM information_schema.COLUMNS 
                    WHERE TABLE_SCHEMA = DATABASE() 
                    AND TABLE_NAME = '{tableName}' 
                    AND COLUMN_NAME = '{columnName}'";
                
                var result = command.ExecuteScalar();
                var count = Convert.ToInt64(result);

                if (count == 0)
                {
                    using var alterCmd = connection.CreateCommand();
                    alterCmd.CommandText = $"ALTER TABLE `{tableName}` ADD COLUMN `{columnName}` {columnDef};";
                    alterCmd.ExecuteNonQuery();
                    Console.WriteLine($"Added column {columnName} to table {tableName}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking/adding column {columnName} to table {tableName}: {ex.Message}");
            }
            finally
            {
                if (!wasOpen) connection.Close();
            }
        }

        private static void TryExec(EasyOrderDbContext context, string sql)
        {
            try
            {
                context.Database.ExecuteSqlRaw(sql);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error executing SQL: {sql}");
                Console.WriteLine(ex.Message);
            }
        }

        private static void SeedCouponsIfNeeded(EasyOrderDbContext context)
        {
            if (context.Coupons.Any())
            {
                return;
            }

            context.Coupons.AddRange(
                new Coupon { Title = "新客立减", Amount = 5m, MinSpend = 0m, ExpireAt = DateTime.UtcNow.AddYears(1), IsActive = true, CreatedAt = DateTime.UtcNow },
                new Coupon { Title = "满减券", Amount = 10m, MinSpend = 50m, ExpireAt = DateTime.UtcNow.AddYears(1), IsActive = true, CreatedAt = DateTime.UtcNow }
            );
            context.SaveChanges();
        }
    }
}
