using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ShoppingMallService.Business
{
    public class GroupBusiness
    {
        #region GetInstance

        private static Lazy<GroupBusiness> _instance = new Lazy<GroupBusiness>(() => new GroupBusiness());
        public static GroupBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region init repo

        /// <summary>
        /// 拼团订单表表
        /// </summary>
        GroupOrderRepository gOrderRep => RepositoryContainer.Resolve<GroupOrderRepository>();

        /// <summary>
        /// 拼团参与表
        /// </summary>
        GroupJoinRepository gJoinRep=> RepositoryContainer.Resolve<GroupJoinRepository>();

        #endregion

        /// <summary>
        /// 添加一条拼团参与表数据
        /// </summary>
        /// <param name="groupJoin"></param>
        public void AddOneGroupJoin(GroupJoin groupJoin)
        {
            gJoinRep.Insert(groupJoin);
        }

        /// <summary>
        /// 开团/参团修改状态
        /// </summary>
        /// <param name="OrderNo"></param>
        public void JoinGroupByOrderNo(string OrderNo)
        {
            var gJoin = gJoinRep.Get(x => x.OrderNo == OrderNo);

            var gOrder = gOrderRep.Get(x => x.GroupOrderNo == gJoin.GroupOrderNo);

            gJoinRep.FindOneAndUpdate(x => x.ID == gJoin.ID, u => u.Set(x => x.JoinStatus, JoinStatus.Success));

            gOrderRep.FindOneAndUpdate(x => x.ID == gOrder.ID, u => u.Set(x => x.GroupOrderStatus, GroupOrderStatus.OnGrouping));
        }

        /// <summary>
        /// 还原订单剩余可参与人数
        /// </summary>
        /// <param name="orderNo"></param>
        public void ResetGroupOrder(string orderNo)
        {
            var gJoin = gJoinRep.Get(x => x.OrderNo == orderNo);

            if (gJoin == null)
            {
                return;
            }

            var gOrder = gOrderRep.Get(x => x.GroupOrderNo == gJoin.GroupOrderNo);
            if (gOrder == null)
            {
                return;
            }

            //新团，如果取消时，需要关闭拼团订单
            if (gOrder.GroupOrderStatus == GroupOrderStatus.Request)
            {
                CloseGroupOrder(gOrder.GroupOrderNo);
            }
            else
            {
                gOrderRep.OperatingRemainCount(gOrder.ID, 1, gOrder.Size);
            }
        }

        /// <summary>
        /// 关闭拼团订单
        /// </summary>
        /// <param name="gOrderNo"></param>
        private void CloseGroupOrder(string gOrderNo)
        {
            gOrderRep.UpdateOne(x => x.GroupOrderNo == gOrderNo, u =>
                u.Set(x => x.GroupOrderStatus, GroupOrderStatus.SystemClose)
                .Set(x => x.RemainCount, 0));
        }

        /// <summary>
        /// 关闭拼团参与
        /// </summary>
        /// <param name="orderNo"></param>
        public void CloseGroupJoin(string orderNo)
        {
            gJoinRep.FindOneAndUpdate(x => x.OrderNo == orderNo, u =>
                       u.Set(x => x.JoinStatus, JoinStatus.Failed));
        }
    }
}
