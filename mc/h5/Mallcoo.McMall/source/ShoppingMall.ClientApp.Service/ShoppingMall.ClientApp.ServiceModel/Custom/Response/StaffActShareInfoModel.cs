using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 员工分享页面
    /// </summary>
    public class StaffActShareInfoModel
    {
        /// <summary>
        /// 是否已领取
        /// </summary>
        public bool Received { get; set; }

        /// <summary>
        /// 是否可领取
        /// </summary>
        public bool CanReceive { get; set; }

        /// <summary>
        /// 按钮描述 仅canreceivew为false 时，有数据
        /// </summary>
        public string BtnDesc { get; set; }

        public StaffActShareInfoModel()
        {
        }

        public StaffActShareInfoModel( bool canReceive, string btnDesc,bool received=false)
        {
            Received = received;
            CanReceive = canReceive;
            BtnDesc = btnDesc;
        }
    }
}
