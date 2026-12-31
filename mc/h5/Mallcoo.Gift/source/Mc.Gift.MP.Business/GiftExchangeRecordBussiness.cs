using Mc.Gift.Entity;
using Mc.Gift.MP.Repository;
using MongoDB.Bson.Serialization;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Mc.Gift.Enum;

namespace Mc.Gift.MP.Business
{
    public class GiftExchangeRecordBussiness
    {
        private static GiftExchangeRecordRepo GiftExchangeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftExchangeRecordRepo>();
            }
        }

        /// <summary>
        /// 获取礼品兑换记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<List<GiftExchangeRecord>> GetGiftInfoList(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord, OrderRecordStatus? status, GiftType? giftType, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            return await GiftExchangeRecordRepo.GetList(mallID, GID, keyWord, startTime, endTime, status, giftType, sortBy, sortDirection, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取礼品兑换记录数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<long> GetGiftInfoListCount(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord, OrderRecordStatus? status, GiftType? giftType)
        {
            return await GiftExchangeRecordRepo.GetListCount(mallID, GID, keyWord, startTime, endTime, status, giftType);
        }


        /// <summary>
        /// 获取用户成功兑换的个数
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <param name="gid"></param>
        /// <returns></returns>
        public static async Task<long> GetUserExchangedCount(long mallid,long uid,long gid)
        {
           return await GiftExchangeRecordRepo.GetListCount(mallid, uid, gid);
        }

        /// <summary>
        /// 查询兑换记录
        /// </summary>
        /// <param name="rid"></param>
        /// <returns></returns>
        public static async Task<GiftExchangeRecord> GetRecord(long rid)
        {
            return await GiftExchangeRecordRepo.GetModel(rid);
        }

        public static async Task UpdateRecord(GiftExchangeRecord record)
        {
            await GiftExchangeRecordRepo.UpdateRecord(record);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="gID"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="keyword"></param>
        /// <param name="status"></param>
        /// <param name="uid"></param>
        /// <param name="uname"></param>
        /// <returns></returns>
        public static Mc.Park.OrderExportService.Thrift.OrderExportTask Export(long mallID, long? gID, DateTime? startTime, DateTime? endTime, string keyword, OrderRecordStatus? status, long uid, string uname)
        {
            var filter = GiftExchangeRecordRepo.ExportUtil(mallID, gID, startTime, endTime, keyword, status);

            var task = new Mc.Park.OrderExportService.Thrift.OrderExportTask()
            {
                MallID = mallID,
                UserID = uid,
                ConnectionString = GiftExchangeRecordRepo.connString,
                DatabaseName = GiftExchangeRecordRepo.dbName,
                CollectionName = nameof(GiftExchangeRecord),
                Filter = filter.Item1,
                Author = uname,
                Sorter = filter.Item2,
                Fields = new List<string>
                {
                    "UserName","Mobile","CardNo",/*"MallID","MallName",*/
                    "GiftType","GiftID","ItemNo","GiftName","Count" ,"Bonus",
                    "Status","ErrorMsg","CreateTime",/*"ThirdVCode","MallCooVCode"*/
                },
                DisplayFieldNames = new List<string>
                {
                    "用户名","手机号","卡号",/*"商场ID","商场名称",*/
                    "礼品类型","礼品编号","礼品编码","礼品名称","兑换数量" ,"积分",
                    "兑换状态","备注","兑换时间"/*,"CRM券码","MallCoo券码"*/
                },
                SkipExp = "{{$lt:{0}}}",
                Limit = 20000,
                BusinessName = "GiftExchangeRecordExport",
            };

            task.Extensions = new List<Park.OrderExportService.Thrift.Extension>();
            // 扩展项添加
            task.Extensions.Add(new Mc.Park.OrderExportService.Thrift.Extension()
            {
                Field = "GiftType",
                FieldDict = (new JavaScriptSerializer()).Serialize(new Dictionary<string, string>()
                {
                    {"1",  "Mallcoo CRM礼品"},
                    {"2",  "第三方CRM礼品"},
                    {"3",  "同步库存礼品"},
                })
            });

            // 扩展项添加
            task.Extensions.Add(new Mc.Park.OrderExportService.Thrift.Extension()
            {
                Field = "Status",
                FieldDict = (new JavaScriptSerializer()).Serialize(new Dictionary<string, string>()
                {
                    {"1",  "成功"},
                    {"-1",  "失败"},
                    {"2",  "库存退还成功"},
                    {"-2",  "库存退还失败"},
                    {"-3",  "兑换失败,积分扣减失败"},
                    {"-4",  "兑换失败,库存扣减失败"},
                    {"-5",  "库存扣减成功,发券失败"},
                })
            });
            return task;
        }
    }
}
