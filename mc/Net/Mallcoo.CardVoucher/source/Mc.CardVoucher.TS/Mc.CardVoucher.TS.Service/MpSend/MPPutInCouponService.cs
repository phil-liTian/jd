using Mc.CardVoucher.Enum;
using Mc.CardVoucher.TS.Repository;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.MpSend
{
    /// <summary>
    /// 后台发券服务
    /// </summary>
    public class MPPutInCouponService
    {
        #region 初始化

        /// <summary>
        /// 后台发券详情表-异步仓储
        /// </summary>
        private MPPutInCouponInfoRepositoryAsync mppiciRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<MPPutInCouponInfoRepositoryAsync>();
            }
        }

        /// <summary>
        /// 后台发券模板表-异步仓储
        /// </summary>
        private MPPutInCouponRuleRepositoryAsync mppicrRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<MPPutInCouponRuleRepositoryAsync>();
            }
        }

        #endregion

        #region 保存[后台发券模板]时更新其投放状态【注：从Mc.CardVoucher.MP.Service.MPPutInCouponService中完整copy而来】

        /// <summary>
        /// 保存[后台发券模板]时更新其投放状态
        /// </summary>
        /// <param name="mppicrID">后台发券模板ID</param>
        /// <param name="updateID">修改人ID</param>
        /// <param name="updateName">修改人姓名</param>
        /// <returns></returns>
        public async Task UpdatePutInStateToSave(long mallID, long mppicrID, long updateID, string updateName)
        {
            //获取待投放的用户数量  待更改
            //var count = await mppiciRepAsync.CountAsync(x => x.MPPutInCouponRuleID == mppicrID);
            var count = await mppiciRepAsync.CountUser(mallID: mallID, id: mppicrID);
            //获取[后台发券模板]
            var mppicr = await mppicrRepAsync.GetAsync(mppicrID, readPreference: MongoDB.Driver.ReadPreference.Primary);
            var picmIDList = mppicr.PICMList.FindAll(x => x.State == State.Normal).Select(x => x.PutInCouponManageID).ToList();
            //获取所有已经投放的券模板
            //var picmList = await picmRepAsync.GetList(picmIDList);
            #region 获取券投放信息

            var opeParamList = new List<PutInCouponEntity>();

            GetPutListByIDsParam getPutListByIDsParam = new GetPutListByIDsParam()
            {
                MallID = mallID,
                PICMIDList = picmIDList
            };

            var picmList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync(getPutListByIDsParam);

            #endregion

            bool isNormal = true;
            if (count == 0)
            {
                isNormal = false;
            }
            if (isNormal)
            {
                if (picmList.Data == null || picmList.Data.Count == 0)
                {
                    isNormal = false;
                }
                else
                {
                    foreach (var item in picmList.Data)
                    {
                        if (item.State == Mc.CouponCenter.Enum.State.Normal && item.StoreCount < count * item.EPMaxGet)
                        {
                            isNormal = false;
                        }
                    }
                }
            }
            await mppicrRepAsync.UpdatePutInState(mppicrID, isNormal ? MPPutInState.Ready : MPPutInState.Lock, updateID, updateName, mppicr.MallID);
        }

        #endregion
    }
}
