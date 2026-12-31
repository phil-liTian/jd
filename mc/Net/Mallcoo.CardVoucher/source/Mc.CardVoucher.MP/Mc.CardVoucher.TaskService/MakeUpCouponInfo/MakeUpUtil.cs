using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    /// <summary>
    /// 卡券用户信息补全 帮助类
    /// </summary>
    public class MakeUpUtil
    {
        #region GetInstance
        private static readonly Lazy<MakeUpUtil> _lazy = new Lazy<MakeUpUtil>(() => { return new MakeUpUtil(); });
        public static MakeUpUtil GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        #endregion

        #region Init
        /// <summary>
        /// 卡券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRep = RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();
        #endregion

        #region 调用用户接口获取用户信息，并将对应卡券补全
        /// <summary>
        /// 调用用户接口获取用户信息，并将对应卡券补全
        /// </summary>
        /// <param name="couponList">卡券实体集合</param>
        /// <returns></returns>
        public async Task MakeUpUserInfo(List<CardVoucherInfo> couponList)
        {
            if (couponList == null || couponList.Count == 0)
            {
                return;
            }

            var couponListGroupBy = couponList.GroupBy(l => new KeyValuePair<long, long>(l.UserID, l.MallID));

            #region 遍历卡券列表，执行更新操作
            //通过批量得到接口拿到所有得到用户信息
            GetUserBatchRequest userBatchRequest = new GetUserBatchRequest() { GetList = new List<GetUserBatchModel>() };
            foreach (var item in couponListGroupBy)
            {
                userBatchRequest.GetList.Add(new GetUserBatchModel()
                {
                    MallID = item.Key.Value,
                    ParaType = 1,//1：userid
                    ParaValue = item.Key.Key.ToString(),
                    RefID = item.Key.Key.ToString()
                });
            }

            var useBatch = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserBatchAsync(userBatchRequest);
            if (useBatch.Code != 1 || useBatch.Data.UserBatchDic.Count() == 0)
            {
                return;//查询失败，跳出本次执行
            }

            foreach (var cviGroup in couponListGroupBy)
            {
                //如果当前的userid不在查询出来的batachuser里面，当前直接跳出
                var hasUsers = useBatch.Data.UserBatchDic.Keys.Contains(cviGroup.Key.Key.ToString());
                if (!hasUsers)
                {
                    continue;
                }
                var currentUser = useBatch.Data.UserBatchDic[cviGroup.Key.Key.ToString()];
                if (currentUser == null)
                {
                    continue;
                }

                #region 执行更新

                //修改filter为按照ID去筛选
                var filterForCVIMany = CardVoucherInfoRepositoryAsync.Filter.In(nameof(CardVoucherInfo.ID), cviGroup.Select(l => l.ID));

                List<UpdateDefinition<CardVoucherInfo>> updates = new List<UpdateDefinition<CardVoucherInfo>>();
                UpdateDefinitionBuilder<CardVoucherInfo> builder = Builders<CardVoucherInfo>.Update;

                //判断昵称是否为空
                if (!string.IsNullOrEmpty(currentUser.NickName))
                {
                    updates.Add(CardVoucherInfoRepositoryAsync.Update.Set(nameof(CardVoucherInfo.NickName), currentUser.NickName));
                }
                //判断手机号码是否为空
                if (!string.IsNullOrEmpty(currentUser.Mobile))
                {
                    updates.Add(CardVoucherInfoRepositoryAsync.Update.Set(nameof(CardVoucherInfo.Mobile), currentUser.Mobile));
                }
                //判断卡号是否为空
                if (!string.IsNullOrEmpty(currentUser.CardNo))
                {
                    updates.Add(CardVoucherInfoRepositoryAsync.Update.Set(nameof(CardVoucherInfo.CardNo), currentUser.CardNo));
                }
                updates.Add(CardVoucherInfoRepositoryAsync.Update.Set(nameof(CardVoucherInfo.UpdateTime), DateTime.Now));

                if (updates.Count() > 0)
                {
                    var updateForCVIOne = builder.Combine(updates);
                    await cviRep.UpdateManyAsync(filterForCVIMany, updateForCVIOne);
                }
                #endregion
            }
            #endregion
        }
        #endregion
    }
}
