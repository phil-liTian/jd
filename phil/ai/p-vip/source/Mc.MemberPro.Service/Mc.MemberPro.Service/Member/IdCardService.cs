using ApiStore.Api;
using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.MemberPro.Service.Repository;
using Mc.MemberPro.Service.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Service
{
    /// <summary>
    /// 身份证Service
    /// </summary>
    public class IdCardService
    {
        #region 初始化
        private readonly IdCardAppConfigRepo idCardAppConfigRepo;
        private readonly IdCardRecordRepo idCardRecordRepo;
        private readonly IdCardFailRecordRepo idCardFailRecordRepo;

        public IdCardService(IdCardAppConfigRepo idCardAppConfigRepo, IdCardRecordRepo idCardRecordRepo, IdCardFailRecordRepo idCardFailRecordRepo)
        {
            this.idCardAppConfigRepo = idCardAppConfigRepo;
            this.idCardRecordRepo = idCardRecordRepo;
            this.idCardFailRecordRepo = idCardFailRecordRepo;
        }
        #endregion

        /// <summary>
        /// 身份证认证
        /// </summary>
        public async Task<ResponseModel<CheckIdCardAuthenticationModel>> CheckIdCardAuthentication(CheckIdCardAuthenticationRequest request, int idCardAuthen_PerUserCount, int idCardAuthen_PerDayMallCount)
        {
            var res = new ResponseModel<CheckIdCardAuthenticationModel>();
            res.Code = CodeEnum.Fail.GetValue();

            try
            {
                request.IDNumber = request.IDNumber.Trim();
                request.RealName = request.RealName.Trim();

                if (request.MallID <= 0)
                {
                    throw new Exception(string.Format("参数有误，mallID：{0}", request.MallID));
                }
                if (string.IsNullOrWhiteSpace(request.IDNumber))
                {
                    throw new Exception("参数有误，身份证号不能为空");
                }
                if (string.IsNullOrWhiteSpace(request.RealName))
                {
                    throw new Exception("参数有误，真实姓名不能为空");
                }
                if (request.UserID <= 0)
                {
                    throw new Exception(string.Format("参数有误，userID：{0}", request.UserID));
                }
                if (!CommonHelper.CheckIDCard(request.IDNumber))
                {
                    throw new Exception(string.Format("身份证号无效：{0}", request.IDNumber));
                }
                if (!CommonHelper.CheckRealName(request.RealName))
                {
                    throw new Exception(string.Format("真实姓名格式无效：{0}", request.RealName));
                }


                //查已有认证记录
                var historyTuple = await CheckHistory(request.IDNumber, request.RealName);
                IdCardDetails idCardDetailsModel = null;
                if (historyTuple.Item3 != null)
                {
                    idCardDetailsModel = Mc.Util.ModelConverter.ConvertObject<Entity.IdCardDetails, IdCardDetails>(historyTuple.Item3);
                }

                if (historyTuple.Item2)//认证过的
                {
                    res.Code = CodeEnum.Success.GetValue();
                    res.Data = new CheckIdCardAuthenticationModel()
                    {
                        PassAuthentication = historyTuple.Item1,
                        IsFromCache = true,
                        IdCardDetails = idCardDetailsModel
                    };
                    if (!res.Data.PassAuthentication)
                    {
                        res.Code = CodeEnum.Fail.GetValue();
                        res.Message = "认证不通过";
                    }
                }
                else
                {
                    //调用认证服务
                    await ValidAuthenticationTimes(request.MallID, request.UserID, idCardAuthen_PerUserCount, idCardAuthen_PerDayMallCount);

                    //var flagTuple = await CheckIdCardAuthentication3rd(request);
                    res = await CheckIdCardByMallcoo3rd(request);
                }
            }
            catch (IdCardAuthenTimesException ex)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = ex.Message;
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = ex.Message;
            }

            return res;
        }

        /// <summary>
        /// 查历史认证记录
        /// </summary>
        private async Task<Tuple<bool, bool, Entity.IdCardDetails>> CheckHistory(string IDNumber, string realName)
        {
            var isPass = false;
            var isFromCache = false;
            Entity.IdCardDetails idCardDetails = null;

            //查通过记录
            var model = await idCardRecordRepo.GetAsync(t => t.IDNumber == IDNumber && t.Del == false);
            if (model != null)//认证通过的不再调第三方接口
            {
                isPass = model.RealName == realName;
                isFromCache = true;
                idCardDetails = model.IdCardDetails;
            }
            else
            {//查不通过记录
                //code为-100是未调用第三方认证服务的失败情况，可能是未配置认证账号等情况，忽略此错误
                var has = await idCardFailRecordRepo.ExistsAsync(t => t.IDNumber == IDNumber && t.RealName == realName && t.Del == false && t.ErrorCode != -100
                && t.IsUnknowError == false && t.CreateTime <= DateTime.Now.AddMinutes(-10));
                if (has)//相同信息已认证过的不再调第三方接口
                {
                    isPass = false;
                    isFromCache = true;
                }
            }
            return new Tuple<bool, bool, Entity.IdCardDetails>(isPass, isFromCache, idCardDetails);
        }

        /// <summary>
        /// 检查认证次数
        /// </summary>
        private async Task ValidAuthenticationTimes(long mallID, long userID, int idCardAuthen_PerUserCount, int idCardAuthen_PerDayMallCount)
        {
            var userCount = await idCardFailRecordRepo.CountAsync(t => t.UserID == userID && t.Del == false && t.ErrorCode != -100 && t.IsUnknowError == false);
            if (userCount >= idCardAuthen_PerUserCount)
            {
                var code = 101;
                throw new IdCardAuthenTimesException(code, string.Format("错误代码：{0}，说明：{1}", code, "认证失败，认证次数过多"));
            }

            var mallCount = await idCardFailRecordRepo.CountAsync(t => t.MallID == mallID && t.Del == false && t.CreateTime >= DateTime.Today && t.ErrorCode != -100 && t.IsUnknowError == false);
            if (mallCount >= idCardAuthen_PerDayMallCount)
            {
                var code = 102;
                throw new IdCardAuthenTimesException(code, string.Format("错误代码：{0}，说明：{1}", code, "认证失败，认证次数过多"));
            }
        }

        #region mallcoo 3rd身份认证接口
        private async Task<ResponseModel<CheckIdCardAuthenticationModel>> CheckIdCardByMallcoo3rd(CheckIdCardAuthenticationRequest request)
        {
            var res = new ResponseModel<CheckIdCardAuthenticationModel>();

            //认证
            var now = DateTime.Now;
            try
            {
                var isPassed = false;
                var result = MallCardHelper.MallCardOutSideHelper.CheckIdCard(new MVip.Contract.Param.CheckIdCardParam()
                {
                    MallID = request.MallID,
                    IdCard = request.IDNumber,
                    Name = request.RealName
                });
                IdCardDetails idCardDetailsModel = null;
                Entity.IdCardDetails idcardDetail = null;
                isPassed = (result.Code == 1 && result.Data != null && result.Data.error_code == 0);
                if (isPassed && result.Data.result?.details != null)
                {
                    idCardDetailsModel = Mc.Util.ModelConverter.ConvertObject<MVip.Contract.Model.CheckIdCardDetails, IdCardDetails>(result.Data.result.details);
                    idcardDetail = Mc.Util.ModelConverter.ConvertObject<MVip.Contract.Model.CheckIdCardDetails, Entity.IdCardDetails>(result.Data.result.details);
                }
                res.Data = new CheckIdCardAuthenticationModel()
                {
                    IsFromCache = false,
                    PassAuthentication = isPassed,
                    IdCardDetails = idCardDetailsModel
                };
                res.Code = isPassed ? CodeEnum.Success.GetValue() : CodeEnum.Fail.GetValue();
                res.Message = result.Message;

                //保存认证记录
                if (isPassed)
                {
                    var record = new Entity.IdCardRecord()
                    {
                        MallID = request.MallID,
                        IDNumber = request.IDNumber,
                        RealName = request.RealName,
                        RecordTime = now,
                        CreateTime = now,
                        UpdateTime = now,
                        IdCardDetails = idcardDetail
                    };
                    await idCardRecordRepo.InsertAsync(record);
                }
                else
                {
                    var errorCode = result.Code == -100 ? result.Code : (result.Data?.error_code ?? 0);//code为-100未调用第三方认证服务
                    var errorReason = result.Code == -100 ? result.Message : result.Data?.reason;
                    var messageExt = string.Format("3rd result,code:{0},message:{1}", result.Code, result.Message);

                    res.Code = errorCode;
                    res.Message = errorReason;

                    var failRecord = new Entity.IdCardFailRecord()
                    {
                        MallID = request.MallID,
                        UserID = request.UserID,
                        IDNumber = request.IDNumber,
                        RealName = request.RealName,
                        ErrorCode = errorCode,
                        ErrorReason = result.Data?.reason,
                        MessageExt = messageExt,
                        CreateTime = now,
                        UpdateTime = now,
                    };
                    await idCardFailRecordRepo.InsertAsync(failRecord);
                }
            }
            catch (Exception ex)
            {
                var failRecord = new Entity.IdCardFailRecord()
                {
                    MallID = request.MallID,
                    UserID = request.UserID,
                    IDNumber = request.IDNumber,
                    RealName = request.RealName,
                    ErrorCode = 0,
                    ErrorReason = ex.ToString(),
                    IsUnknowError = true,
                    CreateTime = now,
                    UpdateTime = now,
                };
                await idCardFailRecordRepo.InsertAsync(failRecord);
                res.Code = CodeEnum.Error.GetValue();
                res.Message = ex.Message;
            }

            return res;
        }
        #endregion
    }
}
