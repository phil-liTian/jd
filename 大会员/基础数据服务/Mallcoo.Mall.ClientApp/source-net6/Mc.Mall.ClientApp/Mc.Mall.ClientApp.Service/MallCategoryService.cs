using MallCoo.Framework.MongoDB;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    public class MallCategoryService
    {
        private readonly MallCategoryRepo cateRepo;

        public MallCategoryService(MallCategoryRepo cateRepo)
        {
            this.cateRepo = cateRepo;
        }

        #region 业态列表
        /// <summary>
        /// 业态列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallCateListResponse> GetList(GetMallCateListRequest request)
        {
            GetMallCateListResponse result = new GetMallCateListResponse();
            result.Data = new GetMallCateListModel();
            result.Data.List = new List<MallCategoryModel>();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var res = await cateRepo.GetListAsync(x => x.MallID == request.MallID && x.Status == Enum.Status.Normal && (x.ParentID == 0 || x.ParentID==-1 && x.Code==0), null, o => o.Order, SortType.Descending);
            List<MallCategoryModel> list = new List<MallCategoryModel>();
            if (res != null && res.Count > 0)
            {
                res.Where(t=>t.ParentID==0).ToList().ForEach(t => list.Add(new MallCategoryModel()
                {
                    Code = t.Code,
                    Name = t.Name,
                    Icon = t.Icon
                }));
                //foreach (var item in res)
                //{
                //    list.Add(new MallCategoryModel() { Code = item.Code, Name = item.Name, Icon = item.Icon });
                //}
                result.Data.List = list;
                //默认业态
                var defCate = res.FirstOrDefault(t => t.ParentID == -1 && t.Code == 0);
                if (defCate != null)
                {
                    result.Data.Icon = defCate.Icon;
                }
            }

            return result;
        }
        #endregion

        #region 二级业态列表
        /// <summary>
        /// 二级业态列表（按一级业态Code查询）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallSubCateListResponse> GetSubList(GetMallSubCateListRequest request)
        {
            GetMallSubCateListResponse result = new GetMallSubCateListResponse();
            result.Data = new List<MallCategoryModel>();
            if (request == null || request.MallID <= 0 || request.Code <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var res = await cateRepo.GetListAsync(x => x.MallID == request.MallID && x.Status == Enum.Status.Normal && x.ParentID == request.Code, null, o => o.Order, SortType.Descending);
            if (res != null && res.Count > 0)
            {
                res.ForEach(t => result.Data.Add(new MallCategoryModel()
                {
                    Code = t.Code,
                    Name = t.Name,
                    Icon = t.Icon
                }));
            }

            return result;
        }
        #endregion
    }
}
