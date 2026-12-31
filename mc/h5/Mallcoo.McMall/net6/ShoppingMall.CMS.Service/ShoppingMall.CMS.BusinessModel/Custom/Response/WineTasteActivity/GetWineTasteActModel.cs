using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取品鉴会活动申请记录列表
    /// </summary>
    public class GetWineTasteActModel
    {
        /// <summary> 
        /// 主键Id
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 申请人
        /// </summary>
        public string Applicant { get; set; }

        /// <summary>
        /// 申请人ID
        /// </summary>
        public long ApplicantID { get; set; }

        /// <summary>
        /// 申请人手机号
        /// </summary>
        public string ApplicantMobile { get; set; }

        /// <summary>
        /// 主办方名称（活动参与经销商名称）
        /// </summary>
        public string Sponsor { get; set; }

        /// <summary>
        /// 主办方名称联系电话
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 主办方ID (经销商ID)
        /// </summary>
        public long SponsorID { get; set; }

        /// <summary>
        /// 主办方联系人
        /// </summary>
        public string Contacts { get; set; }

        /// <summary>
        /// 活动时间
        /// </summary>
        public string ActTime { get; set; }

        /// <summary>
        ///  品鉴会酒桌数
        /// </summary>
        public int DeskNbr { get; set; }

        /// <summary>
        /// 参数人数
        /// </summary>
        public int ParticipantsNbr { get; set; }


        /// <summary>
        /// 活动状态   1 |创建 10| 已创建  99| 删除
        /// </summary>
        public WineTasteActStatus ActStatus { get; set; }

        #region 品鉴会三五好友相关字段
        /// <summary>
        /// 是否已创建活动
        /// </summary>
        public bool IsAddTac { get; set; }

        /// <summary>
        /// 品鉴会三五好友活动ID（TastingActConfig.ID）
        /// </summary>
        public string TacID { get; set; }
        #endregion

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public string CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public string UpdateTime { get; set; }
    }
}
