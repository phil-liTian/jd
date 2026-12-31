using Mc.Mall.Enum;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Bson;
using ShoppingMall.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.Redis;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 商品会员权限
    /// </summary>
    public class ProductAuthBusiness
    {
        #region GetInstance

        private static Lazy<ProductAuthBusiness> _instance = new Lazy<ProductAuthBusiness>(() => new ProductAuthBusiness());
        public static ProductAuthBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        private ProductAuthBusiness()
        {

        }

        #region 仓储初始化

        /// <summary>
        /// 操作日志
        /// </summary>
        private OperationLogRepo OperationLogRepo => RepositoryContainer.Resolve<OperationLogRepo>();

        /// <summary>
        /// redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        #endregion

        /// <summary>
        /// 更新(新增)商品的会员权限
        /// 支持批量
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        public Result UpdateVipRights(UpdateVipRightsRequest request, CMSUserSModel currentCMSUser)
        {
            var result = new Result();

            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    foreach (var pid in request.ProductIDs)
                    {
                        if (!rep_Redis.LockeTake(pid.ToString(), "product",2))
                        {
                            result.Code = CodeEnum.Error;
                            result.SetException(new Exception("正在处理，请稍后"));
                            return result;
                        }
                        var model = work.ProductAuthRep.GetAuthByProductAndMallID(pid, request.MallID);

                        BsonDocument oldBsonDocument = null;

                        if (model != null)//Update
                        {
                            oldBsonDocument = model.ToBsonDocument();
                            model.MallCardLevels = request.MallCardLevels;
                            model.VIPCardLevels = request.VIPCardLevels;
                            model.UpdateTime = DateTime.Now;
                            model.Updator = currentCMSUser.Name;
                            model.UpdatorID = currentCMSUser.ID;
                            work.ProductAuthRep.Update(model);

                        }
                        else//Add
                        {
                            model = new ProductAuth();
                            model.MallID = request.MallID;
                            model.ProductID = pid;
                            model.MallCardLevels = request.MallCardLevels;
                            model.VIPCardLevels = request.VIPCardLevels;
                            model.Updator = currentCMSUser.Name;
                            model.UpdatorID = currentCMSUser.ID;
                            model.Creator = currentCMSUser.Name;
                            model.CreatorID = currentCMSUser.ID;

                            work.ProductAuthRep.Insert(model);
                        }

                        work.Save();

                        //加入操作日志
                        OperationLogRepo.AddLog(2, model, oldBsonDocument);
                        rep_Redis.LockRelease(pid.ToString(), "product");
                    }

                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;

        }

        /// <summary>
        /// 获取商品的会员权限配置
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public Result<ProductAuth> GetVipRights(long productID, long mallID)
        {
            var result = new Result<ProductAuth>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    result.Data = work.ProductAuthRep.GetAuthByProductAndMallID(productID, mallID);
                }
            }
            catch
            {
            }
            return result;
        }

    }
}
