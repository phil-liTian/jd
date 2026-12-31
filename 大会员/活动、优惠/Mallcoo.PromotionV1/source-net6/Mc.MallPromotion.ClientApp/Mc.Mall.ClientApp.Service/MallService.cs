using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallService
    {
        #region 仓储与构造
        private readonly MallCategoryRepo cateRepo;
        private readonly MallRepo mallRepo;

        /// <summary>
        /// 构造
        /// </summary>
        public MallService(MallCategoryRepo cateRepo, MallRepo mallRepo)
        {
            this.cateRepo = cateRepo;
            this.mallRepo = mallRepo;
        }
        #endregion

        #region 商场详情
        /// <summary>
        /// 商场详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetMallResponse> Get(long mallID)
        {
            GetMallResponse result = new GetMallResponse();
            var item = await mallRepo.GetAsync(x => x.ID == mallID && x.Status == Enum.Status.Normal);
            if (item != null)
            {
                result.Data = GetData(item);
            }
            else
            {
                result.Code = CodeEnum.MallNotExist.GetValue();
                result.Message = CodeEnum.MallNotExist.GetDesc();
            }
            return result;
        }
        #endregion

        private MallModel GetData(Entity.Mall mall)
        {
            return new MallModel()
            {
                ID = mall.ID,
                Name = mall.Name,
                Address = mall.Address,
                City = mall.City,
                District = mall.District,
                ENName = mall.ENName,
                Telphone = mall.Telphone,
                Desc = mall.Desc,
                Logo = mall.Logo,
                Photo = mall.Photo
            };
        }

        #region 根据midlist获取mall列表
        /// <summary>
        /// 根据midlist获取mall列表
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <returns></returns>
        public async Task<GetMallListResponse> GetListByMidList(List<long> mallIDList)
        {
            GetMallListResponse result = new GetMallListResponse();
            result.Data = new GetMallListModel();
            var mallList = await mallRepo.GetListAsync(x => mallIDList.Contains(x.ID) && x.Status == Enum.Status.Normal);
            List<MallListModel> mlModel = new List<MallListModel>();
            if (mallList != null && mallList.Count > 0)
            {
                foreach (var mall in mallList)
                {
                    if (mall != null)
                    {
                        mlModel.Add(ModelConverter.ConvertObject<Entity.Mall, MallListModel>(mall));
                    }
                }
            }

            List<MallListModel> resMallList = new List<MallListModel>();
            if (mlModel != null && mlModel.Count > 0)
            {
                foreach (var mid in mallIDList)
                {
                    var mall = mlModel.FirstOrDefault(x => x.ID == mid);
                    if (mall != null)
                    {
                        resMallList.Add(mall);
                    }
                }
            }

            result.Data.MallList = resMallList;
            return result;
        }
        #endregion
    }
}
