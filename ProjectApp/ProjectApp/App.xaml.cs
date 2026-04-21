using ProjectApp.Models;
using ProjectApp.Services;

namespace ProjectApp
{
    public partial class App : Application
    {
        public static DatabaseService Database { get; private set; } = null!;
        public static AudioQueueService Audio { get; private set; } = null!;

        public App()
        {
            InitializeComponent();
            Database = new DatabaseService();
            Audio = new AudioQueueService();
            InitializeSampleData();
            MainPage = new AppShell();
        }

        private async void InitializeSampleData()
        {
            try
            {
                await Database.ClearRestaurantsAsync();
                await Database.ClearAudiosAsync();
                
                var restaurants = await Database.GetRestaurantsAsync();
                if (restaurants.Count == 0)
                {
                    var r1 = new Restaurant
                    {
                        Name = "Ốc Oanh",
                        Description = "Ốc nướng tiêu, ốc hấp sả đặc sản",
                        Lat = 10.760825909365554,
                        Lng = 106.70331368648232,
                        Address = "Vĩnh Khánh, Phường 8, Quận 4",
                        ImagePath = "oc_oanh.jpg",
                        Rating = 4.6,
                        OpenHours = "16:00 - 23:00",
                        Radius = 50.0,
                        Priority = 10
                    };
                    await Database.SaveRestaurantAsync(r1);

                    await Database.SaveAudioAsync(new Audio { RestaurantId = r1.Id, LanguageCode = "vi-VN", TextContent = "Chào mừng bạn đến với Ốc Oanh, nơi nổi tiếng với món ốc nướng tiêu và ốc hấp sả đặc sản." });
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r1.Id, LanguageCode = "en-US", TextContent = "Welcome to Oc Oanh, famous for its pepper grilled snails and lemongrass steamed snails." });
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r1.Id, LanguageCode = "zh-CN", TextContent = "欢迎来到蜗牛大王，这里以黑胡椒烤蜗牛和香茅蒸蜗牛闻名。" });

