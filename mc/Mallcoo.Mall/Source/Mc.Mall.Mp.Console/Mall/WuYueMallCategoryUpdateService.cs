using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Mc.Mall.Service.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;

namespace Mc.Mall.Mp.Console
{
    public class WuYueMallCategoryUpdateService
    {

        private static MallCategoryRepo cateRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCategoryRepo>();
            }
        }
        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }
        private static long[] wuyueMallIds = new long[]
        { 12617, 12613, 12603, 12605, 12592, 12564, 12556, 12518, 12509, 12448, 12442, 12421, 12422, 12423, 12424, 12425,
            12426, 12427, 12428, 12429, 12430, 12420, 12404, 12395, 12378, 12352, 12338, 12331, 12323, 12324, 12325, 12322,
            12302, 12303, 12296, 12297, 12298, 12299, 12300, 12301, 12258, 10809, 12112, 12085, 12079, 12061, 12024, 11933,
            11915, 11869, 11742, 11741, 11740, 11739, 11738, 11737, 11736, 11735, 11734, 11733, 11732, 11731, 11730, 11729,
            11728, 11727, 11726, 11725, 11724, 11723, 11588, 11469, 11401, 11381, 11379, 11377, 11375, 11372, 11369, 11367,
            11362, 11361, 11359, 11357, 11355, 11353, 11351, 11349, 11347, 11345, 11343, 11341, 11339, 11337, 11335, 11333,
            11330, 11329, 11327, 11325, 11323, 11321, 11319, 11317, 11315, 11313, 11311, 11003, 11000, 10997, 10995, 10993,
            10991, 10989, 10987, 10985, 10983, 10981, 10979, 10977, 10975, 10973, 10971, 10969, 10967, 10965, 10963, 10961,
            10866, 10817, 10815, 10813, 10807, 10805, 10803, 10801, 10799, 10797, 10741, 10739, 10737, 10735, 10733, 10760,
            10754, 10752, 10710, 10708, 10706, 10704, 10702, 10700, 10698, 10696, 10694, 10692, 10690, 10687, 10685, 10683,
            10681, 10679, 10675, 10673, 10658, 10656, 10654, 10653 };
        //private static long[] wuyueMallIds = new long[] { 12327, 12320, 12311 };
        public static async Task DoUpdate()
        {
            System.Console.WriteLine("冻结所有吾悦商场业态...");

            await FreezedAll();

            System.Console.WriteLine("冻结所有吾悦商场业态结束...");

            System.Console.WriteLine("开始新增业态...");

            var categoryDic = new Dictionary<string, List<string>>();
            categoryDic.Add("文化教育", new List<string> { "成人教培", "儿童教培", "文化传播" });
            categoryDic.Add("餐饮", new List<string> { "大型餐饮", "中餐", "异国餐", "特色餐", "简餐", "饮品烘焙", "锅类", "自助餐厅" });
            categoryDic.Add("零售集合", new List<string> { "其他集合店（多品牌集合店）" });
            categoryDic.Add("服装", new List<string> { "女装", "男装", "运动户外", "儿童服装", "男女装集合", "快时尚" });
            categoryDic.Add("超市", new List<string> { "精品超市", "大型综合超市", "社区超市", "便利店" });
            categoryDic.Add("服饰精品", new List<string> { "珠宝首饰", "钟表眼镜", "化妆护肤", "穿搭配饰", "儿童配饰", "鞋品箱包" });
            categoryDic.Add("生活精品", new List<string> { "数码设备", "居家用品", "器械器材", "文具文创", "食品烟酒", "智能家电" });
            categoryDic.Add("娱乐运动", new List<string> { "运动竞技", "娱乐体验", "儿童娱乐", "影院", "健康养生", "专业美护", "生活服务", "交通出行" });
            categoryDic.Add("生活健康", new List<string> { "其他生活服务" });
            foreach (var mallId in wuyueMallIds)
            {
                System.Console.WriteLine("开始新增商场【{0}】的业态...", mallId);
                foreach (var dic in categoryDic)
                {
                    var key = dic.Key;
                    System.Console.WriteLine("开始新增商场【{0}】一级业态【{1}】...", mallId, key);
                    var parent = await UpdateCategory(mallId, key, 1, 0);
                    var value = dic.Value;
                    foreach (var v in value)
                    {
                        System.Console.WriteLine("开始新增商场【{0}】二级业态【{1}】...", mallId, v);
                        await UpdateCategory(mallId, v, 2, parent.Code);
                    }
                }
            }
            System.Console.WriteLine("任务已完成，按任意键关闭窗口");
        }

        private static async Task<MallCategory> UpdateCategory(long mallId, string name, int level, int parentCode)
        {
            var nameExist = await cateRepo.GetAsync(x => x.MallID == mallId && x.Name == name && x.Level == level && x.Status != Enum.Status.Deleted);
            if (nameExist != null)
            {
                nameExist.Status = Enum.Status.Normal;
                nameExist.ParentID = parentCode;
                nameExist.UpdateTime = DateTime.Now;
                await cateRepo.UpdateOneAsync(x => x.ID == nameExist.ID, nameExist, writeConcern: WriteConcern.W1);
                return nameExist;
            }

            var category = new MallCategory();
            category.MallID = mallId;
            category.Name = name;
            category.Level = level;
            category.ParentID = parentCode;
            long def = 0;
            var maxCate = await cateRepo.GetAsync(t => t.MallID == mallId && t.Status != Enum.Status.Deleted, sortExp: t => t.Code, sortType: SortType.Descending, readPreference: MongoDB.Driver.ReadPreference.Primary);
            if (maxCate != null)
            {
                def = maxCate.Code + (category.ParentID == 0 ? 20 : 1);
            }
            else
            {
                def = category.ParentID == 0 ? 100 : 10001;
            }
            long maxcode = 0;
            if (parentCode > 0)
            {
                maxcode = await autoIncrementedRepo.GetIncValue(mallId, "MallCategory", "ChildCode", 1, def);
            }
            else
            {
                maxcode = await autoIncrementedRepo.GetIncValue(mallId, "MallCategory", "ParentCode", 20, def);
            }

            category.Code = Convert.ToInt32(maxcode);

            category.UpdatorID = category.CreatorID = 0;
            category.Updator = category.Creator = "System";
            await cateRepo.InsertAsync(category, writeConcern: WriteConcern.W1);
            return category;

        }

        private static async Task FreezedAll()
        {
            FilterDefinition<MallCategory> filter =
               Builders<MallCategory>.Filter.Where(x => wuyueMallIds.Contains(x.MallID) && x.Status != Enum.Status.Deleted);
            UpdateDefinition<MallCategory> update = Builders<MallCategory>.Update
                .Set(x => x.Status, Enum.Status.Freezed)
                .Set(x => x.UpdateTime, DateTime.Now);
            await cateRepo.UpdateManyAsync(filter, update, writeConcern: WriteConcern.W1);
        }
    }
}
