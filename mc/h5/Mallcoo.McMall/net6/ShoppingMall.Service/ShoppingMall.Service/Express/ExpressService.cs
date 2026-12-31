using MongoDB.Bson.IO;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Express;
using ShoppingMall.ContractModel.ShoppingService.ExpressRequest;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
using ShoppingMall.General.Kuaidi100.SDK;
using ShoppingMall.General.Kuaidi100.SDK.Response;
using ShoppingMall.Service.Kuaidi100;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMallService.Business.Express;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Express
{
    public class ExpressService
    {
        #region GetInstance
        private static Lazy<ExpressService> _lazy = new Lazy<ExpressService>(() => { return new ExpressService(); });
        public static ExpressService GetInstance
        {
            get { return _lazy.Value; }
        }
        private ExpressService() { }
        #endregion

        #region 查找数据

        /// <summary>
        /// 获取所有物流公司
        /// </summary>
        /// <returns></returns>
        public ResponseModel<List<ExpressComponyResponse>> GetExpressCompany()
        {
            var result = new ResponseModel<List<ExpressComponyResponse>>();
            try
            {
                var data = ExpressBusiness.GetInstance.GetExpressCompany();
                result.Data = data.Select(o => new ExpressComponyResponse
                {
                    ID = o.ID,
                    CompanyCode = o.CompanyCode,
                    CompanyName = o.CompanyName
                }).ToList();
            }
            catch (Exception e)
            {
                result.Code = 0;
                result.Message = e.Message;
            }

            return result;
        }

        /// <summary>
        /// 获取物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<ExpressFollowResponse> GetExpressFollows(ExpressFollowRequest request)
        {
            var result = new ResponseModel<ExpressFollowResponse>();
            try
            {
                var data = ExpressBusiness.GetInstance.GetExpressFollowList(request);
                result.Data = data;
            }
            catch (Exception e)
            {
                result.Code = 0;
                result.Message = e.Message;
            }

            return result;
        }


        #endregion

        #region 保存数据
        /// <summary>
        /// 保存物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel SaveExpresses(ExpressRequest request)
        {
            var result = new ResponseModel();
            var insertList = new List<long>();
            try
            {
                var checkData = ExpressDataCheck(request);
                var expressList = checkData.Item1;//过滤 该平台下得重复数据
                var expressFlows = checkData.Item2;//查找该单号是否再expressfollow表中存在，返回数据
                if (expressList?.Count > 0)
                {
                    var expressCompanys = ExpressBusiness.GetInstance.GetExpressCompanyByCode(expressList.Select(o => o.CompanyCode).Distinct().ToList());
                    foreach (var item in expressList)
                    {
                        var express = request.Expresses.FirstOrDefault(o => o.ExpressCompanyCode == item.CompanyCode && o.ExpressNumber == item.ExpressNumber);
                        var companyName = expressCompanys.FirstOrDefault(o => o.CompanyCode == item.CompanyCode)?.CompanyName ?? "";
                        item.CompanyName = companyName;
                        ExpressBusiness.GetInstance.SaveExpress(item);
                        //物流跟踪表中如果已经存在该单号 就不再订阅
                        if (expressFlows?.FirstOrDefault(o => o.CompanyCode == item.CompanyCode && o.ExpressNumber == item.ExpressNumber) == null)
                        {
                            //Helper.SubscribeKuaidi100(item, express.Phone);
                            ExpressBusiness.GetInstance.AddExpressSubscribeTask(request.MallID, item.ID, express.Phone);
                        }
                        ExpressBusiness.GetInstance.Success(item);
                        insertList.Add(item.ID);
                    }

                }

            }
            catch (Exception e)
            {
                if (insertList.Count > 0)
                {
                    ExpressBusiness.GetInstance.DeleteInsertExpress(insertList);
                }
                result.Code = 0;
                result.Message = e.Message;
            }

            return result;

        }
        #endregion 

        /// <summary>
        /// 数据检查
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Tuple<List<ShoppingMall.Entity.Express>, List<ShoppingMall.Entity.ExpressFollow>> ExpressDataCheck(ExpressRequest request)
        {
            if (request == null)
            {
                throw new Exception("参数不能为空");
            }
            if (request.Expresses == null || request.Expresses.Count == 0)
            {
                throw new Exception("运单号信息不能为空");
            }
            if (request.MallID <= 0)
            {
                throw new Exception("MallID不能为0");
            }
            if (request.SourceType <= 0)
            {
                throw new Exception("SourceType不能为0");
            }
            var list = request.Expresses.Where(o => !string.IsNullOrEmpty(o.ExpressCompanyCode) && !string.IsNullOrEmpty(o.ExpressNumber)).ToList();
            if (list == null || list.Count == 0)
            {
                throw new Exception("运单号或物流公司不能为空");
            }
            var expressCompanys = ExpressBusiness.GetInstance.GetExpressCompanyByCode(request.Expresses.Select(o => o.ExpressCompanyCode).ToList());
            var expressList = new List<ShoppingMall.Entity.Express>();

            foreach (var item in request.Expresses)
            {
                var company = expressCompanys.FirstOrDefault(o => o.CompanyCode == item.ExpressCompanyCode);
                if (company == null)
                {
                    throw new Exception("快递公司编号不正确");
                }
                //hard code  顺丰快递特殊梳理
                if (company.CompanyCode.Equals("shunfeng") && string.IsNullOrEmpty(item.Phone))
                {
                    throw new Exception("顺丰快递必须填写手机号");
                }
                expressList.Add(new Entity.Express
                {
                    CompanyCode = company.CompanyCode,
                    ExpressNumber = item.ExpressNumber,
                    MallID = request.MallID,
                    CreatorID = request.UID,
                    CreatorName = request.UserName,
                    UpdateTime = DateTime.Now,
                    CheckStatus = ExpressCheckStatus.NoResults,
                    CurrentStatus = ExpressCurrentStatus.OnWay,
                    SourceType = request.SourceType
                });
            }
            //校验数据是否存在
            var follows = ExpressBusiness.GetInstance.CheckExpressesIsExist(expressList, request.SourceType);
            return new Tuple<List<Entity.Express>, List<ExpressFollow>>(expressList, follows);
        }

        /// <summary>
        /// 单号智能识别
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task<ResponseModel<AutoNumberResponse>> AutoNumber(string num) {
            var result = new ResponseModel<AutoNumberResponse>();
            try
            {
                result.Data =await AutoNumberService.GetInstance.GetAutoNumber(num);
            }
            catch (Exception ex)
            {

                result.SetException(ex);
            }
            return result; 
        }

    }

}
