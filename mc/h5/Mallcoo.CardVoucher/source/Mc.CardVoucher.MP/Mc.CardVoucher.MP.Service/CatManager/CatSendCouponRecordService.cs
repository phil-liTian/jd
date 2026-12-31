using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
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
    /// 发券记录
    /// </summary>
    public class CatSendCouponRecordService
    {
        /// <summary>
        /// 猫管家发券记录仓储
        /// </summary>
        private CatSendCouponRecordRespository catSendAsync
        {
            get { return RepositoryContainer.Resolve<CatSendCouponRecordRespository>(); }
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

    }
}
