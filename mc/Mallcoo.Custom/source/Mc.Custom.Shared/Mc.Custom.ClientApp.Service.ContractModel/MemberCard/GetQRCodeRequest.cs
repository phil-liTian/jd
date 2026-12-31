using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MemberCard
{
    public class GetQRCodeRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }

    }


    public class GetQRCodeResponse : ResponseModel<GenerateQRCodeModel>
    {

    }
    public class GenerateQRCodeModel
    {
        // 服务响应结果码
        public int result_code { get; set; }
        // 服务响应消息
        public string result_msg { get; set; }
        // 响应数据
        public GetQRCodeModel data { get; set; }
    }

    public class GetQRCodeModel
    {

        //可用积分价值（金额）	decimal
        public double usableScoreWorth { get; set; }

        //状态 int
        public int status { get; set; }

        // 等级编号 String
        public string grade { get; set; }

        // 会员卡等级编号 int
        public int clubId { get; set; }

        // 可用积分 int
        public int usableScore { get; set; }

        //会员卡编号 long
        public int cardId { get; set; }

        // 二维码 string
        public string qrCode { get; set; }

        // 会员编号 string
        public string cid { get; set; }

        // 会员名称 string
        public string name { get; set; }

        // 手机号 string
        public string mobile { get; set; }

        // 会员卡号 string
        public string cardNo { get; set; }

        // 会员卡名称 string
        public string cardName { get; set; }

        // 会员卡等级名称 string
        public string clubName { get; set; }


    }
}
