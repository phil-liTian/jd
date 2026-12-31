using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson;
using Mc.CardVoucher.Entity;
using System.Linq.Expressions;

namespace Mc.CardVoucher.ControlSystem
{
    /// <summary>
    /// 每人领取限制表处理
    /// </summary>
    public class UserGetCouponRecordService
    {
        Stopwatch sw = new Stopwatch();

        #region 卡券信息-异步仓储

        /// <summary>
        /// 每人领取限制-异步仓储
        /// </summary>
        private UserGetCouponRecordRepositoryAsync ugGetRep = RepositoryContainer.Resolve<UserGetCouponRecordRepositoryAsync>();

        #endregion

        #region GetInstance
        private static readonly Lazy<UserGetCouponRecordService> _lazy = new Lazy<UserGetCouponRecordService>(() => { return new UserGetCouponRecordService(); });
        public static UserGetCouponRecordService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private UserGetCouponRecordService() { }
        #endregion

        /// <summary>
        /// 去掉重复的数据
        /// </summary>
        /// <returns></returns>
        public async Task Distinct()
        {
            sw.Start();
            Console.WriteLine("开始刷新数据");
            var mallRawResult = await ugGetRep.DistinctAsync<long>(x => x.MallID, null);
            if (mallRawResult == null || mallRawResult.Count == 0)
            {
                Console.WriteLine("抱歉，当前未找到需要处理的MallID");
                return;
            }
            //根据MallID来聚合（不然数据太大了，一次性聚合会报错）
            foreach (var mallID in mallRawResult)
            {
                await AggregateByMallID(mallID);
            }
            sw.Stop();
            Console.WriteLine("所有数据处理完成，共耗时“{0}”毫秒", sw.ElapsedMilliseconds);
        }

        /// <summary>
        /// 根据MallID聚合数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        private async Task AggregateByMallID(long mallID)
        {
            Console.WriteLine("````````````````````````````````````````````````");
            Console.WriteLine("开始聚合{0}的数据", mallID);
            List<Distinct> result = null;
            #region 写法1
            //var stages = new List<IPipelineStageDefinition>();
            //stages.Add(new JsonPipelineStageDefinition<BsonDocument, BsonDocument>("{$match:{MallID:" + mallID + "}}"));
            //stages.Add(new JsonPipelineStageDefinition<BsonDocument, BsonDocument>("{$group:{_id:{UID:\"$UID\",PICMID:\"$PICMID\",MallID:\"$MallID\"},total:{$sum:1}}}"));
            //stages.Add(new JsonPipelineStageDefinition<BsonDocument, BsonDocument>("{$sort:{total:-1}}"));
            //var pipeline = new PipelineStagePipelineDefinition<BsonDocument, BsonDocument>(stages);
            //var rawResult2 = await ugGetRep.Database.GetCollection<BsonDocument>("UserGetCouponRecord").AggregateAsync(pipeline);
            //if (await rawResult2.MoveNextAsync())
            //{
            //    var aa = rawResult2.Current;
            //}
            #endregion

            #region 写法2
            BsonDocument id = new BsonDocument();
            id.Add(new BsonElement(nameof(UserGetCouponRecord.MallID), "$" + nameof(UserGetCouponRecord.MallID)));
            id.Add(new BsonElement(nameof(UserGetCouponRecord.PICMID), "$" + nameof(UserGetCouponRecord.PICMID)));
            id.Add(new BsonElement(nameof(UserGetCouponRecord.UID), "$" + nameof(UserGetCouponRecord.UID)));
            var rawResult = await ugGetRep.AggregateAsync<DistinctBD, BsonDocument>(x => x.MallID == mallID, u => id,
                (g) => new DistinctBD() { Value = g.Key, Count = g.Count() });
            if (rawResult == null || rawResult.Count == 0)
            {
                Console.WriteLine("抱歉，当前根据“{0}”未聚合到数据", mallID);
                return;
            }
            result = rawResult.Select(x => new Distinct()
            {
                MallID = x.Value.GetElement(nameof(UserGetCouponRecord.MallID)).Value.AsInt64,
                PICMID = x.Value.GetElement(nameof(UserGetCouponRecord.PICMID)).Value.AsInt64,
                UID = x.Value.GetElement(nameof(UserGetCouponRecord.UID)).Value.AsInt64,
                Count = x.Count
            }).ToList();
            #endregion
            if (result == null || result.Count == 0)
            {
                Console.WriteLine("恭喜，当前没有聚合到重复数据");
                return;
            }
            var okResult =  result.Where(x => x.Count > 1);
            if(okResult == null || okResult.Count() == 0)
            {
                Console.WriteLine("MallID:{0}，没有需要处理的重复数据", mallID);
                return;
            }
            Console.WriteLine("MallID:{0}，共有 {1} 条重复数据需要处理", mallID, okResult.Count());
            //处理重复数据
            foreach (var item in okResult)
            {
                var list = await ugGetRep.GetListAsync(x => x.MallID == item.MallID && x.PICMID == item.PICMID && x.UID == item.UID);
                if (list == null || list.Count <= 1)
                {
                    continue;
                }
                list = list.OrderByDescending(x => x.Count).ToList();
                //将第二行及以后的count加起来，加到第一行的count中，当作总的count，然后将第二行及以后的数据都删除
                int sumCount = 0;
                List<string> ids = new List<string>();
                for (int i = 1; i < list.Count; i++)
                {
                    sumCount += list[i].Count;
                    ids.Add(list[i].ID);
                }
                await ugGetRep.DeleteManyAsync(x => ids.Contains(x.ID));
                await ugGetRep.UpdateOneAsync(x => x.ID == list[0].ID, u => u.Inc(f => f.Count, sumCount));
            }
            Console.WriteLine("MallID:{0} 数据处理完成", mallID);
        }
    }

    #region 重复值实体
    public class DistinctBD
    {
        public BsonDocument Value { get; set; }
        public int Count { get; set; }
    }

    public class Distinct : DistinctBD
    {
        public long UID { get; set; }
        public long PICMID { get; set; }
        public long MallID { get; set; }
    }
    #endregion
}