                    var r2 = new Restaurant
                    {
                        Name = "Ốc Sáu Nở",
                        Description = "Ốc tươi ngon đa dạng",
                        ImagePath = "oc_sau_no.jpg",
                        Lat = 10.761090779311022,
                        Lng = 106.70289908345818,
                        Address = "Vĩnh Khánh, Phường 8, Quận 4",
                        Rating = 4.4,
                        OpenHours = "15:00 - 23:00"
                    };
                    await Database.SaveRestaurantAsync(r2);
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r2.Id, LanguageCode = "vi-VN", TextContent = "'Ốc Sáu Nở là điểm dừng chân cho những ai yêu thích sự đa dạng. Menu ở đây phong phú với đủ loại ốc tươi ngon được nhập mới mỗi ngày. Dù bạn thích xào tỏi, rang muối hay nướng mỡ hành, tay nghề chế biến đậm đà của quán chắc chắn sẽ khiến bạn hài lòng. Quán mở cửa từ 3 giờ chiều, rất hợp để bắt đầu cuộc vui sớm." });
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r2.Id, LanguageCode = "en-US", TextContent = "Ốc Sáu Nở is the stop for those who love variety. The menu is rich with all kinds of fresh snails imported daily. Whether you like garlic sautéed, salt-toasted, or grilled with scallion oil, the restaurant''s flavorful cooking will surely satisfy you. Opening from 3 PM, it’s perfect for starting your fun early." });
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r2.Id, LanguageCode = "zh-CN", TextContent = "Ốc Sáu Nở 是喜愛多樣化口味遊客的停靠站。這裡的菜單非常豐富，每天都有新鮮運達的各種螺類。無論您喜歡蒜炒、鹽焗還是蔥油烤，餐廳濃郁的烹飪手藝一定會讓您滿意。下午 3 點開始營業，非常適合早點開始您的美食之旅。" });


                    var r3 = new Restaurant
                    {
                        Name = "Ốc Thảo",
                        Description = "Ốc các loại chế biến đa dạng",
                        Lat = 10.761758951046252,
                        Lng = 106.70235823553499,
                        ImagePath = "oc_thao.jpg",
                        Address = "Vĩnh Khánh, Phường 8, Quận 4",
                        Rating = 4.2,
                        OpenHours = "16:00 - 22:30"
                    };
                    await Database.SaveRestaurantAsync(r3);
                    
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r3.Id, LanguageCode = "vi-VN", TextContent = "Dành cho những tâm hồn ăn uống yêu thích sự tỉ mỉ, Ốc Thảo mang đến thực đơn ốc với phong cách chế biến cực kỳ đa dạng. Từ những món quen thuộc đến cách gia giảm gia vị độc đáo, mỗi đĩa ốc đều mang một hương vị riêng biệt. Không gian bình dân, gần gũi chính là điểm cộng giúp bạn cùng bạn bè lai rai xuyên màn đêm." });
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r3.Id, LanguageCode = "en-US", TextContent = "For foodies who love meticulousness, Oc Thao offers a snail menu with extremely diverse cooking styles. From familiar dishes to unique spice combinations, each plate of snails has its own distinct flavor. The simple, cozy atmosphere is a big plus, allowing you and your friends to chat and enjoy the night away." });
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r3.Id, LanguageCode = "zh-CN", TextContent = "对于喜欢细致的吃货来说，Oc Thao提供了极具多样烹饪风格的蜗牛菜单。从熟悉的菜肴到独特的香料组合，每一盘蜗牛都有其独特的风味。简单舒适的氛围是一个很大的优点，让您和朋友可以聊天，享受夜晚。" });

                    var r4 = new Restaurant
                    {
                        Name = "Lãng Quán",
                        Description = "Quán ăn phong cách trẻ trung",
                        Lat = 10.761281731910726,
                        Lng = 106.70537328006456,
                        ImagePath = "lang.jpg",
                        Address = "Vĩnh Khánh, Phường 8, Quận 4",
                        Rating = 4.5,
                        OpenHours = "10:00 - 22:00"
                    };
                    await Database.SaveRestaurantAsync(r4);
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r4.Id, LanguageCode = "vi-VN", TextContent = "Lãng Quán mang đến một làn gió mới cho phố ẩm thực Vĩnh Khánh với phong cách trẻ trung và năng động. Menu đa dạng với các món ăn bắt trend, phù hợp cho những buổi tối trò chuyện cùng bạn bè. Nếu bạn muốn tìm một nơi vừa có đồ ăn ngon, vừa có không khí ''chill'' thì đừng bỏ qua địa chỉ này nhé." });
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r4.Id, LanguageCode = "en-US", TextContent = "Lãng Quán brings a new breeze to Vinh Khanh food street with its youthful and dynamic style. The diverse menu with trending dishes is suitable for evening chats with friends. If you want a place with good food and a ''chill'' atmosphere, don''t miss this address." });
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r4.Id, LanguageCode = "zh-CN", TextContent = "以其年輕活力的風格為永慶美食街帶來了一股新風。多樣化的菜單搭配潮流菜餚，非常適合與朋友在夜晚聊天。如果您想找一個既有美食又有『Chill』氛圍的地方，千萬不要錯過這裡。" });


                    var r5 = new Restaurant
                    {
                        Name = "Ớt Xiêm Quán",
                        Description = "Đồ ăn cay nồng đậm đà",
                        Lat = 10.761345472033696,
                        Lng = 106.70569016657214,
                        ImagePath = "ot_xiem.jpg",
                        Address = "Vĩnh Khánh, Phường 8, Quận 4",
                        Rating = 4.4,
                        OpenHours = "11:00 - 21:00"
                    };
                    await Database.SaveRestaurantAsync(r5);
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r4.Id, LanguageCode = "vi-VN", TextContent = "Dành riêng cho những ai có ''gu'' ăn cay, Ớt Xiêm Quán sẽ đánh thức vị giác của bạn bằng những món ăn đậm đà và cay nồng. Sự kết hợp tinh tế giữa nguyên liệu tươi và vị cay đặc trưng của ớt xiêm xanh tạo nên dấu ấn riêng biệt, khiến mỗi bữa ăn trở thành một cuộc phiêu lưu hương vị đầy thú vị." });
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r4.Id, LanguageCode = "en-US", TextContent = "Dedicated to those with a ''spicy palate'', Ớt Xiêm Quán will awaken your taste buds with rich and pungent dishes. The delicate combination of fresh ingredients and the characteristic heat of green chili creates a unique mark, making every meal a flavorful adventure." });
                    await Database.SaveAudioAsync(new Audio { RestaurantId = r4.Id, LanguageCode = "zh-CN", TextContent = "专为爱吃辣的人士打造，Ớt Xiêm Quán将用浓郁辛辣的菜肴唤醒您的味蕾。新鲜食材与青辣椒独特辣味的精致结合，营造出独特的风味，让每一餐都成为一场充满趣味的风味冒险。" });

                    var r6 = new Restaurant
                    {
                        Name = "Bún Cá Châu Đốc - Dì Tư",
                        Description = "Bún cá Châu Đốc chính gốc",
                        Lat = 10.761060311531145,
                        Lng = 106.70668201075144,
                        ImagePath = "bun_ca.jpg",
                        Address = "Vĩnh Khánh, Phường 8, Quận 4",
                        Rating = 4.6,
                        OpenHours = "06:00 - 14:00"
                    };
                    await Database.SaveRestaurantAsync(r6);

                    var r7 = new Restaurant
                    {
                        Name = "Chilli Lẩu Nướng Quán",
                        Description = "Lẩu nướng buffet giá sinh viên",
                        Lat = 10.760840551806485,
                        Lng = 106.70405082000606,
                        ImagePath = "chili.jpg",
                        Address = "Vĩnh Khánh, Phường 8, Quận 4",
                        Rating = 4.3,
                        OpenHours = "10:00 - 23:00"
                    };
                    await Database.SaveRestaurantAsync(r7);

                    var r8 = new Restaurant
                    {
                        Name = "Thế Giới Bò",
                        Description = "Các món bò đa dạng chất lượng",
                        Lat = 10.764267370582093,
                        Lng = 106.70118183588556,
                        ImagePath = "tgbo.jpg",
                        Address = "Vĩnh Khánh, Phường 9, Quận 4",
                        Rating = 4.5,
                        OpenHours = "10:00 - 22:00"
                    };
                    await Database.SaveRestaurantAsync(r8);

                    var r9 = new Restaurant
                    {
                        Name = "Cơm Cháy Kho Quẹt",
                        Description = "Cơm cháy giòn rụm kho quẹt đậm đà",
                        Lat = 10.760625291110975,
                        Lng = 106.70371667475501,
                        ImagePath = "com_chay_kho_quet.jpg",
                        Address = "Vĩnh Khánh, Phường 10, Quận 4",
                        Rating = 4.4,
                        OpenHours = "10:00 - 21:00"
                    };
                    await Database.SaveRestaurantAsync(r9);

                    var r10 = new Restaurant
                    {
                        Name = "Bò Lá Lốt Cô Út",
                        Description = "Bò lá lốt nướng thơm ngon",
                        Lat = 10.761278781423528,
                        Lng = 106.70529381362458,
                        ImagePath ="bo_la_lot.jpg",
                        Address = "Vĩnh Khánh, Phường 8, Quận 4",
                        Rating = 4.7,
                        OpenHours = "15:00 - 23:00"
                    };
                    await Database.SaveRestaurantAsync(r10);

                    var r11 = new Restaurant
                    {
                        Name = "Bún Thịt Nướng Cô Nga",
                        Description = "Bún thịt nướng đặc biệt",
                        Lat = 10.760883450920542,
                        Lng = 106.70674182239293,
                        ImagePath = "bun_thit_nuong.jpg",
                        Address = "Vĩnh Khánh, Phường 8, Quận 4",
                        Rating = 4.5,
                        OpenHours = "06:00 - 20:00"
                    };
                    await Database.SaveRestaurantAsync(r11);
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DB Error: {ex.Message}");
            }
        }
    }
}