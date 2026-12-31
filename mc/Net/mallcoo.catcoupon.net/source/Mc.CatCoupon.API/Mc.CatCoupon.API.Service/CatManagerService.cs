using Mallcoo.LiteApp.Code.Std;
using Mc.CatCoupon.API.Business;
using Mc.CatCoupon.API.ContractModel;
using Mc.CatCoupon.API.ContractModel.DTO;
using Mc.CatCoupon.API.Repository;
using Mc.CatCoupon.API.Repository.TaskR;
using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.Util;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR;
using Mc.Web.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Web;

namespace Mc.CatCoupon.API.Service
{
    /// <summary>
    /// 猫管家发券服务
    /// </summary>
    [DependencyIoc(typeof(CatManagerService))]
    public class CatManagerService
    {
        #region 初始化

        private MallNewsMessageSendTaskRepositoryAsync mallRepAsync = GlobalAppContext.ServiceProvider.GetRequiredService<MallNewsMessageSendTaskRepositoryAsync>();
        private CatMallMiniAppConfigRepository mallAppRepAsync = GlobalAppContext.ServiceProvider.GetRequiredService<CatMallMiniAppConfigRepository>();

        /// <summary>
        /// 猫管家投放针对冻结使用
        /// </summary>
        private CatPutInCouponManageRespository catPutMRepAsync = GlobalAppContext.ServiceProvider.GetRequiredService<CatPutInCouponManageRespository>();


        private CatOperationRecordRespository catOperationAsync = GlobalAppContext.ServiceProvider.GetRequiredService<CatOperationRecordRespository>();

        private ShopRepositoryReaderAsync shopAsync = GlobalAppContext.ServiceProvider.GetRequiredService<ShopRepositoryReaderAsync>();

