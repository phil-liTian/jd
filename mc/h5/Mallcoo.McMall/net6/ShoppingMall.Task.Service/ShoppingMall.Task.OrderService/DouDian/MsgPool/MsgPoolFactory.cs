using ShoppingMall.Enum.DouDian;
using ShoppingMall.Task.OrderService.DouDian.MsgPool;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.DouDian
{
    /// <summary>
    /// 抖店消息处理工厂
    /// </summary>
    internal class MsgPoolFactory
    {
        /// <summary>
        /// 所有实现了消息处理的对象
        /// </summary>
        private static ConcurrentDictionary<DouDianMsgTagType, IMsgConsume> _msgHandleDic = new ConcurrentDictionary<DouDianMsgTagType, IMsgConsume>();

        /// <summary>
        /// 获取对应处理对象
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal static IMsgConsume Get(DouDianMsgTagType type)
        {
            ConcurrentDictionary<DouDianMsgTagType, IMsgConsume> msgHandleDic = MsgHandleListToDic();
            if (msgHandleDic.ContainsKey(type))
            {
                return msgHandleDic[type];
            }
            return null;
        }

        /// <summary>
        /// 获取消息处理的Dic
        /// </summary>
        /// <returns></returns>
        private static ConcurrentDictionary<DouDianMsgTagType, IMsgConsume> MsgHandleListToDic()
        {
            if (_msgHandleDic.Count > 0)
            {
                return _msgHandleDic;
            }

            List<IMsgConsume> msgHandleList = ObjectFactory.GetInsByInterface<IMsgConsume>();
            foreach (IMsgConsume handle in msgHandleList)
            {
                _msgHandleDic.TryAdd(handle.GetMsgTag(), handle);
            }

            return _msgHandleDic;
        }
    }
}
