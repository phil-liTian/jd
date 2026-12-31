using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.OpenEntity;
using System.Linq.Expressions;
using MongoDB.Driver;

namespace ShoppingMall.Open.Repository.Mongo
{
    public class AutoIncrementedRepository : ShoppingMallOpenBaseRepository_Mongo<AutoIncremented, string>
    {
        /// <summary>
        /// 通过 主键 获取自增记录
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public AutoIncremented GetAutoIncrementedByID(string id)
        {
            return base.Get(id);
        }

        /// <summary>
        /// 通过CollectionName和FieldName获取自增记录
        /// </summary>
        /// <param name="cName"></param>
        /// <param name="fName"></param>
        /// <returns></returns>
        public AutoIncremented GetAutoIncrementedByCollectionNameAndFieldName(string cName, string fName)
        {
            return base.Get(x => x.CollectionName == cName && x.FieldName == fName);
        }

        /// <summary>
        /// 通过Lambda表达式获取自增记录
        /// </summary>
        /// <param name="cName"></param>
        /// <param name="fName"></param>
        /// <returns></returns>
        public AutoIncremented GetAutoIncrementedByExpression(Expression<Func<AutoIncremented, bool>> express)
        {
            return base.Get(express);
        }

        /// <summary>
        /// 拓展自增记录查询累加 或 新增（添加支付记录功能使用）
        /// </summary>
        /// <param name="cName">CollectionName</param>
        /// <param name="fName">FieldName</param>
        /// <param name="def">默认值</param>
        /// <param name="mid">MallID</param>
        /// <param name="inc">自增量(默认是1)</param>
        /// <returns></returns>
        public AutoIncremented FindModifyOrAdd(string cName, string fName, long def, long mid, long inc = 1)
        {
            #region 老版本写法（废弃，新增时不支持并发）
            //string nowTimeStr = DateTime.Now.ToString("yyyyMMdd");
            ////当前商场的
            //Expression<Func<AutoIncremented, bool>> exp = x => x.CollectionName == cName && x.FieldName == fName && x.MallID == mid && x.RelationValue == nowTimeStr;
            //AutoIncremented ai = base.Get(exp);

            //base.FindOneAndUpdate(x => x.ID == "", m => m.Set("", ""));

            //if (ai == null)
            //{
            //    AutoIncremented newObj = new AutoIncremented
            //    {
            //        CollectionName = cName,
            //        FieldName = fName,
            //        IncrementID = def,
            //        RelationValue = nowTimeStr,
            //        ShopID = 0,
            //        MallID = mid
            //    };

            //    base.Insert(newObj);
            //    return newObj;
            //}
            //else
            //{
            //    var update = AutoIncrementedRepository.Update.Inc(u => u.IncrementID, inc);

            //    ai = base.FindOneAndUpdate(exp, update);
            //    return ai;
            //}
            #endregion

            string nowTimeStr = DateTime.Now.ToString("yyyyMMdd");
            //当前商场的
            Expression<Func<AutoIncremented, bool>> exp = x => x.CollectionName == cName && x.FieldName == fName && x.MallID == mid && x.RelationValue == nowTimeStr;
            //AutoIncremented newObj = new AutoIncremented
            //{
            //    CollectionName = cName,
            //    FieldName = fName,
            //    IncrementID = def,
            //    RelationValue = nowTimeStr,
            //    ShopID = 0,
            //    MallID = mid
            //};
            var update = AutoIncrementedRepository.Update.Inc(u => u.IncrementID, inc);
            var ai = base.FindOneAndUpdate(exp, update, true);
            return ai;
        }

        /// <summary>
        /// 删除满足条件的自增记录
        /// </summary>
        /// <param name="express">条件表达式</param>
        public void DeleteAutoIncremented(Expression<Func<AutoIncremented, bool>> express)
        {
            //base.Delete(express);
            base.DeleteMany(express);
        }

