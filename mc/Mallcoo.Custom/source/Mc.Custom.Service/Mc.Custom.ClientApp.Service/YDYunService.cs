using EmitMapper;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Repository;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.Entity;
using Mc.Custom.Entity.YDYun;
using Mc.MVip.Contract.Param;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel.YDYun;
using Mc.Custom.ClientApp.Repository.YDYun;
using MongoDB.Driver;
using Mc.MallCardHelper;
using Mc.Mall.Code;
using Mallcoo.Core.Util;
using Mc.Custom.Code;
using Mc.Custom.Enum;
using Mc.Tuan.API.ContractModel.Order;
using System.Net.Mail;
using Mc.Mall.Service.ContractModel;
using System.Web;
using Mc.Custom.ClientApp.Service.ContractModel.Internal;
using Mc.Gift.ClientApp.Service.ContractModel;
using Mc.Tuan.API.ContractModel.TuanList;
using Mc.Promotion.Service.ContractModel;
using Mc.Mall.Enum;

namespace Mc.Custom.ClientApp.Service
{
    public class YDYunService
    {
        BodyDataRepo bodyDataRepo => RepositoryContainer.Resolve<BodyDataRepo>();
        BodyDataTempRepo bodyDataTempRepo => RepositoryContainer.Resolve<BodyDataTempRepo>();
        GateRepo gateRepo => RepositoryContainer.Resolve<GateRepo>();
        RunningStoreRepo runningStoreRepo => RepositoryContainer.Resolve<RunningStoreRepo>();
        //ClockRecordRepo clockRecordRepo => RepositoryContainer.Resolve<ClockRecordRepo>();
        //BonusLogRepo bonusLogRepo => RepositoryContainer.Resolve<BonusLogRepo>();

        CheckInRepo checkInRepo => RepositoryContainer.Resolve<CheckInRepo>();
        FocusPhotosRepo focusPhotosRepo => RepositoryContainer.Resolve<FocusPhotosRepo>();

        MotionStatisticsRepo motionStatisticsRepo => RepositoryContainer.Resolve<MotionStatisticsRepo>();

        UserMedalRepo userMedalRepo => RepositoryContainer.Resolve<UserMedalRepo>();

        MedalRepo medalRepo => RepositoryContainer.Resolve<MedalRepo>();

        MedalRewardRecordRepo medalRewardRecordRepo => RepositoryContainer.Resolve<MedalRewardRecordRepo>();

        ClockInPointRepo clockInPointRepo => RepositoryContainer.Resolve<ClockInPointRepo>();

        EquipmentRepo equipmentRepo => RepositoryContainer.Resolve<EquipmentRepo>();



        /// <summary>
        /// 楼层
        /// </summary>
        public static List<int> floors = new List<int> { -1, 1, 2, 3, 4, 5 , 11, 12, 13, 14, 15, 16 };//新增六个打卡点

        public async Task<Service.ContractModel.ResponseModel> AddBodyData(BodyDataRequest request)
        {
            var result = new Service.ContractModel.ResponseModel();
            //var cardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            //{
            //    UserID = request.UID,
            //    MallID = request.MallID
            //});
            //if (cardRes.Code != (int)Mall.Code.CodeEnum.Success || cardRes.Data == null)
            //{
            //    result.Code = cardRes.Code;
            //    result.Message = cardRes.Message;
            //    return result;
            //}

            var data = ObjectMapperManager.DefaultInstance.GetMapper<BodyDataRequest, BodyDataTemp>().Map(request);
            //bodyData.MallID = request.MallID;
            //bodyData.UID = request.UID;
            //bodyData.Mobile = cardRes.Data.Mobile;
            //bodyData.CardID = cardRes.Data.RefID;
            //bodyData.CardNo = cardRes.Data.CardNo;
            if (await bodyDataTempRepo.Add(data))
            {
                result.Code = 1;
            }
            return result;
        }


        /// <summary>
        /// 闸机数据同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel> AddGateData(GateRequest request)
        {
            var result = new Service.ContractModel.ResponseModel();
            var data = ObjectMapperManager.DefaultInstance.GetMapper<GateRequest, Gate>().Map(request);
            if (await gateRepo.Add(data))
            {
                double bonus = -25.0;
                //await clockRecordRepo.Add(new ClockRecord(request.MallID, request.CardID, request.CardNo, 1));
                var modifyBonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                {
                    Bonus = bonus,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    Reason = "长风运动云闸机",
                    BonusTime = DateTime.Now,
                    CreatorID = request.UID,
                    MallID = request.MallID,
                    UserID = request.UID,
                    RefID = $"GateData-{data.ID}"
                });
                
                if (modifyBonusResult.Code != 1)
                {
                    result.Message = modifyBonusResult.Message + "：扣减积分失败";
                    //result.Message = modifyBonusResult.Message + "：赠送积分失败";
                }
                result.Code = modifyBonusResult.Code;

                //var bonusEntity = new BonusLog
                //{
                //    MallID = request.MallID,
                //    CardID = request.CardID,
                //    BonusSource = 1,
                //    Bonus = bonus,
                //    RefID = data.ID,
                //    Remark = "code:" + result.Code + "message:" + result.Message
                //};
                //await bonusLogRepo.Add(bonusEntity);

                await AddMotionStatistics(request.MallID, request.UID, request.OpenTime,
                    request.Mobile, request.CardNo, request.CardID);

            }
            return result;
        }





