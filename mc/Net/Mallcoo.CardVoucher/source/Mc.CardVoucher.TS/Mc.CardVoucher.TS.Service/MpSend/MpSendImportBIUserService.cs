using System;
using System.Threading.Tasks;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.TS.Repository;
using Mc.HF.ContractModels;
using MongoDB.Repository;

namespace Mc.CardVoucher.TS.Service.MpSend
{
    /// <summary>
    /// 后台发券 导入BI用户数据service
    /// </summary>
    public class MpSendImportBIUserService
    {
        #region GetInstance
        private static Lazy<MpSendImportBIUserService> _lazy => new Lazy<MpSendImportBIUserService>(() => { return new MpSendImportBIUserService(); });
        public static MpSendImportBIUserService GetInstance => _lazy.Value;
        private MpSendImportBIUserService() { }
        #endregion

        #region Init
        /// <summary>
        /// 后台发券详情表-异步仓储
        /// </summary>
        private MPPutInCouponInfoRepositoryAsync mpicRep => RepositoryContainer.Resolve<MPPutInCouponInfoRepositoryAsync>();

        /// <summary>
        /// 后台发券模板表-异步仓储
        /// </summary>
        private MPPutInCouponRuleRepositoryAsync mpicrRep => RepositoryContainer.Resolve<MPPutInCouponRuleRepositoryAsync>();

        /// <summary>
        /// 投放券管理-异步仓储
        /// </summary>
        private PutInCouponManageRepositoryAsync picmRepAsync => RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();

        /// <summary>
        /// 后台发券服务
        /// </summary>
        private static MPPutInCouponService mppicService => new MPPutInCouponService();

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olRepAsync => RepositoryContainer.Resolve<OperatingLogRepositoryAsync>();
        #endregion


        #region 执行数据接收并导入

