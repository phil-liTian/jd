using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MemberCard
{
    public class GetMallCardDetailResponse : ResponseModel<GetMallCardDetailModel>
    {
    }
    public class GetMallCardDetailModel
    {
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        public string Name { get; set; }
        public string NickName { get; set; }
        public int Gender { get; set; }
        public double Bonus { get; set; }
        public string CreateTime { get; set; }
        public string CardTypeName { get; set; }
        public int MemberProStatus { get; set; }
        public string MemberProTypeName { get; set; }
        public string[] Tags { get; set; }

    }
}
