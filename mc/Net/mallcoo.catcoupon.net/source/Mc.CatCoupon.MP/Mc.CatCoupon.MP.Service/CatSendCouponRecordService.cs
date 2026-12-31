using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.MP.Repository;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.MP.Service
{
    /// <summary>
    /// 发券记录
    /// </summary>
    [DependencyIoc(typeof(CatSendCouponRecordService))]
    public class CatSendCouponRecordService
    {
        /// <summary>
        /// 猫管家发券记录仓储
        /// </summary>
        private CatSendCouponRecordRespository catSendAsync
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatSendCouponRecordRespository>(); }
        }

        private CatCouponConfigRespository catCouponConfigResp
        {
            get { return GlobalAppContext.ServiceProvider.GetRequiredService<CatCouponConfigRespository>(); }
        }

        #region 后台查询
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="vcode">券码</param>
        /// <param name="verType">发券方</param>
        /// <param name="verficationName">发券方名称</param>
        /// <param name="nickName">昵称</param>
        /// <param name="phone">手机号</param>
        /// <param name="userCard">用户卡号</param>
        /// <param name="sendType">发送类型</param>
        /// <param name="sendResult">发送结果</param>
        /// <param name="startTime">发券开始时间</param>
        /// <param name="endTime">发券结束时间</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<CatSendCouponRecord>, long>> GetList_Async(long mallId, string cvrNo, VerificationType? verType, string verficationName, string sendName, string phone, string userCard, CatSendCouponType? sendType, string sendResult, DateTime? startTime, DateTime? endTime, int pageIndex = 1, int pageSize = 10)
        {
            return await catSendAsync.GetList_Async(mallId: mallId, cvrNo: cvrNo, verType: verType, verficationName: verficationName, sendName: sendName, phone: phone, userCard: userCard, sendType: sendType, sendResult: sendResult, startTime: startTime, endTime: endTime, pageIndex: pageIndex, pageSize: pageSize);
        }

        /// <summary>
        /// 获取列表的查询条件json
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="cvrNo"></param>
        /// <param name="verType"></param>
        /// <param name="verficationName"></param>
        /// <param name="sendName"></param>
        /// <param name="phone"></param>
        /// <param name="userCard"></param>
        /// <param name="sendType"></param>
        /// <param name="sendResult"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<string> GetListFilterJson(long mallId, string cvrNo, VerificationType? verType, string verficationName, string sendName, string phone, string userCard, CatSendCouponType? sendType, string sendResult, DateTime? startTime, DateTime? endTime)
        {
            return await catSendAsync.GetListFilterJson(mallId, cvrNo, verType, verficationName, sendName, phone, userCard, sendType, sendResult, startTime, endTime);
        }

        #endregion

        #region 发券记录
        /// <summary>
        /// 新增发券记录
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Insert_Async(CatSendCouponRecord entity)
        {
            await catSendAsync.InsertAsync(entity);
        }

        #endregion 


        /// <summary>
        /// 获取指定商场配置的长效二维码的有效天数
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<int> GetValiday(long mallId)
        {
            return await catCouponConfigResp.GetValiday(mallId);
        }

    }
}
