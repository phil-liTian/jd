using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Entity;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Coupon
{
    /// <summary>
    /// 券码相关操作服务-券相关接口很多访问
    /// </summary>
    public class CouponCodeService
    {
        #region 初始化

        /// <summary>
        /// 券撤销核销--异步仓储
        /// </summary>
        private CouponCancelUseRepositoryAsync ccuRepAsync
        {
            get { return RepositoryContainer.Resolve<CouponCancelUseRepositoryAsync>(); }
        }

        /// <summary>
        /// 开放平台关联用户信息-异步仓储
        /// </summary>
        private static OpenUserRepositoryAsync ouRepAsync
        {
            get { return RepositoryContainer.Resolve<OpenUserRepositoryAsync>(); }
        }

        /// <summary>
        /// 第三方开发者商户编号--异步仓储
        /// </summary>
        private ThirdPartyShopCodeRepositoryAsync tpscRepAsync
        {
            get { return RepositoryContainer.Resolve<ThirdPartyShopCodeRepositoryAsync>(); }
        }

        /// <summary>
        /// 商户信息-异步仓储
        /// </summary>
        private ShopRepositoryReaderAsync shopRepRedAsync => RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();

        #endregion

        #region 核销撤销接口（V1，有用户信息）

        /// <summary>
        /// 核销撤销接口 1年没有访问量
        /// </summary>
        /// <param name="param">接口参数</param>
        /// <param name="basicInfo">基础信息</param>
        /// <returns></returns>
        public async Task<APIResponse<CancelUseModel>> CancelUse(CancelUseParam param, CheckAPIAuthority basicInfo)
        {
            var result = new APIResponse<CancelUseModel>();
            if (param.CouponInfoList == null || param.CouponInfoList.Count == 0)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //存储返回结果的集合
            var outList = new List<CancelUse_Out>();

            #region 验证本批数据内部是否有重复数据

            //判断是否有重复的VCode
            var RepeatList = param.CouponInfoList.Where((x, i) => param.CouponInfoList.FindIndex(z => z.VCode == x.VCode) == i).ToList();
            if (RepeatList == null || param.CouponInfoList.Count != param.CouponInfoList.Count)
            {
                result.Code = (int)ClientCode.RepeatVCode;
                result.Message = ClientCode.RepeatVCode.Description();
                return result;
            }
            RepeatList = null;
            //判断是否有重复的TraceID
            RepeatList = param.CouponInfoList.Where((x, i) => param.CouponInfoList.FindIndex(p => p.TraceID == x.TraceID) == i).ToList();
            if (RepeatList == null || param.CouponInfoList.Count != param.CouponInfoList.Count)
            {
                result.Code = (int)ClientCode.RepeatTraceID;
                result.Message = ClientCode.RepeatTraceID.Description();
                return result;
            }

            #endregion

            //var api_CancelUse_InList = new List<Mc.CardVoucher.ContractModel.DTO.OpenAPI.CancelUse_In>();
            var api_CancelUse_InList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
            #region 初步验证传入数据的完整性

            foreach (var item in param.CouponInfoList)
            {
                #region 验证用户身份信息是否传入

                if (string.IsNullOrWhiteSpace(item.OpenUserID) && string.IsNullOrWhiteSpace(item.MallCardNo) && string.IsNullOrWhiteSpace(item.Mobile))
                {
                    outList.Add(new CancelUse_Out()
                    {
                        IsSuccess = false,
                        Code = (int)ClientCode.ParamsError,
                        Msg = ClientCode.ParamsError.Description(),
                        TraceID = item.TraceID,
                        VCode = item.VCode
                    });
                    continue;
                }

                //用户ID
                long userID = 0;

                #region 验证开放平台用户ID

                if (!string.IsNullOrWhiteSpace(item.OpenUserID))
                {
                    //获取用户
                    var openUser = await ouRepAsync.GetByOpenUserID(item.OpenUserID);

                    #region 验证用户ID的正确性

                    if (openUser == null || openUser.DeveloperInfoID != basicInfo.DevID || openUser.Type != Enum.UserType.SP_Lapp)
                    {
                        outList.Add(new CancelUse_Out()
                        {
                            IsSuccess = false,
                            OpenUserID = item.OpenUserID,
                            MallCardNo = item.MallCardNo,
                            Mobile = item.Mobile,
                            Code = (int)ClientCode.UserIsNull,
                            Msg = ClientCode.UserIsNull.Description(),
                            TraceID = item.TraceID,
                            VCode = item.VCode
                        });
                        continue;
                    }

                    #endregion

                    userID = openUser.UserID;
                }

                #endregion

                #region 验证手机号码

                if (!string.IsNullOrWhiteSpace(item.Mobile) && userID == 0)
                {
                    //获取用户信息
                    var checkUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { MallID = basicInfo.MallID, Mobile = item.Mobile });
                    if (checkUser == null || checkUser.Code != 1)
                    {
                        outList.Add(new CancelUse_Out()
                        {
                            IsSuccess = false,
                            OpenUserID = item.OpenUserID,
                            MallCardNo = item.MallCardNo,
                            Mobile = item.Mobile,
                            Code = (int)ClientCode.UserIsNull,
                            Msg = ClientCode.UserIsNull.Description(),
                            TraceID = item.TraceID,
                            VCode = item.VCode
                        });
                        continue;
                    }

                    userID = checkUser.Data.ID;
                }

                #endregion

                #region 验证会员卡号

                if (!string.IsNullOrWhiteSpace(item.MallCardNo) && userID == 0)
                {
                    //获取用户信息
                    var checkUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new ClientUser.Service.ContractModel.GetUserBatchRequest() { GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>() { new ClientUser.Service.ContractModel.GetUserBatchModel() { MallID = basicInfo.MallID, ParaType = 3, ParaValue = item.MallCardNo, RefID = item.MallCardNo } } });

                    if (checkUser == null || checkUser.Code != 1 || checkUser.Data.UserBatchDic.Count != 1 || !checkUser.Data.UserBatchDic.ContainsKey(item.MallCardNo))
                    {
                        outList.Add(new CancelUse_Out()
                        {
                            IsSuccess = false,
                            OpenUserID = item.OpenUserID,
                            MallCardNo = item.MallCardNo,
                            Mobile = item.Mobile,
                            Code = (int)ClientCode.UserIsNull,
                            Msg = ClientCode.UserIsNull.Description(),
                            TraceID = item.TraceID,
                            VCode = item.VCode
                        });
                        continue;
                    }
                    userID = checkUser.Data.UserBatchDic[item.MallCardNo].UserID;
                }

                #endregion

                if (userID == 0)
                {
                    outList.Add(new CancelUse_Out()
                    {
                        IsSuccess = false,
                        OpenUserID = item.OpenUserID,
                        MallCardNo = item.MallCardNo,
                        Mobile = item.Mobile,
                        Code = (int)ClientCode.UserIsNull,
                        Msg = ClientCode.UserIsNull.Description(),
                        TraceID = item.TraceID,
                        VCode = item.VCode
                    });
                    continue;
                }

                #endregion

                #region 验证券码是否传入

                if (string.IsNullOrWhiteSpace(item.VCode))
                {
                    outList.Add(new CancelUse_Out()
                    {
                        IsSuccess = false,
                        OpenUserID = item.OpenUserID,
                        MallCardNo = item.MallCardNo,
                        Mobile = item.Mobile,
                        Code = (int)ClientCode.VCodeError,
                        Msg = ClientCode.VCodeError.Description(),
                        TraceID = item.TraceID
                    });
                    continue;
                }

                #endregion

                #region 验证追踪ID是否传入

                if (string.IsNullOrWhiteSpace(item.TraceID))
                {
                    outList.Add(new CancelUse_Out()
                    {
                        IsSuccess = false,
                        OpenUserID = item.OpenUserID,
                        MallCardNo = item.MallCardNo,
                        Mobile = item.Mobile,
                        Code = (int)ClientCode.TraceIDNotEmpty,
                        Msg = ClientCode.TraceIDNotEmpty.Description(),
                        VCode = item.VCode
                    });
                    continue;
                }

                #endregion

                //查询是否已经提交过相同的数据
                var cancelUse = await ccuRepAsync.Get(basicInfo.AppID, item.TraceID);

                #region 追踪ID唯一性验证

                if (cancelUse != null && cancelUse.IsSuccess && cancelUse.VCode == item.VCode)
                {
                    outList.Add(new CancelUse_Out()
                    {
                        IsSuccess = true,
                        OpenUserID = item.OpenUserID,
                        MallCardNo = item.MallCardNo,
                        Mobile = item.Mobile,
                        Code = (int)ClientCode.RepeatSubmit,
                        Msg = ClientCode.RepeatSubmit.Description(),
                        TraceID = item.TraceID,
                        VCode = item.VCode
                    });
                    continue;
                }

                if (cancelUse != null && cancelUse.VCode != item.VCode)
                {
                    outList.Add(new CancelUse_Out()
                    {
                        IsSuccess = false,
                        OpenUserID = item.OpenUserID,
                        MallCardNo = item.MallCardNo,
                        Mobile = item.Mobile,
                        Code = (int)ClientCode.RepeatSubmit,
                        Msg = "【追踪ID】已经在其它券码撤销核销时使用过",
                        TraceID = item.TraceID,
                        VCode = item.VCode
                    });
                    continue;
                }

                #endregion

                //api_CancelUse_InList.Add(new CardVoucher.ContractModel.DTO.OpenAPI.CancelUse_In()
                api_CancelUse_InList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam()
                {
                    MallID = basicInfo.MallID,
                    UserID = userID,
                    VCode = item.VCode
                });
            }

            #endregion

            //判断是否存在正常的数据
            if (api_CancelUse_InList.Count == 0)
            {
                result.Code = (int)ClientCode.Success;
                result.Message = ClientCode.Success.Description();
                result.Data = new CancelUseModel() { CouponInfoList = outList };
                return result;
            }

            //Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi()

            //var apiParam = new CardVoucher.ContractModel.DTO.OpenAPI.CancelUseParam();
            //apiParam.ChangePeople = basicInfo.DevName;
            //apiParam.ChangePeopleID = basicInfo.DevID;
            //apiParam.ChangePlatform = (Mc.CardVoucher.Enum.CouponChangePlatform)param.ChangePlatform;
            //apiParam.CouponInfoList = api_CancelUse_InList;
            //var apiResult = await Mc.CardVoucher.Service.Client.CouponOpenAPIClient.GetInstance.CancelUse(apiParam);

            var apiParam = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.CancelUseParam();
            apiParam.ChangePeople = basicInfo.DevName;
            apiParam.ChangePeopleID = basicInfo.DevID;
            apiParam.ChangePlatform = (Mc.CouponCenter.Enum.CouponChangePlatformV2)param.ChangePlatform;
            apiParam.CouponInfoList = api_CancelUse_InList;
            var apiResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelUse_OP(apiParam);

            if (apiResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && apiResult.Data != null)
            {
                #region 生成返回结果并新增结果记录数据

                var entityList = new List<Entity.CouponCancelUse>();

                foreach (var item in apiResult.Data.CouponInfoList)
                {
                    //var entity = param.CouponInfoList.Where(x => x.VCode == item.VCode).ToList()[0];
                    var entity = param.CouponInfoList.FirstOrDefault(x => x.VCode.Contains(item.VCode) || item.VCode.Contains(x.VCode));
                    //把操作结果加入返回结果集合
                    outList.Add(new CancelUse_Out()
                    {
                        IsSuccess = item.IsSuccess,
                        Msg = item.Msg,
                        OpenUserID = entity.OpenUserID,
                        Mobile = entity.Mobile,
                        MallCardNo = entity.MallCardNo,
                        VCode = item.VCode,
                        Code = item.IsSuccess ? 1 : 0,
                        TraceID = entity.TraceID
                    });

                    entityList.Add(new Entity.CouponCancelUse()
                    {
                        AppID = basicInfo.AppID,
                        CancelUseTraceID = entity.TraceID,
                        IsSuccess = item.IsSuccess,
                        ErrorDesc = item.Msg,
                        LogTraceID = basicInfo.Mc_LogTraceID,
                        MallID = basicInfo.MallID,
                        VCode = item.VCode,
                        SuccessTime = item.IsSuccess ? DateTime.Now : DateTime.MinValue,
                    });
                }

                await ccuRepAsync.AddList(entityList);

                result.Code = (int)ClientCode.Success;
                result.Message = ClientCode.Success.Description();
                result.Data = new CancelUseModel() { CouponInfoList = outList };

                #endregion
            }
            else
            {
                result.Code = (int)apiResult.Code;
                result.Message = apiResult.Message;
                result.Data = null;
            }

            return result;
        }

        #endregion

        #region 核销撤销接口V2（无用户信息）

        /// <summary>
        /// 核销撤销接口 单日1940
        /// </summary>
        /// <param name="param">接口参数</param>
        /// <param name="basicInfo">基础信息</param>
        /// <returns></returns>
        public async Task<APIResponse<ContractModel.DTO.API.V2.Coupon.CancelUseModel>> CancelUseV2(ContractModel.DTO.API.V2.Coupon.CancelUseParam param
            , CheckAPIAuthority basicInfo)
        {
            var result = new APIResponse<ContractModel.DTO.API.V2.Coupon.CancelUseModel>();
            #region 基础参数验证
            if (param.CouponInfoList == null || param.CouponInfoList.Count == 0)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }

            //存储返回结果的集合
            var outList = new List<ContractModel.DTO.API.V2.Coupon.CancelUse_Out>();

            #region 验证本批数据内部是否有重复数据
            //判断是否有重复的VCode
            var RepeatList = param.CouponInfoList.Where((x, i) => param.CouponInfoList.FindIndex(z => z.VCode == x.VCode) == i).ToList();
            if (RepeatList == null || param.CouponInfoList.Count != param.CouponInfoList.Count)
            {
                result.Code = (int)ClientCode.RepeatVCode;
                result.Message = ClientCode.RepeatVCode.Description();
                return result;
            }
            RepeatList = null;
            //判断是否有重复的TraceID
            RepeatList = param.CouponInfoList.Where((x, i) => param.CouponInfoList.FindIndex(p => p.TraceID == x.TraceID) == i).ToList();
            if (RepeatList == null || param.CouponInfoList.Count != param.CouponInfoList.Count)
            {
                result.Code = (int)ClientCode.RepeatTraceID;
                result.Message = ClientCode.RepeatTraceID.Description();
                return result;
            }
            #endregion
            #endregion

            var api_CancelUse_InList = new List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
            #region 初步验证传入数据的完整性

            foreach (var item in param.CouponInfoList)
            {
                #region 验证券码是否传入
                if (string.IsNullOrWhiteSpace(item.VCode))
                {
                    outList.Add(new ContractModel.DTO.API.V2.Coupon.CancelUse_Out()
                    {
                        IsSuccess = false,
                        Code = (int)ClientCode.VCodeError,
                        Msg = ClientCode.VCodeError.Description(),
                        TraceID = item.TraceID
                    });
                    continue;
                }
                #endregion

                #region 验证追踪ID是否传入
                if (string.IsNullOrWhiteSpace(item.TraceID))
                {
                    outList.Add(new ContractModel.DTO.API.V2.Coupon.CancelUse_Out()
                    {
                        IsSuccess = false,
                        Code = (int)ClientCode.TraceIDNotEmpty,
                        Msg = ClientCode.TraceIDNotEmpty.Description(),
                        VCode = item.VCode
                    });
                    continue;
                }
                #endregion

                //查询是否已经提交过相同的数据
                var cancelUse = await ccuRepAsync.Get(basicInfo.AppID, item.TraceID);

                #region 追踪ID唯一性验证
                if (cancelUse != null && cancelUse.IsSuccess && cancelUse.VCode == item.VCode)
                {
                    outList.Add(new ContractModel.DTO.API.V2.Coupon.CancelUse_Out()
                    {
                        IsSuccess = true,
                        Code = (int)ClientCode.RepeatSubmit,
                        Msg = ClientCode.RepeatSubmit.Description(),
                        TraceID = item.TraceID,
                        VCode = item.VCode
                    });
                    continue;
                }

                if (cancelUse != null && cancelUse.VCode != item.VCode)
                {
                    outList.Add(new ContractModel.DTO.API.V2.Coupon.CancelUse_Out()
                    {
                        IsSuccess = false,
                        Code = (int)ClientCode.RepeatSubmit,
                        Msg = "【追踪ID】已经在其它券码撤销核销时使用过",
                        TraceID = item.TraceID,
                        VCode = item.VCode
                    });
                    continue;
                }
                #endregion

                api_CancelUse_InList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam()
                {
                    MallID = basicInfo.MallID,
                    VCode = item.VCode
                });
            }

            #endregion

            //判断是否存在正常的数据
            if (api_CancelUse_InList.Count == 0)
            {
                result.Code = (int)ClientCode.Success;
                result.Message = ClientCode.Success.Description();
                result.Data = new ContractModel.DTO.API.V2.Coupon.CancelUseModel() { CouponInfoList = outList };
                return result;
            }
            var apiParam = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.CancelUseParam();
            apiParam.ChangePeople = basicInfo.DevName;
            apiParam.ChangePeopleID = basicInfo.DevID;
            //apiParam.ChangePlatform = Mc.CardVoucher.Enum.CouponChangePlatform)param.ChangePlatform;
            apiParam.CouponInfoList = api_CancelUse_InList;
            var apiResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelUse_OP(apiParam);

            if (apiResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && apiResult.Data != null)
            {
                #region 生成返回结果并新增结果记录数据
                var entityList = new List<Entity.CouponCancelUse>();
                foreach (var item in apiResult.Data.CouponInfoList)
                {
                    var entity = param.CouponInfoList.FirstOrDefault(x => x.VCode.Contains(item.VCode) || item.VCode.Contains(x.VCode));
                    //把操作结果加入返回结果集合
                    outList.Add(new ContractModel.DTO.API.V2.Coupon.CancelUse_Out()
                    {
                        IsSuccess = item.IsSuccess,
                        Msg = item.Msg,
                        VCode = item.VCode,
                        Code = item.IsSuccess ? 1 : 0,
                        TraceID = entity.TraceID
                    });

                    entityList.Add(new Entity.CouponCancelUse()
                    {
                        AppID = basicInfo.AppID,
                        CancelUseTraceID = entity.TraceID,
                        IsSuccess = item.IsSuccess,
                        ErrorDesc = item.Msg,
                        LogTraceID = basicInfo.Mc_LogTraceID,
                        MallID = basicInfo.MallID,
                        VCode = item.VCode,
                        SuccessTime = item.IsSuccess ? DateTime.Now : DateTime.MinValue,
                    });
                }
                await ccuRepAsync.AddList(entityList);

                result.Code = (int)ClientCode.Success;
                result.Message = ClientCode.Success.Description();
                result.Data = new ContractModel.DTO.API.V2.Coupon.CancelUseModel() { CouponInfoList = outList };
                #endregion
            }
            else
            {
                result.Code = (int)apiResult.Code;
                result.Message = apiResult.Message;
                result.Data = null;
            }

            return result;
        }

        #endregion

        #region 导入第三方券码接口
        /// <summary>
        /// 上传第三方券码 1年没有访问量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<ThirdVCodeBatchAddModel>> ThirdVCodeBatchAdd(ThirdVCodeBatchAddParam request, CheckAPIAuthority basicInfo)
        {
            APIResponse<ThirdVCodeBatchAddModel> response = new APIResponse<ThirdVCodeBatchAddModel>() { Code = (int)ClientCode.Success, Message = ClientCode.Success.Description() };

            #region 参数校验
            if (request == null || request.VCodeList == null || request.VCodeList.Count == 0
                || string.IsNullOrWhiteSpace(request.CardVoucherRuleNo))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            #endregion

            #region 调用卡券的 导入第三方券 接口
            var thirdVCodeAddRequest = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.ThirdVCodeBatchAddParam()
            {
                CardVoucherRuleNo = request.CardVoucherRuleNo,
                MallID = basicInfo.MallID,
                OperateID = basicInfo.DevID,
                OperateName = basicInfo.DevName,
            };
            thirdVCodeAddRequest.VCodeList = request.VCodeList.Select(x => ModelConverter.ConvertObject<VCode, Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.VCode>(x)).ToList();
            var thirdVCodeAddResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.ThirdVCodeBatchAddAsync_OP(thirdVCodeAddRequest);
            if (thirdVCodeAddResponse.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                response.Code = (int)thirdVCodeAddResponse.Code;
                response.Message = thirdVCodeAddResponse.Message;
                return response;
            }
            #endregion

            #region 拼接返回值
            response.Data = ModelConverter.ConvertObject<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.ThirdVCodeBatchAddModel, ThirdVCodeBatchAddModel>(thirdVCodeAddResponse.Data);
            #endregion

            return response;
        }
        #endregion 导入第三方券码接口

        #region 根据券码批量查询券状态接口
        /// <summary>
        /// 根据券码批量查询券状态接口  单日1940
        /// </summary>
        /// <param name="request"></param>
        /// <param name="basicInfo"></param>
        /// <returns></returns>
        public async Task<APIResponse<List<GetBatchUseStateByVCodeModel>>> GetBatchUseStateByVCode(GetBatchUseStateByVCodeParam request, CheckAPIAuthority basicInfo)
        {
            APIResponse<List<GetBatchUseStateByVCodeModel>> response = new APIResponse<List<GetBatchUseStateByVCodeModel>>() { Code = (int)ClientCode.Success, Message = ClientCode.Success.Description() };

            #region 参数校验
            if (request == null || request.VCodeList == null || request.VCodeList.Count == 0)
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            #endregion

            #region 调用卡券的 根据券码批量查询券状态接口
            Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetBatchUseStateByVCodeParam getBatchRequest
                = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetBatchUseStateByVCodeParam()
                {
                    MallID = basicInfo.MallID,
                    VCodeList = request.VCodeList
                };
            var getBatchResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetBatchUseStateByVCode_OP(getBatchRequest);
            if (getBatchResponse.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success || getBatchResponse.Data == null)
            {
                response.Code = (int)getBatchResponse.Code;
                response.Message = getBatchResponse.Message;
                return response;
            }
            #endregion

            #region 拼接结果集
            response.Data = ModelConverter.ConvertObject<List<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetBatchUseStateByVCodeModel>, List<GetBatchUseStateByVCodeModel>>(getBatchResponse.Data);
            #endregion

            return response;
        }
        #endregion

        #region 券作废（领取撤销）接口
        /// <summary>
        /// 券作废（领取撤销）接口
        /// </summary>
        /// <param name="param">接口参数</param>
        /// <param name="basicInfo">基础信息</param>
        /// <returns></returns>
        public async Task<APIResponse<CancelSendModel>> CancelSend(CancelSendParam param, CheckAPIAuthority basicInfo)
        {
            var response = new APIResponse<CancelSendModel>() { Code = (int)ClientCode.Success, Message = ClientCode.Success.Description() };

            #region 用户信息获取及验证
            var checkUseResult = await CheckUser(basicInfo.MallID, basicInfo.DevID, param.OpenUserID, param.Mobile, param.MallCardNo);
            if (checkUseResult.Code != (int)ClientCode.Success)
            {
                response.Code = checkUseResult.Code;
                response.Message = checkUseResult.Message;
                return response;
            }
            //猫酷用户ID
            long userID = checkUseResult.Data;
            #endregion

            #region 调用卡券的券作废（领取撤销接口）
            var apiRequest = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.CancelByBusinessIDParam()
            {
                BussinessID = param.BussinessID,
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.OpenPlatform,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,   //默认web端
                IsAllSuccess = param.IsAllSuccess,
                MallID = basicInfo.MallID,
                ChangePeople = basicInfo.DevName,
                ChangePeopleID = basicInfo.DevID,
                UID = userID
            };
            var apiResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID_OP(apiRequest);
            if (apiResponse.Code != Mc.Coupon.API.ClientCode.ClientCode_OpenAPI.Success || apiResponse.Data == null || apiResponse.Data.Count == 0)
            {
                response.Code = (int)apiResponse.Code;
                response.Message = apiResponse.Message;
                return response;
            }
            #region 生成返回结果
            response.Data = new CancelSendModel();
            response.Data.CancelSendList = new List<CancelSend_Out>();
            foreach (var apiData in apiResponse.Data)
            {
                CancelSend_Out outModel = new CancelSend_Out()
                {
                    Code = (int)apiData.Code,
                    Msg = apiData.CodeMsg,
                    IsSuccess = false,
                };
                if (apiData.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    outModel.IsSuccess = true;
                    outModel.VCode = apiData.VCode;
                }
                response.Data.CancelSendList.Add(outModel);
            }
            #endregion 生成返回结果

            #endregion 调用卡券的券作废（领取撤销接口）

            return response;
        }
        #endregion 券作废（领取撤销）接口

        #region 券冻结/解冻接口
        /// <summary>
        /// 券冻结/解冻接口
        /// </summary>
        /// <param name="param">接口参数</param>
        /// <param name="basicInfo">基础信息</param>
        /// <returns></returns>
        public async Task<APIResponse<FreezeAndThawModel>> FreezeAndThaw(FreezeAndThawParam param, CheckAPIAuthority basicInfo)
        {
            var response = new APIResponse<FreezeAndThawModel>() { Code = (int)ClientCode.Success, Message = ClientCode.Success.Description() };

            #region 用户信息获取及验证
            var checkUseResult = await CheckUser(basicInfo.MallID, basicInfo.DevID, param.OpenUserID, param.Mobile, param.MallCardNo);
            if (checkUseResult.Code != (int)ClientCode.Success)
            {
                response.Code = checkUseResult.Code;
                response.Message = checkUseResult.Message;
                return response;
            }
            //猫酷用户ID
            long userID = checkUseResult.Data;
            #endregion

            #region 调用卡券的券冻结/解冻接口
            var apiRequest = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.FreezeAndThawParam()
            {
                MallID = basicInfo.MallID,
                UserID = userID,
                IsFreeze = param.IsFreeze,
                IsAllSuccess = param.IsAllSuccess,
                BussinessID = param.BussinessID,
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.OpenPlatform,
                ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                ChangePeopleID = basicInfo.DevID,
                ChangePeople = basicInfo.DevName
            };
            var apiResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThaw_OP(apiRequest);
            if (apiResponse.Code != Mc.Coupon.API.ClientCode.ClientCode_OpenAPI.Success || apiResponse.Data == null
                || apiResponse.Data.FreezeAndThawList == null || apiResponse.Data.FreezeAndThawList.Count == 0)
            {
                response.Code = (int)apiResponse.Code;
                response.Message = apiResponse.Message;
                return response;
            }
            #endregion

            #region 生成返回结果
            response.Data = new FreezeAndThawModel()
            {
                IsSuccess = apiResponse.Data.IsSuccess,
                FreezeAndThawList = ModelConverter.ConvertObject<List<Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.FreezeAndThaw_Out>, List<FreezeAndThaw_Out>>(apiResponse.Data.FreezeAndThawList)
            };
            #endregion
            
            return response;
        }
        #endregion 券冻结/解冻接口

        #region 验证实际用户并获取其在猫酷中对应的UID
        /// <summary>
        /// 验证实际用户并获取其在猫酷中对应的UID
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="devID">开发者ID</param>
        /// <param name="openUserID">开放平台用户ID</param>
        /// <param name="mobile">手机号</param>
        /// <param name="mallCardNo">会员卡号</param>
        /// <returns></returns>
        private async Task<APIResponse<long>> CheckUser(long mallID, long devID, string openUserID, string mobile, string mallCardNo)
        {
            APIResponse<long> response = new APIResponse<long>() { Code = (int)ClientCode.Success };

            #region 验证用户身份信息是否传入
            if (string.IsNullOrWhiteSpace(openUserID) && string.IsNullOrWhiteSpace(mallCardNo) && string.IsNullOrWhiteSpace(mobile))
            {
                response.Code = (int)ClientCode.ParamsError;
                response.Message = ClientCode.ParamsError.Description();
                return response;
            }
            #endregion

            //猫酷用户ID
            long userID = 0;

            #region 验证开放平台用户ID
            if (!string.IsNullOrWhiteSpace(openUserID))
            {
                //获取用户
                var openUser = await ouRepAsync.GetByOpenUserID(openUserID);
                if (openUser == null || openUser.DeveloperInfoID != devID || openUser.Type != Enum.UserType.SP_Lapp)
                {
                    response.Code = (int)ClientCode.UserIsNull;
                    response.Message = ClientCode.UserIsNull.Description();
                    return response;
                }
                userID = openUser.UserID;
            }
            #endregion

            #region 验证手机号码
            if (!string.IsNullOrWhiteSpace(mobile) && userID == 0)
            {
                //获取用户信息
                var checkUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
                { MallID = mallID, Mobile = mobile });
                if (checkUser == null || checkUser.Code != 1)
                {
                    response.Code = (int)ClientCode.UserIsNull;
                    response.Message = ClientCode.UserIsNull.Description();
                    return response;
                }
                userID = checkUser.Data.ID;
            }
            #endregion

            #region 验证会员卡号
            if (!string.IsNullOrWhiteSpace(mallCardNo) && userID == 0)
            {
                //获取用户信息
                var checkUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(new ClientUser.Service.ContractModel.GetUserBatchRequest()
                {
                    GetList = new List<ClientUser.Service.ContractModel.GetUserBatchModel>() { new ClientUser.Service.ContractModel.GetUserBatchModel()
                    { MallID = mallID, ParaType = 3, ParaValue = mallCardNo, RefID = mallCardNo } }
                });

                if (checkUser == null || checkUser.Code != 1 || checkUser.Data.UserBatchDic.Count != 1 || !checkUser.Data.UserBatchDic.ContainsKey(mallCardNo))
                {
                    response.Code = (int)ClientCode.UserIsNull;
                    response.Message = ClientCode.UserIsNull.Description();
                    return response;
                }
                userID = checkUser.Data.UserBatchDic[mallCardNo].UserID;
            }
            #endregion

            response.Data = userID;
            return response;
        }
        #endregion
    }
}
