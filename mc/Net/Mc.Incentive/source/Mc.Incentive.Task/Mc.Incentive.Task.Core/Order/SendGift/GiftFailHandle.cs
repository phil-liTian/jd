using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Core.Order.SendGift
{
    /// <summary>
    /// 对发放赠品出错的订单做处理任务
    /// </summary>
    [Obsolete]
    public class GiftFailHandle : Handle
    {
        #region GetInstance

        private static Lazy<GiftFailHandle> _instance = new Lazy<GiftFailHandle>(() => new GiftFailHandle("对发放赠品出错的订单做处理任务"));

        public static GiftFailHandle GetInstance
        {
            get { return _instance.Value; }
        }

        #endregion
        private GiftFailHandle(string serverName)
            : base(serverName, 30000)
        {
            
        }
        protected override Action ProcessWorkAction
        {
            get
            {
                return ProcessWork;
            }
        }

        private new void ProcessWork()
        {
            GiftFailTask.GetInstance.UpdateGiftFail().Wait();
        }

        protected override Action StopCheckAction
        {
            get
            {
                return null;
            }
        }
    }
}
