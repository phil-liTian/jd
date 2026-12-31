using Mc.Park.DiscountService.ContractModel;
using Org.BouncyCastle.Asn1.Ocsp;
using Raven.Rpc.IContractModel;

namespace Mc.Park.DiscountService.WebApi.Util
{
    public class EncryptRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 加密后的参数，前端把json参数加密后传到后端，通过解析成Json后再转换成原参数
        /// </summary>
        public String Data { get; set; }

        /// <summary>
        /// 来源，默认为0，0为H5，1为小程序
        /// </summary>
        public int Channel { get; set; } = 0;

        /// <summary>
        /// 
        /// </summary>
        public GetDiscountRequest requestDes { get; set; }

        public string GetSearchKey()
        {
            try
            {
                GetDiscountRequest requestDes = DecryptionHelper.DecryptAndParse<GetDiscountRequest>(new EncryptRequest()
                {
                    Data = this.Data,
                    Channel = this.Channel
                });

                if (requestDes == null)
                {
                    return "";
                }
                this.requestDes = requestDes;
                return $"{requestDes.MallID} {requestDes.BusiType}";
            }
            catch (Exception)
            {
                return "";
            }
        }
    }
}
