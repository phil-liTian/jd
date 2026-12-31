using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class ExpressBusiness
    {
        #region GetInstance

        private static Lazy<ExpressBusiness> _instance = new Lazy<ExpressBusiness>(() => new ExpressBusiness());
        public static ExpressBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        ExpressRepository expressRep
        {
            get { return RepositoryContainer.Resolve<ExpressRepository>(); }
        }


        ExpressCompanyRepository expressCompanyRep
        {
            get { return RepositoryContainer.Resolve<ExpressCompanyRepository>(); }
        }

        private ExpressBusiness()
        {

        }


        /// <summary>
        /// 所有的快递公司 包含禁用
        /// </summary>
        /// <returns></returns>
        public Result<List<ExpressCompany>> ExpressCompanys(string keyword = "")
        {
            var result = new Result<List<ExpressCompany>>();
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    result.Data = this.expressCompanyRep.GetList(null).ToList();
                }
                else
                {
                    keyword = keyword.ToLower();
                    result.Data = this.expressCompanyRep.GetList(x => x.CompanyCode.Contains(keyword) || x.CompanyName.Contains(keyword)).ToList();
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 获取物流信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result<Express> GetExpressByID(long id)
        {
            var result = new Result<Express>();

            result.Data = this.expressRep.Get(id);

            return result;
        }

        /// <summary>
        /// 获取开普勒订单轨迹信息
        /// </summary>
        /// <param name="jdCPTOrderId"></param>
        /// <returns>Item1: waybillCode运单号；Item2:logisticsName物流公司名称</returns>
        public List<Tuple<string, string, List<ExpressFollow>>> GetJDCPTExpress(long jdCPTOrderId, long mallID, Enum.ProductSource3TP jdWorldwide)
        {
            List<Tuple<string, string, List<ExpressFollow>>> result = new List<Tuple<string, string, List<ExpressFollow>>>();

            CPT_GetLogisticsRequest getLogisticrequest = new CPT_GetLogisticsRequest()
            {
                customerId = Convert.ToInt64(ConfigurationManager.AppSettings["JDCPTCustomerID"]),
                clientPort = "",
                channelId = Convert.ToInt64(ConfigurationManager.AppSettings["JDCPTChannelID"]),
                traceId = Guid.NewGuid().ToString(),
                clientIp = "127.0.0.1",
                appKey = ConfigurationManager.AppSettings["JDCPTApp_key"],
                pin = ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                orderId = jdCPTOrderId
            };

            var getLogisticresponse = GetLogisticsService.GetInstance.InvokeSync(getLogisticrequest, mallID, jdCPTOrderId.ToString(), JDCPTUtil.GetByProductSource3tp(jdWorldwide));

            if (getLogisticresponse.code == "0" && getLogisticresponse.result.success)
            {
                foreach (CPT_GetLogisticsResponse resItem in getLogisticresponse.result.data)
                {
                    List<ExpressFollow> expressFollows = new List<ExpressFollow>();
                    foreach (var operatorNode in resItem.operatorNodeList)
                    {
                        ExpressFollow expreeFollow = new ExpressFollow()
                        {
                            //ExpressID = resItem.,
                            CompanyCode = "jdzy",
                            CompanyName = resItem.logisticsName,
                            ExpressNumber = resItem.waybillCode,
                            FollowTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1)).AddMilliseconds(operatorNode.msgTime),// Convert.ToDateTime(),
                            ExpressContext = operatorNode.content,
                            CreateTime = DateTime.Now,
                        };

                        expressFollows.Add(expreeFollow);
                    }
                    expressFollows = expressFollows.OrderByDescending(x => x.FollowTime).ToList();
                    result.Add(new Tuple<string, string, List<ExpressFollow>>(resItem.waybillCode, resItem.logisticsName, expressFollows));
                }
            }

            return result;
        }

        /// <summary>
        /// 获取VOP订单轨迹信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="jdVOPOrderId"></param>
        /// <returns></returns>
        public List<Tuple<string, string, List<ExpressFollow>>> GetJDVOPExpress(long mallId, long jdVOPOrderId)
        {
            List<Tuple<string, string, List<ExpressFollow>>> result = new List<Tuple<string, string, List<ExpressFollow>>>();

            JDVOPRpcResult<DeliveryInfoQueryOpenModel> getDeliveryInfoRes = JDVOPService.GetInstance.VopOrderQueryDeliveryInfo(mallId, jdVOPOrderId);

            if (getDeliveryInfoRes.Success && getDeliveryInfoRes.Result != null)
            {
                //vop订单物流不会拆分成多个物流单号，只会拆分成多个包裹且对我们是黑盒的，返回的logisticInfoList中的运单号都是一样的
                var logicInfo = getDeliveryInfoRes.Result.logisticInfoList != null ? getDeliveryInfoRes.Result.logisticInfoList.FirstOrDefault() : null;
                if (logicInfo == null)
                {
                    return result;
                }
                List<ExpressFollow> expressFollows = new List<ExpressFollow>();
                foreach (TrackInfoOrderOpenModel resItem in getDeliveryInfoRes.Result.trackInfoList)
                {
                    ExpressFollow expreeFollow = new ExpressFollow()
                    {
                        //ExpressID = resItem.,
                        CompanyCode = "jdzy",
                        CompanyName = "京东自营",
                        ExpressNumber = logicInfo.deliveryOrderId,
                        FollowTime = TimeHelper.ConvertStringToDateTime(resItem.trackMsgTime.ToString()),// Convert.ToDateTime(),
                        ExpressContext = resItem.trackContent,
                        CreateTime = DateTime.Now,
                    };

                    expressFollows.Add(expreeFollow);

                }
                expressFollows = expressFollows.OrderByDescending(x => x.FollowTime).ToList();
                result.Add(new Tuple<string, string, List<ExpressFollow>>(logicInfo.deliveryOrderId, logicInfo.deliveryCarrier, expressFollows));
            }

            return result;
        }


        /// <summary>
        /// 根据code 精确查找 物流公司
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public ExpressCompany ExpressCompanysByCode(string code = "")
        {
            ExpressCompany expressCompany = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(code))
                {
                    expressCompany = this.expressCompanyRep.Get(x => x.CompanyCode == code);
                }
            }
            catch (Exception ex)
            {
            }
            return expressCompany;
        }

        /// <summary>
        /// 更新订单快递单号
        /// </summary>
        /// <param name="expressId"></param>
        /// <param name="expressNo"></param>
        public void UpdateExpressNo(long expressId, string expressNo)
        {
            expressRep.UpdateOne(x => x.ID == expressId, x => x.Set(t => t.ExpressNumber, expressNo));
        }

        /// <summary>
        /// 添加或编辑物流公司信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public async Task<Result> SaveCompany(SaveExpressCompanysRequest request, CMSUserSModel currentCMSUser)
        {
            if (request.ID <= 0 || string.IsNullOrWhiteSpace(request.CompanyCode) || string.IsNullOrWhiteSpace(request.CompanyName))
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            request.CompanyCode = request.CompanyCode.Trim();
            var entity = await expressCompanyRep.GetAsync(x => x.ID == request.ID);
            var entityByCode = await expressCompanyRep.GetAsync(x => x.CompanyCode == request.CompanyCode);
            if (request.IsAdd && entity != null) {
                return Result.Error(CodeEnum.ParamError, "ID参数不对，指定ID已存在");
            }
            if (entity == null && entityByCode != null)
            {
                return Result.Error(CodeEnum.ParamError, "ID参数不对，指定code已存在");
            }
            if (entity != null) {
                entity.CompanyName = request.CompanyName;
                entity.CompanyCode = request.CompanyCode;
                entity.WxDeliveryID = request.WxDeliveryID;
                entity.WxDeliveryName= request.WxDeliveryName;
                entity.UpdateTime = DateTime.Now;
                entity.UpdatorID = currentCMSUser.ID;
                await expressCompanyRep.UpdateOneAsync(x=>x.ID==request.ID,entity);
                return Result.Success();
            }
            entity = new ExpressCompany();
            entity.ID = request.ID;
            entity.CompanyName = request.CompanyName;
            entity.CompanyCode = request.CompanyCode;
            entity.WxDeliveryID = request.WxDeliveryID;
            entity.WxDeliveryName = request.WxDeliveryName;
            entity.UpdateTime = DateTime.Now;
            entity.UpdatorID = currentCMSUser.ID;
            await expressCompanyRep.InsertAsync(entity);
            return Result.Success();
        }
    }
}