        /// <summary>
        /// 执行数据接收并导入
        /// 2023-11-03 BI反馈该功能已下线
        /// </summary>
        /// <returns></returns>
        [Obsolete("2023-11-03 BI反馈该功能已下线", error: false)]
        public async Task<JobResponse<string>> ImportBIMPPutInCouponUserInfo()
        {
            //const int PAGESIZE = 1000;

            //#region 查询出排队中的记录导出任务
            ////查询条件：当前后台投放券模板状态锁定，BI投放类型，可能还有一个
            //var filterForMPICR = MPPutInCouponRuleRepositoryAsync.Filter.Where(x => x.PutInState == MPPutInState.ThirdMPWaitLoad
            //&& (x.ThirdType == MpPutInCouponType.BI || x.ThirdType == MpPutInCouponType.Marketing));
            ////var filterForMPICR = MPPutInCouponRuleRepositoryAsync.Filter.And(
            ////    MPPutInCouponRuleRepositoryAsync.Filter.Eq(nameof(MPPutInCouponRule.PutInState), MPPutInState.ThirdMPWaitLoad),
            ////    MPPutInCouponRuleRepositoryAsync.Filter.Eq(nameof(MPPutInCouponRule.ThirdType), MpPutInCouponType.BI));
            //var mpicr = await mpicrRep.GetAsync(filterForMPICR).ConfigureAwait(false);
            //if (mpicr == null)
            //{
            //    return JobResponse.Ok(null, "暂无待处理任务");
            //}
            //#endregion

            ////先修改当前的状态为处理中
            //await mpicrRep.UpdatePutInState(mpicr.ID, MPPutInState.ThirdMPLoading, mpicr.CreateID, mpicr.CreateName, mpicr.MallID);

            //CouponPushModelRequest param = new CouponPushModelRequest()
            //{
            //    Code = mpicr.ThirdCode,
            //    CreateUserID = mpicr.CreateID,
            //    Source = CouponBusiness.GetBISource(mpicr.ThirdType)
            //};
            ////查询数量，方便分页查询
            //var countData = Mallcoo.BI.API.Client.APIClient.GetInstance.GetCouponUserCount(param);
            //if (countData.Code != 1)//失败
            //{
            //    await this.Failure(mpicr.ID, mpicr.CreateID, mpicr.CreateName, mpicr.MallID);
            //}
            //int pageCount = ((int)countData.Data - 1) / PAGESIZE + 1;

            ////await mppicService.DelOtherInfo(itemForBITask.MallID, itemForBITask.ID);//以前的逻辑,以后做重试的时候，这边功能打开
            //int userCount = 0;
            ////开始分页查询
            //for (int i = 0; i < pageCount; i++)
            //{
            //    CouponPushModelRequest requestForUserList = new CouponPushModelRequest()
            //    {
            //        Code = mpicr.ThirdCode,
            //        CreateUserID = mpicr.CreateID,
            //        PageSize = PAGESIZE,
            //        PageIndex = i + 1,
            //        Source = CouponBusiness.GetBISource(mpicr.ThirdType)
            //    };
            //    var responseForUserResult = await Mallcoo.BI.API.Client.APIClient.GetInstance.GetCouponUserListAsync(requestForUserList).ConfigureAwait(false);
            //    if (responseForUserResult.Code != 1)//查询券报错，要做相应的券的状态处理
            //    {
            //        await this.Failure(mpicr.ID, mpicr.CreateID, mpicr.CreateName, mpicr.MallID);
            //    }

            //    userCount += responseForUserResult.Data.Records.Count();

            //    #region 这边按照投放渠道进行分组插入

            //    int rank = 1;//排序字段

            //    //投放券模板，进行投放
            //    var picmIDList = mpicr.PICMList.FindAll(x => x.State == State.Normal).Select(x => x.PutInCouponManageID).ToList();
            //    //获取所有已经投放的券模板
            //    var picmList = await picmRepAsync.GetList(picmIDList);
            //    foreach (var item in picmList)
            //    {
            //        //进行卡券信息数据整形，并批量查询
            //        var couponList = new List<MPPutInCouponInfo>();
            //        foreach (var itemForcouponinfo in responseForUserResult.Data.Records)
            //        {
            //            var mpCouponInfo = new MPPutInCouponInfo();
            //            if (itemForcouponinfo.UID == 0 && string.IsNullOrWhiteSpace(itemForcouponinfo.Mobile) && string.IsNullOrWhiteSpace(itemForcouponinfo.CardNo))
            //            {
            //                continue;
            //            }
            //            mpCouponInfo.UserID = itemForcouponinfo.UID;
            //            mpCouponInfo.MallID = mpicr.MallID;
            //            mpCouponInfo.CardNumber = itemForcouponinfo.CardNo;
            //            mpCouponInfo.PhoneNumber = itemForcouponinfo.Mobile;
            //            mpCouponInfo.MPPutInCouponRuleID = mpicr.ID;
            //            mpCouponInfo.IsSend = false;
            //            mpCouponInfo.IsSuccess = false;
            //            mpCouponInfo.IsEnable = null;
            //            //增加卡券模板ID和卡券Rank
            //            mpCouponInfo.CardVoucherRuleID = item.CardVoucherRuleID;
            //            mpCouponInfo.Rank = rank;
            //            couponList.Add(mpCouponInfo);
            //        }
            //        await mpicRep.AddList(couponList);//批量插入数据，加入状态的修改

            //        //增加后台发券明细数据的操作日志
            //        await olRepAsync.Add(new OperatingLog()
            //        {
            //            ContentAfter = couponList,
            //            MallID = mpicr.MallID,
            //            OperatingID = mpicr.CreateID,
            //            OperatingName = mpicr.CreateName,
            //            OperatingTime = DateTime.Now,
            //            TableName = nameof(MPPutInCouponInfo),
            //            Type = LogType.Add
            //        });
            //        rank++;//进行rank加1
            //    }
            //}
            //#endregion

            ////如果说用户数量和查询的数量是否相当
            //if (userCount != (int)countData.Data)
            //{
            //    await this.Failure(mpicr.ID, mpicr.CreateID, mpicr.CreateName, mpicr.MallID);
            //}

            ////准备完成之后进行后台投放券模板的状态和状态检查
            //await mppicService.UpdatePutInStateToSave(mpicr.MallID, mpicr.ID, mpicr.CreateID, mpicr.CreateName).ConfigureAwait(false);


            return JobResponse.Ok(null, "任务执行完成");
        }

        #endregion

        #region 异常状态

        /// <summary>
        /// 进行异常信息处理，此处将会改成统一的投放状态管理方法
        /// </summary>
        /// <returns></returns>
        private async Task Failure(long mpicrID, long updateId, string updateName, long mallID)
        {
            ////单次执行失败之后，进行状态变更，状态变成传输失败
            await mpicrRep.UpdatePutInState(mpicrID, MPPutInState.ThirdMPFail, updateId, updateName, mallID);
        }

        #endregion
    }
}
