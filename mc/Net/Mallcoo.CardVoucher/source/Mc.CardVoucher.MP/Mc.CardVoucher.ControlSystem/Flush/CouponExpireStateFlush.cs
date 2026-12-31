using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Flush
{
    /// <summary>
    /// 优化后的自动过期任务，将只要是到了过期时间的卡券全部置为过期状态了
    /// 没有做 State == State.Normal 和 UseState = UseState.Normal 的条件限制
    /// 现在需要将这部分数据的卡券状态，从“已过期”刷新回“待使用”
    /// 大概是“核销时间”和“过期时间”在 2018-11-16 00:00:01 到 2018-11-26 23:59:59 之间的券，可能会被变更为此状态
    /// </summary>
    public class CouponExpireStateFlush
    {
        #region GetInstance
        private static Lazy<CouponExpireStateFlush> _lazy = new Lazy<CouponExpireStateFlush>(() => { return new CouponExpireStateFlush(); });
        public static CouponExpireStateFlush GetInstance
        {
            get { return _lazy.Value; }
        }
        private CouponExpireStateFlush() { }
        #endregion

        //#region Init
        ///// <summary>
        ///// 卡券信息-异步仓储
        ///// </summary>
        //private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        ///// <summary>
        ///// 卡券生命周期 - 异步仓储
        ///// </summary>
        //private CouponLifeCycleRepositoryAsync CouponLifeRepAsync => RepositoryContainer.Resolve<CouponLifeCycleRepositoryAsync>();
        //#endregion

        ///// <summary>
        ///// 每批次获取的数据量
        ///// </summary>
        //private const int LIMIT = 1000;

        ///// <summary>
        ///// 记录ID的文件路径
        ///// </summary>
        //private string IDFilePath = AppDomain.CurrentDomain.BaseDirectory;

        ///// <summary>
        ///// 需要处理卡券数据的时间段
        ///// </summary>
        //private readonly DateTime OperatorTimeStart = DateTime.Parse("2018-11-16 00:00:01");
        //private readonly DateTime OperatorTimeEnd = DateTime.Parse("2018-11-26 23:59:59");

        ///// <summary>
        ///// 刷新数据
        ///// </summary>
        ///// <returns></returns>
        //public async Task Flush()
        //{
        //    var nowTime = DateTime.Now;

        //    IDFilePath = IDFilePath + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";

        //    await FlushExpireState();

        //    Console.WriteLine("恭喜，流程全部完成");
        //    Console.WriteLine("记录文件就存放在：{0}", IDFilePath);
        //}

        //private async Task FlushExpireState(int pageIndex = 1)
        //{
        //    Console.WriteLine("开始执行本批次数据");

        //    var cviList = await CouponRepAsync.GetListByOperatorTime(OperatorTimeStart, OperatorTimeEnd, pageIndex, LIMIT);
        //    if (cviList == null || cviList.Count == 0) { return; }

        //    #region 获取所有很可能有问题的券集合
        //    List<CardVoucherInfo> cvi_NeedGetLife_List = new List<CardVoucherInfo>();
        //    foreach (var cvi in cviList)
        //    {
        //        //当券有核销信息且处于“已过期”状态时，则基本表示需要处理
        //        if (cvi.OperatorMallID > 0 && cvi.UseState == Enum.UseCouponState.Expire)
        //        {
        //            cvi_NeedGetLife_List.Add(cvi);
        //        }
        //    }
        //    #endregion

        //    //可能需要处理的卡券的进一步处理
        //    await CVIHandle(cvi_NeedGetLife_List);

        //    #region 开始执行下一批
        //    if (cviList.Count >= LIMIT)
        //    {
        //        pageIndex++;
        //        await FlushExpireState(pageIndex);
        //    }
        //    #endregion
        //}

        ///// <summary>
        ///// 可能需要处理的卡券的进一步处理
        ///// </summary>
        ///// <param name="cviList">可能需要处理的卡券集合</param>
        ///// <returns></returns>
        //private async Task CVIHandle(List<CardVoucherInfo> cviList)
        //{
        //    if (cviList.Count == 0)
        //    {
        //        Console.WriteLine("本批次无卡券需要处理");
        //        return;
        //    }

        //    //获取其对应的券生命周期集合
        //    List<long> mallIDList = cviList.Select(x => x.MallID).ToList();
        //    List<long> cviIDList = cviList.Select(x => x.ID).ToList();
        //    var couponLifeList = await CouponLifeRepAsync.GetListByCVIIDList(mallIDList, cviIDList);
        //    if (couponLifeList == null)
        //    {
        //        couponLifeList = new List<CouponLifeCycle>();
        //    }

        //    #region 获取所有一定需要修改状态的卡券集合
        //    List<CardVoucherInfo> cvi_NeedUpdate_List = new List<CardVoucherInfo>();
        //    foreach (var cvi in cviList)
        //    {
        //        var couponLife_GetList = couponLifeList.Where(x => x.MallID == cvi.MallID && x.CardVoucherInfoID == cvi.ID);
        //        //通过生命周期判断，看是否需要修改
        //        if (CouponLifeCheck(couponLife_GetList))
        //        {
        //            cvi_NeedUpdate_List.Add(cvi);
        //        }
        //    }
        //    #endregion

        //    Console.WriteLine("本批次可能需要修改的卡券条数：{0}，一定需要修改的卡券条数：{1}", cviList.Count, cvi_NeedUpdate_List.Count);

        //    #region 开始修改卡券状态
        //    List<long> cviID_NeedUpdate_List = cvi_NeedUpdate_List.Select(x => x.ID).ToList();
        //    await CouponRepAsync.UpdateUseStateByIDs(cviID_NeedUpdate_List);
        //    #endregion

        //    //记录修改的卡券ID
        //    RecordIDInFile(cviID_NeedUpdate_List.Select(x => x.ToString()).ToList());
        //}

        ///// <summary>
        ///// 卡券对应的生命周期集合检查
        ///// </summary>
        ///// <param name="couponLifeList">生命周期集合检查</param>
        ///// <returns></returns>
        //private bool CouponLifeCheck(IEnumerable<CouponLifeCycle> couponLifeList)
        //{
        //    //发券 -> 核销
        //    if (couponLifeList == null || couponLifeList.Count() == 2) { return true; }

        //    //获取总共核销的次数
        //    var useList = couponLifeList.Where(x => x.ChangeType == Enum.CouponChangeType.Use);
        //    //获取总共撤销的次数
        //    var cancelUseList = couponLifeList.Where(x => x.ChangeType == Enum.CouponChangeType.CancelVerification);
        //    //发券 -> 核销 -> 撤销核销 -> 核销
        //    if (couponLifeList.Count() == 4 && useList != null && useList.Count() == 2 && cancelUseList != null && cancelUseList.Count() == 1)
        //    {
        //        return true;
        //    }

        //    return false;
        //}

        ///// <summary>
        ///// 将ID写入文件，一行一个ID
        ///// </summary>
        ///// <param name="IDList"></param>
        //private void RecordIDInFile(List<string> IDList)
        //{
        //    System.IO.File.AppendAllLines(IDFilePath, IDList);
        //}
    }
}
