using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.HL;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.HL
{
    public class HLBusiness : BaseBusiness
    {
        private MLong_CustomRepostory<ParkingOperator> ParkingOperatorRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ParkingOperator>>();
        private MLong_CustomRepostory<ParkingOrder> ParkingOrderRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<ParkingOrder>>();

        private MLong_CustomRepostory<MechanicalParkingQA> QARepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<MechanicalParkingQA>>();
        private MLong_CustomRepostory<MechanicalParkingQAConfig> QAConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<MechanicalParkingQAConfig>>();

        public async Task<Tuple<List<ParkingOperator>, long>> GetParkingOperators(long mallid,string nickName,string EmployeeNo,string Phone, int pageIndex = 1, int pageSize = 10)
        {
            Expression<Func<ParkingOperator, bool>> filter = x => x.MallID == mallid && !x.IsDel;
            if (!string.IsNullOrEmpty(nickName))
            {
                filter = filter.And(x => x.NickName.Contains(nickName));
            }
            if (!string.IsNullOrEmpty(EmployeeNo))
            {
                filter = filter.And(x => x.EmployeeNo.Contains(EmployeeNo));
            }
            if (!string.IsNullOrEmpty(Phone))
            {
                filter = filter.And(x => x.Phone.Contains(Phone));
            }
            return await ParkingOperatorRepostory.TupleList(filter, null, x => x.ID, SortType.Descending, null, null, pageIndex, pageSize);
        }

        public async Task<ParkingOperator> GetParkingOperator(long mallid,long? id)
        {
            if (!id.HasValue)
            {
                id = 0;
            }
            return await ParkingOperatorRepostory.GetAsync(x => x.ID == id && !x.IsDel&&x.MallID== mallid);
        }
        public async Task<(bool,string)> SaveParkingOperator(ParkingOperator entity)
        {
            try
            {
                entity = DefaultVal<ParkingOperator>(entity);
                if (entity.ID > 0)
                {
                    var count = await ParkingOperatorRepostory.CountAsync(x => !x.IsDel && x.MallID == entity.MallID && x.EmployeeNo == entity.EmployeeNo && x.ID != entity.ID);
                    if (count > 0)
                    {
                        return (false, $"已存在其他账号为{entity.EmployeeNo}的操作员信息");
                    }
                    await ParkingOperatorRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    var count = await ParkingOperatorRepostory.CountAsync(x => !x.IsDel && x.MallID == entity.MallID && x.EmployeeNo == entity.EmployeeNo);
                    if (count > 0)
                    {
                        return (false, $"已存在其他账号为{entity.EmployeeNo}的操作员信息");
                    }
                    await ParkingOperatorRepostory.InsertAsync(entity);
                }
                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(bool, string)> DelParkingOperator(long id)
        {
            return await Del(ParkingOperatorRepostory, id);
        }

        public async Task<Tuple<List<ParkingOrder>,long>> getParkingOrder(long mallid, string OrderNo, string UserName, string CardNo, string Mobile, string ParkingNo, int? OrderStatus, int? pageIndex = null, int? pageSize = null)
        {
            Expression<Func<ParkingOrder, bool>> filter = x => x.MallID == mallid ;
            if (!string.IsNullOrEmpty(OrderNo))
            {
                filter = filter.And(x => x.OrderNo.Contains(OrderNo));
            }
            if (!string.IsNullOrEmpty(UserName))
            {
                filter = filter.And(x => x.UserName.Contains(UserName));
            }
            if (!string.IsNullOrEmpty(CardNo))
            {
                filter = filter.And(x => x.CardNo.Contains(CardNo));
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                filter = filter.And(x => x.Mobile.Contains(Mobile));
            }
            if (!string.IsNullOrEmpty(ParkingNo))
            {
                filter = filter.And(x => x.ParkingNo.Contains(ParkingNo));
            }
            if (OrderStatus.HasValue)
            {
                filter = filter.And(x => x.OrderStatus== OrderStatus);
            }
            return await ParkingOrderRepostory.TupleList(filter, null, x => x.CreateTime, SortType.Descending, null, null, pageIndex, pageSize);
        }

        public async Task<(bool, string)> SetOperatorOfParkingOrder(long mallid, long operatorid, List<long> orderids)
        {
            var Operator = await ParkingOperatorRepostory.GetAsync(x => x.MallID == mallid && x.ID == operatorid && !x.IsDel);
            if (Operator != null)
            {
               var orderlist=await ParkingOrderRepostory.GetListAsync(x => x.MallID == mallid && orderids.Contains(x.ID) && x.OrderStatus == 0);
                if (orderlist.Count == orderids.Count)
                {
                    try
                    {
                        orderlist.ForEach(x =>
                        {
                            x.Operation = new OperationInfo()
                            {
                                EmployeeNo = Operator.EmployeeNo,
                                ProduceTime = DateTime.Now
                            };
                            x.Log.Add(new ParkingOrderLog() { Explain = "指派了操作员", OrderStatus = 1, ProduceMenber = CurrentUser.UserId + "", ProduceMenberName = CurrentUser.UserName, ProduceMenberType = 1, ProduceTime = DateTime.Now });
                            ParkingOrderRepostory.UpdateOneAsync(e => e.ID == x.ID, x);
                        });
                        return (true, string.Empty);
                    }
                    catch (Exception ex)
                    {
                        return (false, ex.Message);
                    }
                }
                else
                {
                    return (false, $"ID为{string.Join("、", orderids.Where(x => !orderlist.Select(e => e.ID).Contains(x)).ToList())}的订单状态不正确");
                }
            }
            else
            {
                return (false, "未找到操作员信息");
            }
        }

        /// <summary>
        /// 获取机械车场 聊天记录
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="OrderNo"></param>
        /// <param name="UserName"></param>
        /// <param name="UserID"></param>
        /// <param name="ProduceType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<MechanicalParkingQA>, long>> getQAList(long mallid, string OrderNo, string UserName, string UserID, int? ProduceType, int? pageIndex = null, int? pageSize = null)
        {
            Expression<Func<MechanicalParkingQA, bool>> filter = x => x.MallID == mallid;
            if (!string.IsNullOrEmpty(OrderNo))
            {
                filter = filter.And(x => x.OrderNo.Contains(OrderNo));
            }
            if (!string.IsNullOrEmpty(UserName))
            {
                filter = filter.And(x => x.NickName.Contains(UserName));
            }
            if (!string.IsNullOrEmpty(UserID))
            {
                filter = filter.And(x => x.UserID == UserID);
            }
            if (ProduceType.HasValue)
            {
                filter = filter.And(x => x.ProduceType == ProduceType);
            }
            return await QARepostory.TupleList(filter, null, x => x.CreateTime, SortType.Descending, null, null, pageIndex, pageSize);
        }

        public async Task<(bool, string)> SaveQAConfig(MechanicalParkingQAConfig entity)
        {
            try
            {
                entity = DefaultVal<MechanicalParkingQAConfig>(entity);

                var config = await QAConfigRepostory.GetAsync(x => !x.IsDel && x.MallID == entity.MallID);
                if (config != null)
                {
                    entity.ID = config.ID;
                    await QAConfigRepostory.UpdateOneAsync(x => x.ID == entity.ID, entity);
                }
                else
                {
                    await QAConfigRepostory.InsertAsync(entity);
                }
                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
        public async Task<MechanicalParkingQAConfig> GetQAConfig(long mallid)
        {
            return await QAConfigRepostory.GetAsync(x => !x.IsDel && x.MallID == mallid);
        }

        /// <summary>
        /// 管理员结单
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="operatorid"></param>
        /// <param name="orderids"></param>
        /// <returns></returns>
        public async Task<(bool, string)> LockParkingOrder(long mallid, string orderid)
        {
            var orderInfo = await ParkingOrderRepostory.GetAsync(x => x.MallID == mallid && x.OrderNo == orderid && x.OrderStatus < 4);
            if (orderInfo == null)
            {
                return (false, "当前订单状态不可操作结单");
            }
            try
            {
                var endTime = DateTime.Now;
                orderInfo.Log.Add(new ParkingOrderLog() { Explain = "管理员后台操作结单", OrderStatus = 5, ProduceMenber = CurrentUser.UserId + "", ProduceMenberName = CurrentUser.UserName, ProduceMenberType = 1, ProduceTime = endTime });

                if (orderInfo.Operation == null)
                {
                    orderInfo.Operation = new OperationInfo()
                    {
                        EndTime = endTime
                    };
                }else {
                    orderInfo.Operation.EndTime = endTime;
                }
                await ParkingOrderRepostory.UpdateOneAsync(e => e.ID == orderInfo.ID, x => x.Set(f => f.OrderStatus, 5).Set(f => f.Log, orderInfo.Log).Set(f => f.Operation, orderInfo.Operation));

                #region 消息中心2.0
                Dictionary<string, string> parameters = new Dictionary<string, string>();

                parameters.Add("ParkingNo", orderInfo.ParkingNo);
                parameters.Add("OrderNo", orderInfo.OrderNo);
                parameters.Add("OrderStatus", "后台操作结单");
                parameters.Add("CreateTime", orderInfo.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                parameters.Add("ProduceTime", endTime.ToString("yyyy-MM-dd HH:mm:ss"));
                _ = Task.Run(async () =>
                    await Mc.MessageCenter2.Client.MessageService.Instance.SendMessage(new MessageCenter2.Client.contract.SendMessageRequest()
                    {
                        MallId = orderInfo.MallID,
                        Module = "custombusiness",
                        Event = "HL_ParkingSpace_End",
                        Parameters = parameters,
                        UserAuth = new MessageCenter2.Client.contract.UserAuth()
                        {
                            UserId = orderInfo.UserId
                        },
                        Order = new MessageCenter2.Client.contract.OrderCollection()
                        {
                            BusinessId = orderInfo.OrderNo,
                            RelationId = orderInfo.ID.ToString()
                        },
                    })

                 );
                #endregion

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

    }
}
