using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.XFZS
{
    public class XFZSChatModel
    {
        /// <summary>
        /// 当前回话唯一标识
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 是否结束
        /// </summary>
        public bool Finish { get; set; }

        /// <summary>
        /// 回复内容
        /// </summary>
        public List<ChoiceModel> Choices { get; set; }

        /// <summary>
        /// 接口描述信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 场景ID（接口区分对应场景后，会将新的场景ID返回在此处）
        /// </summary>
        public string ScenarioIdNo { get; set; }

        /// <summary>
        /// 切换主场景（true：切换了，false：未切换）
        /// </summary>
        public bool SwitchMain { get; set; }

        public XFZSChatModel()
        {
            Choices = new List<ChoiceModel>();
        }
    }
}
