using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Event
{
    public class EditEventConfigRequest : BaseRequest
    {

        /// <summary>
        /// 分组id
        /// </summary>
        public string GroupId { get; set; }
        /// <summary>
        /// 自定义事件处理地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 事件id
        /// </summary>
        public string EventId { get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        public string EventName { get; set; }

        /// <summary>
        /// 交换机名称
        /// </summary>
        public string ExChangeName { get; set; }

        /// <summary>
        /// 路由Key
        /// </summary>
        public string RouteKey { get; set; }

        /// <summary>
        /// 队列名称
        /// </summary>
        public string QueueName { get; set; }

        /// <summary>
        /// 扩展配置Key
        /// </summary>
        public string MallExConfigKey { get; set; }

        /// <summary>
        /// 事件类型
        /// 1：添加订阅
        /// 0：取消订阅
        /// </summary>
        public int? EventType { get; set; }


        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }


        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; }
        public string exchangeType { get; set; }
        /// <summary>
        /// 服务器数量
        /// </summary>
        public int ServiceCount { get; set; }

        /// <summary>
        /// MQ服务器地址
        /// </summary>
        public string MQConnectionStr { get; set; }

        /// <summary>
        /// 当前配置适用mallid
        /// </summary>
        public List<long> execMallids { get; set; }
        /// <summary>
        /// 附加参数
        /// </summary>
        public Dictionary<string, string> ExtendConfig { get; set; }
        private bool? edit;
        public bool Edit { get => edit == null ? true : edit.Value; set => edit = value; }

        public override string verify()
        {
            if (string.IsNullOrEmpty(GroupId))
            {
                return "GroupId不能为空";
            }
            if (string.IsNullOrEmpty(EventId))
            {
                return "EventId不能为空";
            }
            if (Edit)
            {
                if (string.IsNullOrEmpty(Url))
                {
                    return "Url不能为空";
                }
                if (string.IsNullOrEmpty(EventName))
                {
                    return "EventName不能为空";
                }
                if (string.IsNullOrEmpty(ExChangeName))
                {
                    return "ExChangeName不能为空";
                }
                if (string.IsNullOrEmpty(RouteKey))
                {
                    return "RouteKey不能为空";
                }
                if (string.IsNullOrEmpty(QueueName))
                {
                    return "QueueName不能为空";
                }
                if (string.IsNullOrEmpty(MallExConfigKey))
                {
                    return "MallExConfigKey不能为空";
                }
                if (ServiceCount <= 0)
                {
                    return "服务器数量错误";
                }
            }
            else
            {
               if (EventType == null)
                {
                    return "EventType不能为空";
                }
            }
            return base.verify();
        }
    }
}
