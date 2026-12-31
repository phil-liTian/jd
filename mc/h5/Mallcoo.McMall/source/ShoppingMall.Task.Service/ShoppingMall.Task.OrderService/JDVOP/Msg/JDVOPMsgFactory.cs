using ShoppingMall.Enum.JDVOP;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.JDVOP.Msg
{
    /// <summary>
    /// VOP消息处理工厂
    /// </summary>
    internal class JDVOPMsgFactory
    {
        /// <summary>
        /// 所有实现了消息处理的对象
        /// </summary>
        private static ConcurrentDictionary<JDVOPMsgType, IJDVOPMsgHandle> _msgHandleDic = new ConcurrentDictionary<JDVOPMsgType, IJDVOPMsgHandle>();

        /// <summary>
        /// 获取对应处理对象
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        internal static IJDVOPMsgHandle Get(JDVOPMsgType type)
        {
            ConcurrentDictionary<JDVOPMsgType, IJDVOPMsgHandle> msgHandleDic = MsgHandleListToDic();
            if (!msgHandleDic.ContainsKey(type))
            {
                return null;
            }

            return msgHandleDic[type];
        }

        /// <summary>
        /// 获取消息处理的Dic
        /// </summary>
        /// <returns></returns>
        private static ConcurrentDictionary<JDVOPMsgType, IJDVOPMsgHandle> MsgHandleListToDic()
        {
            if (_msgHandleDic.Count > 0)
            {
                return _msgHandleDic;
            }

            List<IJDVOPMsgHandle> msgHandleList = ObjectFactory.GetInsByInterface<IJDVOPMsgHandle>();
            foreach (IJDVOPMsgHandle handle in msgHandleList)
            {
                _msgHandleDic.TryAdd(handle.GetMsgType(), handle);
            }

            return _msgHandleDic;
        }
    }
}
