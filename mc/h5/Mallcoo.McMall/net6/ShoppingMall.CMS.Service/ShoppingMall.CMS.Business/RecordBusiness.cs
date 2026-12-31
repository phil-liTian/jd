using ShoppingMall.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 记录 Business
    /// </summary>
    public class RecordBusiness
    {
        #region GetInstance
        private static Lazy<RecordBusiness> _lazy = new Lazy<RecordBusiness>(() => { return new RecordBusiness(); });
        public static RecordBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private RecordBusiness() { }
        #endregion

        #region Init
        private PriceScaleRecordRepository PriceScaleRecordRep => RepositoryContainer.Resolve<PriceScaleRecordRepository>();
        #endregion

        /// <summary>
        /// 获取指定商场最新一次设置的批量改价比例
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Result<PriceScaleRecord> GetPriceScaleByMallID(long mallID,long channelID, ScaleType scaleType = ScaleType.Point)
        {
            Result<PriceScaleRecord> result = new Result<PriceScaleRecord>() { };
            result.Data = PriceScaleRecordRep.GetByMallID(mallID,channelID, scaleType);
            if (result.Data == null)
            {
                result.Data = new PriceScaleRecord() { MallID = mallID,ChannelID=channelID, Scale = 0 };
            }
            
            return result;
        }

        /// <summary>
        /// 获取‘全部'类型的批量改价记录,用户同步
        /// </summary>
        /// <returns></returns>
        public List<PriceScaleRecord> GetPriceScalesForSync()
        {
            var allRecords = PriceScaleRecordRep.GetList(x => x.ChannelID == -2).OrderByDescending(x=>x.ID);

            ////默认取每个商场经过ID倒序的第一条数据
            //var recordList = allRecords.Select(x => x.FirstOrDefault()).ToList();

            return allRecords.ToList();
        }

        /// <summary>
        /// 批量插入
        /// </summary>
        /// <param name="entities"></param>
        public void InsertBatch(List<PriceScaleRecord> entities)
        {
            PriceScaleRecordRep.InsertBatch(entities);
        }

        public Result<List<PriceScaleRecord>> GetMallPriceScale(long mallID, long channelID)
        {
            Result<List<PriceScaleRecord>> result = new Result<List<PriceScaleRecord>>() { };
            result.Data = PriceScaleRecordRep.GetByMallID(mallID, channelID);
            return result;
        }
    }
}
