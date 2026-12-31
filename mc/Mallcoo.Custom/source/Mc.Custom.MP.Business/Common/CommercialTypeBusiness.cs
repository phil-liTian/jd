using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.Common
{
    /// <summary>
    /// MP业态
    /// </summary>
    public class CommercialTypeBusiness
    {
        /// <summary>
        /// 获取全部业态信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<MallCategoryV2Model>> GetAllCommercialTypeListAsync(long mallId)
        {
            bool flag = true;
            int pageSize = 100;
            int pageIndex = 1;
            var result = new List<MallCategoryV2Model>();
            do
            {
                var commercialTypeRes = await Mc.Mall.Client.APIClient.GetInstance.GetMallCategoryListV2Async(new Mall.Service.ContractModel.GetMallCateListV2Request()
                {
                    MallID = mallId,
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                });
                if (commercialTypeRes.Code == 1)
                {
                    pageIndex++;
                    foreach (var item in commercialTypeRes.Data)
                    {
                        result.Add(item);
                    }
                }
                flag = commercialTypeRes.Code == 1 && commercialTypeRes.Data.Count == pageSize;
            }
            while (flag);
            return result;
        }
    }
}
