using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.MP.Code;
using Mc.OpenPlatform.MP.ContractModel;
using Mc.OpenPlatform.MP.ContractModel.DTO.Shared;
using Mc.OpenPlatform.MP.Repository.Shared;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Service.Shared
{
    /// <summary>
    /// 标准版公共查询服务
    /// </summary>
    public class SPService
    {
        #region 初始化

        /// <summary>
        /// 商场信息-异步仓储
        /// </summary>
        private MallGroupRepositoryAsync mallGroupRepoAsync
        {
            get { return RepositoryContainer.Resolve<MallGroupRepositoryAsync>(); }
        }

        /// <summary>
        /// 商场信息-异步仓储
        /// </summary>
        private MallRepositoryAsync mallRepAsync
        {
            get { return RepositoryContainer.Resolve<MallRepositoryAsync>(); }
        }

        /// <summary>
        /// 商户信息-异步仓储
        /// </summary>
        private ShopRepositoryAsync shopRepAsync
        {
            get { return RepositoryContainer.Resolve<ShopRepositoryAsync>(); }
        }

        #endregion

        #region 获取所有集团

        /// <summary>
        /// 获取所有商场
        /// </summary>
        /// <returns></returns>
        public async Task<MPResponse<List<MallGroupModel>>> GetMallGroupAll()
        {
            var result = await mallGroupRepoAsync.GetAll();
            if (result != null && result.Count > 0)
            {
                var data = Mc.Util.ModelConverter.ConvertObject<List<Mc.Mall.Entity.MallGroup>, List<MallGroupModel>>(result);
                return new MPResponse<List<MallGroupModel>>
                {
                    Code = MPCode.Success,
                    Message = MPCode.Success.Description(),
                    Data = data
                };
            }
            else
            {
                return new MPResponse<List<MallGroupModel>>
                {
                    Code = MPCode.Fail,
                    Message = MPCode.Fail.Description(),
                };
            }
        }

        #endregion

        #region 获取所有商场

        /// <summary>
        /// 获取所有商场
        /// </summary>
        /// <returns></returns>
        public async Task<MPResponse<List<GetMallAllModel>>> GetMallAll()
        {
            var result = new MPResponse<List<GetMallAllModel>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            result.Data = Mc.Util.ModelConverter.ConvertObject<List<Mc.Mall.Entity.Mall>, List<GetMallAllModel>>(await mallRepAsync.GetAll());
            return result;
        }
        /// <summary>
        /// 查询一个集团
        /// </summary>
        /// <param name="mallGroupID"></param>
        /// <returns></returns>
        public async Task<MallGroupModel> GetMallGroupByID(long mallGroupID)
        {
            var result = new MallGroupModel();
            var entity = await mallGroupRepoAsync.GetAsync(mallGroupID);
            if (entity != null)
            {
                result.ID = entity.ID;
                result.Name = entity.Name;
                result.ProjectConfigID = entity.ProjectConfigID;
            }
            return result;
        }

        #endregion

        #region 获取所有商户

        /// <summary>
        /// 获取所有商户
        /// </summary>
        /// <returns></returns>
        public async Task<MPResponse<List<Mc.Mall.Entity.Shop>>> GetShopAll(long mallID, bool isNormal = false)
        {
            var result = new MPResponse<List<Mc.Mall.Entity.Shop>>();
            result.Code = MPCode.Success;
            result.Message = result.Code.Description();
            result.Data = await shopRepAsync.GetAll(mallID, isNormal);
            return result;
        }

        #endregion
    }
}
