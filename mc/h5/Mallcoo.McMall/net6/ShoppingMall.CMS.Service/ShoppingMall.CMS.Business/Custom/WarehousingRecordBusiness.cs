using Newtonsoft.Json;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// WarehousingRecordRepository
    /// </summary>
    public class WarehousingRecordBusiness
    {
        #region GetInstance

        private static Lazy<WarehousingRecordBusiness> _instance = new Lazy<WarehousingRecordBusiness>(() => new WarehousingRecordBusiness());
        public static WarehousingRecordBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();
        /// <summary>
        /// 酒实体
        /// </summary>
        WarehousingRecordRepository warehousingRecordRep => RepositoryContainer.Resolve<WarehousingRecordRepository>();
        /// <summary>
        /// 酒操作记录
        /// </summary>
        WarehousingRecordOperateRepository warehousingRecordOperateRep => RepositoryContainer.Resolve<WarehousingRecordOperateRepository>();
        /// <summary>
        /// 发货任务
        /// </summary>
        DeliveryTaskRepository deliveryTaskRep => RepositoryContainer.Resolve<DeliveryTaskRepository>();
        /// <summary>
        /// 任务
        /// </summary>
        CustomOrderStatusTaskRepository customOrderStatusTaskRep => RepositoryContainer.Resolve<CustomOrderStatusTaskRepository>();

        #region 操作记录处理
        public void Execute(long mallID,long shopID)
        {
            var recordList = warehousingRecordRep.GetSendWineList(mallID: mallID, shopID: shopID);
            if(recordList!=null && recordList.Count >0)
            {
                foreach(var item in recordList)
                {
                    if (string.IsNullOrEmpty(item.GridNum))
                    {
                        // 邮寄 没有存储
                        var findEn = warehousingRecordOperateRep.GetByRecordID(item.ID,isPostOrder:true);
                        if(findEn == null || findEn.ID < 1)
                        {
                            // 没有找到  需要补充记录
                            AddPostOrderRecord(item);
                        }
                    }
                    else
                    {
                        // 出库单正常 无须刷数据
                      /*  var findEn = warehousingRecordOperateRep.GetByRecordID(item.ID, isPostOrder: false);
                        if (findEn == null && findEn.ID < 1)
                        {
                            // 没有找到  需要补充记录
                        }*/
                    }
                }
            }
        }
        #endregion

        #region 增加邮寄单记录
        private void AddPostOrderRecord(WarehousingRecord warehousingRecord)
        {
            var entity = new WarehousingRecordOperate();
            entity.MallID = warehousingRecord.MallID;
            entity.ShopID = warehousingRecord.ShopID;
            entity.RecordId = warehousingRecord.ID;
            entity.OperateType = 55;
            entity.OrderNo = "";
            var orderEn = customOrderRep.GetByOrderNo(orderNo: warehousingRecord.OrderNo);
            if(orderEn != null && orderEn.ID > 0)
            {
                var deliveryTask = deliveryTaskRep.GetByOrderID(orderID: orderEn.ID, orderType: 1);
                if(deliveryTask!=null && deliveryTask.ID > 0)
                {
                    var TupleExpress = GetExpress(deliveryTask);
                    entity.ExpressType = TupleExpress.Item6;
                    entity.WaybillNo = TupleExpress.Item1;
                    entity.WaybillSubNo = TupleExpress.Item2;
                    entity.Consignee = TupleExpress.Item4;
                    entity.Mobile = TupleExpress.Item5;
                    entity.Address = TupleExpress.Item3;
                }
                var statusTask = customOrderStatusTaskRep.GetTask(orderEn.ID, billType: 1, beforeStatus: 15);
                if(statusTask!=null && statusTask.ID > 0)
                {
                    entity.CreatorID = statusTask.UserID;
                    entity.Creator = statusTask.UserName;
                }
            }
            entity.NewData = JsonConvert.SerializeObject(warehousingRecord);
            var oldEn = warehousingRecord;
            oldEn.WarehousingStatus = 20;
            oldEn.DepositTypeId = 0;
            oldEn.DepositName = "";
            oldEn.SendDate = DateTime.MinValue;
            oldEn.OldDepositTypeId = 0;
            oldEn.OldDepositName = "";
            entity.OldData =  JsonConvert.SerializeObject(oldEn);

            warehousingRecordOperateRep.Insert(entity);
        }
        #endregion

        #region 增加出库单记录  出库单正常 无须刷数据

       /* private void AddOutOrderRecord(WarehousingRecord warehousingRecord)
        {
            var entity = new WarehousingRecordOperate();
            entity.MallID = warehousingRecord.MallID;
            entity.ShopID = warehousingRecord.ShopID;
            entity.RecordId = warehousingRecord.ID;
            entity.OperateType = 60;

        }*/


        #endregion

        #region 获取快递单相关信息
        private Tuple<string,string,string,string,string,int> GetExpress(DeliveryTask deliveryTask)
        {
            var waybillNo = "";var waybillSubNo = "";var address = "";var userName = "";var userMobile = "";
            var expressType = 0;
            if(deliveryTask != null && deliveryTask.ID > 0)
            {
                address = deliveryTask.Address;
                userName = deliveryTask.Contact;
                userMobile = deliveryTask.Moblie;
                expressType = deliveryTask.ExpressType;
                if (deliveryTask.WaybillNoList != null && deliveryTask.WaybillNoList.Count > 0)
                {
                    if(deliveryTask.WaybillNoList.Count == 1)
                    {
                        waybillNo = deliveryTask.WaybillNoList[0];
                    }
                    else
                    {
                        waybillNo = deliveryTask.WaybillNoList[0];
                        deliveryTask.WaybillNoList.RemoveAt(0);
                        waybillSubNo = string.Join(",", deliveryTask.WaybillNoList);
                    }
                }
            }
            return new Tuple<string, string, string, string, string, int>(waybillNo, waybillSubNo, address,userName,userMobile, expressType);
        }
        #endregion

    }
}
