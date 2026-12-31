using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HFWK
{
    public class OpenMallCardRequest : BusinessSourceModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        /// <summary>
        /// 加密后的会员卡号
        /// </summary>
        public string q { get; set; }
        public string UserName { get; set; }
        public byte Gender { get; set; }
        public string Birthday { get; set; }
        public string Address { get; set; }
        /// <summary>
        /// 车牌
        /// </summary>
        public string Plate { get; set; }

        public string HasChildren { get; set; }
        /// <summary>
        /// 子女生日
        /// </summary>
        public object ChildrenBirthday { get; set; }
        /// <summary>
        /// 结婚纪念日
        /// </summary>
        public object WeddingAnniversary { get; set; }
        public DataSource DataSource { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
}