        /// <summary>
        /// 增加运动统计数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="motionTime"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <param name="cardID"></param>
        /// <param name="val"></param>
        /// <returns></returns>
        public async Task AddMotionStatistics(long mallID, long uid, DateTime motionTime, string mobile, string cardNo, string cardID, double val = 0)
        {
            var filter = Builders<MotionStatistics>.Filter.Where(e => e.MallID == mallID && e.UID == uid);
            // 增加运动统计数据
            var lastMotionStatistic = await motionStatisticsRepo.GetAsync(e => e.MallID == mallID && e.UID == uid);
            if (lastMotionStatistic == null)
            {
                var updator = Builders<MotionStatistics>.Update.Set(e => e.UID, uid)
                    .Set(e => e.CardNo, cardNo).Set(e => e.CardID, cardID).Inc(e => e.ContinueMotionDays, 1)
                    .Inc(e => e.TotalMotionDays, 1).Inc(e => e.TotalMotionDistance, val).Inc(e => e.TotalRuningCount, val > 0 ? 1 : 0)
                    .Set(e => e.LastContinueMotionStamp, motionTime.Date.Ticks).Set(e => e.MallID, mallID)
                    .Set(e => e.Mobile, mobile).Set(e => e.OperateTime, DateTime.Now);
                await motionStatisticsRepo.FindOneAndUpdateAsync(filter, updator, true);
            }
            else
            {
                var updator = Builders<MotionStatistics>.Update.Inc(e => e.ContinueMotionDays, 1)
                    .Inc(e => e.TotalMotionDays, 1).Inc(e => e.TotalMotionDistance, val)
                    .Inc(e => e.TotalRuningCount, val > 0 ? 1 : 0)// 跑步次数
                   .Set(e => e.LastContinueMotionStamp, motionTime.Date.Ticks).Set(e => e.OperateTime, DateTime.Now);
                // 同一天多次运动 只记录累积里程
                if (lastMotionStatistic.LastContinueMotionStamp == motionTime.Date.Ticks)
                {
                    updator = Builders<MotionStatistics>.Update.Inc(e => e.TotalMotionDistance, val)
                        .Inc(e => e.TotalRuningCount, val > 0 ? 1 : 0)// 跑步次数
                        .Set(e => e.OperateTime, DateTime.Now);
                }
                else if (lastMotionStatistic.LastContinueMotionStamp != (motionTime.Date.AddDays(-1)).Ticks)
                {
                    updator = Builders<MotionStatistics>.Update.Set(e => e.ContinueMotionDays, 1)
                        .Inc(e => e.TotalMotionDays, 1).Inc(e => e.TotalMotionDistance, val)
                        .Inc(e => e.TotalRuningCount, val > 0 ? 1 : 0)// 跑步次数
                        .Set(e => e.LastContinueMotionStamp, motionTime.Date.Ticks).Set(e => e.OperateTime, DateTime.Now);
                }
                await motionStatisticsRepo.FindOneAndUpdateAsync(filter, updator);
            }
        }