        /// <summary>
        /// 猫管家发券仓储
        /// </summary>
        private CatSendCouponRespositoryAsync catSendAsync
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatSendCouponRespositoryAsync>(); }
        }

        /// <summary>
        /// 猫管家投放券管理仓储 针对冻结
        /// </summary>
        private CatPutInCouponManageRespository picmRepAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<CatPutInCouponManageRespository>();
            }
        }

        /// <summary>
        /// 券冻结
        /// </summary>
        private CatOptCouponRespository cocRepAsync
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatOptCouponRespository>(); }
        }



        /// <summary>
        /// 商场配置  如:获取长效二维码 
        /// </summary>
        private CatCouponConfigRespository catConfigRepAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<CatCouponConfigRespository>();
            }
        }



        /// <summary>
        /// 猫管家发券记录仓储
        /// </summary>
        private CatSendCouponRecordRespository catSendRecordAsync
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatSendCouponRecordRespository>(); }
        }

        /// <summary>
        /// 领取明细
        /// </summary>
        private ReceiveOrderRespository receiveOdAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<ReceiveOrderRespository>();
            }
        }

        private CardVoucherRuleService cvrService = GlobalAppContext.ServiceProvider.GetRequiredService<CardVoucherRuleService>();

        /// <summary>
        /// 发券服务
        /// </summary>
        private SendCouponService scService = GlobalAppContext.ServiceProvider.GetRequiredService<SendCouponService>();

        /// <summary>
        /// 用户领券时的发券追踪表（用于防止重复发券） 仓储
        /// </summary>
        private SendCouponTraceRepository sendCouponTraceRep = GlobalAppContext.ServiceProvider.GetRequiredService<SendCouponTraceRepository>();

        /// <summary>
        /// 每日发放数量记录表仓储
        /// </summary>
        private EDSendCountRecordRepository edSendCountRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<EDSendCountRecordRepository>();

        #endregion

        /// <summary>
        /// 临时二维码有效时间（分钟）
        /// </summary>
        private int UnFreezeMinute = 6;

        #region 获取当前用户的猫管家发券列表

        /// <summary>
        /// 获取当前用户的猫管家发券列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GetCouponListModel>> GetCouponRuleList(GetCouponListParam param)
        {
            APIResponse<GetCouponListModel> result = new APIResponse<GetCouponListModel>();
            result.Data = new GetCouponListModel() { Count = 0 };

            //传输参数判断
            if (param.MallID < 1)
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }

            //获取主动发券集合
            var data = await catSendAsync.GetPageList(param);

            //没有找到发券集合数据
            if (data.Item1 == null || data.Item1.Count == 0)
            {
                result.Code = ClientCode.APIClientCode.Success;
                result.Message = ClientCode.APIClientCode.Success.Description();
                return result;
            }

            //获取券规则信息
            var mallID = data.Item1.First().MallID;
            var cvridlist = data.Item1.Select(x => x.CardVoucherRuleID).Distinct().ToList();

            var cvrlist = cvrService.GetListByMallIDAndIDs(mallID, cvridlist);
            if (cvrlist == null || cvrlist.Count == 0)
            {
                result.Code = ClientCode.APIClientCode.DataError;
                result.Message = ClientCode.APIClientCode.DataError.Description();
                return result;
            }

            //获取投放信息 GetListByPICMID
            var picidlist = data.Item1.Select(x => x.PICMID).Distinct().ToList();
            var piclist = await picmRepAsync.GetListByPICMID(mallID: param.MallID, picmid: picidlist);
            if (piclist == null || piclist.Count == 0)
            {
                result.Code = ClientCode.APIClientCode.DataError;
                result.Message = ClientCode.APIClientCode.DataError.Description();
                return result;
            }

            //获取发券数量信息
            List<long> catSendIDList = data.Item1.Select(x => x.ID).ToList();
            List<EDSendCountRecord> edRecordList = await edSendCountRecordRep.GetByCatSendsAndDay(mallID, catSendIDList, long.Parse(DateTime.Now.ToString("yyyyMMdd")));

            var rclist = ConvertCouponInfoModel(data.Item1, cvrlist, piclist, edRecordList);
            List<GetCouponListEntity> slist = new List<GetCouponListEntity>();

            //如果传入了冻结ID，则查询上一次冻结的券列表
            if (!string.IsNullOrEmpty(param.LastFreezeCatOptID))
            {
                var lastCatOpt = await cocRepAsync.GetByGuid(param.LastFreezeCatOptID, param.MallID);//传输错误的LastFreezeCatOptID，有可能是切换商场导致的
                if (lastCatOpt == null)//走入查询
                {
                    //跳过条数
                    int skip2 = (param.pageIndex - 1) * param.pageSize;
                    slist = (from a in rclist orderby a.PutCouponStatus ascending select a).Skip(skip2).Take(param.pageSize).ToList();
                }
                else
                {
                    var sendIDs = lastCatOpt.OptCouponList.Select(l => l.CatSendID);
                    var lastCouponList = rclist.Where(l => sendIDs.Contains(l.ID) && l.PutCouponStatus == 1).OrderBy(l => l.PutCouponStatus);//上次发券的猫管家发券投放数据
                    lastCouponList.ToList().ForEach(l => l.LastSelected = true);
                    var newRclist = rclist.Where(l => !sendIDs.Contains(l.ID) || l.PutCouponStatus != 1).OrderBy(l => l.PutCouponStatus);//筛选不包含上次发券的猫管家发券投放
                    int skip = (param.pageIndex - 1) * param.pageSize;//跳过条数
                    slist = (lastCouponList.Concat(newRclist)).Skip(skip).Take(param.pageSize).ToList();
                }
            }
            else
            {
                //跳过条数
                int skip = (param.pageIndex - 1) * param.pageSize;
                slist = (from a in rclist orderby a.PutCouponStatus ascending select a).Skip(skip).Take(param.pageSize).ToList();
            }

            result.Code = ClientCode.APIClientCode.Success;
            result.Message = ClientCode.APIClientCode.Success.Description();
            result.Data.CouponList = slist;
            result.Data.Count = data.Item2;
            return result;

        }



        /// <summary>
        /// 数据类型转换
        /// </summary>
        /// <param name="csclist"></param>
        /// <param name="cvrlist"></param>
        /// <param name="piclist"></param>
        /// <param name="edRecordList"></param>
        /// <returns></returns>
        private List<GetCouponListEntity> ConvertCouponInfoModel(List<CatSendCoupon> csclist, List<CVRByMallIDAndIDs> cvrlist, List<CatPutInCouponManage> piclist
            , List<EDSendCountRecord> edRecordList)
        {
            var couponlist = new List<GetCouponListEntity>();
            GetCouponListEntity refModel = null;

            CVRByMallIDAndIDs cvr = null;
            CatPutInCouponManage picm = null;

            foreach (var item in csclist)
            {
                cvr = cvrlist.Find(x => x.CVRID == item.CardVoucherRuleID);
                picm = piclist.Find(x => x.PICMID == item.PICMID);
                EDSendCountRecord edRecord = edRecordList.FirstOrDefault(x => x.CatSendID == item.ID);

                if (cvr == null || picm == null)
                {
                    continue;
                }
                refModel = new GetCouponListEntity();
                refModel.PutCouponStatus = 1;//默认正常券

                if (picm.StoreOverCount == 0)
                {
                    refModel.PutCouponStatus = 2;
                }
                else if (cvr.IndateType == CouponCenter.Enum.IndateType.Fixed)
                {
                    if (DateTime.Compare(DateTime.Now, cvr.FixedDateEnd) > 0)
                    {
                        refModel.PutCouponStatus = 3;
                    }
                }
                refModel.ID = item.ID;
                refModel.CVRID = cvr.CVRID;
                refModel.CVRName = cvr.Name;
                refModel.PICMID = picm.PICMID;
                refModel.Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvr.Type).ToString());
                refModel.StoreOverCount = picm.StoreOverCount;
                refModel.LastSelected = false;//上次是否选中
                refModel.SubTitle = cvr.Subtitle;
                #region 拼接描述
                refModel.CVRValidity = cvr.ExpDate;
                //var desc = "";
                //if (cvr.IsFixedDate)
                //{
                //    desc = cvr.FixedDateBegin.ToString("yyyy.MM.dd") + "-" + cvr.FixedDateEnd.ToString("yyyy.MM.dd");
                //}
                //else
                //{
                //    if (cvr.DelayEffectiveDays == 0)
                //    {
                //        desc = string.Format("领券后{0}天内有效", cvr.EffectiveDays);
                //    }
                //    else
                //    {
                //        desc = string.Format("领券{0}天后起效,{1}天内有效", cvr.DelayEffectiveDays, cvr.EffectiveDays);
                //    }
                //}
                #endregion
                //refModel.CVRValidity = desc;

                #region 每日发放限制
                if (item.EDMaxSend != null && item.EDMaxSend > 0)
                {
                    refModel.OpenEDMaxSendLimit = true;
                    refModel.TodayOverCount = GetTodayOverCount(item, edRecord, picm.StoreOverCount);
                }
                #endregion

                couponlist.Add(refModel);
            }
            return couponlist;
        }

        /// <summary>
        /// 获取本日剩余数量
        /// </summary>
        /// <param name="catSendCoupon"></param>
        /// <param name="edRecord"></param>
        /// <param name="storeOverCount"></param>
        /// <returns></returns>
        private int GetTodayOverCount(CatSendCoupon catSendCoupon, EDSendCountRecord edRecord, int storeOverCount)
        {
            if (edRecord == null)
            {
                //如果配置的每日领取限制数量大于剩余库存，则直接返回剩余库存（比如配置每日领取数量20，剩余库存12，则返回12），否则返回配置的每日领取数量限制
                if (catSendCoupon.EDMaxSend.Value > storeOverCount)
                {
                    return storeOverCount;
                }
                else
                {
                    return catSendCoupon.EDMaxSend.Value;
                }
            }

            //本日剩余发放数量
            int edOverCount = catSendCoupon.EDMaxSend.Value - edRecord.Count;
            if (edOverCount <= 0)
            {
                return 0;
            }

            if (edOverCount > storeOverCount)
            {
                return storeOverCount;
            }

            return edOverCount;
        }

        #endregion

        #region 生成发券二维码

        #region 生成发券二维码

        /// <summary>
        /// 生成发券二维码
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<GenerateCouponQRModel>> GenerateCouponQR(GenerateCouponQRParam param)
        {
            var result = new APIResponse<GenerateCouponQRModel>();
            DateTime dayTime = DateTime.Now;
            #region 判断是否是长时效数据
            //获取长时效 
            if (param.IsLTQrCode)
            {
                var days = 1;

                var configEn = await catConfigRepAsync.Get(mallID: param.MallID);
                if (configEn != null)
                {
                    days = configEn.LongDayQRCode == 0 ? 1 : configEn.LongDayQRCode;
                }
                dayTime = Convert.ToDateTime(DateTime.Now.AddDays(days).ToString("yyyy-MM-dd") + " 23:59:59");
            }
            #endregion

            #region 使用类
            CatOptCoupon entity = new CatOptCoupon();
            entity.Guid = Guid.NewGuid().ToString("N");
            List<OptCoupon> optCouponList = new List<OptCoupon>();
            OptCoupon optEntity = null;
            List<CouponQRCouponDetailEntity> list = new List<CouponQRCouponDetailEntity>();
            bool isAllSuccess = true;
            #endregion
            //券总数量
            int totalCouponCount = 0;

            //如果QRID传值，则进行从冻结数据中取值出来
            if (!string.IsNullOrEmpty(param.QRID) && param.QRID != "0")
            {
                var qrData = await cocRepAsync.GetByGuid(param.QRID, param.MallID);
                if (qrData == null)
                {
                    result.Code = ClientCode.APIClientCode.DataIsNull;
                    result.Message = ClientCode.APIClientCode.DataIsNull.Description();
                    return result;
                }

                //开始替代原来数据中的Minutes和OptCouponList
                param.OptCouponList = (from a in qrData.OptCouponList
                                       select new CouponQRCouponDetailEntity()
                                       {
                                           CVRID = a.CVRID,
                                           MallID = a.MallID,
                                           OptNumber = a.OptCount,
                                           PICMID = a.PutID,
                                           ID = a.CatSendID,

                                       }).ToList();

            }


            #region 参数是否正常
            if (param.OptCouponList.Count < 1 || param.MallID < 1)
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }
            #endregion

            List<long> catSendIDList = param.OptCouponList.Select(x => x.ID).ToList();
            List<CatSendCoupon> catSendList = await catSendAsync.GetListByCatSendIdList(param.MallID, catSendIDList);

            var cvrIDList = param.OptCouponList.Select(o => o.CVRID).ToList();
            var cvrList = new List<GetCouponRuleList_Out>();
            //如果是长效二维码
            if (cvrIDList.Count > 0)
            {
                cvrList = await cvrService.GetListByIDList(cvrIDList);
            }

            var selCouponRecordList = new List<GenerateCouponQREntity>();
            GenerateCouponQREntity recordEntity = null;
            //失败类型（1：库存不足，2：已达每日发放上限）
            int failType = 1;
            //失败关键描述
            string failKeywordDesc = "";
            long dailyInt = DateTimeUtil.GetDailyInt();
            #region 冻结库存
            foreach (var item in param.OptCouponList)
            {
                CatSendCoupon catSend = catSendList.Find(x => x.ID == item.ID);

                recordEntity = new GenerateCouponQREntity();
                optEntity = new OptCoupon();
                totalCouponCount += item.OptNumber;
                var upEntity = await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PICMID, storeCount: item.OptNumber);
                if (upEntity == null)
                {
                    failType = 1;
                    isAllSuccess = false;
                    break;
                }

                //扣除库存成功后来记录每日发券数量
                EDSendCountRecord edSendRecord = await edSendCountRecordRep.UpdateGetCount(param.MallID, item.ID, dailyInt, item.OptNumber, catSend.EDMaxSend);
                if (edSendRecord == null)
                {
                    //回滚 库存扣除
                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PICMID, storeCount: item.OptNumber, isReset: true);
                    failType = 2;
                    failKeywordDesc = "{" + catSend.CardVoucherRuleName + "}";
                    isAllSuccess = false;
                    break;
                }

                #region 如果是长效二维码
                recordEntity = new GenerateCouponQREntity();
                var ruleEn = cvrList.Find(x => x.ID == item.CVRID);
                if (ruleEn != null)
                {
                    recordEntity.CouponDesc = ruleEn.ValidityDateDesc;
                    recordEntity.CVRName = ruleEn.Name;
                    recordEntity.Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)ruleEn.Type).ToString());
                    recordEntity.SubTitle = ruleEn.Subtitle;
                }
                recordEntity.CVRID = item.CVRID;
                recordEntity.PICMID = item.PICMID;
                recordEntity.PutCount = item.OptNumber;
                selCouponRecordList.Add(recordEntity);
                #endregion
                optEntity.CatSendID = item.ID;
                optEntity.CVRID = upEntity.CardVoucherRuleID;
                optEntity.MallID = item.MallID;
                optEntity.PutID = item.PICMID;
                optEntity.OptCount = item.OptNumber;
                optCouponList.Add(optEntity);

                list.Add(item);
            }
            #endregion 

            if (isAllSuccess)
            {
                #region 冻结成功存储冻结数据
                //添加选择的数据
                entity.MallID = param.MallID;
                entity.OperatName = param.UserName;
                entity.Operator = param.UserID;
                entity.OperatTime = DateTime.Now;
                entity.OptCouponList = optCouponList;
                entity.OptCouponTotal = totalCouponCount;
                entity.Status = GrantStatus.FrozenIn;
                entity.IsLongQRCode = param.IsLTQrCode;
                entity.IsSPMallUser = param.IsSPMallUser;
                entity.ShopName = param.ShopName;
                entity.ShopID = param.ShopID;
                //发放备注
                entity.SendRemark = param.SendRemark;

                //获取有效时间(秒)
                var expireSeconds = 0;
                if (!param.IsLTQrCode)
                {
                    expireSeconds = 3 * 24 * 60 * 60; //默认3天
                    //entity.EffectiveEndTime = dayTime.AddMinutes(param.Minutes == 0 ? UnFreezeMinute : param.Minutes);
                    entity.EffectiveEndTime = dayTime.AddMinutes(UnFreezeMinute);
                }
                else
                {
                    entity.EffectiveEndTime = dayTime;
                    var timeSpan = (dayTime - DateTime.Now);
                    expireSeconds = timeSpan.Days * 24 * 60 * 60 + timeSpan.Hours * 60 * 60 + timeSpan.Minutes * 60 + timeSpan.Seconds;
                }
                //调用微信获取二维码
                var request2 = new Mc.OPService.ContractModel.WxQrMapRequest
                {
                    MallID = param.MallID,
                    isTemp = true,
                    ExpireSeconds = expireSeconds,
                    qbt = OPService.Enum.QrBusinessType.CardVoucher_Cat //待变更
                };
                bool isSuccessQrCode = false;
                try
                {
                    var res = OPService.Client.APIClient.GetInstance.GetWxQr(request2);
                    if (res.Code == OPService.Code.CodeEnum.Success)
                    {
                        var qrData = res.Data;
                        entity.QrID = qrData.QrID;
                        entity.QrString = qrData.QrString;
                        isSuccessQrCode = true;
                    }
                }
                catch (Exception) { }

                if (!isSuccessQrCode)
                {
                    //这边重新做的逻辑是，当调用表哥那边的接口失败，显示直接领券跳转领券连接
                    entity.QrID = Mc.Util.GUDIHelper.GetBy16();
                    string site_MP_CatCoupon = System.Configuration.ConfigurationManager.AppSettings["Site_MP_CatCoupon"].Trim();
                    string sendCoupon_MallcooCallback = System.Configuration.ConfigurationManager.AppSettings["SendCoupon_MallcooCallback"].Trim();
                    entity.QrString = string.Format(site_MP_CatCoupon + param.MallID + sendCoupon_MallcooCallback, entity.QrID);
                }

                await cocRepAsync.Insert_Async(entity: entity);
                #region 拼接返回数据
                GenerateCouponQRModel refModel = new GenerateCouponQRModel();
                refModel.ID = entity.Guid;
                refModel.MallID = entity.MallID;
                refModel.QrID = entity.QrID;
                refModel.QrString = entity.QrString;
                refModel.CouponRecordList = selCouponRecordList;
                refModel.QrCodeValidity = dayTime;
                #endregion
                #region 如果是长效二维码生成发券记录
                if (param.IsLTQrCode)
                {
                    //查询记录是否已经生成过
                    bool isExists = await catSendRecordAsync.IsQrExists(mallid: param.MallID, freezeID: entity.ID);
                    if (!isExists)
                    {
                        #region 券规则
                        List<GetCouponRuleList_Out> ruleList = new List<GetCouponRuleList_Out>();
                        //券规则ID列表
                        //var cvrIDList = param.OptCouponList.Select(o => o.CVRID).ToList();
                        if (cvrIDList.Count > 0)
                        {
                            ruleList = await cvrService.GetListByIDList(cvrIDList);
                        }
                        #endregion
                        var currentDay = DateTime.Now;
                        var plusDay = currentDay.Month + "" + currentDay.Day + "" + currentDay.Hour + "" + currentDay.Minute + "" + currentDay.Second + "" + currentDay.Millisecond;
                        var groupNo = GetGroupData(Convert.ToInt64(plusDay));

                        foreach (var item in param.OptCouponList)
                        {
                            var cvrEn = ruleList.Find(x => x.ID == item.CVRID);
                            for (int i = 0; i < item.OptNumber; i++)
                            {
                                CatSendCouponRecord record = new CatSendCouponRecord()
                                {
                                    FreezeID = entity.ID,
                                    CatSendID = item.ID,
                                    CardVoucherRuleID = item.CVRID,
                                    CardVoucherRuleName = cvrEn == null ? "" : cvrEn.Name,
                                    CardVoucherRuleNO = cvrEn == null ? "" : cvrEn.RuleNo,
                                    MallID = param.MallID,
                                    NickName = "",
                                    OperateTime = DateTime.Now,
                                    ReceiveTime = DateTime.MinValue,
                                    OperatorID = param.UserID,
                                    OperatorName = param.UserName,
                                    SendCouponGroup = groupNo,
                                    SendCouponType = CatSendCouponType.LongTermQRCode,
                                    SendResult = "待领取",
                                    UserCard = "",
                                    UserPhone = "",
                                    VCode = "",
                                    Verification = param.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification,
                                    VerificationName = param.IsSPMallUser ? "商场" : param.ShopName,
                                    GUID = "",
                                    SendRemark = param.SendRemark
                                };
                                await catSendRecordAsync.InsertAsync(record);
                            }
                        }
                    }
                }
                #endregion
                result.Code = ClientCode.APIClientCode.Success;
                result.Message = Code.Success.Description();
                result.Data = refModel;
                return result;

                #endregion
            }
            else
            {
                #region 冻结失败回滚数据 库存不足
                foreach (var item in list)
                {
                    //回滚冻结库存
                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PICMID, storeCount: item.OptNumber, isReset: true);
                    //回滚每日发券数量
                    await edSendCountRecordRep.RestoreCount(item.MallID, item.ID, dailyInt, item.OptNumber);
                }
                #endregion

                switch (failType)
                {
                    //库存不足
                    case 1:
                        result.Code = ClientCode.APIClientCode.StockNotEnough;
                        result.Message = ClientCode.APIClientCode.StockNotEnough.Description();
                        return result;
                    //已达每日发放上限
                    case 2:
                        result.Code = ClientCode.APIClientCode.EDGetInventoryShortage;
                        if (param.OptCouponList.Count == 1)
                        {
                            result.Message = "已达每日发放上限";
                        }
                        else
                        {
                            result.Message = failKeywordDesc + "达到每日发券上限，请重新选择";
                        }
                        return result;
                    default:
                        result.Code = ClientCode.APIClientCode.StockNotEnough;
                        result.Message = ClientCode.APIClientCode.StockNotEnough.Description();
                        return result;
                }
            }
        }

        #region 发券分组组号

        /// <summary>
        /// 获取分组号码
        /// </summary>
        /// <param name="id"></param>
        /// <param name="baseNum"></param>
        /// <returns></returns>
        private string GetGroupData(long id, int baseNum = 10000000)
        {
            string idStr = id.ToString();
            var beDivided = id / baseNum;
            if (beDivided > 0)
            {
                idStr = (id - (beDivided * baseNum)).ToString();
            }
            var cover = "";
            if (idStr.Length < baseNum.ToString().Length)
            {
                string plusZero = "0";
                for (int i = idStr.Length; i < baseNum.ToString().Length; i++)
                {
                    cover += plusZero;
                }
            }
            return Gethundigit(id) + GetTen(id) + Individual(id) + cover + idStr;
        }

        /// <summary>
        /// 取个位
        /// </summary>
        /// <param name="addCount"></param>
        /// <returns></returns>
        private string Individual(long addCount)
        {
            char startChar = 'A';
            long numb = addCount % 26;
            var getChar = Convert.ToChar(startChar + numb);
            return getChar.ToString();
        }

        /// <summary>
        /// 取十位数量
        /// </summary>
        /// <param name="addCount"></param>
        /// <returns></returns>
        private string GetTen(long addCount)
        {
            long numb = addCount / 26;
            return Individual(numb);
        }

        /// <summary>
        /// 取百位数
        /// </summary>
        /// <param name="addCount"></param>
        /// <returns></returns>
        private string Gethundigit(long addCount)
        {
            long numb = addCount / 676;
            return Individual(numb);
        }
        #endregion

        #endregion

        #endregion

        #region 显示发券二维码中券的详情

        /// <summary>
        /// 显示发券二维码中券的详情
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<GetQRCouponListModel>> GetQRCouponList(GetQRCouponListParam param)
        {
            var result = new APIResponse<GetQRCouponListModel>();
            #region 参数是否正常
            if (string.IsNullOrEmpty(param.ID) || param.MallID < 1 || param.ID == "0")
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }
            #endregion
            #region 查询数据是否存在
            var findEn = await cocRepAsync.GetByGuid(param.ID, param.MallID);
            if (findEn == null)
            {
                result.Code = ClientCode.APIClientCode.DataIsNull;
                result.Message = ClientCode.APIClientCode.DataIsNull.Description();
                return result;
            }
            #endregion

            #region 使用类
            GetQRCouponListModel optCouponModel = new GetQRCouponListModel();
            optCouponModel.FreezeID = findEn.ID;
            List<GenerateCouponQREntity> list = new List<GenerateCouponQREntity>();
            GenerateCouponQREntity selCouponModel = null;
            #endregion

            #region 查询券数据
            var cvrList = new List<GetCouponRuleList_Out>();
            var cvridList = findEn.OptCouponList.Select(o => o.CVRID).ToList();
            if (cvridList.Count > 0)
            {
                cvrList = await cvrService.GetListByIDList(cvridList);
            }
            #endregion

            #region 返回选择数据
            foreach (var item in findEn.OptCouponList)
            {
                var ruleEn = cvrList.Find(x => x.ID == item.CVRID);
                selCouponModel = new GenerateCouponQREntity();
                if (ruleEn != null)
                {
                    selCouponModel.CouponDesc = ruleEn.ValidityDateDesc;
                    selCouponModel.CVRName = ruleEn.Name;
                    selCouponModel.Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)ruleEn.Type).ToString());
                    selCouponModel.SubTitle = ruleEn.Subtitle;
                }
                selCouponModel.CVRID = item.CVRID;
                selCouponModel.PICMID = item.PutID;
                selCouponModel.PutCount = item.OptCount;
                list.Add(selCouponModel);
            }
            #endregion 
            optCouponModel.CouponRecordList = list;
            result.Data = optCouponModel;
            result.Code = ClientCode.APIClientCode.Success;// Code.Success;
            return result;
        }


        #endregion

        #region 查询用户信息

        /// <summary>
        /// 查询用户信息
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<QueryUserInfoModel>> QueryUserInfo(QueryUserInfoParam param)
        {
            var result = new APIResponse<QueryUserInfoModel>();
            //返回data数据
            var model = new QueryUserInfoModel();
            model.MallID = param.MallID;

            #region 判断参数
            if (param.MallID < 1 || (string.IsNullOrEmpty(param.CardNo) && string.IsNullOrEmpty(param.Mobile)))
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }
            #endregion

            #region 通过手机号OR会员卡号查询
            var cardParam = new MallCardGetRequest
            {
                MallID = param.MallID,
            };

            ///如果是手机号 则先通过手机号查询 再查询卡号信息
            if (!string.IsNullOrEmpty(param.Mobile))
            {
                #region 如果是手机号 先通过手机号查询然后通过UID再去查卡号相关信息
                var userParam = new UserGetRequest
                {
                    MallID = param.MallID,
                    Mobile = param.Mobile
                };
                //手机号查询用户相关信息
                var cardNoResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request: userParam);
                if (cardNoResult.Code != 1 || cardNoResult == null || cardNoResult.Data == null)
                {
                    cardParam.CardNO = param.Mobile;
                    var cardModel = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: cardParam);
                    if (cardModel != null && cardModel.Data != null && cardModel.Code == 1)
                    {
                        model.UserCard = cardModel.Data.CardNo;
                        model.UserCardTitle = cardModel.Data.CardTitle;
                        model.UserID = cardModel.Data.UID;
                        //model.UserName = cardModel.Data.UserName;
                        model.UserMobile = cardModel.Data.Mobile;
                    }
                    else
                    {
                        result.Code = ClientCode.APIClientCode.DataIsNull;
                        result.Message = "手机号或会员卡号不存在";
                        return result;
                    }
                }
                else
                {
                    model.UserID = cardNoResult.Data.ID;
                    model.UserName = cardNoResult.Data.NickName;
                    if (!string.IsNullOrEmpty(cardNoResult.Data.UserName))
                    {
                        model.UserName = model.UserName + "(" + cardNoResult.Data.UserName + ")";
                    }
                    model.UserMobile = cardNoResult.Data.Mobile;
                    model.NickName = cardNoResult.Data.NickName;

                    cardParam.UserID = cardNoResult.Data.ID;
                    var cardModel = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: cardParam);
                    if (cardModel != null && cardModel.Data != null && cardModel.Code == 1)
                    {
                        model.UserCard = cardModel.Data.CardNo;
                        model.UserCardTitle = cardModel.Data.CardTitle;
                    }
                }
                #endregion
            }
            else
            {
                cardParam.CardNO = param.CardNo;
                var cardModel = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: cardParam);
                if (cardModel != null && cardModel.Code == 1 && cardModel.Data != null)
                {
                    model.UserCard = cardModel.Data.CardNo;
                    model.UserCardTitle = cardModel.Data.CardTitle;
                    model.UserID = cardModel.Data.UID;
                    //model.UserName = cardModel.Data.UserName;
                    //model.UserMobile = cardModel.Data.Mobile;
                    var userParam = new UserGetRequest
                    {
                        MallID = param.MallID,
                        UID = cardModel.Data.UID
                    };
                    //手机号查询用户相关信息
                    var userResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request: userParam);
                    if (userResult != null && userResult.Code == 1 && userResult.Data != null)
                    {
                        model.UserName = userResult.Data.NickName;
                        model.UserMobile = userResult.Data.Mobile;
                        if (!string.IsNullOrEmpty(userResult.Data.UserName))
                        {
                            model.UserName = model.UserName + "(" + userResult.Data.UserName + ")";
                        }
                        model.NickName = userResult.Data.NickName;
                    }
                }
                else//通过卡号查询不到相关用户信息
                {
                    result.Data = model;
                    result.Code = ClientCode.APIClientCode.DataIsNull;
                    result.Message = "手机号或者会员卡号不存在";
                    return result;
                }
            }
            #endregion

            result.Data = model;
            result.Code = ClientCode.APIClientCode.Success;
            return result;
        }

        #endregion

        #region 确认发券

        #region 确认发券

        /// <summary>
        /// 确认发券,后面有时间在优化
        /// </summary>
        /// <param name="param"></param>
        /// <param name="isLapp">是否是轻应用前段调用</param>
        /// <returns></returns>
        public async Task<APIResponse<SendCatCouponModel>> SendCatCoupon(SendCatCouponParam param, bool isLapp)
        {
            var result = new APIResponse<SendCatCouponModel>();
            var returnModel = new SendCatCouponModel();
            int failCount = 0; int successCount = 0;
            List<ResetCatPutManagerEntity> resetList = new List<ResetCatPutManagerEntity>();
            ResetCatPutManagerEntity resetCatPutManager = null;
            List<long> usedCatSendID = new List<long>();//代码比较绕，此处存放的是已经使用的发券记录数据

            var recordList = new List<CatSendCouponRecord>();

            #region 判断参数

            if (param.MallID < 1 || string.IsNullOrEmpty(param.ID) || param.UserID < 1)
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }

            //如果是轻应用端，则必须传GUID
            if (isLapp)
            {
                if (string.IsNullOrEmpty(param.GUID))
                {
                    result.Code = ClientCode.APIClientCode.ParamError;
                    result.Message = ClientCode.APIClientCode.ParamError.Description();
                    return result;
                }
            }

            #endregion

            var frozenEntity = await cocRepAsync.GetByGuid(param.ID, param.MallID);
            if (frozenEntity == null || frozenEntity.OptCouponList == null || frozenEntity.OptCouponList.Count < 1)
            {
                result.Code = ClientCode.APIClientCode.DataIsNull;
                result.Message = ClientCode.APIClientCode.DataIsNull.Description();
                return result;
            }

            #region 防重，防止C端领券重复

            //增加分布式锁，进行防重处理
            string key = GetSendCouponRedisKey(param, frozenEntity);
            string lockValue = Mc.Util.GUDIHelper.GetBy16();
            bool @lock = await DistributeHelper.Instance().Lock(key, lockValue, TimeSpan.FromSeconds(60));
            //var @lock = DistributeHelper.Instance().DistributedLock(key, TimeSpan.FromSeconds(1));
            //if (!@lock.GetLockResult())
            if (!@lock)
            {
                result.Code = ClientCode.APIClientCode.OperationTooFrequent;
                result.Message = ClientCode.APIClientCode.OperationTooFrequent.Description();
                return result;
            }

            #endregion

            #region 取券数据
            //重新再获取一次，防止加锁前数据变更了
            frozenEntity = await cocRepAsync.GetByGuid(param.ID, param.MallID);

            param.IsSPMallUser = frozenEntity.ShopID < 1;
            //如果是C端轻应用，则判断是否已经领取过优惠券
            if (isLapp)
            {
                if (frozenEntity.IsSend && (frozenEntity.IsAllSuccess == null || frozenEntity.IsAllSuccess.Value == true))
                {
                    await DistributeHelper.Instance().LockRelease(key, lockValue);
                    result.Code = ClientCode.APIClientCode.QrCodeIsInvalid;
                    result.Message = ClientCode.APIClientCode.QrCodeIsInvalid.Description();
                    return result;
                }
                //如果是c端的请求，则将其操作人设置为冻结券的相关人员信息
                param.OperatorID = frozenEntity.Operator;
                param.OperatorName = frozenEntity.OperatName;
            }
            else//判断是否进行过指定用户发券
            {
                if (frozenEntity.IsSend && frozenEntity.SendWithUser)
                {
                    await DistributeHelper.Instance().LockRelease(key, lockValue);
                    result.Code = ClientCode.APIClientCode.FrozenEntityIsUsed;
                    //result.Message = ClientCode.APIClientCode.FrozenEntityIsUsed.Description();
                    result.Message = "当前券码已发放，您可以使用其他券码重新发放";
                    return result;
                }
            }

            #region 判断是短效还是长效二维码 短效二维码 则以48小时为准，长效二维码以配置时间为准
            try
            {
                if (frozenEntity.IsLongQRCode)
                {
                    #region 长效 查询有效天数 没有配置时默认为1天
                    var validays = 1;
                    var catConfig = await catConfigRepAsync.Get(mallID: param.MallID);
                    if (catConfig != null)
                        validays = catConfig.LongDayQRCode;
                    if (frozenEntity.OperatTime.AddDays(validays) <= DateTime.Now)
                    {
                        await DistributeHelper.Instance().LockRelease(key, lockValue);
                        result.Code = ClientCode.APIClientCode.ReceiveOverTime;
                        //code=670有重复导致message不对，所以需要单独赋值
                        result.Message = "超过最晚领取时间";
                        return result;
                    }
                    #endregion
                }
                else
                {
                    #region 短效 直接查询CatOptCoupon数据的操作时间
                    if (frozenEntity.OperatTime.AddDays(2) <= DateTime.Now)
                    {
                        await DistributeHelper.Instance().LockRelease(key, lockValue);
                        result.Code = ClientCode.APIClientCode.ReceiveOverTime;
                        result.Message = "超过最晚领取时间";
                        return result;
                    }
                    #endregion
                }
            }
            catch
            {

            }
            #endregion

            long dailyInt = DateTimeUtil.GetDailyIntByDate(frozenEntity.OperatTime);

            #region 获取当前冻结数据的每张要发的券的追踪信息（防止部分领取时重复发放），如果没有，则给每张券都生成一条
            List<SendCouponTrace> allCouponTraceList = new List<SendCouponTrace>();
            List<SendCouponTrace> successCouponTraceList = new List<SendCouponTrace>();
            //已经使用过的券发放追踪信息ID
            List<string> useSendCouponTraceIDList = new List<string>();
            if (!frozenEntity.IsLongQRCode)
            {
                allCouponTraceList = await sendCouponTraceRep.GetListByFreezeID(param.MallID, frozenEntity.ID);
                if (allCouponTraceList.Count == 0)
                {
                    allCouponTraceList = await SaveSendCouponTraces(param.UserID, frozenEntity);
                }
                //已经有领取成功的券，则不能换别人来领取
                successCouponTraceList = allCouponTraceList.Where(x => x.CouponID > 0).ToList();
                if (successCouponTraceList.Count > 0)
                {
                    if (successCouponTraceList.First().UserID != param.UserID)
                    {
                        await DistributeHelper.Instance().LockRelease(key, lockValue);
                        result.Code = ClientCode.APIClientCode.AnotherUserReceive;
                        result.Message = "当前券码已被其他人领取，您无法再次领取";
                        return result;
                    }
                }

                //如果全部领取成功，则无需再做后面处理
                if (successCouponTraceList.Count == allCouponTraceList.Count)
                {
                    //设置全部领取成功
                    await cocRepAsync.SetAllSuccess(frozenEntity.ID, true);
                    await DistributeHelper.Instance().LockRelease(key, lockValue);
                    result.Code = ClientCode.APIClientCode.Success;
                    return result;
                }

                //重新赋值库存投放数量（下面在发现冻结失效后会重新去冻结）
                foreach (var item in frozenEntity.OptCouponList)
                {
                    item.OptCount = allCouponTraceList.Count(x => x.CVRID == item.CVRID && x.PutID == item.PutID && x.CouponID <= 0);
                }
            }
            #endregion


            //长效二维码在加入发券记录的时候，为修改记录，因为创建长效二维码的时候，会主动创建一个发券状态是带领取的券的状态
            if (frozenEntity.IsLongQRCode)
            {
                recordList = await catSendRecordAsync.GetListByFreezeID(param.MallID, frozenEntity.ID);
            }
            returnModel.FrozenID = frozenEntity.ID;

            #region 取得规则信息数据

            var cvrList = new List<GetCouponRuleList_Out>();
            var cvridList = frozenEntity.OptCouponList.Select(o => o.CVRID).ToList();
            if (cvridList.Count > 0)
            {
                cvrList = await cvrService.GetListByIDList(cvridList);
            }

            #endregion

            //获取猫管家发券配置
            var catSendIdList = frozenEntity.OptCouponList.Select(p => p.CatSendID).ToList();
            var catSendCouponList = await catSendAsync.GetListByCatSendIdList(param.MallID, catSendIdList);

            var currentDay = DateTime.Now;
            var plusDay = currentDay.Month + "" + currentDay.Day + "" + currentDay.Hour + "" + currentDay.Minute + "" + currentDay.Second + "" + currentDay.Millisecond;
            var groupNo = GetGroupData(Convert.ToInt64(plusDay));

            #region 定义正确与错误返回列表信息
            var successResultList = new List<SendCouponItemDetailEntity>();
            var faileResultList = new List<SendCouponItemDetailEntity>();
            #endregion

            //把冻结状态改为已发放
            var finEn = await cocRepAsync.FindAndModifySendStatus(mallId: param.MallID, id: frozenEntity.ID);
            if (!isLapp)
            {
                await cocRepAsync.ModifySendWithUser(mallId: param.MallID, id: frozenEntity.ID);
            }
            if (finEn == null)//如果冻结的数据已经被撤销
            {
                Tuple<CatOptCoupon, int, string> storeTup = await StoreIsEnough(frozenEntity, catSendCouponList);
                if (storeTup.Item1 != null && storeTup.Item1.ID < 1)
                {
                    await DistributeHelper.Instance().LockRelease(key, lockValue);

                    switch (storeTup.Item2)
                    {
                        //库存不足
                        case 1:
                            result.Code = ClientCode.APIClientCode.StockNotEnough;
                            result.Message = ClientCode.APIClientCode.StockNotEnough.Description();
                            return result;
                        //达到每日发券上限
                        case 2:
                            result.Code = ClientCode.APIClientCode.EDGetInventoryShortage;
                            if (storeTup.Item1.OptCouponList.Count > 1)
                            {
                                result.Message = storeTup.Item3 + "达到每日发券上限";
                            }
                            else
                            {
                                result.Message = "已达每日发券上限";
                            }
                            return result;
                        default:
                            result.Code = ClientCode.APIClientCode.StockNotEnough;
                            result.Message = ClientCode.APIClientCode.StockNotEnough.Description();
                            return result;
                    }
                }

                //先把状态变为已发放
                await cocRepAsync.FindAndModifySendStatus(mallId: param.MallID, id: storeTup.Item1.ID);
                await cocRepAsync.ModifySendStatus(mallId: param.MallID, id: frozenEntity.ID);
                if (!isLapp)
                {
                    await cocRepAsync.ModifySendWithUser(mallId: param.MallID, id: frozenEntity.ID);
                }
            }

            /*新版发券接口的写法 begin */

            Dictionary<string, OPTUserInfo> dict = new Dictionary<string, OPTUserInfo>();//定义此模型，通过发券结果的tracing得到返回结果

            //添加发券结果得消息队列实体
            CatCouponSendResult catCouponSendResult = new CatCouponSendResult()
            {

                CatcouponSendItemList = new List<CatCouponSendItem>(),
                IsLongQRCode = frozenEntity.IsLongQRCode,
                SendWithUser = frozenEntity.SendWithUser,
                OperatTime = frozenEntity.OperatTime,
                OperatName = frozenEntity.OperatName,
                Operator = frozenEntity.Operator,
                SendRemark = frozenEntity.SendRemark,
                SendTime = DateTime.Now,
                MallID = frozenEntity.MallID,
                UserID = param.UserID
            };

            var needCheckSendCouponList = catSendCouponList.Where(p => p.IsOpenCouponReceiveLimit == true && p.CouponReceiveLimit != null).ToList();
            long memberCardId = 0;
            if (needCheckSendCouponList != null && needCheckSendCouponList.Count > 0)
            {
                var reqMCard = new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = param.MallID,
                    UserID = param.UserID,
                    ISRealBonus = false
                };
                //查询用户会员卡相关信息
                var userResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: reqMCard);
                if (userResult != null && userResult.Code == 1 && userResult.Data != null)
                {
                    memberCardId = userResult.Data.CardTypeID.HasValue ? (long)userResult.Data.CardTypeID : 0;
                }
            }
            const int MAXLENGTH = 50;
            foreach (var opCoupon in frozenEntity.OptCouponList)
            {
                var cvrEn = cvrList.Find(x => x.ID == opCoupon.CVRID);
                for (int i = 0; i < opCoupon.OptCount; i++)
                {
                    //获取一条未发放成功的对应的券追踪信息（支持重复发放）
                    SendCouponTrace couponTrace = null;
                    if (!frozenEntity.IsLongQRCode)
                    {
                        couponTrace = allCouponTraceList.First(x => x.MallID == opCoupon.MallID && x.CVRID == opCoupon.CVRID && x.PutID == opCoupon.PutID && x.CouponID <= 0 && !useSendCouponTraceIDList.Contains(x.ID));
                        useSendCouponTraceIDList.Add(couponTrace.ID);
                    }

                    int sendResultID = 1;// 1成功2：待领取3：放弃发券4：重复领取5：库存不足6：服务器错误 7:已达到当日领取上限 8:已达到该用户领取上限,9：仅限会员领取，10：会员卡级不符
                    var catSendCouponEntity = needCheckSendCouponList.Where(p => p.ID == opCoupon.CatSendID).FirstOrDefault();
                    if (catSendCouponEntity != null)
                    {
                        string cardLevelName = string.Empty;
                        var faileResult = new SendCouponItemDetailEntity()
                        {
                            CVRName = cvrEn == null ? "" : cvrEn.Name,
                            TermOfValidity = cvrEn.ValidityDateDesc,
                            Type = cvrEn == null ? Mc.CatCoupon.Enum.CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()),
                            TotalCount = 1,
                            SubTitle = cvrEn == null ? "" : (cvrEn.Subtitle ?? "")
                        };

                        if ((catSendCouponEntity.CouponReceiveLimit.LimitType == CouponReceiveLimitType.Member && memberCardId <= 0) ||
                          (catSendCouponEntity.CouponReceiveLimit.LimitType == CouponReceiveLimitType.AppointMemberLevel && (memberCardId <= 0 || !catSendCouponEntity.CouponReceiveLimit.MermberCardLevelIds.Contains(memberCardId))))
                        {
                            if (catSendCouponEntity.CouponReceiveLimit.LimitType == CouponReceiveLimitType.AppointMemberLevel)
                            {
                                faileResult.Desc = ClientCode.APIClientCode.ReceiveIsAllowAppointMemberLevel.GetDesc();
                                sendResultID = 10;
                                faileResult.DescID = 8;
                            }
                            else
                            {
                                faileResult.Desc = ClientCode.APIClientCode.ReceiveIsAllowMember.Description();
                                sendResultID = 9;
                                faileResult.DescID = 7;
                            }

                            faileResultList.Add(faileResult);
                            failCount++;

                            //失败的同时，保存到对象中，，后面进行回滚
                            resetCatPutManager = new ResetCatPutManagerEntity();
                            resetCatPutManager.MallID = param.MallID;
                            resetCatPutManager.PutID = catSendCouponEntity.PICMID;
                            resetCatPutManager.ResetCount = 1;//由于本处是一张一张的券发放，所以此处是1
                            resetCatPutManager.CatSendID = opCoupon.CatSendID;
                            resetList.Add(resetCatPutManager);

                            //插入操作记录
                            try
                            {
                                CatCouponSendItem couponSendItem = new CatCouponSendItem()
                                {
                                    VCode = "",
                                    CatSendID = catSendCouponEntity.ID,
                                    CardVoucherRuleID = catSendCouponEntity.CardVoucherRuleID,
                                    Code = "",
                                    Msg = faileResult.Desc,
                                    PutID = cvrEn.PutInID,
                                    SendResult = faileResult.Desc,
                                    Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()),

                                };
                                catCouponSendResult.CatcouponSendItemList.Add(couponSendItem);

                                ReceiveOrder recieveOrder = new ReceiveOrder()
                                {
                                    CardVoucherRuleID = cvrEn.ID,
                                    Desc = faileResult.Desc,
                                    EffectiveDesc = cvrEn.ValidityDateDesc,
                                    FreezeID = frozenEntity.ID,
                                    GUID = param.GUID,
                                    IsReceive = true,
                                    ReceiveSuccess = false,
                                    MallID = param.MallID,
                                    Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()),
                                    UserID = param.UserID
                                };
                                await receiveOdAsync.InsertAsync(recieveOrder);

                                if (frozenEntity.IsLongQRCode)
                                {
                                    var carSendItem = recordList.First(l => l.CardVoucherRuleID == cvrEn.ID && !usedCatSendID.Contains(l.ID));
                                    var filter = CatSendCouponRecordRespository.Filter.Eq(nameof(CatSendCouponRecord.ID), carSendItem.ID);
                                    var update = CatSendCouponRecordRespository.Update
                                        .Set(nameof(CatSendCouponRecord.SendResult), faileResult.Desc)
                                        .Set(nameof(CatSendCouponRecord.UserID), param.UserID)
                                        .Set(nameof(CatSendCouponRecord.NickName), param.NickName)
                                        .Set(nameof(CatSendCouponRecord.UserCard), param.CardNumber)
                                        .Set(nameof(CatSendCouponRecord.UserPhone), param.PhoneNumber)
                                        .Set(nameof(CatSendCouponRecord.VCode), "")
                                        .Set(nameof(CatSendCouponRecord.GUID), param.GUID)
                                        .Set(nameof(CatSendCouponRecord.ReceiveTime), DateTime.Now);
                                    await catSendRecordAsync.UpdateOneAsync(filter, update);
                                    usedCatSendID.Add(carSendItem.ID);
                                }
                                else
                                {
                                    CatSendCouponRecord record = new CatSendCouponRecord()
                                    {
                                        FreezeID = frozenEntity.ID,
                                        CatSendID = catSendCouponEntity.ID,
                                        CardVoucherRuleID = catSendCouponEntity.CardVoucherRuleID,
                                        CardVoucherRuleName = cvrEn == null ? "" : cvrEn.Name,
                                        CardVoucherRuleNO = cvrEn == null ? "" : cvrEn.RuleNo,
                                        MallID = param.MallID,
                                        NickName = param.NickName,
                                        OperateTime = DateTime.Now,
                                        ReceiveTime = DateTime.Now,
                                        OperatorID = frozenEntity.Operator,
                                        OperatorName = frozenEntity.OperatName,
                                        SendCouponGroup = groupNo,
                                        SendCouponType = isLapp ? CatSendCouponType.QrCode : CatSendCouponType.AppointUser,
                                        SendResult = faileResult.Desc,
                                        UserCard = param.CardNumber,
                                        UserPhone = param.PhoneNumber,
                                        UserID = param.UserID,
                                        VCode = "",
                                        Verification = frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification,
                                        VerificationName = frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName,
                                        GUID = param.GUID,
                                        Code = "",
                                        Msg = faileResult.Desc,
                                        SendResultID = sendResultID,
                                        SendRemark = frozenEntity.SendRemark
                                    };
                                    await catSendRecordAsync.InsertAsync(record);

                                    //发放失败
                                    await sendCouponTraceRep.SendFail(couponTrace.ID, -1, faileResult.Desc);
                                }
                            }
                            catch
                            { }
                            //停止本次循环
                            continue;
                        }
                    }

                    string traceID = GetSendTraceID(frozenEntity, couponTrace);
                    dict.Add(traceID, new OPTUserInfo()
                    {
                        optCoupon = opCoupon,
                        UserInfo = new SendCoupon_UserInfo()
                        {
                            BussinessID = param.ID.ToString(),
                            CardNo = param.CardNumber,
                            Mobile = param.PhoneNumber,
                            NickName = param.NickName,
                            PICMID = opCoupon.PutID,
                            TraceID = traceID,
                            UserID = param.UserID,
                            UserName = param.UserName
                        }
                    });
                }
            }
            //转换模型成新版发券接口需要的模型数据.
            List<SendCoupon_UserInfo> userInfos = dict.Select(l => l.Value).Select(l => l.UserInfo).ToList();
            Func<SendCoupon_UserInfo, Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo> convert = x => new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
            {
                BussinessID = x.BussinessID,
                CardNo = x.CardNo,
                Mobile = x.Mobile,
                NickName = x.NickName,
                PICMID = x.PICMID,
                TraceID = x.TraceID,
                UserID = x.UserID,
                UserName = x.UserName
            };
            //进行分页发券，以MAXLENGTH为每页的页码
            int pageCount = 0;
            if (userInfos.Count() > 0)
            {
                pageCount = (userInfos.Count() - 1) / MAXLENGTH + 1;
            }
            for (int i = 0; i < pageCount; i++)//进行分页发券
            {
                string index = i.ToString();
                var newParam = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam()
                {
                    MallID = param.MallID,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.MallManager,
                    ChangePeople = param.OperatorName,
                    ChangePeopleID = param.OperatorID,
                    ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                    IsAllSuccess = false,
                    ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive,
                    SendType = param.IsSPMallUser ? Mc.CouponCenter.Enum.OperationMethod.Mall : Mc.CouponCenter.Enum.OperationMethod.Shop,
                    SendShopID = frozenEntity.ShopID,//param.ShopID ，c端可能那不多shopid，所以这边改成从optentity中取数据
                    UserList = userInfos.Skip(i * MAXLENGTH).Take(MAXLENGTH).Select(x => convert(x)).ToList(),
                };
                var sendCouponResult = await scService.SendCoupon(newParam);

                if (sendCouponResult.Code != Coupon.API.ClientCode.APIClientCode.Success)//如果多券发放接口除了异常，则
                {//这里继续，构建返回值
                    result.Code = (Mc.CatCoupon.API.ClientCode.APIClientCode)System.Enum.Parse(typeof(Mc.CatCoupon.API.ClientCode.APIClientCode), ((int)sendCouponResult.Code).ToString());
                    result.Message = sendCouponResult.Message;//todo 发券结果失败之后处理

                    #region 葛炼 2025-08-05 发券失败了也需要接着走下面的成功或者失败的逻辑（否则库存回滚、发券结果记录都会有问题）
                    if (sendCouponResult.Data == null || sendCouponResult.Data.Count == 0)
                    {
                        sendCouponResult.Data = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>();
                        foreach (var userInfo in newParam.UserList)
                        {
                            sendCouponResult.Data.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel()
                            {
                                BussinessID = userInfo.BussinessID,
                                Code = sendCouponResult.Code,
                                CodeMsg = sendCouponResult.Message,
                                MallID = param.MallID,
                                PICMID = userInfo.PICMID,
                                SendResult = Coupon.API.ContractModel.Enum.SendResultStatus.Failure,
                                TraceID = userInfo.TraceID
                            });
                        }
                    }
                    #endregion

                    //continue;
                }

                //调用接口成功，里面每张券可能依然有失败情况
                foreach (var item in sendCouponResult.Data)
                {
                    //取出来optCoupon
                    if (!dict.ContainsKey(item.TraceID))
                    {
                        continue;//应该不会有这种情况出现
                    }
                    var optuserinfo = dict[item.TraceID];

                    //成功列表
                    var successResult = new SendCouponItemDetailEntity();
                    var cvrEn = cvrList.Find(x => x.ID == optuserinfo.optCoupon.CVRID);
                    int optcount = 0;
                    int successRuleCount = 0;//该规则信息发放成功的次数
                    var sendResult = "成功";
                    int descID = 0;
                    int sendResultID = 1;// 1成功2：待领取3：放弃发券4：重复领取5：库存不足6：服务器错误 7:已达到当日领取上限 8:已达到该用户领取上限

                    //发放成功：成功或者重复发放都算成功
                    bool sendSuccess = (item.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success || item.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive);
                    //if (item.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)//这张券发放失败
                    if (!sendSuccess) //葛炼 2024-07-08：不知道为什么之前猫管家这里要这么写，按理来说重复发券在这里应该也属于发券成功，不该再去还库存的
                    {
                        switch (item.Code)
                        {
                            case Mc.Coupon.API.ClientCode.APIClientCode.CouponReceive: sendResult = "重复领取"; sendResultID = 4; descID = 4; break;
                            case Mc.Coupon.API.ClientCode.APIClientCode.UpdateEPGetFailure: sendResult = "重复领取"; sendResultID = 5; descID = 4; break;
                            case Mc.Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage: sendResult = "已达到该用户领取上限"; sendResultID = 5; descID = 4; break;
                            case Mc.Coupon.API.ClientCode.APIClientCode.UpdateEDGetFailure: descID = 5; sendResultID = 5; sendResult = "库存不足"; break;
                            case Mc.Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage: descID = 4; sendResultID = 5; sendResult = "已达到当日领取上限"; break;
                            case Mc.Coupon.API.ClientCode.APIClientCode.UserEDGetInventoryShortage: descID = 4; sendResultID = 5; sendResult = "已达到该用户在当日的领取上限"; break;
                            case Mc.Coupon.API.ClientCode.APIClientCode.StockNotEnough: descID = 5; sendResultID = 5; sendResult = "库存不足"; break;
                            default: sendResultID = 6; sendResult = "服务器错误"; break;
                        }
                        var faileResult = new SendCouponItemDetailEntity()
                        {
                            CVRName = cvrEn == null ? "" : cvrEn.Name,
                            Desc = sendResult,
                            DescID = descID,
                            TermOfValidity = cvrEn.ValidityDateDesc,
                            Type = cvrEn == null ? Mc.CatCoupon.Enum.CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()),
                            TotalCount = 1,
                            SubTitle = cvrEn == null ? "" : (cvrEn.Subtitle ?? "")
                        };
                        faileResultList.Add(faileResult);
                        optcount++; failCount++;

                        //失败的同时，保存到对象中，，后面进行回滚
                        resetCatPutManager = new ResetCatPutManagerEntity();
                        resetCatPutManager.MallID = param.MallID;
                        resetCatPutManager.PutID = optuserinfo.optCoupon.PutID;
                        resetCatPutManager.ResetCount = 1;//由于本处是一张一张的券发放，所以此处是1
                        resetCatPutManager.CatSendID = optuserinfo.optCoupon.CatSendID;
                        resetList.Add(resetCatPutManager);
                    }
                    else
                    {
                        successCount++; successRuleCount++;
                        successResult.CVRName = cvrEn == null ? "" : cvrEn.Name;
                        successResult.Desc = "领取成功";
                        successResult.DescID = 3;
                        successResult.TermOfValidity = cvrEn.ValidityDateDesc;
                        successResult.Type = cvrEn == null ? Mc.CatCoupon.Enum.CardVoucherType.Coupon : (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString());
                        successResult.TotalCount = 1;
                        successResult.SubTitle = cvrEn == null ? "" : (cvrEn.Subtitle ?? "");
                        successResultList.Add(successResult);

                        if (item.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                        {
                            successResult.Desc = sendResult = "重复领取";
                            successResult.DescID = sendResultID = 4;
                        }
                    }

                    CatCouponSendItem couponSendItem = new CatCouponSendItem()
                    {
                        VCode = string.IsNullOrEmpty(item.VCode) ? "" : item.VCode,
                        CatSendID = optuserinfo.optCoupon.CatSendID,
                        CardVoucherRuleID = optuserinfo.optCoupon.CVRID,
                        Code = ((int)item.Code).ToString(),
                        Msg = sendResult,
                        PutID = optuserinfo.optCoupon.PutID,
                        SendResult = sendResult,
                        Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()),

                    };
                    catCouponSendResult.CatcouponSendItemList.Add(couponSendItem);


                    #region 存入操作历史

                    ReceiveOrder recieveOrder = new ReceiveOrder()
                    {
                        CardVoucherRuleID = cvrEn.ID,
                        Desc = sendCouponResult.Message,
                        EffectiveDesc = cvrEn.ValidityDateDesc,
                        FreezeID = frozenEntity.ID,
                        GUID = param.GUID,
                        IsReceive = true,
                        ReceiveSuccess = sendSuccess,
                        MallID = param.MallID,
                        Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString()),
                        UserID = param.UserID
                    };
                    await receiveOdAsync.InsertAsync(recieveOrder);

                    if (frozenEntity.IsLongQRCode)
                    {
                        var carSendItem = recordList.First(l => l.CardVoucherRuleID == cvrEn.ID && !usedCatSendID.Contains(l.ID));
                        var filter = CatSendCouponRecordRespository.Filter.Eq(nameof(CatSendCouponRecord.ID), carSendItem.ID);
                        var update = CatSendCouponRecordRespository.Update
                            .Set(nameof(CatSendCouponRecord.SendResult), sendResult)
                            .Set(nameof(CatSendCouponRecord.UserID), param.UserID)
                            .Set(nameof(CatSendCouponRecord.NickName), param.NickName)
                            .Set(nameof(CatSendCouponRecord.UserCard), param.CardNumber)
                            .Set(nameof(CatSendCouponRecord.UserPhone), param.PhoneNumber)
                            .Set(nameof(CatSendCouponRecord.VCode), "")
                            .Set(nameof(CatSendCouponRecord.CouponID), item.CVIID)
                            .Set(nameof(CatSendCouponRecord.GUID), param.GUID)
                            .Set(nameof(CatSendCouponRecord.ReceiveTime), DateTime.Now);
                        await catSendRecordAsync.UpdateOneAsync(filter, update);
                        usedCatSendID.Add(carSendItem.ID);
                    }
                    else
                    {
                        CatSendCouponRecord record = new CatSendCouponRecord()
                        {
                            FreezeID = frozenEntity.ID,
                            CatSendID = optuserinfo.optCoupon.CatSendID,
                            CardVoucherRuleID = optuserinfo.optCoupon.CVRID,
                            CardVoucherRuleName = cvrEn == null ? "" : cvrEn.Name,
                            CardVoucherRuleNO = cvrEn == null ? "" : cvrEn.RuleNo,
                            MallID = param.MallID,
                            NickName = param.NickName,
                            OperateTime = DateTime.Now,
                            ReceiveTime = DateTime.Now,
                            OperatorID = frozenEntity.Operator,
                            OperatorName = frozenEntity.OperatName,
                            SendCouponGroup = groupNo,
                            SendCouponType = isLapp ? CatSendCouponType.QrCode : CatSendCouponType.AppointUser,
                            SendResult = sendResult,
                            UserCard = param.CardNumber,
                            UserPhone = param.PhoneNumber,
                            UserID = param.UserID,
                            VCode = "",
                            CouponID = item.CVIID,
                            Verification = frozenEntity.IsSPMallUser ? VerificationType.MallVerification : VerificationType.ShopVerification,
                            VerificationName = frozenEntity.IsSPMallUser ? "商场" : frozenEntity.ShopName,
                            GUID = param.GUID,
                            Code = ((int)item.Code).ToString(),
                            Msg = sendResult,
                            SendResultID = sendResultID,
                            SendRemark = frozenEntity.SendRemark
                        };
                        await catSendRecordAsync.InsertAsync(record);

                        //在调用完发券接口后，对发券信息追踪的发券结果标记
                        await SendFinishByCallCoupon(item, sendSuccess);
                    }

                    #endregion
                }
            }
            /*新版发券接口的写法 end */

            #endregion

            //添加发券结果到消息队列
            SendCatCouponMq(catCouponSendResult);

            #region  回滚发券失败冻结的库存

            if (resetList.Count > 0)
            {
                //此处合并resetList
                var tempResetList = new List<ResetCatPutManagerEntity>();
                foreach (var item in resetList)
                {
                    if (tempResetList.Any(l => l.MallID == item.MallID && l.PutID == item.PutID))
                    {
                        tempResetList.Where(l => l.MallID == item.MallID && l.PutID == item.PutID).First().ResetCount++;
                    }
                    else
                    {
                        tempResetList.Add(item);
                    }
                }

                //发券错误 回滚
                foreach (var item in tempResetList)
                {
                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.ResetCount, isReset: true);
                    //回滚每日发券数量
                    await edSendCountRecordRep.RestoreCount(item.MallID, item.CatSendID, dailyInt, item.ResetCount);
                }
            }

            //成功的模型做整形，合并起来
            var tempSuccessResultList = new List<SendCouponItemDetailEntity>();
            if (isLapp)//如果是lapp请求，则拆分显示
            {
                tempSuccessResultList = successResultList;
            }
            else
            {
                foreach (var item in successResultList)
                {
                    if (tempSuccessResultList.Any(l => l.CVRName == item.CVRName && l.Desc == item.Desc && l.DescID == item.DescID && l.SubTitle == item.SubTitle &&
                     l.TermOfValidity == item.TermOfValidity && l.Type == item.Type))
                    {
                        tempSuccessResultList.Where(l => l.CVRName == item.CVRName && l.Desc == item.Desc && l.DescID == item.DescID && l.SubTitle == item.SubTitle &&
                     l.TermOfValidity == item.TermOfValidity && l.Type == item.Type).First().TotalCount++;
                    }
                    else
                    {
                        tempSuccessResultList.Add(item);
                    }
                }
            }

            #endregion

            //没有任何需要回滚的，也就是表示所有的都发成功了，则将该冻结数据调整为全部发放成功，否则就是失败
            await cocRepAsync.SetAllSuccess(frozenEntity.ID, resetList.Count == 0);
            //解除分布式锁
            await DistributeHelper.Instance().LockRelease(key, lockValue);

            returnModel.SuccessCount = successCount;
            returnModel.FaileCount = failCount;
            returnModel.SuccessList = tempSuccessResultList;
            returnModel.FaileList = faileResultList;
            result.Data = returnModel;
            result.Code = ClientCode.APIClientCode.Success;
            return result;
        }

        /// <summary>
        /// 获取redis分布式锁
        /// </summary>
        /// <param name="param"></param>
        /// <param name="frozenEntity"></param>
        /// <returns></returns>
        private static string GetSendCouponRedisKey(SendCatCouponParam param, CatOptCoupon frozenEntity)
        {
            string key = "";
            if (frozenEntity.IsLongQRCode)
            {
                key = $"sendCatCoupon_{param.MallID}_{param.ID}_{param.UserID}";
            }
            else
            {
                //支持部分领取、且只能被同一个用户领取，所以此处的锁不能再加用户维度了
                key = $"sendCatCoupon_{param.MallID}_{param.ID}";
            }

            return key;
        }

        /// <summary>
        /// 在调用完发券接口后，对发券信息追踪的发券结果标记
        /// </summary>
        /// <param name="item"></param>
        /// <param name="sendSuccess"></param>
        /// <returns></returns>
        private async Task SendFinishByCallCoupon(Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel item, bool sendSuccess)
        {
            if (sendSuccess)
            {
                await sendCouponTraceRep.SendSuccess(item.TraceID, (int)item.Code, item.CodeMsg, item.CVIID);
            }
            else
            {
                await sendCouponTraceRep.SendFail(item.TraceID, (int)item.Code, item.CodeMsg);
            }
        }

        /// <summary>
        /// 获取发券的tracingID（防止重复发券）
        /// </summary>
        /// <param name="frozenEntity"></param>
        /// <param name="couponTrace"></param>
        /// <returns></returns>
        private static string GetSendTraceID(CatOptCoupon frozenEntity, SendCouponTrace couponTrace)
        {
            string traceID = Mc.Util.GUDIHelper.GetBy16();
            if (!frozenEntity.IsLongQRCode)
            {
                traceID = couponTrace.ID;
            }

            return traceID;
        }

        /// <summary>
        /// 剩成并保存发券追踪信息实体集合
        /// </summary>
        /// <param name="userID">领券用户ID</param>
        /// <param name="frozenEntity">冻结的发券信息实体</param>
        /// <returns></returns>
        private async Task<List<SendCouponTrace>> SaveSendCouponTraces(long userID, CatOptCoupon frozenEntity)
        {
            List<SendCouponTrace> scTraceList = new List<SendCouponTrace>();
            foreach (var item in frozenEntity.OptCouponList)
            {
                for (int i = 0; i < item.OptCount; i++)
                {
                    scTraceList.Add(new SendCouponTrace()
                    {
                        MallID = item.MallID,
                        CatSendID = item.CatSendID,
                        FreezeID = frozenEntity.ID,
                        CVRID = item.CVRID,
                        PutID = item.PutID,
                        UserID = userID
                    });
                }
            }

            await sendCouponTraceRep.AddBatch(scTraceList);

            return scTraceList;
        }


        /// <summary>
        /// 发送猫管家消息队列
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private bool SendCatCouponMq(CatCouponSendResult message)
        {
            try
            {
                return CatCouponMQClient.Instance.MqClient.Publish(message, "catcoupon.SendResult", "catcoupon");
            }
            catch
            {
                return false;
            }
        }



        /// <summary>
        /// 临时内部类，保存批量发券的发券信息和冻结券的规则
        /// </summary>
        public class OPTUserInfo
        {
            /// <summary>
            /// 发券用户实体
            /// </summary>
            public SendCoupon_UserInfo UserInfo { get; set; }

            /// <summary>
            /// 冻结券信息
            /// </summary>
            public OptCoupon optCoupon { get; set; }
        }

        #endregion

        #region 判断库存是否足够

        /// <summary>
        /// 判断库存是否足够
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="catSendCouponList"></param>
        /// <returns>tup1：CatOptCoupon，tup2：错误类型（1：库存不足，2：达到每日发券上限），tup3：错误关键描述</returns>
        private async Task<Tuple<CatOptCoupon, int, string>> StoreIsEnough(CatOptCoupon entity, List<CatSendCoupon> catSendCouponList)
        {
            OptCoupon optEntity = null;
            List<OptCoupon> list = new List<OptCoupon>();
            long dailyInt = DateTimeUtil.GetDailyInt();
            //错误类型（1：库存不足，2：达到每日发券上限）
            int failType = 1;
            string failKeywordDesc = "";
            bool isAllSuccess = true;
            #region 冻结库存
            foreach (var item in entity.OptCouponList)
            {
                CatSendCoupon catSend = catSendCouponList.First(x => x.ID == item.CatSendID);

                var upEntity = await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.OptCount);
                if (upEntity == null)
                {
                    isAllSuccess = false;
                    failType = 1;
                    break;
                }

                //每日发券数量上限记录并校验
                EDSendCountRecord edSendRecord = await edSendCountRecordRep.UpdateGetCount(item.MallID, item.CatSendID, dailyInt, item.OptCount, catSend.EDMaxSend);
                if (edSendRecord == null)
                {
                    //回滚库存
                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.OptCount, isReset: true);

                    isAllSuccess = false;
                    failType = 2;
                    failKeywordDesc = "{" + catSend.CardVoucherRuleName + "}";
                    break;
                }

                optEntity = new OptCoupon();
                optEntity.CVRID = upEntity.CardVoucherRuleID;
                optEntity.MallID = item.MallID;
                optEntity.PutID = item.PutID;
                optEntity.OptCount = item.OptCount;
                list.Add(item);
            }
            #endregion 
            if (!isAllSuccess)
            {
                #region 冻结失败回滚数据 库存不足
                foreach (var item in list)
                {
                    //回滚库存
                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.OptCount, isReset: true);

                    //回滚每日发券数量
                    await edSendCountRecordRep.RestoreCount(item.MallID, item.CatSendID, dailyInt, item.OptCount);
                }
                #endregion
                return new Tuple<CatOptCoupon, int, string>(new CatOptCoupon(), failType, failKeywordDesc);
            }
            else
            {
                CatOptCoupon catOptCoupon = new CatOptCoupon();
                catOptCoupon.EffectiveEndTime = DateTime.Now.AddMinutes(UnFreezeMinute);
                catOptCoupon.IsLongQRCode = false;
                catOptCoupon.IsSend = false;
                catOptCoupon.IsSPMallUser = entity.IsSPMallUser;
                catOptCoupon.MallID = entity.MallID;
                catOptCoupon.OperatName = entity.OperatName;
                catOptCoupon.Operator = entity.Operator;
                catOptCoupon.OperatTime = DateTime.Now;
                catOptCoupon.OptCouponList = entity.OptCouponList;
                catOptCoupon.OptCouponTotal = entity.OptCouponTotal;
                catOptCoupon.ShopName = entity.ShopName;
                catOptCoupon.Status = GrantStatus.FrozenIn;
                await cocRepAsync.Insert_Async(catOptCoupon);

                return new Tuple<CatOptCoupon, int, string>(catOptCoupon, failType, failKeywordDesc);
            }
        }

        #endregion

        #endregion

        #region 释放冻结库存

        /// <summary>
        /// 释放冻结库存
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> ReleaseCouponQR(ReleaseCouponQRParam param)
        {
            #region 参数是否正常

            APIResponse result = new APIResponse();
            if (string.IsNullOrEmpty(param.ID) || param.MallID < 1)
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }

            #endregion

            #region 解冻库存

            var frozenEntity = await cocRepAsync.GetByGuid(param.ID, param.MallID);

            CatOptCoupon frozenStockEn = await cocRepAsync.ModifyStatus(param.MallID, frozenEntity.ID, GrantStatus.FrozenIn, GrantStatus.Normal);
            #endregion

            long dailyInt = DateTimeUtil.GetDailyIntByDate(frozenEntity.OperatTime);

            #region  返还库存

            if (frozenStockEn != null)
            {
                #region 如果是长效二维码则更改记录状态
                if (param.IsLongQrCode)
                {
                    await catSendRecordAsync.ModifyRecordStatus(mallID: param.MallID, freezeID: frozenEntity.ID, sendResult: "放弃发券");
                }
                #endregion 

                #region 返还库存
                foreach (var item in frozenStockEn.OptCouponList)
                {
                    await picmRepAsync.ReceiveCoupon(mallId: item.MallID, picmid: item.PutID, storeCount: item.OptCount, isReset: true);
                    //回滚每日发券数量
                    await edSendCountRecordRep.RestoreCount(item.MallID, item.CatSendID, dailyInt, item.OptCount);
                }
                #endregion
            }

            result.Code = ClientCode.APIClientCode.Success;
            result.Message = ClientCode.APIClientCode.Success.Description();
            return result;

            #endregion 
        }

        #endregion

        #region 扫一扫回调

        /// <summary>
        /// 扫一扫回调
        /// </summary>
        /// <param name="param"></param>
        /// <param name="article"></param>
        /// <param name="guid"></param>
        /// <returns></returns>
        public async Task<APIResponse<WXCallbackToSendCouponModel>> WXCallbackToCatManager(WXCallbackToCatManagerParam param)
        {
            var result = new APIResponse<WXCallbackToSendCouponModel>();

            if (param.MallID < 1)
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }

            var frozenEntity = await cocRepAsync.GetByQrID(param.QrID);
            if (frozenEntity == null)
            {
                result.Code = ClientCode.APIClientCode.DataIsNull;
                result.Message = ClientCode.APIClientCode.DataIsNull.Description();
                return result;
            }

            var mallConfig = await GetMallConfig(param.MallID);
            var formatUrl = CatCouponCacheConfig.Get("Site_MP_CatCoupon") + param.MallID + CatCouponCacheConfig.Get("SendCoupon_WXCallback_Url2");
            string clientRecieveUrl = string.Format(formatUrl, frozenEntity.Guid, Mc.Util.GUDIHelper.GetBy16(), frozenEntity.ShopID);

            //原来的H5页面,如果是降级的，就直接使用H5的功能
            if (mallConfig.NotifyType == MsgNotifyType.ImageText || param.IsDemotion)
            {
                var wxctscm = new WXCallbackToSendCouponModel();
                wxctscm.MsgType = "News";
                wxctscm.ArticleList.Add(new ArticleCatManagerEntity()
                {
                    Url = clientRecieveUrl,
                    PicUrl = "http:" + ImageUtility.GetPhotoByUrl(mallConfig.FileUrl, 80, 80, PhotoResizeTypeEnum.WidthBase),
                    Title = mallConfig.MsgTitle,
                });
                result.Code = ClientCode.APIClientCode.Success;
                result.Message = ClientCode.APIClientCode.Success.Description();
                result.Data = wxctscm;
            }
            //小程序
            else
            {
                result.Code = ClientCode.APIClientCode.Success;
                result.Message = ClientCode.APIClientCode.Success.Description();
                result.Data = null; //设置Data为null

                //保存一个任务
                var task = new MallNewsMessageSendTask()
                {
                    MallID = param.MallID,
                    QrID = param.QrID,
                    UserID = param.UID,
                    OpenID = param.OpenID,
                    MiniProgrameAppId = mallConfig.MiniProgrameAppId,
                    MiniProgramePagePath = CreatePagePath(clientRecieveUrl),
                    Title = mallConfig.MsgTitle,
                    PicUrl = mallConfig.FileUrl,
                    ThumbMediaId = mallConfig.ThumbMediaId
                };
                await mallRepAsync.Add(task);
            }

            return result;
        }

        /// <summary>
        /// 获取商场当前配置的数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private async Task<CatMallMiniAppConfig> GetMallConfig(long mallId)
        {
            //先取小程序配置数据
            var mallConfig = await mallAppRepAsync.Get(mallId);
            //这边取默认逻辑，如果数据是空，则进行默认值得处理，记住前端显示的时候也要进行这样的处理
            if (mallConfig == null)
            {
                mallConfig = new CatMallMiniAppConfig()
                {
                    MallID = mallId,
                    MsgTitle = "恭喜您已获得优惠券,赶快点击领取吧!",
                    FileUrl = CatCouponCacheConfig.Get("SendCoupon_WXCallback_PicUrl"),
                    NotifyType = MsgNotifyType.ImageText
                };
            }
            return mallConfig;
        }

        private string CreatePagePath(string redirect)
        {
            var path = "pages/index/index?q=" + HttpUtility.UrlEncode(redirect);
            return path;
        }
        #endregion

        #region 轻应用端获取优惠券列表

        /// <summary>
        /// 轻应用端获取优惠券列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<WXReceiveListModel>> GetRecieveCatCouponList(GetRecieveCatCouponListParam param)
        {
            var result = new APIResponse<WXReceiveListModel>();

            #region 判断参数
            if (param.MallID < 1 || string.IsNullOrEmpty(param.ID))
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }
            #endregion

            #region 查询数据
            var frozenEntity = await cocRepAsync.GetByGuid(param.ID, param.MallID);
            if (frozenEntity == null || frozenEntity.OptCouponList.Count < 1)
            {
                result.Code = ClientCode.APIClientCode.DataIsNull;
                result.Message = ClientCode.APIClientCode.DataIsNull.Description();
                return result;
            }
            #endregion            

            #region 取得规则信息数据
            var cvrList = new List<GetCouponRuleList_Out>();
            var cvridList = frozenEntity.OptCouponList.Select(o => o.CVRID).ToList();
            if (cvridList.Count > 0)
            {
                cvrList = await cvrService.GetListByIDList(cvridList);
            }
            #endregion

            #region 拼接返回数据
            var receiveOrderList = await receiveOdAsync.GetList_Async(mallID: param.MallID, userID: 0, freezeID: frozenEntity.ID);

            WXReceiveListModel receiveModel = new WXReceiveListModel();
            receiveModel.ID = frozenEntity.ID;
            receiveModel.MallID = param.MallID;
            receiveModel.UserID = param.UID;
            List<WXCouponRecordEntity> list = new List<WXCouponRecordEntity>();
            WXCouponRecordEntity model = null;

            if (receiveOrderList.Count > 0)
            {
                receiveOrderList = receiveOrderList.OrderByDescending(x => x.ID).ToList();
                //已经领取
                receiveModel.IsReceived = true;
            }

            //券是否全部发放成功（默认成功，实际在循环中有一张未成功就是false）
            receiveModel.IsAllSuccess = true;
            //已经使用过的领取订单数据ID
            List<long> useReceiveOrderIDList = new List<long>();
            foreach (var item in frozenEntity.OptCouponList)
            {
                var cvrEn = cvrList.Find(x => x.ID == item.CVRID);
                string userSpanDesc = cvrEn.ValidityDateDesc;

                for (var i = 0; i < item.OptCount; i++)
                {
                    //当前券的领取结果（）
                    bool couponResult = false;
                    model = new WXCouponRecordEntity();
                    model.CouponDesc = userSpanDesc;
                    model.CVRID = item.CVRID;
                    model.CVRName = cvrEn.Name;
                    model.PICMID = item.PutID;
                    model.PutCount = 1;
                    model.Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvrEn.Type).ToString());
                    model.SubTitle = string.IsNullOrEmpty(cvrEn.Subtitle) ? "" : cvrEn.Subtitle;
                    model.WXReceiveStateDesc = "未领取";
                    model.IsReceivedSuccess = false;
                    list.Add(model);

                    //当前券发放结果（新版本）
                    bool receiveOrderSuccess = false;
                    if (param.UID > 0)
                    {
                        ReceiveOrder receiveOrder = receiveOrderList.FirstOrDefault(x => x.UserID == param.UID && x.CardVoucherRuleID == item.CVRID && !useReceiveOrderIDList.Contains(x.ID));
                        if (receiveOrder != null)
                        {
                            useReceiveOrderIDList.Add(receiveOrder.ID);
                            model.WXReceiveStateDesc = receiveOrder.Desc; //领取状态描述

                            receiveOrderSuccess = receiveOrder.ReceiveSuccess ?? false;
                        }
                    }
                    //真实领取成功了
                    model.IsReceivedSuccess = (receiveOrderSuccess || model.WXReceiveStateDesc == "成功");

                    //当前券总发放结果（兼容老版本）
                    if (!receiveOrderSuccess || model.WXReceiveStateDesc != "成功")
                    {
                        receiveModel.IsAllSuccess = false;
                    }
                }
            }

            receiveModel.RefCouponRecordList = list;
            result.Data = receiveModel;
            result.Code = ClientCode.APIClientCode.Success;

            #endregion

            return result;
        }

        #endregion


        #region 轻应用端获取优惠券列表前的领取检查
        /// <summary>
        /// 轻应用端获取优惠券列表前的领取检查
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<CheckRecieveALLCatCouponModel>> CheckRecieveALLCatCoupon(SendCatCouponParam param)
        {
            APIResponse<CheckRecieveALLCatCouponModel> result = new APIResponse<CheckRecieveALLCatCouponModel>();
            #region 判断参数
            if (param.MallID < 1 || string.IsNullOrEmpty(param.ID) || param.UserID < 1 || string.IsNullOrEmpty(param.GUID))
            {
                result.Code = ClientCode.APIClientCode.ParamError;
                result.Message = ClientCode.APIClientCode.ParamError.Description();
                return result;
            }
            #endregion

            #region 取券数据
            var frozenEntity = await cocRepAsync.GetByGuid(param.ID, param.MallID);
            if (frozenEntity == null || frozenEntity.OptCouponList == null || frozenEntity.OptCouponList.Count < 1)
            {
                result.Code = ClientCode.APIClientCode.DataIsNull;
                result.Message = ClientCode.APIClientCode.DataIsNull.Description();
                return result;
            }
            if (frozenEntity.IsSend && (frozenEntity.IsAllSuccess == null || frozenEntity.IsAllSuccess.Value == true))
            {
                result.Code = ClientCode.APIClientCode.CouponReceive;
                result.Message = "券已被领取";
                return result;
            }
            #endregion

            //1：正常
            result.Data = new CheckRecieveALLCatCouponModel() { CodeType = 1 };

            //过滤已经发放成功的券的数量
            await FilterOptCountBySend(param.MallID, frozenEntity);

            //获取猫管家发券配置
            var catSendIdList = frozenEntity.OptCouponList.Where(x => x.OptCount > 0).Select(p => p.CatSendID).ToList();
            if (catSendIdList.Count == 0)
            {
                result.Code = ClientCode.APIClientCode.CouponReceive;
                result.Message = "券已被领取";
                return result;
            }
            var catSendCouponList = await catSendAsync.GetListByCatSendIdList(param.MallID, catSendIdList);
            //含会员领取条件的券
            var needCheckSendCouponList = catSendCouponList.Where(p => p.IsOpenCouponReceiveLimit == true && p.CouponReceiveLimit != null).ToList();
            long memberCardId = 0;
            //没有券领取限制条件，或者全部满足限制条件，直接返回成功
            if (needCheckSendCouponList.Count == 0)
            {
                return result;
            }

            //获取用户会员卡ID
            memberCardId = await GetMemberCardId(param, memberCardId);
            if (memberCardId > 0)
            {
                //是会员，但是当前还领取不了的券
                bool existsNotAppointMemberLevel = catSendCouponList.Exists(x => x.IsOpenCouponReceiveLimit && x.CouponReceiveLimit != null && x.CouponReceiveLimit.LimitType == CouponReceiveLimitType.AppointMemberLevel && !x.CouponReceiveLimit.MermberCardLevelIds.Contains(memberCardId));
                if (!existsNotAppointMemberLevel)
                {
                    //表示虽然限制会员，但是当前用户会员等级全部满足条件，所以直接返回成功
                    return result;
                }
            }

            //获取检查说明的完整描述
            result.Data.CodeMsg = await GetCheckWholeDesc(param, needCheckSendCouponList);

            //a. 用户非会员
            if (memberCardId <= 0)
            {
                //2：含会员领取条件+其他券
                //3：只有会员领取条件的券
                result.Data.CodeType = needCheckSendCouponList.Count < catSendCouponList.Count ? 2 : 3;
            }
            else //b. 用户是会员
            {
                //存在会员即可领取的券
                bool existsMember = catSendCouponList.Exists(x => x.IsOpenCouponReceiveLimit && x.CouponReceiveLimit != null && x.CouponReceiveLimit.LimitType == CouponReceiveLimitType.Member);
                //存在当前卡级满足会员领取卡级条件的券
                bool existsAppointMemberLevel = catSendCouponList.Exists(x => x.IsOpenCouponReceiveLimit && x.CouponReceiveLimit != null && x.CouponReceiveLimit.LimitType == CouponReceiveLimitType.AppointMemberLevel && x.CouponReceiveLimit.MermberCardLevelIds.Contains(memberCardId));

                //4：只有会员领取条件的券
                //5：含会员领取条件+其他券
                if (needCheckSendCouponList.Count < catSendCouponList.Count || existsMember || existsAppointMemberLevel)
                {
                    result.Data.CodeType = 5;
                }
                else
                {
                    result.Data.CodeType = 4;
                }
            }

            //含其它券
            if (result.Data.CodeType == 2 || result.Data.CodeType == 5)
            {
                result.Data.CodeMsg += "您当前账号未满足领取条件，您可以先领取其他优惠券，待在满足领取条件后领取剩余优惠券。";
            }
            else //只有会员领取条件的券
            {
                result.Data.CodeMsg += "您当前账号未满足领取条件，您可以在满足领取条件后重新领取。";
            }

            return result;
        }

        /// <summary>
        /// 过滤已经发放成功的券的数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="frozenEntity"></param>
        /// <returns></returns>
        private async Task FilterOptCountBySend(long mallID, CatOptCoupon frozenEntity)
        {
            //获取冻结数据对应的所有发券追踪信息
            List<SendCouponTrace> sendTraceList = await sendCouponTraceRep.GetListByFreezeIDAndSuccess(mallID, frozenEntity.ID);
            if (sendTraceList.Count == 0)
            {
                return;
            }

            foreach (var optCoupon in frozenEntity.OptCouponList)
            {
                optCoupon.OptCount -= sendTraceList.Count(x => x.CVRID == optCoupon.CVRID && x.PutID == optCoupon.PutID);
            }
        }

        /// <summary>
        /// 获取检查的完整描述
        /// </summary>
        /// <param name="param"></param>
        /// <param name="needCheckSendCouponList"></param>
        /// <returns></returns>
        private async Task<string> GetCheckWholeDesc(SendCatCouponParam param, List<CatSendCoupon> needCheckSendCouponList)
        {
            //会员即可领取
            List<CatSendCoupon> memberCheckSendCouponList = needCheckSendCouponList.Where(x => x.CouponReceiveLimit.LimitType == CouponReceiveLimitType.Member).ToList();
            //指定会员等级可领取
            List<CatSendCoupon> appointMemberCheckSendCouponList = needCheckSendCouponList.Where(x => x.CouponReceiveLimit.LimitType == CouponReceiveLimitType.AppointMemberLevel).ToList();

            //拼接会员即可领取描述
            string memberCheckDesc = "";
            if (memberCheckSendCouponList.Count > 0)
            {
                memberCheckDesc = string.Join("、", memberCheckSendCouponList.Select(x => x.CardVoucherRuleName)) + "，仅限会员领取";
            }

            //拼接指定会员卡级可领取描述
            string appointMemberCheckDesc = "";
            if (appointMemberCheckSendCouponList.Count > 0)
            {
                //获取商场所有会员卡级
                List<MemberCardModel> memberCardList = await GetMemberCardList(param.MallID);

                var appointMemberLookup = appointMemberCheckSendCouponList.ToLookup(x => string.Join(",", x.CouponReceiveLimit.MermberCardLevelIds.OrderBy(v => v)));
                foreach (var item in appointMemberLookup)
                {
                    //拼接会员卡级描述
                    List<MemberCardModel> memberCardByReceiveLimitList = memberCardList.Where(x => item.First().CouponReceiveLimit.MermberCardLevelIds.Contains(x.Id)).ToList();
                    string memberCardByReceiveLimitDesc = string.Join(",", memberCardByReceiveLimitList.Select(x => x.Name));

                    //拼接券模板领取限制描述
                    appointMemberCheckDesc += string.Join("、", item.ToList().Select(x => x.CardVoucherRuleName)) + "，仅限 " + memberCardByReceiveLimitDesc + " 会员领取；";
                }
                appointMemberCheckDesc = appointMemberCheckDesc.TrimEnd('；') + "。";
            }

            string wholeDesc = "";
            if (!string.IsNullOrWhiteSpace(memberCheckDesc))
            {
                wholeDesc += memberCheckDesc + "；";
            }
            if (!string.IsNullOrWhiteSpace(appointMemberCheckDesc))
            {
                wholeDesc += appointMemberCheckDesc;
            }

            return wholeDesc;
        }

        /// <summary>
        /// 获取用户会员卡ID
        /// </summary>
        /// <param name="param"></param>
        /// <param name="memberCardId"></param>
        /// <returns></returns>
        private static async Task<long> GetMemberCardId(SendCatCouponParam param, long memberCardId)
        {
            var reqMCard = new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = param.MallID,
                UserID = param.UserID,
                ISRealBonus = false
            };
            //查询用户会员卡相关信息
            var userResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(request: reqMCard);
            if (userResult != null && userResult.Code == 1 && userResult.Data != null)
            {
                memberCardId = userResult.Data.CardTypeID.HasValue ? (long)userResult.Data.CardTypeID : 0;
            }

            return memberCardId;
        }

        #region 获取指定商场的全量会员卡等级
        /// <summary>
        /// 获取会员卡等级
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MemberCardModel>> GetMemberCardList(long mallID)
        {
            List<MemberCardModel> mallCards = new List<MemberCardModel>();
            var request = new ClientUser.Service.ContractModel.MemberCardConfigRequest { MallID = mallID };
            var res = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(request);
            if (res.Code == 1)
            {
                if (res.Data != null)
                {
                    foreach (var mcc in res.Data)
                    {
                        MemberCardModel mallCard = new MemberCardModel
                        {
                            Id = mcc.ID,
                            Name = mcc.Title,
                        };
                        mallCards.Add(mallCard);
                    }
                }
            }
            return mallCards;
        }
        #endregion
        #endregion

        #region 商户投放券

        /// <summary>
        /// 商户投放券
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<PutInCouponModel>> PutInCoupon(PutInCouponParam param)
        {
            var result = new APIResponse<PutInCouponModel>();
            var returnModel = new PutInCouponModel();
            try
            {
                CheckParam(param);
                //判断是否重复数据
                bool isExists = await CheckIsExist(param);
                if (isExists)//如果存在重复，就修改库存和其他数据
                {
                    var exisitCatSendCoupon = await GetExistCatSendCoupon(param);
                    if (exisitCatSendCoupon.PICMID <= 0)
                        throw new McException(ClientCode.APIClientCode.DataError, ClientCode.APIClientCode.CatSendCouponPCMIDError.GetDesc());

                    //设置增加或减少库存数据,不是增加或减少后的库存,同时修改每人最多，每人每天最多，覆盖老的数据
                    var tmpEPEDMaxGet = exisitCatSendCoupon.EPEDMaxGet;
                    var tmpEPMaxGet = exisitCatSendCoupon.EPMaxGet;
                    exisitCatSendCoupon.StoreCount = param.OptCoupon.StoreCount;
                    exisitCatSendCoupon.EPEDMaxGet = param.OptCoupon.EPEDMaxGet;
                    exisitCatSendCoupon.EPMaxGet = param.OptCoupon.EPMaxGet;
                    //调用卡券系统都放接口添加库存等数据
                    var updateResponse = await PutInCoupon(param, exisitCatSendCoupon, isNew: false);
                    var isupdatePutInSuccess = updateResponse.Item1;
                    if (!isupdatePutInSuccess)//失败直接返回错误
                        return CreateError(result, ClientCode.APIClientCode.CardVouncherPutInError, message: updateResponse.Item2);

                    //成功后，修改猫管家投放
                    var modifyEn = await catPutMRepAsync.ModifyManage(mallId: param.MallID, picmid: exisitCatSendCoupon.PICMID, storeCount: param.OptCoupon.StoreCount);
                    if (modifyEn != null)//投放成功就添加投放记录
                    {
                        //增加投放操作记录
                        await AddOpeartionRecord(exisitCatSendCoupon, CatOperatorType.AddDelivery, param.OptCoupon.StoreCount, param);

                        if (tmpEPEDMaxGet != exisitCatSendCoupon.EPEDMaxGet)//修改了每人每天最多领取
                        {
                            var isSuccess = await catSendAsync.UpdateEPedMaxGet(id: exisitCatSendCoupon.ID, maxGet: param.OptCoupon.EPEDMaxGet);
                            if (isSuccess)
                            {
                                //增加操作记录
                                await AddOpeartionRecord(exisitCatSendCoupon, CatOperatorType.UpdateEPEDMax, param.OptCoupon.EPEDMaxGet, param);
                            }
                        }

                        if (tmpEPMaxGet != exisitCatSendCoupon.EPMaxGet)//修改了每人最多领取
                        {
                            var isSuccess = await catSendAsync.UpdateEPMaxGet(id: exisitCatSendCoupon.ID, maxGet: param.OptCoupon.EPMaxGet);
                            if (isSuccess)
                            {
                                //增加操作记录
                                await AddOpeartionRecord(exisitCatSendCoupon, CatOperatorType.UpdateEPMax, param.OptCoupon.EPMaxGet, param);
                            }
                        }
                    }
                    else//投放不成功，回滚卡券系统投放
                    {
                        await AddOpeartionRecord(exisitCatSendCoupon, CatOperatorType.ReduceDelivery, 0 - param.OptCoupon.StoreCount, param);

                        exisitCatSendCoupon.StoreCount = 0 - param.OptCoupon.StoreCount;
                        var rollbackResponse = await PutInCoupon(param, exisitCatSendCoupon, isNew: false);
                        var isRollbackPutInSuccess = updateResponse.Item1;
                        if (!isRollbackPutInSuccess)//回滚失败直接返回错误
                            return CreateError(result, ClientCode.APIClientCode.CatSendCouponRollbackError, message: updateResponse.Item2);
                        //回滚成功，整个操作还是失败的
                        return CreateError(result, ClientCode.APIClientCode.Failure, ClientCode.APIClientCode.CardVoucherRollbackSuccess.GetDesc());
                    }

                    returnModel.PutInID = exisitCatSendCoupon.PICMID;
                    returnModel.CatPutInID = modifyEn.ID;
                    result.Data = returnModel;
                    return result;
                }
                //先保存主动发券数据，调用卡券系统的接口进行投放需要一个ThirdPartyID就是新添加的主动发券数据的ID
                var catSendCoupon = await CreateCatSendCouponEntity(param);

                //调用卡券系统接口投放数据
                var response = await PutInCoupon(param, catSendCoupon);
                //如果投放失败，就直接返回失败
                var isPutInCouponSuccess = response.Item1;
                if (!isPutInCouponSuccess)
                    return CreateError(result, ClientCode.APIClientCode.CardVouncherPutInError, message: response.Item2);

                //投放成功之后
                // 获取接口返回数据
                var putInResultData = response.Item3.First();
                var putInId = putInResultData.Value.PutInID;
                var cardVoucherRuleID = putInResultData.Value.CardVoucherRuleID;
                //库存
                var couponStore = catSendCoupon != null ? catSendCoupon.StoreCount : 0;
                // 保存主动发券对象数据
                //修改主动发券数据的投放Id putId
                await catSendAsync.UpdatePutID(Convert.ToInt64(putInResultData.Key), putInId);
                //增加猫管家投放记录
                var catPutInManage = await AddCatPutInManage(catSendCoupon, param.MallID, putInId, cardVoucherRuleID, couponStore);
                //增加操作记录
                await AddOpeartionRecord(catSendCoupon, CatOperatorType.InitDelivery, couponStore, param);

                returnModel.PutInID = putInId;
                returnModel.CatPutInID = catPutInManage.ID;
                result.Data = returnModel;
                return result;
            }
            catch (McException ex)
            {
                return CreateError(result, ex.Code, ex.Message);
            }
            catch (Exception ex)
            {
                return CreateError(result, ClientCode.APIClientCode.Failure, ex.Message);
            }
        }

        /// <summary>
        /// 新增操作记录
        /// </summary>
        /// <param name="entity">对象</param>
        /// <param name="opType">操作类型</param>
        /// <param name="opTotal">操作数量</param>
        /// <returns></returns>
        private async Task AddOpeartionRecord(CatSendCoupon entity, CatOperatorType opType, int opTotal, PutInCouponParam param)
        {
            var operationRecordModel = new CatOperationRecord
            {
                CatSendID = entity.ID,
                CardVoucherRuleID = entity.CardVoucherRuleID,
                CardVoucherRuleName = entity.CardVoucherRuleName,
                CardVoucherRuleNO = entity.CardVoucherRuleNO,
                MallID = entity.MallID,
                OperatorID = param.OperateUserId,
                OperatorName = param.OperateUserName,
                OperatorTotal = opTotal,
                OperatorType = opType,
                OperatTime = DateTime.Now,
                Verification = entity.Verification,
                VerificationName = entity.Verification == VerificationType.MallVerification ? (string.Join(",", entity.JoinMallUserIDList.Select(o => o.UName).ToList())) : entity.JoinShop.Name
            };
            await catOperationAsync.Insert_Async(operationRecordModel);
        }

        private async Task<CatPutInCouponManage> AddCatPutInManage(CatSendCoupon catSendCoupon, long mallId, long putInId, long cardVoucherRuleID, int couponStore)
        {
            var catPutManage = new CatPutInCouponManage
            {
                CardVoucherRuleID = cardVoucherRuleID,
                MallID = mallId,
                PICMID = putInId,
                StoreCount = couponStore,
                StoreOverCount = couponStore
            };
            await catPutMRepAsync.Insert_Async(catPutManage);
            return catPutManage;
        }

        private void CheckParam(PutInCouponParam param)
        {
            if (param == null)
            {
                throw new McException(ClientCode.APIClientCode.ParamError, ClientCode.APIClientCode.ParamIsNull.GetDesc());
            }
            if (param.MallID <= 0)
            {
                throw new McException(ClientCode.APIClientCode.ParamError, ClientCode.APIClientCode.MallIdError.GetDesc());
            }
            if (param.JoinShopId <= 0)
            {
                throw new McException(ClientCode.APIClientCode.ParamError, ClientCode.APIClientCode.JoinShopError.GetDesc());
            }
            if (param.OptCoupon == null || param.OptCoupon.CardVoucherRuleID <= 0)
            {
                throw new McException(ClientCode.APIClientCode.ParamError, ClientCode.APIClientCode.CardVoucherRuleError.GetDesc());
            }
            if (param.OptCoupon.StoreCount <= 0)
            {
                throw new McException(ClientCode.APIClientCode.ParamError, ClientCode.APIClientCode.CardVoucherStoreCountError.GetDesc());
            }

            if (param.OptCoupon.StoreCount > 999999999)
            {
                throw new McException(ClientCode.APIClientCode.ParamError, ClientCode.APIClientCode.CardVoucherStoreCountBig.GetDesc());
            }
            if (param.OptCoupon.EPMaxGet < 0)
            {
                throw new McException(ClientCode.APIClientCode.ParamError, ClientCode.APIClientCode.CardVoucherEPMaxError.GetDesc());
            }
        }

        private async Task<bool> CheckIsExist(PutInCouponParam param)
        {
            bool isExists = await catSendAsync.IsExists(id: 0, mid: param.MallID, cvid: param.OptCoupon.CardVoucherRuleID, type: param.Verification, joinShopList: new List<Entity.JoinShop>() { new Entity.JoinShop() { ID = param.JoinShopId } }, joinMallUserList: null, attributeType: param.AttributeType);
            return isExists;
        }

        private async Task<CatSendCoupon> GetExistCatSendCoupon(PutInCouponParam param)
        {
            var catList = await catSendAsync.GetListByCVRIDListShopIDList(mallId: param.MallID, cvrIDList: new List<long>() { param.OptCoupon.CardVoucherRuleID }, joinShopList: new List<Entity.JoinShop>() { new Entity.JoinShop() { ID = param.JoinShopId } }, attributeType: param.AttributeType);
            if (catList != null && catList.Count > 0)
            {
                return catList.First();
            }
            throw new McException(ClientCode.APIClientCode.DataError, ClientCode.APIClientCode.CatSendCouponDataError.GetDesc());
        }

        private async Task<CatSendCoupon> CreateCatSendCouponEntity(PutInCouponParam param)
        {
            var cvrList = cvrService.GetListByMallIDAndIDs(param.MallID, new List<long>() { param.OptCoupon.CardVoucherRuleID });
            if (cvrList == null | cvrList.Count <= 0)
                throw new McException(ClientCode.APIClientCode.DataError, string.Format(ClientCode.APIClientCode.CardVoucherRuleIDDataError.GetDesc(), param.OptCoupon.CardVoucherRuleID));
            var cvr = cvrList.First();
            var shop = await shopAsync.Get(param.JoinShopId);
            if (shop == null)
                throw new McException(ClientCode.APIClientCode.DataError, string.Format(ClientCode.APIClientCode.ShopDataError.GetDesc(), param.JoinShopId));

            var catSendCoupon = new CatSendCoupon
            {
                AttributeType = param.AttributeType,
                CardVoucherRuleID = param.OptCoupon.CardVoucherRuleID,
                CardVoucherRuleName = cvr.Name,
                CardVoucherRuleNO = cvr.RuleNo,
                EPMaxGet = param.OptCoupon.EPMaxGet,
                EPEDMaxGet = param.OptCoupon.EPEDMaxGet,
                JoinShop = new Entity.JoinShop() { ID = shop.ID, Name = shop.Name, Logo = shop.Logo },
                LastUpdateTime = DateTime.Now,
                MallID = param.MallID,
                OperatorID = param.OperateUserId,
                OperatorName = param.OperateUserName,
                StoreCount = param.OptCoupon.StoreCount,
                Type = (Mc.CatCoupon.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CatCoupon.Enum.CardVoucherType), ((int)cvr.Type).ToString()),
                ShopId = param.ShopId,
                Verification = param.Verification
            };
            await catSendAsync.Insert_Async(catSendCoupon);
            return catSendCoupon;
        }

        private async Task<Tuple<bool, string, Dictionary<string, PutInEntity>>> PutInCoupon(PutInCouponParam param, CatSendCoupon catSendCoupon, bool isNew = true)
        {
            var request = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
            {
                MallID = param.MallID,
                UserID = param.OperateUserId,
                UserName = param.OperateUserName,
                ShopID = param.ShopId
            };
            var addCoupon = CouponV2PutIn(new List<CatSendCoupon>() { catSendCoupon });
            if (isNew)
            {
                request.AddPutInCoupon = addCoupon;
            }
            else
            {
                request.UpdatePutInCoupon = addCoupon;
            }

            var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(request);
            //不是新增不需要判断response.Data.ItemResult.Count > 0
            if (response.Code == Coupon.API.ClientCode.APIClientCode.Success && response.Data != null && string.IsNullOrEmpty(response.Data.FailKey) && ((isNew && response.Data.ItemResult.Count > 0) || !isNew))
            {
                return new Tuple<bool, string, Dictionary<string, PutInEntity>>(true, "", response.Data.ItemResult);
            }
            return new Tuple<bool, string, Dictionary<string, PutInEntity>>(false, response.Message, null);
        }

        private List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> CouponV2PutIn(List<CatSendCoupon> couponList)
        {
            var list = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity>();
            Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity putInEn;
            foreach (var item in couponList)
            {
                putInEn = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity
                {
                    ID = item.PICMID,//新增时候为0，修改时候非0
                    CardVoucherRuleID = item.CardVoucherRuleID,
                    EPMaxGet = item.EPMaxGet,
                    EPEDMaxGet = item.EPEDMaxGet,
                    IsEPEDMaxGetInfinite = (item.EPEDMaxGet > 0) ? false : true,
                    IsEDMaxGetInfinite = true,
                    IsEPMaxGetInfinite = (item.EPMaxGet > 0) ? false : true,
                    PutInChannelID = 7,
                    StoreCount = item.StoreCount,
                    ThirdPartyID = item.ID
                };
                if (item.JoinMallUserIDList != null && item.JoinMallUserIDList.Count > 0)
                {
                    putInEn.ThirdPartyName = "商场";
                }
                else
                {
                    putInEn.ThirdPartyName = item.JoinShop.Name + item.AttributeType.Description();
                }
                putInEn.Type = (Mc.CouponCenter.Enum.CardVoucherType)System.Enum.Parse(typeof(Mc.CouponCenter.Enum.CardVoucherType), ((int)item.Type).ToString());
                list.Add(putInEn);
            }
            return list;
        }

        private APIResponse<PutInCouponModel> CreateError(APIResponse<PutInCouponModel> response, ClientCode.APIClientCode code, string message = "")
        {
            response.Code = code;
            response.Message = code.GetDesc() + ":" + message;
            return response;
        }

        #endregion
    }
}
