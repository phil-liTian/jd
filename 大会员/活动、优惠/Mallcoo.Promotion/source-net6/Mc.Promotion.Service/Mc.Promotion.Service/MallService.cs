using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel;
using Mc.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 商场
    /// </summary>
    public class MallService
    {
        #region 仓储与构造
        private readonly MallRepo mallRepo;

        /// <summary>
        /// 构造
        /// </summary>
        public MallService(MallRepo mallRepo)
        {
            this.mallRepo = mallRepo;
        }
        #endregion

        #region 根据midlist获取mall列表
        /// <summary>
        /// 根据midlist获取mall列表
        /// </summary>
        /// <param name="mallIDList"></param>
        /// <returns></returns>
        public async Task<GetMallItemListResponse> GetListByMidList(List<long> mallIDList)
        {
            GetMallItemListResponse result = new GetMallItemListResponse();
            result.Data = new GetMallListModelItem();
            var mallList = await mallRepo.GetListAsync(x => mallIDList.Contains(x.ID) && x.Status == Mc.Mall.Enum.Status.Normal);
            List<MallListModel> mlModel = new List<MallListModel>();
            if (mallList != null && mallList.Count > 0)
            {
                foreach (var mall in mallList)
                {
                    if (mall != null)
                    {
                        mlModel.Add(ModelConverter.ConvertObject<Mc.Mall.Entity.Mall, MallListModel>(mall));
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
