using System;
using Mc.Incentive.Enum;

namespace Mc.Incentive.ClientApp.Business
{
    /// <summary>
    /// 将枚举转换成对应的中文描述
    /// </summary>
    public class EnumToDescBusiness
    {
        /// <summary>
        /// 将IncentiveOrder.OrderState转换成前端的描述
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string OrderStateToDesc(OrderStateType type)
        {
            string desc = "";
            switch (type)
            {
                case OrderStateType.Success:
                    desc = "参与成功";
                    break;
                case OrderStateType.ProcessWait:
                case OrderStateType.Processing:
                    desc = "处理中";
                    break;
                case OrderStateType.Fail:
                    desc = "参与失败";
                    break;
            }
            return desc;
        }

        /// <summary>
        /// 将消费小票在满赠中的状态转换为前端的描述
        /// </summary>
        /// <param name="CBHState"></param>
        /// <returns></returns>
        public static string CBHStateToDesc(int CBHState)
        {
            String desc = "";
            switch (CBHState)
            {
                case 1:
                    break;
                case 2:
                    desc = "（已参与）";
                    break;
                case 3:
                    desc = "（不满足）";
                    break;
                case 4:
                    desc = "（商户不存在）";
                    break;
            }
            return desc;
        }
    }
}
