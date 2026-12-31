using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.BaseRepository;
using Mc.Promotion.Service.ContractModel;

namespace Mc.Mc.Promotion.Repository
{
    public class BasicDataRepo : MallSPBaseRepository_Mongo<BasicData, long>
    {

        #region 根据Code查询所有子项信息
        /// <summary>
        /// 根据Code查询所有项目信息
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<List<BasicData>> GetBasicDataList(string code)
        {
            var filter = Filter.Eq(nameof(BasicData.Code), code) & Filter.Eq(nameof(BasicData.Status), Status.Normal);
            //查询父类数据
            filter = filter & Filter.Eq(nameof(BasicData.ParentID), 0);
            var entity = await base.GetAsync(filter: filter);
            if (entity != null)
            {
                #region 再根据父类查询子类
                filter = Filter.Eq(nameof(BasicData.ParentID), entity.ID);
                var list = await base.GetListAsync(filter: filter);
                if (list != null & list.Count > 0)
                {
                    //是否把父类也加入返回
                    //list.Add(entity);
                    return list;
                }
                else
                {
                    //是否需要返回父类数据

                }
                #endregion
            }
            return new List<BasicData>();
        }

        #endregion

        #region 根据基础分类查询列表
        /// <summary>
        /// 根据基础分类查询列表
        /// </summary>
        /// <param name="code">分类code</param>
        /// <param name="isNormal">是否取正常数据</param>
        /// <returns></returns>
        public async Task<BasicDataListResponse> GetList(string code, bool isNormal = true)
        {
            BasicDataListResponse basicDataListResponse = new BasicDataListResponse();
            var dataList = new List<BasicData>();
            var resultCode = 1;
            var message = "";
            try
            {
                var filter = Filter.Empty;
                filter = Filter.And(filter, Filter.Eq(nameof(BasicData.Code), code));
                filter = Filter.And(filter, Filter.Eq(nameof(BasicData.ParentID), 0));
                if (isNormal)
                {
                    filter = Filter.And(filter, Filter.Eq(nameof(Status), Status.Normal));
                }
                var entity = await base.GetAsync(filter: filter);
                if (entity != null)
                {
                    #region 再根据父类查询子类
                    filter = Filter.Eq(nameof(BasicData.ParentID), entity.ID);
                    dataList = await base.GetListAsync(filter: filter, sort: Sort.Ascending(p => p.SortNum));
                    #endregion
                }
            }
            catch (Exception e) {
                resultCode = -1;
                message = e.Message;
            }
            basicDataListResponse.Code = resultCode;
            basicDataListResponse.Data = dataList;
            basicDataListResponse.Message = message;

            return basicDataListResponse;
        }
        #endregion

    }
}
