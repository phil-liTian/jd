using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class MallCardThirdCModel
    {
        /// <summary>
        /// 选卡的html代码【弃用】
        /// </summary>
        public string CardHtml { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 卡号ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 第三方会员卡信息
        /// </summary>
        public List<ThirdCardInfo> ThirdCardList { get; set; }

        /// <summary>
        /// 选卡的相关字段集合
        /// </summary>
        public string OVList { get; set; }
    }

    public class ThirdCardInfo
    {
        /// <summary>
        /// 卡用户名称
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 卡号ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNO { get; set; }
        /// <summary>
        /// 卡名称（卡等级名称）
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 卡图片
        /// </summary>
        public string CardPhoto { get; set; }
    }

    public class MallCardThirdGetResponse : ResponseModel<MallCardThirdCModel>
    {

    }
}
