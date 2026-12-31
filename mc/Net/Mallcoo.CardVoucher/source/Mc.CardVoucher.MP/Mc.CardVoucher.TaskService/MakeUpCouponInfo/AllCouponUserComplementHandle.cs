using Mc.CardVoucher.TaskService.MakeUpCouponInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService
{
    ///// <summary>
    ///// 卡券用户信息补全任务 - 全量
    ///// </summary>
    //public class AllCouponUserComplementHandle : Handle
    //{
    //    #region GetInstance

    //    private static Lazy<AllCouponUserComplementHandle> _instance = new Lazy<AllCouponUserComplementHandle>(() => new AllCouponUserComplementHandle("【券信息中缺失的用户信息补偿【全部补偿】】"));
    //    public static AllCouponUserComplementHandle GetInstance
    //    {
    //        get { return _instance.Value; }
    //    }
    //    /// <summary>
    //    /// 私有构造函数
    //    /// </summary>
    //    /// <param name="serverName"></param>
    //    private AllCouponUserComplementHandle(string serverName) : base(serverName)
    //    {
    //        //base.isFirst = false;
    //    }

    //    #endregion
        
    //    #region 执行补偿券信息中的用户信息

    //    /// <summary>
    //    /// 设置时间
    //    /// </summary>
    //    /// <returns></returns>
    //    protected override TimeSpan GetIntervalMilliseconds()
    //    {
    //        return TimeSpan.FromMinutes(ConfigHelper.AllMakeCouponUserTaskTime);
    //    }

    //    /// <summary>
    //    /// 执行方法
    //    /// </summary>
    //    protected override Action ProcessWorkAction
    //    {
    //        get
    //        {
    //            return MakeUpCoupleWithUserMessage;
    //        }
    //    }
        
    //    /// <summary>
    //    /// 执行补偿券信息中的用户信息【快速补偿】
    //    /// </summary>
    //    private void MakeUpCoupleWithUserMessage()
    //    {
    //        try
    //        {
    //            Mc.Log.Log4Helper.GetInstance.Info("AllCouponUserComplementHandle Job Start");
                
    //            CouponUserComplementTask.GetInstance.MCUTProcess().Wait();
    //        }
    //        catch (Exception ex)
    //        {
    //            Mc.Log.Log4Helper.GetInstance.Info("AllCouponUserComplementHandle Error，Message：{0}", ex.ToString());
    //        }
    //    }
    //    #endregion
    //}
}