        /// <summary>
        /// 获取退款分账退还号
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public string GetTRReturnNo(long mid, long sid)
        {
            var no = GetSerialNumberWidthShopID("TradeRebateReturn", "TRReturnNo", mid, sid);
            return string.Format("{0}{1}{2}", "trr", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 业务补差回退订单号
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public string GetSubsibyReturnNo(long mid, long sid)
        {
            var no = GetSerialNumberWidthShopID("OrderReturn", "SubsibyReturnNo", mid, sid);

            return string.Format("{0}{1}{2}", "srn", FormatDateTime(DateTime.Now), no);
        }


        /// <summary>
        /// 获取退款分账退还号 京东速配与普通退款单调用
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public string GetRefundNo(long mid)
        {
            var no = GetSerialNumberWidthMallID("OrderReturn", "RefundNo", mid);
            return string.Format("{0}{1}{2}", "rfd", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取完结分账单号，用于微信合单解冻时的唯一单号
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public string GetSharingOrderNo(long mid)
        {
            var no = GetSerialNumberWidthMallID("TradeRebate", "SharingOrderNo", mid);
            return string.Format("{0}{1}{2}", "son", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        ///获取分销订单编号
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public string GetDOrderNo(long mid)
        {
            var no = GetSerialNumberWidthMallID("DistributionOrder", "DOrderNo", mid);
            return string.Format("{0}{1}{2}", "don", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        ///获取分销交易编号
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public string GetDTradeNo(long mid)
        {
            var no = GetSerialNumberWidthMallID("DistributionTrade", "DTradeNo", mid);
            return string.Format("{0}{1}{2}", "dtn", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="field"></param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public string GetSerialNumberWidthShopID(string collection, string field, long mallId, long shopId, long inc = 1, long def = 10000001)
        {
            string formatStr = "{0:D4}";
            string formatStrShopID = "{0:D6}";
            if (mallId.ToString().Length > 4)
            {
                formatStr = "{0:D5}";
            }
            if (shopId.ToString().Length > 6)
            {
                formatStrShopID = "{0:D7}";
            }
            var m = this.FindOneAndUpdate(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                this.Insert(item);

                return string.Format(formatStr, mallId) + string.Format(formatStrShopID, shopId) + def;
            }
            return string.Format(formatStr, mallId) + string.Format(formatStrShopID, shopId) + m.IncrementID;
        }

        /// <summary>
        /// 获取到自增的值
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="field"></param>
        /// <param name="value">增加值</param>
        /// <param name="def">起始值</param>
        /// <returns></returns>
        public string GetSerialNumberWidthMallID(string collection, string field, long mallId, long inc = 1, long def = 10000001)
        {
            string formatStr = "{0:D4}";
            if (mallId.ToString().Length > 4)
            {
                formatStr = "{0:D5}";
            }
            var m = FindOneAndUpdate(x => x.CollectionName == collection && x.FieldName == field, u => u.Inc(x => x.IncrementID, inc));
            if (m == null)
            {
                var item = new AutoIncremented();
                item.CollectionName = collection;
                item.FieldName = field;
                item.IncrementID = def;
                Insert(item);

                return string.Format(formatStr, mallId) + def;
            }
            return string.Format(formatStr, mallId) + m.IncrementID;
        }


        /// <summary>
        /// 格式化日期
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private string FormatDateTime(DateTime time)
        {
            int value = Convert.ToInt32(time.ToString("yyyyMMdd"));
            return ConvertHex(value);

        }

        /// <summary>
        /// int转十六进制
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ConvertHex(int value)
        {
            string s = value.ToString("X");
            return s;
        }

        /// <summary>
        ///获取YOD分销交易编号
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public string GetDrpTradeNo(long mid)
        {
            var no = GetSerialNumberWidthMallID("drp_sku_out_order", "order_nbr", mid);
            return string.Format("{0}{1}{2}", "dtn", FormatDateTime(DateTime.Now), no);
        }

        /// <summary>
        /// 获取YOD分账交易编号
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public string GetDrpShareNo(long mid)
        {
            var no = GetSerialNumberWidthMallID("drp_order_share", "share_nbr", mid);
            return string.Format("{0}{1}{2}", "dtn", FormatDateTime(DateTime.Now), no);
        }


        /// <summary>
        /// 获取标准分账交易编号
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public string GetStandardShareNo(long mallID)
        {
            var no = GetSerialNumberWidthMallID("BrokerageShare", "ShareOrderNo", mallID);
            return string.Format("{0}{1}{2}", "smobsn", FormatDateTime(DateTime.Now), no);
        }

       
    }
}
