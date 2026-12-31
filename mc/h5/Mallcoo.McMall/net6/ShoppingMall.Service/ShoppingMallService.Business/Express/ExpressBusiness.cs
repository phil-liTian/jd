using ShoppingMall.ContractModel.ShoppingService.Express;
using ShoppingMall.Entity;
using ShoppingMall.Enum.Express;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Web.Util;

namespace ShoppingMallService.Business.Express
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

        ExpressCompanyRepository expressCompanyRep
        {
            get { return RepositoryContainer.Resolve<ExpressCompanyRepository>(); }
        }

        ExpressRepository expressRep => RepositoryContainer.Resolve<ExpressRepository>();
        ExpressFollowRepository expressFollowRep => RepositoryContainer.Resolve<ExpressFollowRepository>();
        ExpressSubscribeTaskRepository expressSubscribeTaskRep => RepositoryContainer.Resolve<ExpressSubscribeTaskRepository>();

        /// <summary>
        /// 获取所有物流公司
        /// </summary>
        /// <returns></returns>
        public List<ExpressCompany> GetExpressCompany()
        {

            return this.expressCompanyRep.GetList();
        }
        /// <summary>
        /// 根据公司编号获取
        /// </summary>
        /// <param name="codes"></param>
        /// <returns></returns>
        public List<ExpressCompany> GetExpressCompanyByCode(List<string> codes)
        {

            return this.expressCompanyRep.GetList(o => codes.Contains(o.CompanyCode));
        }

        /// <summary>
        /// 获取单号的物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ExpressFollowResponse GetExpressFollowList(ExpressFollowRequest request)
        {

            if (request.SourceType == 0)
            {
                throw new Exception("请传递业务来源");
            }
            if ((request.OrderId == 0 && request.ReturnOrderId == 0) && (string.IsNullOrEmpty(request.ExpressCompanyCode) && string.IsNullOrEmpty(request.ExpressNumber)) && request.ExpressId == 0)
            {
                throw new Exception("参数有误");
            }
            List<ShoppingMall.Entity.Express> expressList = new List<ShoppingMall.Entity.Express>();
            if (request.OrderId != 0 || request.ReturnOrderId != 0)
            {
                expressList = expressRep.GetListByOrderId(request.OrderId, request.ReturnOrderId, request.SourceType);
            }
            else if (!string.IsNullOrEmpty(request.ExpressCompanyCode) && !string.IsNullOrEmpty(request.ExpressNumber))
            {
                expressList = expressRep.GetListByExpressNumber(request.ExpressCompanyCode, request.ExpressNumber, request.SourceType);
            }
            else if (request.ExpressId > 0)
            {
                var express = expressRep.GetListByID(request.ExpressId);
                expressList.Add(express);
            }
            if (expressList.Count == 0)
            {
                throw new Exception("暂无数据");
            }
            ExpressFollowResponse response = new ExpressFollowResponse();
            response.ExpressList = expressList.Distinct(o => o.ErrorNumber + o.CompanyName).Select(x => new ExpressInfo
            {
                ExpressComponyCode = x.CompanyCode,
                ExpressId = x.ID,
                ExpressNumber = x.ExpressNumber,
                ExpressCompony = x.CompanyName
            }).ToList();


            var firstExpress = response.ExpressList.FirstOrDefault();
            var expressFollows = expressFollowRep.GetListByExpressNumber(firstExpress.ExpressComponyCode, firstExpress.ExpressNumber);

            response.ExpressFollows = expressFollows.Select(o => new ExpressFollowInfo
            {
                FollowTime = o.FollowTime.ToString("yyyy-MM-dd HH:mm:ss"),
                ExpressConetext = o.ExpressContext
            }).Distinct(o => o.ExpressConetext + o.FollowTime).ToList();

            return response;
        }


        /// <summary>
        /// 保存物流信息
        /// </summary>
        /// <param name="expresses"></param>
        /// <returns></returns>
        public ShoppingMall.Entity.Express SaveExpress(ShoppingMall.Entity.Express expresses)
        {

            expressRep.Insert(expresses);
            return expresses;
        }

        public List<ShoppingMall.Entity.Express> SaveExpressBatch(List<ShoppingMall.Entity.Express> expresses)
        {

            expressRep.InsertBatch(expresses);
            return expresses;
        }
        /// <summary>
        /// 订阅成功修改状态
        /// </summary>
        /// <param name="express"></param>
        public void Success(ShoppingMall.Entity.Express express)
        {
            expressRep.Success(express);
        }

        /// <summary>
        /// 判断运单号是否存在
        /// </summary>
        /// <param name="expresses"></param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.ExpressFollow> CheckExpressesIsExist(List<ShoppingMall.Entity.Express> expresses, SourceType sourceType)
        {
            var expressNumbers = expresses.Select(o => o.ExpressNumber).ToList();
            var expressCompanyCode = expresses.Select(o => o.CompanyCode).ToList();
            var _ExpressList = expressRep.GetList(o => expressCompanyCode.Contains(o.CompanyCode) && expressNumbers.Contains(o.ExpressNumber) && o.SourceType == sourceType);
            var follows = expressFollowRep.GetList(o => expressCompanyCode.Contains(o.CompanyCode) && expressNumbers.Contains(o.ExpressNumber));
            var existList = new List<ShoppingMall.Entity.Express>();
            if (_ExpressList != null && _ExpressList.Count > 0)
            {
                foreach (var item in expresses)
                {
                    var info = _ExpressList.FirstOrDefault(o => o.ExpressNumber == item.ExpressNumber && o.CompanyCode == item.CompanyCode && o.SourceType == sourceType);
                    if (info != null)
                    {
                        //throw new Exception($"存在相当物流公司的相同物流单号:{info.CompanyName}:{info.ExpressNumber}");
                        existList.Add(item);
                    }
                }

                if (existList.Count > 0)
                {
                    foreach (var item in existList)
                    {
                        expresses.Remove(item);
                    }
                }

            }

            return follows;
        }

        /// <summary>
        /// 订阅失败 需删除已插入数据
        /// </summary>
        /// <param name="expressIDs"></param>
        public void DeleteInsertExpress(List<long> expressIDs)
        {
            var expressList = expressRep.GetList(x => expressIDs.Contains(x.ID)).ToList();

            expressRep.DeleteMany(x => expressIDs.Contains(x.ID));

            expressList.ForEach(x =>
            {
                expressFollowRep.DeleteMany(d => d.ExpressID == x.ID);
            });
        }

        /// <summary>
        /// 添加快递100订阅任务
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="expressId"></param>
        /// <param name="mobile"></param>
        public void AddExpressSubscribeTask(long mallId, long expressId, string mobile)
        {
            expressSubscribeTaskRep.Insert(new ExpressSubscribeTask(mallId, expressId, mobile));
        }

        /// <summary>
        /// 根据orderId集合获取
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderIds"></param>
        /// <param name="sourceType"></param>
        /// <returns></returns>
        public List<ShoppingMall.Entity.Express> GetListByOrderIds(long mallId, List<long> orderIds, SourceType sourceType)
        {
            return expressRep.GetList(x => x.MallID == mallId && orderIds.Contains(x.OrderID) && x.SourceType == sourceType, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }
    }


}