        public async Task<Service.ContractModel.ResponseModel> AddRunningStoreData(RunningStoreRequest request)
        {
            var result = new Service.ContractModel.ResponseModel();
            var data = ObjectMapperManager.DefaultInstance.GetMapper<RunningStoreRequest, RunningStore>().Map(request);
            if (await runningStoreRepo.Add(data))
            {
                double bonus = 5.0;
                //await clockRecordRepo.Add(new ClockRecord(request.MallID, request.CardID, request.CardNo, 1));

                var modifyBonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                {
                    Bonus = bonus,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    Reason = "长风运动云跑步仓",
                    BonusTime = DateTime.Now,
                    CreatorID = request.UID,
                    MallID = request.MallID,
                    UserID = request.UID,
                    RefID = $"GateData-{data.ID}"
                });
                result.Code = modifyBonusResult.Code;

                if (modifyBonusResult.Code != 1)
                {
                    result.Code = (int)Mall.Code.CodeEnum.AddBounsFailed;
                    result.Message = modifyBonusResult.Message + "：赠送积分失败";
                }

                //var bonusEntity = new BonusLog
                //{
                //    MallID = request.MallID,
                //    CardID = request.CardID,
                //    BonusSource = 2,
                //    Bonus = bonus,
                //    RefID = data.ID,
                //    Remark = "code:" + result.Code + "message:" + result.Message
                //};
                //await bonusLogRepo.Add(bonusEntity);

                await AddMotionStatistics(request.MallID, request.UID, request.BeginTime,
                    request.Mobile, request.CardNo, request.CardID, request.Distance);
            }
            return result;
        }

        //private async Task AddClockRecord(ClockRecord clockRecord)
        //{
        //    await clockRecordRepo.Add(clockRecord);
        //}

        /// <summary>
        /// 用户绑定魔镜数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public async Task<BindDisplayDataResponse> BindDisplayData(BindDisplayDataRequest request, long uid)
        {
            var res = new BindDisplayDataResponse();
            var tempData = await bodyDataTempRepo.GetUnDealDataByRefID(request.MallID, request.MirrorID);
            if (tempData == null)
            {
                // 上次数据
                var lastTwoDatas = await bodyDataRepo.GetLastTwoDatas(uid);
                if (lastTwoDatas != null && lastTwoDatas.Count > 0)
                {
                    // 成功
                    res.Data = new DisplayDatasModel
                    {
                        ThisData = ObjectMapperManager.DefaultInstance.GetMapper<BodyData, DisplayDataModel>().Map(lastTwoDatas[0]),
                        LastData = lastTwoDatas.Count == 2 ? ObjectMapperManager.DefaultInstance.GetMapper<BodyData, DisplayDataModel>().Map(lastTwoDatas[1]) : null
                    };
                    return res;
                }
                // 不存在
                res.Code = 0;
                res.Message = "请先测量，再扫二维码获取数据!";
                return res;
            }
            // 更新状态
            var dealRel = await bodyDataTempRepo.UpdateUnDealDataByID(tempData.ID);
            if (!dealRel)
            {
                res.Code = 0;
                res.Message = "二维码已失效，请重新测量!";
                return res;
            }
            // 绑定用户
            var cardRel = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = uid
            });
            if (cardRel.Code != 1)
            {
                // 用户信息异常
                res.Code = 0;
                res.Message = cardRel.Message;
                return res;
            }
            var data = ObjectMapperManager.DefaultInstance.GetMapper<BodyDataTemp, BodyData>().Map(tempData);
            data.ID = "";
            data.RefID = tempData.ID;
            data.UID = uid;
            data.Mobile = cardRel.Data.Mobile;
            data.CardID = cardRel.Data.RefID;
            data.CardNo = cardRel.Data.CardNo;
            // 上次数据
            var lastData = await bodyDataRepo.GetLastData(uid);
            if (await bodyDataRepo.Add(data))
            {
                // 成功
                res.Data = new DisplayDatasModel
                {
                    LastData = ObjectMapperManager.DefaultInstance.GetMapper<BodyData, DisplayDataModel>().Map(lastData),
                    ThisData = ObjectMapperManager.DefaultInstance.GetMapper<BodyDataTemp, DisplayDataModel>().Map(tempData)
                };
                return res;
            }
            res.Code = 0;
            res.Message = "服务异常,请重试";
            return res;
        }

        /// <summary>
        /// 长风大悦城楼层签到
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel<double>> UserCheckIn(UserCheckInRequest request)
        {
            var response = new Service.ContractModel.ResponseModel<double>();
            // 判断楼层是否合法
            if (!floors.Contains(request.Floor))
            {
                response.Code = 0;
                response.Message = "无效的二维码，请联系商场客服人员!";
                return response;
            }

            double[] bonusArr = { 106, 248, 268, 180, 168, 258 };
            List<double> testList = new List<double>(bonusArr);//关卡签到送积分

            // 签到
            double bonus = 5;//楼层签到送积分

            if (request.Floor > 10)
            {
                if (request.Floor > testList.Count + 10)
                {
                    response.Code = 0;
                    response.Message = "无效的二维码，请联系商场客服人员!";
                    return response;
                }else
                {
                    bonus = bonusArr[request.Floor - 11];
                }
            }

            

            // 判断是否已经扫码
            var filter = CheckInRepo.Filter.Where(e => e.UID == request.UID
                        && e.MallID == request.MallID && e.Floor == request.Floor && e.Timestamp == DateTime.Today.Ticks);
            var isCheckIn = await checkInRepo.ExistsAsync(filter);
            if (isCheckIn)
            {
                response.Code = 0;
                response.Message = "当前楼层今日已签到!";
                if (request.Floor > 10)
                {
                    response.Message = "当前关卡已完成!";
                }
                return response;
            }
            // 会员信息校验
            var cardRel = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRel.Code != 1)
            {
                response.Code = 0;
                response.Message = cardRel.Message;
                return response;
            }

            try
            {
                var modifyBonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                {
                    Bonus = bonus,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    Reason = "长风运动云签到",
                    BonusTime = DateTime.Now,
                    CreatorID = request.UID,
                    MallID = request.MallID,
                    UserID = request.UID,
                    RefID = $"{cardRel.Data.RefID}{request.Floor}{DateTime.Now.ToString("yyyy-MM-dd")}"
                });

                if (modifyBonusResult.Code != 1)
                {
                    response.Code = 0;
                    response.Message = modifyBonusResult.Message + "：赠送积分失败";
                    return response;
                }

                var checkin = new CheckIn
                {
                    Bonus = bonus,
                    CardID = cardRel.Data.RefID,
                    CardNo = cardRel.Data.CardNo,
                    CheckInTime = DateTime.Now,
                    MallID = request.MallID,
                    Mobile = cardRel.Data.Mobile,
                    UID = request.UID,
                    Floor = request.Floor,
                    Timestamp = DateTime.Today.Ticks
                };
                await checkInRepo.FindOneAndUpdateAsync(filter, checkin, true);

                //var bonusEntity = new BonusLog
                //{
                //    MallID = request.MallID,
                //    CardID = cardRel.Data.RefID,
                //    BonusSource = 3,
                //    Bonus = bonus,
                //    CreateTime = DateTime.Now,
                //    RefID = checkin.ID,
                //    Remark = "code:" + modifyBonusResult.Code + "message:" + modifyBonusResult.Message
                //};
                //var updator = BonusLogRepo.Filter.Where(e => e.RefID == bonusEntity.RefID);
                //await bonusLogRepo.FindOneAndUpdateAsync(updator, bonusEntity, true);

                // 新增运动统计数据
                await AddMotionStatistics(request.MallID, request.UID, DateTime.Now,
                    cardRel.Data.Mobile, cardRel.Data.CardNo, cardRel.Data.RefID);
            }
            catch (Exception ex)
            {
                response.Code = 0;
                response.Message = ex.Message + "：赠送积分失败";
                return response;
            }

            response.Data = bonus;
            return response;
        }


        /// <summary>
        /// 长风大悦城运动云首页滚屏
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        public async Task<FocusPhotosResponse> GetFocusPhotos(FocusPhotosRequest request)
        {
            var res = new FocusPhotosResponse();

            // 数据
            var data = await focusPhotosRepo.GetList(request.MallID,(Module)request.Module,request.Code);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }
            res.Data = ObjectMapperManager.DefaultInstance.GetMapper<List<FocusPhoto>, List<FocusPhotosModel>>().Map(data);
            res.Code = 1;
            res.Message = "";
            return res;
        }

        /// <summary>
        /// 长风大悦城运动云个人中心
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        public async Task<UserInfoResponse> GetUserInfo(UserInfoRequest request)
        {

            var result = new ContractModel.YDYun.UserInfoModel();
            var userinfo = new UserInfoResponse();
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (userRes.Code == 1)
            {
                var data = userRes.Data;
                result.Avatar = data.Avatar;
                result.IDNum = data.IDNum;
                result.Mobile = data.Mobile;
                result.UserName = data.UserName;
                result.NickName = data.NickName;

            }
            else
            {
                userinfo.Code = userRes.Code;
                userinfo.Message = userRes.Message;
                return userinfo;
            }

            var cardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                UserID = request.UID,
                MallID = request.MallID
            });
            if (cardRes.Code == 1)
            {
                var data = cardRes.Data;
                result.CardTitle = data.CardTitle;
                result.Bonus = data.Bonus;
                result.CardTypeID = data.CardTypeID;
                result.CardNo = data.CardNo;
            }
            else
            {
                userinfo.Code = cardRes.Code;
                userinfo.Message = cardRes.Message;
                return userinfo;
            }


            //request.UID = 6589201;
            //request.MallID = 10201;
            var report = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, "GetMemberTotalRanking", new List<string>() { cardRes.Data.RefID })).ConfigureAwait(false);

            if (report.m != (int)CodeEnum.Success)
            {
                //return new UserInfoResponse { Code = (int)CodeEnum.Error, Message = report._e };
                userinfo.Message = report._e;
                result.ReportList = new List<WeeklyReportModel>();
                userinfo.Data = result;
                return userinfo;

            }
            if (!report.d.IsSuccess)
            {
                //return new UserInfoResponse { Code = (int)CodeEnum.Error, Message = report.d.ExceptionMessage };
                userinfo.Message = report.d.ExceptionMessage;
                result.ReportList = new List<WeeklyReportModel>();
                userinfo.Data = result;
                return userinfo;
            }

            List<WeeklyReportModel> weeklyReport = null;
            try
            {
                //System.Xml.XmlElement xmle = new XmlElement();   
                //var weeklyReports = ObjectXmlSerializer.LoadFromXmlMessage<WeeklyReportList>(string.Format("<GetMemberTotalRankingResult>{0}</GetMemberTotalRankingResult>", report.d.Response.GetXmlString("GetMemberTotalRankingResult")));
                var weeklyReports = ObjectXmlSerializer.LoadFromXmlMessage<WeeklyReportList>(string.Format(report.d.Response.GetXmlString("GetMemberTotalRankingResult")));
                if (weeklyReports != null)
                {
                    weeklyReport = weeklyReports.WeeklyReportArray;
                    result.ReportList = weeklyReport;
                }

            }
            catch (Exception ex)
            {
                //return new UserInfoResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
                userinfo.Message = CodeEnum.ParamsError.GetDesc();
                result.ReportList = new List<WeeklyReportModel>();
                userinfo.Data = result;
                return userinfo;
            }

            userinfo.Data = result;
            return userinfo;
        }


        /// <summary>
        /// 用户获取的勋章
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserLimitMedalsResponse> GetUserLimitMedals(UserMedalRequest request)
        {
            var response = new UserLimitMedalsResponse();
            // 获取用户所有已获取勋章
            var userMedals = await userMedalRepo.GetListAsync(e => e.Status == 1 && e.MallID == request.MallID
                && e.UID == request.UID, limit: request.Limit);

            response.Data = userMedals.OrderByDescending(e => e.Time).Select(e => new UserMedalModel
            {
                Icon = e.MedalIcon,
                ID = e.MedalID,
                MedalType = (int)e.MedalType,
                Name = e.MedalName,
                Order = e.MedalOrder,
                Url = e.MedalUrl
            }).ToList();
            return response;
        }

        /// <summary>
        /// 获取用户分类勋章
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserMedalsResponse> GetUserMedals(UserMedalRequest request)
        {

            var response = new UserMedalsResponse();
            // 获取用户所有已获取勋章
            var userMedals = await userMedalRepo.GetListAsync(e => e.Status == 1 && e.MallID == request.MallID
                && e.UID == request.UID);
            // 所有勋章
            var medals = await medalRepo.GetListAsync(Builders<Medal>.Filter.Where(e => e.MallID == request.MallID && e.Status == Mall.Enum.Status.Normal),
                sort: Builders<Medal>.Sort.Ascending(e => e.Order));
            var medalsModel = Mc.Util.ModelConverter.ConvertObject<List<Medal>, List<UserMedalsModel>>(medals);
            if (userMedals.Count > 0)
            {
                medalsModel.ForEach(e =>
                {
                    var userMedal = userMedals.FirstOrDefault(f => e.ID == f.MedalID);
                    if (userMedal != null)
                    {
                        e.IsGet = true;
                        e.UMID = userMedal.ID;
                        e.UID = request.UID;
                        e.Mobile = userMedal.Mobile;
                    }
                });
            }
            response.Data = new UserMedalListModel
            {
                MotionMedals = medalsModel.Where(e => e.MedalType == 1 || e.MedalType == 2).ToList(),
                RuningMedals = medalsModel.Where(e => e.MedalType == 3 || e.MedalType == 4).ToList(),
                CommunityMedals = medalsModel.Where(e => e.MedalType == 5).ToList(),
            };

            return response;
        }


        public async Task<BonusLedgerResponse> GetTotalRanking(BonusLedgerRequest request)
        {
            //request.UID = 6589201;
            //request.MallID = 10201;
            var reportTotal = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, "GetMemberTotalRanking", new List<string>() { request.CardNo })).ConfigureAwait(false);


            var result = new BonusLedgerModel();

            List<WeeklyReportModel> weeklyReport = null;
            try
            {
                var weeklyReports = ObjectXmlSerializer.LoadFromXmlMessage<WeeklyReportList>(string.Format(reportTotal.d.Response.GetXmlString("GetMemberTotalRankingResult")));
                if (weeklyReports != null)
                {
                    weeklyReport = weeklyReports.WeeklyReportArray;
                    result.ReportList = weeklyReport;
                }
            }
            catch (Exception ex)
            {
                return new BonusLedgerResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }

            return new BonusLedgerResponse { Code = 1, Data = result };
        }


        public async Task<BonusLedgerResponse> GetBonusLedger(BonusLedgerRequest request)
        {

            var result = new BonusLedgerModel();

            var reportBonus = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, "GetMemberBonusLedgerCF", new List<string>() { request.CardNo, request.index.ToString(), request.pageSize.ToString() })).ConfigureAwait(false);

            List<WeeklyReportModel> weeklyReport = null;
            try
            {
                var weeklyReports = ObjectXmlSerializer.LoadFromXmlMessage<WeeklyReportList>(string.Format(reportBonus.d.Response.GetXmlString("GetMemberBonusLedgerCFResult")));
                if (weeklyReports != null)
                {
                    weeklyReport = weeklyReports.WeeklyReportArray;
                    result.ReportList = weeklyReport;
                }
            }
            catch (Exception ex)
            {
                return new BonusLedgerResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }

            return new BonusLedgerResponse { Code = 1, Data = result };
        }


        public async Task<BonusLedgerResponse> GetWeeklyReport(BonusLedgerRequest request)
        {

            var result = new BonusLedgerModel();
            //request.MallID = 10201;
            var report = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(request.MallID, "GetMemberWeeklyReport", new List<string>() { "1", "100" })).ConfigureAwait(false);


            List<WeeklyReportModel> weeklyReport = null;
            try
            {
                var weeklyReports = ObjectXmlSerializer.LoadFromXmlMessage<WeeklyReportList>(string.Format(report.d.Response.GetXmlString("GetMemberWeeklyReportResult")));
                if (weeklyReports != null)
                {
                    weeklyReport = weeklyReports.WeeklyReportArray;
                    result.ReportList = weeklyReport;
                }
            }
            catch (Exception ex)
            {
                return new BonusLedgerResponse { Code = (int)CodeEnum.ParamsError, Message = CodeEnum.ParamsError.GetDesc() };
            }


            return new BonusLedgerResponse { Code = 1, Data = result };
        }


        public async Task<GetUserBatchResponse> GetWeeklyReportUserNickName(GetUserBatchRequest request)
        {

            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new GetUserBatchRequest
            {
                GetList = request.GetList,
            });
            if (userRes.Code == 1)
            {
                return new GetUserBatchResponse { Code = 1, Data = userRes.Data };
            }
            else
            {
                return new GetUserBatchResponse { Code = userRes.Code, Message = "查询昵称失败" };
            }
        }

        /// <summary>
        /// 查询团购订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TuanOrderListModelResponse> GetTuanOrderList(TuanOrderListRequest request)
        {
            var goodsListModel = new TuanOrderListModel();

            var tuanListResult = await Tuan.Service.Client.APIClient.GetInstance.OrderList(new OrderListParam()
            {
                MallId = request.MallID,
                UserId = request.UID,
                CategoryIDs = request.categoryIDs,
                Count = request.count,
                PreviousID = request.previousID
            });

            if (tuanListResult.Code == 1 && tuanListResult.Data != null && tuanListResult.Data.Orders.Count > 0)// && tuanListResult.Data.Tuans)// 成功
            {

                goodsListModel.TuanOrderList = tuanListResult.Data.Orders.Select(e =>
                {
                    return new TuanOrderModel
                    {
                        CashPayStatus = Convert.ToInt16(e.CashPayStatus),
                        Count = e.Count,
                        CreateTimestamp = e.CreateTimestamp,
                        ExpireTimestamp = e.ExpireTimestamp,
                        Id = e.Id,
                        MarketPrice = e.MarketPrice,
                        OrderStatus = Convert.ToInt16(e.OrderStatus),
                        TotalPrice = e.TotalPrice,
                        TuanBigImage = e.TuanBigImage,
                        TuanSmallImage = e.TuanSmallImage,
                        TuanBuyLimit = e.TuanBuyLimit,
                        TuanId = e.TuanId,
                        TuanName = e.TuanName,
                        TuanPrice = e.TuanPrice,
                     };
                }).ToList();
                goodsListModel.Count = goodsListModel.TuanOrderList.Count;

            }


            return new TuanOrderListModelResponse
            {
                Code = 1,
                Data = goodsListModel,
            };
        }


        /// <summary>
        /// 长风大悦城运动云 查找勋章奖励
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        public async Task<MedalRewardRecordResponse> GetMedalRewardRecordByID(MedalRewardRecordRequest request)
        {
            var res = new MedalRewardRecordResponse();

            // 数据
            var data = await medalRewardRecordRepo.GetMedalRewardRecordByID(request.MallID, request.MedalID);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }
            res.Data = ObjectMapperManager.DefaultInstance.GetMapper<List<Medal>, List<MedalRewardRecordModel>> ().Map(data);
            res.Code = 1;
            res.Message = "";
            return res;
        }


        /// <summary>
        /// 检查用户绑定魔镜数据
        /// </summary>
        /// <param name="uID"></param>
        /// <returns></returns>
        public async Task<BindDisplayDataResponse> CheckDisplayData(long uid)
        {
            var res = new BindDisplayDataResponse();

            // 上次数据
            var lastTwoDatas = await bodyDataRepo.GetLastTwoDatas(uid);
            if (lastTwoDatas != null && lastTwoDatas.Count > 0)
            {
                // 成功
                res.Data = new DisplayDatasModel
                {
                    ThisData = ObjectMapperManager.DefaultInstance.GetMapper<BodyData, DisplayDataModel>().Map(lastTwoDatas[0]),
                    LastData = lastTwoDatas.Count == 2 ? ObjectMapperManager.DefaultInstance.GetMapper<BodyData, DisplayDataModel>().Map(lastTwoDatas[1]) : null
                };
                return res;
            }
            // 不存在
            res.Code = 0;
            res.Message = "请先测量";
            return res;
        }


        /// <summary>
        /// 发邮件
        /// </summary>
        /// <param name="uID"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel> SendFaultEmail(SendEmailDataRequest request)
        {
            var res = new Service.ContractModel.ResponseModel();

            try
            {
                //var mall = mallInfoRes.Data;
                var mailTos = new string[] { "lixiaoxu@shjoycity.com", "zhangjinchao@shjoycity.com" };//

                var mailBody = "<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'>1.发生故障的设备楼层：<br/>&nbsp;&nbsp;&nbsp;&nbsp;" + request.Floors + "</span></p><br/>";
                mailBody += "<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'>2.故障详情描述：<br/>&nbsp;&nbsp;&nbsp;&nbsp;" + request.FaultDes + "</span></p><br/>";
                mailBody += "<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'>3.查看对应的故障图片请单击下方“点我查看/下载图片”</span></p>";
                mailBody += "<p><img src='" + request.FaultImageUrl + "'  width='200'></p>";
                mailBody += "<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'><a href='" + request.FaultImageUrl + "' class='' style='font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; white-space: normal; background-color: rgb(255, 255, 255); text-decoration-line: none !important;'>点我查看/下载图片</a></span></p>";
                await SendEmail("guzhangbaoxiu@mallcoo.cn", mailTos, null, $"【运动云设备故障报修】【{HttpUtility.UrlDecode(request.FaultDevice)}】", mailBody, "Changfeng123",
                    "smtp.exmail.qq.com", true);
                res.Code = 1;
                res.Message = "发送邮件成功";
            }
            catch (Exception ex)
            {
                res.Code = 0;
                res.Message = "发送邮件失败";
            }

          
            return res;
        }

        public static async Task<bool> SendEmail(string mailFrom, string[] mailToArray, string[] mailCcArray, string mailSubject, string mailBody, string mailPwd, string host, bool isbodyHtml)
        {
            //使用指定的邮件地址初始化MailAddress实例
            MailAddress maddr = new MailAddress(mailFrom);
            //初始化MailMessage实例
            MailMessage myMail = new MailMessage();

            //向收件人地址集合添加邮件地址
            if (mailToArray != null)
            {
                for (int i = 0; i < mailToArray.Length; i++)
                {
                    myMail.To.Add(mailToArray[i].ToString());
                }
            }
            //向抄送收件人地址集合添加邮件地址
            if (mailCcArray != null)
            {
                for (int i = 0; i < mailCcArray.Length; i++)
                {
                    myMail.CC.Add(mailCcArray[i].ToString());
                }
            }
            //发件人地址
            myMail.From = maddr;
            //电子邮件的标题
            myMail.Subject = mailSubject;
            //电子邮件的主题内容使用的编码
            myMail.SubjectEncoding = Encoding.UTF8;
            //电子邮件正文
            myMail.Body = mailBody;
            //电子邮件正文的编码
            myMail.BodyEncoding = Encoding.UTF8;
            myMail.Priority = MailPriority.Normal;
            myMail.IsBodyHtml = isbodyHtml;
            //在有附件的情况下添加附件
            //try
            //{
            //    // 获取pdf流信息
            //    HttpWebRequest requestPdf = (HttpWebRequest)WebRequest.Create(pdfPath);
            //    var fileStream = (await requestPdf.GetResponseAsync()).GetResponseStream();
            //    Attachment attachFile = new Attachment(fileStream, Path.GetFileName(pdfPath), "application/pdf");
            //    myMail.Attachments.Add(attachFile);
            //}
            //catch (Exception err)
            //{
            //    throw new Exception("在添加附件时有错误:" + err);
            //}
            SmtpClient smtp = new SmtpClient(host, 587);
            smtp.UseDefaultCredentials = false;
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
            //指定发件人的邮件地址和密码以验证发件人身份
            smtp.Credentials = new System.Net.NetworkCredential(mailFrom, mailPwd);
            //设置SMTP邮件服务器
            smtp.EnableSsl = true;
            try
            {
                //将邮件发送到SMTP邮件服务器
                smtp.Send(myMail);
                return true;
            }
            catch (System.Net.Mail.SmtpException ex)
            {
                Console.WriteLine("发送邮件失败，出错信息是：{0}", ex);
                throw ex;
            }
            finally
            {
                smtp.Dispose();
            }
        }


        /// <summary>
        /// 长风大悦城楼层签到
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClockInPointResponse> UserCheckInV3(UserCheckInRequest request)
        {
            var response = new ClockInPointResponse();
            var clockinData = await clockInPointRepo.GetClockInPoint(request.MallID, request.Floor);
            if (clockinData == null)
            {
                response.Code = 0;
                response.Message = "无效的二维码，请联系商场客服人员!";
                return response;
            }
            double bonus = clockinData.PresentExp;//楼层签到送积分

            if (bonus <= 0)
            {
                response.Code = 0;
                response.Message = "无效的二维码，请联系商场客服人员!";
                return response;
            }


            // 判断是否已经扫码
            var filter = CheckInRepo.Filter.Where(e => e.UID == request.UID
                        && e.MallID == request.MallID && e.Floor == request.Floor && e.Timestamp == DateTime.Today.Ticks);
            var isCheckIn = await checkInRepo.ExistsAsync(filter);
            if (isCheckIn)
            {
                //response.Code = 0;
                //response.Message = "当前关卡已完成!";

                response.Code = 1;
                response.Data = new ClockInPointModel
                {
                    ID = clockinData.ID,
                    MallID = clockinData.MallID,
                    Title = clockinData.Title,
                    PresentExp = clockinData.PresentExp,
                    Description = clockinData.ReDescription,
                    ButtonText = clockinData.ReButtonText,
                    ButtonUrl = clockinData.ReButtonUrl,
                    ADImage = clockinData.ADImage,
                    ADUrl = clockinData.ADUrl,
                    Remark = clockinData.Remark
                 };

                return response;
            }
            // 会员信息校验
            var cardRel = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (cardRel.Code != 1)
            {
                response.Code = 0;
                response.Message = cardRel.Message;
                return response;
            }

            try
            {
                   var modifyBonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                {
                    Bonus = bonus,
                    BonusAction = ClientUser.Enum.BonusAction.Others,
                    Reason = "长风运动云签到",
                    BonusTime = DateTime.Now,
                    CreatorID = request.UID,
                    MallID = request.MallID,
                    UserID = request.UID,
                    RefID = $"{cardRel.Data.RefID}{request.Floor}{DateTime.Now.ToString("yyyy-MM-dd")}"
                });

                if (modifyBonusResult.Code != 1)
                {
                    response.Code = 0;
                    response.Message = modifyBonusResult.Message + "：赠送积分失败";
                    return response;
                }

                var checkin = new CheckIn
                {
                    Bonus = bonus,
                    CardID = cardRel.Data.RefID,
                    CardNo = cardRel.Data.CardNo,
                    CheckInTime = DateTime.Now,
                    MallID = request.MallID,
                    Mobile = cardRel.Data.Mobile,
                    UID = request.UID,
                    Floor = request.Floor,
                    Timestamp = DateTime.Today.Ticks
                };
                await checkInRepo.FindOneAndUpdateAsync(filter, checkin, true);

                // 新增运动统计数据
                await AddMotionStatistics(request.MallID, request.UID, DateTime.Now,
                    cardRel.Data.Mobile, cardRel.Data.CardNo, cardRel.Data.RefID);
            }
            catch (Exception ex)
            {
                response.Code = 0;
                response.Message = ex.Message + "：赠送积分失败";
                return response;
            }

            response.Data = ObjectMapperManager.DefaultInstance.GetMapper<ClockInPoint, ClockInPointModel>().Map(clockinData);

            return response;
        }

        public async Task<EquipmentResponse> GetEquipmentIntroductionById(EquipmentRequest request)
        {
            var response = new EquipmentResponse();
            var data = await equipmentRepo.GetEquipmentIntroductionById(request.MallID, request.EID);

            if (data == null)
            {
                response.Code = 0;
                response.Message = "服务异常,请重试";
                return response;
            }
            response.Data = ObjectMapperManager.DefaultInstance.GetMapper<Equipment, EquipmentModel>().Map(data);

            return response;
        }

        #region 运动云 首页 活动版块
        /// <summary>
        /// 查询商场商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetGoodsModelResponse> GetGoodsList(GetGoodsListRequest request)
        {
            var goodsModel = new GetGoodsModel();
            List<GetGoodsModel> goodsListModel = new List<GetGoodsModel>();

            request.PageSize = request.Type == 0 ? request.PageSize / 2 : request.PageSize;
            if (request.Type == 0 || request.Type == 1)
            {
                long cid = 0;
                long.TryParse(request.CategoryID, out cid);

                var tuanListResult = await Tuan.Service.Client.APIClient.GetInstance.GetListAsync(new GetTuanList()
                {
                    MallID = request.MallID,
                    CategoryID = cid,
                    pageIndex = request.PageIndex,
                    pageSize = request.PageSize,
                    ShowLimit = request.ShowLimit
                });

                if (tuanListResult.Code == 1 && tuanListResult.Data != null && tuanListResult.Data.Count > 0)
                {
                    List<GetGoodsModel> tuanList = tuanListResult.Data.Tuans.Select(e =>
                    {
                        return new GetGoodsModel
                        {
                            ID = e.ID.ToString(),
                            Name = e.Name,
                            BigImage = string.IsNullOrEmpty(e.SmallImage) ? e.BigImage : e.SmallImage,
                            BImage = e.BigImage,
                            SmallImage = e.SmallImage,
                            Price = Convert.ToDouble(e.Price),
                            StartTime = e.BeginTime.ToString("yyyy.MM.dd"),
                            EndTime = e.EndTime.ToString("yyyy.MM.dd"),
                            Weight = e.Weight,
                            IsTuan = true,
                        };
                    }).ToList();

                    goodsListModel.AddRange(tuanList);

                }
            }
            if (request.Type == 0 || request.Type == 2)
            {
                long gid = 0;
                long.TryParse(request.CategoryID, out gid);
                var giftListResult = await Gift.Client.APIClient.GetInstance.GetListAsync(new GiftInfoListRequest()
                {
                    MallID = request.MallID,
                    CategoryID = gid,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize

                });


                if (giftListResult.Code == 1 && giftListResult.Data != null && giftListResult.Data.Count > 0)// 成功
                {

                   List<GetGoodsModel> giftList = giftListResult.Data.Select(e =>
                    {
                        return new GetGoodsModel
                        {
                            ID = e.ID.ToString(),
                            Name = e.Name,
                            BigImage = string.IsNullOrEmpty(e.Thumbnail) ? e.Photo : e.Thumbnail,
                            BImage = e.Photo,
                            SmallImage = e.Thumbnail,
                            Price = e.Bonus,
                            StartTime = e.OnlineTime.ToString().Split(' ')[0].Replace("/", "."),
                            EndTime = e.OfflineTime.ToString().Split(' ')[0].Replace("/", "."),
                            Weight = e.OrderRank,
                            IsGift = true
                        };
                    }).ToList();

                    goodsListModel.AddRange(giftList);
                }
            }

            if (request.Type == 0 || request.Type == 3)
            {
                long aid = 0;
                long.TryParse(request.CategoryID, out aid);
                var huiListResult = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetListAsync(new PromotionListRequest()
                {
                    MallID = request.MallID,
                    CategoryID = aid,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize,
                    ShowState = 1,
                    UsedForType = PromotionUsedForType.Activity,

                });


                if (huiListResult.Code == 1 && huiListResult.Data != null && huiListResult.Data.Count > 0)// 成功
                {

                   List<GetGoodsModel> huiList = huiListResult.Data.Select(e =>
                    {
                        return new GetGoodsModel
                        {
                            ID = e.ID.ToString(),
                            Name = e.Name,
                            BigImage = e.Photo,
                            BImage = e.Photo,
                            SmallImage = e.Photo,
                            Price = e.DeductionBonus,
                            StartTime = e.StartTime.ToString().Split(' ')[0].Replace("/", "."),
                            EndTime = e.EndTime.ToString().Split(' ')[0].Replace("/", "."),
                            Weight = e.Rank,
                            IsActivity = true
                        };
                    }).ToList();
                    goodsListModel.AddRange(huiList);
                }
            }



            return new GetGoodsModelResponse
            {
                Code = 1,
                Data = goodsListModel,
            };
        }

        #endregion

        #region 发现页面数据处理
        /// <summary>
        /// 查询商场商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetDiscoverModelResponse> GetDiscoverGoodsList(GetDiscoverListRequest request)
        {
            List<GetDiscoverModel> goodsListModel = new List<GetDiscoverModel>();

            if (!string.IsNullOrEmpty(request.GCID))
            {
                long gid = 0;
                long.TryParse(request.GCID, out gid);
                var giftListResult = await Gift.Client.APIClient.GetInstance.GetListAsync(new GiftInfoListRequest()
                {
                    MallID = request.MallID,
                    CategoryID = gid,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize

                });


                if (giftListResult.Code == 1 && giftListResult.Data != null && giftListResult.Data.Count > 0)// 成功
                {

                    List<GetDiscoverModel> giftList = giftListResult.Data.Select(e =>
                    {
                        return new GetDiscoverModel
                        {
                            ID = e.ID.ToString(),
                            Name = e.Name,
                            BigImage = string.IsNullOrEmpty(e.Thumbnail) ? e.Photo : e.Thumbnail,
                            BImage = e.Photo,
                            SmallImage = e.Thumbnail,
                            Price = e.Bonus,
                            StartTime = e.OnlineTime.ToString().Split(' ')[0].Replace("/", "."),
                            EndTime = e.OfflineTime.ToString().Split(' ')[0].Replace("/", "."),
                            Weight = e.OrderRank,
                            IsGift = true
                        };
                    }).ToList();

                    goodsListModel.AddRange(giftList);
                }
            }

            if (!string.IsNullOrEmpty(request.ACID))
            {
                long aid = 0;
                long.TryParse(request.ACID, out aid);
                var huiListResult = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetListAsync(new PromotionListRequest()
                {
                    MallID = request.MallID,
                    CategoryID = aid,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize,
                    ShowState = 1,
                    UsedForType = PromotionUsedForType.Activity,
                });


                if (huiListResult.Code == 1 && huiListResult.Data != null && huiListResult.Data.Count > 0)// 成功
                {

                    List<GetDiscoverModel> huiList = huiListResult.Data.Select(e =>
                    {
                        return new GetDiscoverModel
                        {
                            ID = e.ID.ToString(),
                            Name = e.Name,
                            BigImage = e.Photo,
                            BImage = e.Photo,
                            SmallImage = e.Photo,
                            Price = e.DeductionBonus,
                            StartTime = e.StartTime.ToString().Split(' ')[0].Replace("/", "."),
                            EndTime = e.EndTime.ToString().Split(' ')[0].Replace("/", "."),
                            Weight = e.Rank,
                            IsActivity = true,
                            State = e.State,
                        };
                    }).ToList();
                    goodsListModel.AddRange(huiList);
                }
            }


            return new GetDiscoverModelResponse
            {
                Code = 1,
                Data = goodsListModel,
            };
        }
        #endregion


    }
}