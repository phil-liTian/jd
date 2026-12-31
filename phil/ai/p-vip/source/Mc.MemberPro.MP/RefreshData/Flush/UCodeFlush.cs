using Mc.MemberPro.Entity;
using Mc.MemberPro.MP.Repository;
using Mc.UniqueCode.Client;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefreshData.Flush
{
    /// <summary>
    /// 处理兑换码中唯一码为null的数据
    /// </summary>
    public class UCodeFlush
    {
        #region 初始化
        private readonly RedeemCodeDetailRepo redeemCodeDetailRepo;

        public UCodeFlush(RedeemCodeDetailRepo redeemCodeDetailRepo)
        {
            this.redeemCodeDetailRepo = redeemCodeDetailRepo;
        }
        #endregion

        /// <summary>
        /// 每批次处理的数据量
        /// </summary>
        private const int LIMIT = 100;

        public async Task Start()
        {
            Console.WriteLine("此为“处理兑换码中唯一码为null的数据”，会将指定ID下所有的唯一码数据都过一遍，有唯一码的不管，没有的会去生成并保存进去");
            Console.WriteLine("请输入商场MallID");
            long mallID = long.Parse(Console.ReadLine());
            Console.WriteLine("请输入后台“兑换码管理”菜单中要处理的投放编号，多个用“,”分割");
            string rcIDRaw = Console.ReadLine();
            List<long> rcIDList = rcIDRaw.Split(',').Select(x => long.Parse(x)).ToList();

            int sumUpdateCount = 0;
            int i = 1;
            while (i <= 730000)
            {
                int minID = i;
                int maxID = (i + LIMIT);
                Console.WriteLine("开始处理ID为{0} - {1} 之间的数据", minID, maxID);

                sumUpdateCount += await CodeDetailFlush(mallID, rcIDList, minID, maxID);

                i = maxID;
            }

            Console.WriteLine("恭喜，数据全部处理完成，实际一共处理 {0} 条数据", sumUpdateCount);
        }

        /// <summary>
        /// 处理指定RCID所有有问题的券码数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="rcIDList">投放编号集合</param>
        /// <param name="minID">当前批次最小ID</param>
        /// <param name="maxID">当前批次最大ID</param>
        /// <returns></returns>
        private async Task<int> CodeDetailFlush(long mallID, List<long> rcIDList, long minID, long maxID)
        {
            List<RedeemCodeDetail> codeDetailList = await redeemCodeDetailRepo.GetListAsync(x => x.ID >= minID && x.ID < maxID && x.MallID == mallID && rcIDList.Contains(x.RedeemCodeID) && x.RedeemCode == null);
            if (codeDetailList.Count == 0)
            {
                Console.WriteLine("ID为{0} - {1} 之间未获取到需要处理的数据", minID, maxID);
                return 0;
            }
            Console.WriteLine("ID为{0} - {1} 之间获取到 {2} 条数据需要处理", minID, maxID, codeDetailList.Count);

            //重新获取其对应的唯一码并赋值
            await BulkUpdateCode(codeDetailList);

            return codeDetailList.Count;
        }

        /// <summary>
        /// 批量更新兑换码明细的兑换码Code
        /// </summary>
        /// <param name="redeemCodeDetailList"></param>
        private async Task BulkUpdateCode(List<RedeemCodeDetail> redeemCodeDetailList)
        {
            List<long> rcdIDList = redeemCodeDetailList.Select(A => A.ID).ToList();

            var ReturnData = await Mc.UniqueCode.Client.UniqueCodeAPIClient.GetInstance.GetUniqueCodeByIDsAsync(UCodeType.RedeemCode, rcdIDList, Mc.UniqueCode.ServiceModel.UCodeCategory.Num10);
            if (ReturnData == null || ReturnData.Code != Mc.UniqueCode.Code.CodeEnum.Success)
            {
                return;
            }
            Dictionary<long, string> uniqueCodeMap = new Dictionary<long, string>();
            foreach (var rcd in redeemCodeDetailList)
            {
                if (!ReturnData.Data.ContainsKey(rcd.ID))
                {
                    continue;
                }
                uniqueCodeMap.Add(rcd.ID, "999" + ReturnData.Data[rcd.ID]);//兑换码CD前添加前缀999
            }

            bool res = await RedeemCodeUpdateBatch(redeemCodeDetailList, uniqueCodeMap);
        }

        /// <summary>
        /// 批量更新 
        /// </summary>
        /// <param name="redeemCodeDetailList"></param>
        /// <param name="uniqueCode"></param>
        /// <returns></returns>
        private async Task<bool> RedeemCodeUpdateBatch(List<RedeemCodeDetail> redeemCodeDetailList, Dictionary<long, string> uniqueCode)
        {
            BulkWriteResult result = await UpdateBatch(redeemCodeDetailList, uniqueCode);
            return true;
        }

        private async Task<BulkWriteResult> UpdateBatch(List<RedeemCodeDetail> redeemCodeDetailList, Dictionary<long, string> uniqueCode)
        {
            List<UpdateOneModel<RedeemCodeDetail>> das = new List<UpdateOneModel<RedeemCodeDetail>>();
            for (int i = 0; i < redeemCodeDetailList.Count; i++)
            {
                var filterUpdate = Builders<RedeemCodeDetail>.Filter.Eq(A => A.ID, redeemCodeDetailList[i].ID);
                var update = Builders<RedeemCodeDetail>.Update.Set(A => A.RedeemCode, uniqueCode[redeemCodeDetailList[i].ID]);
                var sd = new UpdateOneModel<RedeemCodeDetail>(filterUpdate, update) { IsUpsert = true };
                das.Add(sd);
            }

            return await redeemCodeDetailRepo.GetCollection().BulkWriteAsync(das);
        }
    }
}
