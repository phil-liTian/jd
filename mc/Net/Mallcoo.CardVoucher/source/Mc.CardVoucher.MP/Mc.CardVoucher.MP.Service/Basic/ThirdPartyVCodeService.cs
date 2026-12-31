using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 第三方VCode管理服务
    /// </summary>
    public class ThirdPartyVCodeService
    {
        #region 初始化

        /// <summary>
        /// 第三方VCode异步仓储
        /// </summary>
        private ThirdPartyVCodeRepositoryAsync tpvcRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<ThirdPartyVCodeRepositoryAsync>();
            }
        }

        #endregion
        
        #region 通过条件查询（后台）

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="tpvc">第三方VCode实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        public async Task<Result<List<ThirdPartyVCode>>> GetThirdpVCList(ThirdPartyVCode tpvc, DateTime? createTimeBegin, DateTime? createTimeEnd, int pageSize = 10, int pageIndex = 1)
        {
            var data = await tpvcRepAsync.GetPageList(tpvc, createTimeBegin, createTimeEnd, pageSize: pageSize, pageIndex: pageIndex);

            return new Result<List<ThirdPartyVCode>>() { Code = Enum.Code.Success, Count = data.Item2, Data = data.Item1 };
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="tpvc">第三方VCode实体</param>
        /// <param name="createTimeBegin">创建时间[开始]</param>
        /// <param name="createTimeEnd">创建时间[结束]</param>
        /// <param name="pageSize">数量</param>
        /// <param name="pageIndex">页数</param>
        /// <returns></returns>
        public async Task<Tuple<List<ThirdPartyVCode>, long>> GetPageList(ThirdPartyVCode tpvc, DateTime? createTimeBegin, DateTime? createTimeEnd, int pageSize = 10, int pageIndex = 1)
        {
            return await tpvcRepAsync.GetPageList(tpvc, createTimeBegin, createTimeEnd, pageSize: pageSize, pageIndex: pageIndex);
        }       

        #endregion 

        #region 逻辑删除

        /// <summary>
        /// 逻辑删除
        /// </summary>
        /// <param name="tpvcList">第三方VCode集合</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人姓名</param>
        /// <returns>返回删除失败的VCode集合</returns>
        public async Task<List<ThirdPartyVCode>> LogicalDelete(List<ThirdPartyVCode> tpvcList, long updateID, string updateName)
        {
            List<ThirdPartyVCode> FailureList = new List<ThirdPartyVCode>();
            ThirdPartyVCode tpvc;
            foreach (var item in tpvcList)
            {
                tpvc = null;
                try
                {
                    tpvc = await tpvcRepAsync.LogicalDelete(item.CardVoucherRuleID, item.VCode, updateID, updateName, item.MallID);
                }
                catch (Exception)
                {
                    FailureList.Add(item);
                    continue;
                }
                if (tpvc == null)
                {
                    FailureList.Add(item);
                }
            }

            return FailureList;
        }

        #endregion

    }
}
