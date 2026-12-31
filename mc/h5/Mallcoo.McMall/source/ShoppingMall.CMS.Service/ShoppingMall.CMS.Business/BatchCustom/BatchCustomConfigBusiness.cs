using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.Repository.MongoDB.BatchCustom;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.BatchCustom
{
    /// <summary>
    /// 批量定制配置
    /// </summary>
    public class BatchCustomConfigBusiness
    {
        #region GetInstance

        private static Lazy<BatchCustomConfigBusiness> _instance = new Lazy<BatchCustomConfigBusiness>(() => new BatchCustomConfigBusiness());
        public static BatchCustomConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        BatchCustomConfigRepository batchCustomConfigRep => RepositoryContainer.Resolve<BatchCustomConfigRepository>();
        #endregion

        /// <summary>
        /// 获取定制配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public Result<GetBCustomConfigDto> GetConfig(long mallId)
        {
            var result = new Result<GetBCustomConfigDto>();
            if (mallId < 1000)
            {
                result.SetError("参数错误");
                return result;
            }
            result.Data = new GetBCustomConfigDto();

            var config = batchCustomConfigRep.Get(x => x.MallID == mallId);

            result.Data.MinAmount = config?.MinAmount ?? 0;
            result.Data.WeCom = config?.WeCom;
            return result;
        }

        /// <summary>
        /// 定制配置保存
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveConfig(SaveBCustomConfigRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID < 1000 || request.MinAmount < 0)
            {
                result.SetError("参数错误");
                return result;
            }
            var config = batchCustomConfigRep.Get(x => x.MallID == request.MallID);
            if (config == null)
            {
                batchCustomConfigRep.Insert(new BatchCustomConfig()
                {
                    MallID = request.MallID,
                    MinAmount = request.MinAmount,
                    WeCom=request.WeCom,
                    Creator= user.Name,
                    CreatorID=user.ID,
                    Updator=user.Updator,
                    UpdatorID=user.ID
                });
            }
            else {
                batchCustomConfigRep.UpdateOne(x => x.MallID==request.MallID, x => x.Set(t => t.MinAmount, request.MinAmount).Set(t => t.WeCom, request.WeCom)
                .Set(t=>t.UpdateTime,DateTime.Now).Set(t=>t.Updator,user.Name).Set(t=>t.UpdatorID,user.ID));
            }
            return result;
        }
    }
}
