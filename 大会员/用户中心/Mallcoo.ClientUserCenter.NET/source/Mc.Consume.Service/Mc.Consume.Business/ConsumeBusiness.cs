using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Util;
using Mc.Consume.Service.ContractModel;
using Mc.Mall.Code;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Consume.Business
{
    public class ConsumeBusiness
    {
        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }
        }
        private static ConsumeBusinessRepo consumeBusinessRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeBusinessRepo>();
            }
        }
        private static EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        /// <summary>
        /// 通过强弱流水号查询消费记录
        /// </summary>
        /// <param name="serialNumberStrong"></param>
        /// <param name="serialNumberWeak"></param>
        /// <returns></returns>
        public static async Task<Mc.ClientUser.Entity.Consumes.Consume> GetConsumeHistory(SerialNumberStrong serialNumberStrong, SerialNumberWeak serialNumberWeak, long? userid = null, int? channel = null, ConsBonusOrigin? consBonusOrigin = null, string appChannelID = "", bool isUsersJudgedRepeat = false)
        {
            Mc.ClientUser.Entity.Consumes.Consume cons = null;
            if (serialNumberStrong != null)
            {
                cons = await consumeRepo.GetConsumeToInterface(mallID: serialNumberStrong.MallID,
                        shopID: serialNumberStrong.ShopID,
                        shopCode: serialNumberStrong.ShopCode,
                        tradeNo: serialNumberStrong.TradeNo);
            }
            else if (serialNumberWeak != null)
            {
                cons = await consumeRepo.GetConsumeToInterface(mallID: serialNumberWeak.MallID,
                        shopID: serialNumberWeak.ShopID,
                        shopCode: serialNumberWeak.ShopCode,
                        amount: serialNumberWeak.Amount,
                        tradeTime: serialNumberWeak.TradeTime);

                if (cons != null)
                {
                    Mc.ClientUser.Entity.Consumes.Consume consTemp = null;

                    if ((!string.IsNullOrEmpty(serialNumberWeak.DeviceID) && !string.IsNullOrEmpty(cons.DeviceID) && (serialNumberWeak.DeviceID != cons.DeviceID)) 
                        || (consTemp == null && !string.IsNullOrEmpty(serialNumberWeak.TradeSerialNo) && !string.IsNullOrEmpty(cons.TradeSerialNo) && (serialNumberWeak.TradeSerialNo != cons.TradeSerialNo)))
                    {
                        if (!string.IsNullOrEmpty(serialNumberWeak.DeviceID) && !string.IsNullOrEmpty(cons.DeviceID) && (serialNumberWeak.DeviceID != cons.DeviceID))
                        {
                            consTemp = await consumeRepo.GetConsumeToInterface(mallID: serialNumberWeak.MallID,
                                        shopID: serialNumberWeak.ShopID,
                                        shopCode: serialNumberWeak.ShopCode,
                                        amount: serialNumberWeak.Amount,
                                        tradeTime: serialNumberWeak.TradeTime,
                                        deviceID: serialNumberWeak.DeviceID);
                        }
                        if (consTemp == null && !string.IsNullOrEmpty(serialNumberWeak.TradeSerialNo) && !string.IsNullOrEmpty(cons.TradeSerialNo) && (serialNumberWeak.TradeSerialNo != cons.TradeSerialNo))
                        {
                            consTemp = await consumeRepo.GetConsumeToInterface(mallID: serialNumberWeak.MallID,
                                        shopID: serialNumberWeak.ShopID,
                                        shopCode: serialNumberWeak.ShopCode,
                                        amount: serialNumberWeak.Amount,
                                        tradeTime: serialNumberWeak.TradeTime,
                                        tradeSerialNo: serialNumberWeak.TradeSerialNo);
                        }
                        cons = consTemp;
                    }
                }

                //增加同一用户在+-2分钟内判重检查
                if (cons == null && channel != null && userid != null)
                {
                    //2021-10-26 积分来源根据渠道转换
                    ConsBonusOrigin consBonusOriginlocal = GetConsBonusOriginByChannel(channel.Value, consBonusOrigin);

                    //多用户判重-userID设置为null不参与查询
                    if (isUsersJudgedRepeat)
                    {
                        userid = null;
                    }

                    //不同渠道前后消费时间前后两分钟查询
                    cons = await consumeRepo.GetConsumeToInterface(mallID: serialNumberWeak.MallID,
                            shopID: serialNumberWeak.ShopID,
                            shopCode: serialNumberWeak.ShopCode,
                            amount: serialNumberWeak.Amount,
                            tradeTime: serialNumberWeak.TradeTime,
                            consBonusOrigin: consBonusOriginlocal,
                            userID: userid,
                            isEqConsBonusOrigin: false,
                            isTradeTimeTwoMinutesAround: true);

                    //录入方式是“POS”(开放平台传入)判重检查
                    if (cons == null && consBonusOriginlocal == ConsBonusOrigin.Pos && !string.IsNullOrWhiteSpace(appChannelID))
                    {
                        cons = await consumeRepo.GetConsumeToInterface(mallID: serialNumberWeak.MallID,
                                shopID: serialNumberWeak.ShopID,
                                shopCode: serialNumberWeak.ShopCode,
                                amount: serialNumberWeak.Amount,
                                tradeTime: serialNumberWeak.TradeTime,
                                appChannelID: appChannelID,
                                consBonusOrigin: consBonusOriginlocal,
                                userID: userid,
                                isEqConsBonusOrigin: true,
                                isTradeTimeTwoMinutesAround: true);
                    }
                }
            }
            return cons;
        }
        /// <summary>
        /// 消费参与积分
        /// </summary>
        /// <param name="consume"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<ConsumeBonus>> ConsumeBonus(ClientUser.Entity.Consumes.Consume consume, ConsumeRequest request)
        {
            ResponseModel<ConsumeBonus> res = new ResponseModel<ConsumeBonus>();
            if (request.Channel == 4)
            {
                ClientUser.Service.ContractModel.GetConsumeBonusRequest consRequest = new ClientUser.Service.ContractModel.GetConsumeBonusRequest()
                {
                    MallID = consume.MallID,
                    ShopID = consume.ShopID,
                    ShopCode = consume.ShopCode,
                    UserID = consume.UserID,
                    Amount = consume.Amount,
                    TradeID = consume.TradeID,
                    TradeNo = consume.TradeNO,
                    TradeSerialNo = consume.TradeSerialNo,
                    DeviceID = consume.DeviceID,
                    TradeTime = consume.TradeTime.Value,
                    Desc = consume.Desc,
                    Other = consume.Other,
                    ConsBonusOrigin = consume.ConsBonusOrigin,
                    AppChannelID = consume.AppChannelID,
                    AppChannelName = consume.AppChannelName,
                };
                var consBonusRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetConsumeBonus(consRequest);

                var consBus = await consumeBusinessRepo.GetAsync(t => t.ConsumeID == consume.ID);
                if (consBus == null)
                {
                    consBus = new Mc.ClientUser.Entity.Consumes.ConsumeBusiness()
                    {
                        ConsumeID = consume.ID,
                        MallID = consume.MallID,
                        UserID = consume.UserID,
                        BusinessType = 1,
                    };
                }

                if (consBonusRes.Code == CodeEnum.Success.GetValue())
                {
                    consBus.BusinessStatus = true;
                    res.Data = ModelConverter.ConvertObject<ClientUser.Service.ContractModel.ConsumeBonus, ConsumeBonus>(consBonusRes.Data);

                }
                else
                {
                    consBus.BusinessStatus = false;
                    consBus.ErrMessage = consBonusRes.Message;

                    res.Code = consBonusRes.Code;
                    res.Message = consBonusRes.Message;
                }

                if (consBus.ID > 0)
                {
                    consBus.UpdateTime = DateTime.Now;
                    await consumeBusinessRepo.FindOneAndUpdateAsync(t => t.ID == consBus.ID, consBus);
                }
                else
                {
                    await consumeBusinessRepo.InsertAsync(consBus);
                }
            }
            else
            {
                var eventbt = await eventBusTaskRepo.GetAsync(t => t.MallID == consume.MallID && t.RefID == consume.ID);
                if (eventbt == null)
                {
                    //加入任务列表
                    EventBusTask ebtEntity = new EventBusTask()
                    {
                        RefID = consume.ID,
                        ProcessState = ProcessState.NotProcess,
                        BusinessType = 1,
                        BusinessChannel = consume.ConsBonusOrigin.GetValue()
                    };

                    await eventBusTaskRepo.InsertAsync(ebtEntity);
                }
            }
            return res;
        }

        /// <summary>
        /// 根据渠道转换积分来源
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="consBonusOrigin"></param>
        /// <returns></returns>
        public static ConsBonusOrigin GetConsBonusOriginByChannel(int channel, ConsBonusOrigin? consBonusOrigin = null)
        {
            //积分来源有值直接用传入的积分来源值
            if (consBonusOrigin.HasValue && consBonusOrigin.Value > 0)
            {
                return consBonusOrigin.Value;
            }
            ConsBonusOrigin consBonusOriginlocal = 0;
            //根据渠道转换积分来源
            switch (channel)
            {
                case 1://平安付线上支付
                    consBonusOriginlocal = ConsBonusOrigin.PaPay;
                    break;
                case 5://口碑线上支付
                    consBonusOriginlocal = ConsBonusOrigin.AliPay;
                    break;
                case 7://新美大（美团）
                    consBonusOriginlocal = ConsBonusOrigin.MeiTuan;
                    break;
                case 8://支付宝云Mall
                    consBonusOriginlocal = ConsBonusOrigin.TMallCloudMall;
                    break;
                case 9://微信
                    consBonusOriginlocal = ConsBonusOrigin.WeiXinMall;
                    break;
                case 10://积分商城
                    consBonusOriginlocal = ConsBonusOrigin.BonusMall;
                    break;
                case 11://买单系统
                    consBonusOriginlocal = ConsBonusOrigin.PayBill;
                    break;
                case 6://线下CRM
                    consBonusOriginlocal = ConsBonusOrigin.CRM;
                    break;
                case 2://Pos渠道
                    consBonusOriginlocal = ConsBonusOrigin.Pos;
                    break;
                case 3://猫酷pos盒子渠道
                    consBonusOriginlocal = ConsBonusOrigin.PosBox;
                    break;
                case 4://CRM后台渠道
                    consBonusOriginlocal = consBonusOrigin.HasValue ? consBonusOrigin.Value : 0;
                    break;
                case 12://云闪付
                    consBonusOriginlocal = ConsBonusOrigin.Yunshanfu;
                    break;
                case 16://美团
                    consBonusOriginlocal = ConsBonusOrigin.MeiTuanByMT;
                    break;
                case 17://点评
                    consBonusOriginlocal = ConsBonusOrigin.MeiTuanByDP;
                    break;
                case 18://美团点评团单
                    consBonusOriginlocal = ConsBonusOrigin.MTSHOP;
                    break;
                case 21:
                    consBonusOriginlocal = ConsBonusOrigin.DouYinLaiKe;
                    break;
            }

            return consBonusOriginlocal;
        }
    }
}
