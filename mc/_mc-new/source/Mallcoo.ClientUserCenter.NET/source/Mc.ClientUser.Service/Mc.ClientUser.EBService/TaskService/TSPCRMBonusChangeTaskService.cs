using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.MQSubscribe;
using Mc.ClientUser.Business.MQSubscribe.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.EBService
{
    /// <summary>
    /// 
    /// </summary>
    public class TSPCRMBonusChangeTaskService
    {
        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly CRMEventBusTaskRepo crmEventBusTaskRepo = RepositoryContainer.Resolve<CRMEventBusTaskRepo>();
        private static readonly MallCardRepo mallCardRepo = RepositoryContainer.Resolve<MallCardRepo>();

        /// <summary>
        /// TSP单任务回调
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ResponseModel> DequeueAsync(long id)
        {
            var response = new ResponseModel();
            try
            {
                var item = await crmEventBusTaskRepo.DequeueAsync(id);
                if (item == null)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = $"CRMEventBusTask|不存在（{id}）";
                    return response;
                }

                return await DequeueAsync(item);
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Error.GetValue();
                response.Message = $"CRMEventBusTask|全局处理异常（{id}）";
                _logger.Error(ex, response.Message);
                await crmEventBusTaskRepo.UnDequeueAsync(id);
                return response;
            }
        }

        private static async Task<ResponseModel> DequeueAsync(Mc.ClientUser.Entity.Task.CRMEventBusTask task)
        {
            var response = new ResponseModel();

            //TODO 执行
            if (task.CRMType == 1)
            {
                response = await ExecuteTaskByCRM2(task);
            }
            else
            {
                response = await ExecuteTaskByCRM3(task);
            }

            if (response.Code == CodeEnum.Success.GetValue())
            {
                await crmEventBusTaskRepo.DeleteOneAsync(t => t.ID == task.ID);
            }
            //接口超时
            else if (response.Code == CodeEnum.TimeOut.GetValue())
            {
                await crmEventBusTaskRepo.UnDequeueAsync(task.ID);
            }
            else
            {
                //失败
                // 结束状态返回给TSP相当于成功
                response.Code = CodeEnum.Success.GetValue();
                await crmEventBusTaskRepo.DequeueFailedAsync(task.ID, response.Message);
            }

            return response;
        }

        private static async Task<ResponseModel> ExecuteTaskByCRM2(Entity.Task.CRMEventBusTask item)
        {
            var response = new ResponseModel();
            var sub_BonusHistoryUser = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<Mc.ClientUser.MQ.Model.SubModel.MQ_Sub_BonusHistoryUser>(item.BusData.ToBsonDocument());
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == sub_BonusHistoryUser.MallID && t.IsBindUser == true && t.RefID == sub_BonusHistoryUser.UserID.ToString());
            if (mallCard == null)
            {
                return response;
            }

            var request = new ModifyVipBonusModel()
            {
                AfterBonus = sub_BonusHistoryUser.Bonus,
                BonusAction = sub_BonusHistoryUser.BonusAction,
                BusinessSourceData = sub_BonusHistoryUser.BusinessSourceData,
                BusinessSourceID = sub_BonusHistoryUser.BusinessSourceID.ToString(),
                CardNo = sub_BonusHistoryUser.CardNO,
                CardRefID = sub_BonusHistoryUser.UserID.ToString(),
                CardTypeID = sub_BonusHistoryUser.CardTypeID.ToString(),
                CreateTime = sub_BonusHistoryUser.BonusTime.Value,
                Desc = sub_BonusHistoryUser.Desc,
                GetBonus = sub_BonusHistoryUser.GetBonus,
                MallID = sub_BonusHistoryUser.MallID,
                RefID = sub_BonusHistoryUser.RefID
            };

            var bres = await ModifyVipBonusSub.Sub(request);

            #region 触发会员数据同步
            //同步会员数据
            var res = await MallCardService.GetMallCard(new MallCardGetRequest()
            {
                MallID = mallCard.MallID,
                Mobile = mallCard.Mobile,
                UserID = mallCard.UID,
                ISRealBonus = true
            });
            #endregion

            return response;
        }

        private static async Task<ResponseModel> ExecuteTaskByCRM3(Entity.Task.CRMEventBusTask item)
        {
            var response = new ResponseModel();

            var sub_BonusChange = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<Mc.ClientUser.MQ.Model.SubModel.CRM3.MQ_SubCRM3_BonusChange>(item.BusData.ToBsonDocument());
            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == sub_BonusChange.projectId && t.IsBindUser == true && t.RefID == sub_BonusChange.userRefId);
            if (mallCard == null)
            {
                return response;
            }

            var request = new ModifyVipBonusModel()
            {
                AfterBonus = sub_BonusChange.usableBonus,
                BonusAction = sub_BonusChange.bonusAction,
                BusinessSourceData = sub_BonusChange.businessSourceData,
                BusinessSourceID = sub_BonusChange.businessSourceId,
                CardNo = mallCard.CardNo,
                CardRefID = sub_BonusChange.userRefId,
                CardTypeID = sub_BonusChange.cardTypeId.ToString(),
                CreateTime = sub_BonusChange.changeTime.Value,
                Desc = sub_BonusChange.remark,
                GetBonus = sub_BonusChange.updatedBonus,
                MallID = sub_BonusChange.projectId,
                RefID = sub_BonusChange.refId
            };

            var bres = await ModifyVipBonusSub.Sub(request);

            #region 触发会员数据同步
            //同步会员数据
            var res = await MallCardService.GetMallCard(new MallCardGetRequest()
            {
                MallID = mallCard.MallID,
                Mobile = mallCard.Mobile,
                UserID = mallCard.UID,
                ISRealBonus = true
            });
            #endregion

            return response;
        }
    }
}
