using Mc.Custom.Enum.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 会员日返回值
    /// </summary>
    public class XTDMemberDayResponse : ResponseModel<XTDMemberDayPageModel>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class XTDMemberDayPageModel
    {

        /// <summary>
        /// 配置名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public PublishStatus Status { get; set; }
        /// <summary>
        /// 页面标题=>最多十个字
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 头部图片
        /// </summary>
        public string HeadPicture { get; set; }
        /// <summary>
        /// 有效期-开始
        /// </summary>
        public DateTime StartTime { set { _start = value; } }

        private DateTime _start;
        /// <summary>
        /// 有效期-开始（时间戳）
        /// </summary>
        public long _StartTime
        {
            get
            {
                if (_start > DateTime.MinValue)
                {
                    return ((_start.ToUniversalTime().Ticks - 621355968000000000) / 10000);
                }
                return 0;
            }
        }

        /// <summary>
        /// 有效期-结束
        /// </summary>
        public DateTime EndTime { set { _end = value; } }

        private DateTime _end;
        /// <summary>
        /// 有效期-结束(时间戳)
        /// </summary>
        public long _EndTime
        {
            get
            {
                if (_end > DateTime.MinValue)
                {
                    return ((_end.ToUniversalTime().Ticks - 621355968000000000) / 10000);
                }
                return 0;
            }
        }
        /// <summary>
        /// 服务器当前时间
        /// </summary>
       // public DateTime CurrentTime { set { current = DateTime.Now; } }

        private DateTime current= DateTime.Now;
        /// <summary>
        /// 服务器当前时间(时间戳)
        /// </summary>
        public long _CurrentTime
        {
            get
            {
                if (current > DateTime.MinValue)
                {
                    return ((current.ToUniversalTime().Ticks - 621355968000000000) / 10000);
                }
                return 0;
            }
        }
        /// <summary>
        /// 模板ID
        /// </summary>
        public string TemplateCode { get; set; }
        /// <summary>
        /// 页面配置
        /// </summary>
        public string PageContent { get; set; }
    }
}
