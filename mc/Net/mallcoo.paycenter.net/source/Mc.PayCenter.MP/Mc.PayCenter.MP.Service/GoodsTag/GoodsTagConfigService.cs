using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository.GoodsTag;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Mc.PayCenter.MP.Service
{

    /// <summary>
    /// GoodsTag配置service
    /// </summary>
    [DependencyIoc(typeof(GoodsTagConfigService))]
    public class GoodsTagConfigService
    {
        static GoodsTagConfigRepository _repository = GlobalAppContext.ServiceProvider.GetRequiredService<GoodsTagConfigRepository>();
        static GoodsTagBindUserInfoRepository _goodsTagBindUserInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<GoodsTagBindUserInfoRepository>();



        #region GoodsTag配置相关




        /// <summary>
        /// 分页获取GoodsTag配置
        /// </summary>
        /// <param name="account"></param>
        /// <param name="accountName"></param>
        /// <param name="accountState"></param>
        /// <param name="mallId"></param>
        /// <param name="appId"></param>
        /// <param name="subjectType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<GoodsTagConfig>, long>> GetPage(string goodstag, string name, string status, DateTime? beginTime, DateTime? endTime, int pageIndex, int pageSize)
        {

            return await _repository.GetPage(goodstag, name, status, beginTime, endTime, pageIndex, pageSize);
        }
        /// <summary>
        /// 变更状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="uid"></param>
        /// <param name="uname"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> ChangeStatus(long id, BaseConfigStatus status, long uid, string uname)
        {
            var u_config = await _repository.GetAsync(id);
            if (u_config == null || u_config.Status == Enum.BaseConfigStatus.Delete)
            {
                throw new Exception("该GoodsTag不存在或者已被删除");
            }
            u_config.Status = status;
            var res = await _repository.ChangeStatus(id, status, uid, uname);

            if (res && u_config.Type == GoodsTagType.User && status== BaseConfigStatus.Delete)
            {
                await _goodsTagBindUserInfoRep.RemoveBindUserInfo(id);
            }
            return res;
        }


        /// <summary>
        /// 获取GoodsTag配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<GoodsTagConfig> GetById(long id)
        {
            return await _repository.GetAsync(id, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 新增GoodsTag配置
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task InserOrUpdateAccount(GoodsTagConfig config)
        {
            try
            {
                if (config != null && config.ID > 0)
                {
                    var u_config = await _repository.GetAsync(config.ID, readPreference: ReadPreference.PrimaryPreferred);

                    if (u_config == null || u_config.Status == Enum.BaseConfigStatus.Delete)
                    {
                        throw new Exception("该GoodsTag不存在或者已被删除");
                    }
                    else if (u_config.Status == Enum.BaseConfigStatus.Normal)
                    {
                        throw new Exception("该GoodsTag已上架，编辑失败");
                    }
                    if (u_config.Version != config.Version)
                    {
                        throw new Exception("该GoodsTag已变更，请刷新页面");
                    }
                    u_config.AppIds = config.AppIds;
                    u_config.MallIds = config.MallIds;
                    u_config.Name = config.Name;
                    u_config.Updator = config.Updator;
                    u_config.UpdateTime = DateTime.Now;
                    u_config.UpdateID = config.UpdateID;
                    u_config.Version++;
                    await _repository.UpdateOneAsync(p => p.ID == config.ID, u_config, false);
                }

                else
                {
                    await _repository.InsertAsync(config);
                }
            }
            catch (Exception ex)
            {

                var tt = ex.Message;
            }
        }



        #endregion

        #region GoodsTagBindUserInfo相关


        /// <summary>
        /// 批量插入
        /// </summary>
        /// <param name="records"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<int> BatchInsertGoodsTagBindUserInfo(List<long> records, GoodsTagConfig config, long uid, string uname)
        {
            //实际总数
            int totalRealCount = 0;
            //插入统计
            int insertCount = 0;
            //循环次数
            int circulateCount = 0;
            Dictionary<long, int> dicUserInfo = new System.Collections.Generic.Dictionary<long, int>();
            List<GoodsTagBindUserInfo> userInfoList = new List<GoodsTagBindUserInfo>();

            foreach (long userId in records)
            {
                circulateCount++;

                if (userId<=0)
                {
                    continue;
                }
                if (dicUserInfo.ContainsKey(userId))
                {
                    continue;
                }
                insertCount++;
                totalRealCount++;
                dicUserInfo.Add(userId, 1);
                GoodsTagBindUserInfo userInfo = new GoodsTagBindUserInfo();
                userInfo.UpdateTime = DateTime.Now;
                userInfo.UserId = userId;
                userInfo.GoodsTagConfigId = config.ID;
                userInfo.ID = $"{userId}_{config.ID}";

                userInfoList.Add(userInfo);

                if (insertCount % 1000 == 0 || circulateCount == records.Count())
                {
                    await _goodsTagBindUserInfoRep.InsertBatchAsync(userInfoList);
                    userInfoList = new List<GoodsTagBindUserInfo>();
                }
            }

            await _repository.UpdateUserNumber(config.ID, totalRealCount,uid, uname);

            return totalRealCount;
        }

        /// <summary>
        /// 新增GoodsTag配置
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task InserOrUpdateBatchGoodsTagBindUserInfo(List<GoodsTagBindUserInfo> list)
        {
            await _goodsTagBindUserInfoRep.InsertBatchAsync(list);
        }
        #endregion
    }
}
