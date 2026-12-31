using Newtonsoft.Json.Linq;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Common
{
    public class ModelUtil
    {
        /// <summary>
        /// 组装提交订单中传输的商品相关信息成Model
        /// </summary>
        /// <param name="jToken">Json对象</param>
        /// <returns></returns>
        public static OrderProductSModel GetOrderProductSModel(JToken jToken)
        {
            OrderProductSModel model = new OrderProductSModel();
            model.PropertyValueIds = jToken.Value<string>("propertyValueIds");
            model.ProductID = jToken.Value<long>("productID");
            model.ProductName= jToken.Value<string>("productName");
            model.Quantity = jToken.Value<int>("qiantity");
            //前端针对商户进行备注，则该商户所有商品都有此相同备注
            model.ClientRemark = jToken.Value<string>("clientRemark");

            #region 配送信息
            //物流
            if (jToken.Value<int>("transportFormType") > 0)
            {
                model.TransportFormType = (TransportFormType)jToken.Value<int>("transportFormType");
                model.DeliverType = DeliverType.Logistics;
            }
            else if (jToken.Value<int>("transportFormType") == -1)
            {
                model.DeliverType = DeliverType.Coupon;
            }
            //自提
            else
            {
                model.DeliverType = DeliverType.StorePickup;
            }
            #endregion

            #region 用户预约配送时间
            string sbdTimeStartStr = jToken.Value<string>("SBDTimeStart");
            if (!string.IsNullOrWhiteSpace(sbdTimeStartStr))
            {
                model.SBDTimeStart = Convert.ToDateTime(sbdTimeStartStr);
            }
            string sbdTimeEndStr = jToken.Value<string>("SBDTimeEnd");
            if (!string.IsNullOrWhiteSpace(sbdTimeEndStr))
            {
                model.SBDTimeEnd = Convert.ToDateTime(sbdTimeEndStr);
            }
            #endregion

            #region 备用字段
            model.BackupField1 = jToken.Value<string>("backupfield1");
            model.BackupField2 = jToken.Value<string>("backupfield2");
            #endregion

            #region 秒杀
            model.SeckillID = jToken.Value<long>("seckillid");
            #endregion

            #region 拼团
            model.GAID = jToken.Value<long>("gaid");
            model.GLadderID = jToken.Value<long>("gladderid");
            model.GOrderID = jToken.Value<long>("gorderid");
            #endregion

            #region 分销
            model.DistributerNo= jToken.Value<string>("distributerNo");
            model.DAID = jToken.Value<long>("daid");
            #endregion

            //渠道码
            model.ChannelCode= jToken.Value<string>("channelCode");

            //预约提货
            model.PickUpAddrID = jToken.Value<long>("pickUpAddrID");
            model.PickUpDay = jToken.Value<int>("pickUpDay");
            model.PickUpEndTime = jToken.Value<string>("pickUpEndTime");
            model.PickUpStartTime = jToken.Value<string>("pickUpStartTime");
            return model;
        }
    }
}
