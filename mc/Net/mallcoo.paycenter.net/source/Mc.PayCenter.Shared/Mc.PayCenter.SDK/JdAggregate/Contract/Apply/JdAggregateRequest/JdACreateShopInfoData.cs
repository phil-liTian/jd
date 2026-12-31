using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate
{
    /// <summary>
    /// 京东聚合支付新增店铺信息接口
    /// </summary>
    public class JdACreateShopInfoData
    {
        /// <summary>
        /// 代理商编号
        /// </summary>
        [JsonProperty("agentNum")]
        public string AgentNum { get; set; }
        /// <summary>
        /// 商户编号
        /// </summary>
        [HttpParam("customerNum")]
        [JsonProperty("CustomerNum")]
        public string CustomerNum { get; set; }

        /// <summary>
        /// 店铺名称
        /// </summary>
        [JsonProperty("shopName")]
        public string ShopName { get; set; }
        /// <summary>
        /// 店铺地址
        /// </summary>
        [JsonProperty("address")]
        public string Address { get; set; }
        /// <summary>
        /// 店铺一级行业
        /// </summary>
        [JsonProperty("oneIndustry")]
        public string OneIndustry { get; set; }
        /// <summary>
        /// 店铺二级行业
        /// </summary>
        [JsonProperty("twoIndustry")]
        public string TwoIndustry { get; set; }
        /// <summary>
        /// 店铺联系人手机号
        /// </summary>
        [JsonProperty("mobilePhone")]
        public string MobilePhone { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        [JsonProperty("mapLng")]
        public string MapLng { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        [JsonProperty("mapLat")]
        public string MapLat { get; set; }

        /// <summary>
        /// 门店所属省，白条必传
        /// </summary>
        [JsonProperty("province")]
        public string Province { get; set; }
        /// <summary>
        /// 门店所属城市，白条必传
        /// </summary>
        [JsonProperty("city")]
        public string City { get; set; }
        /// <summary>
        ///门店所属地区，白条必传
        /// </summary>
        [JsonProperty("district")]
        public string District { get; set; }
        
        /// <summary>
        /// 经营类型
        /// </summary>
        [JsonProperty("microBizType")]
        public string MicroBizType { get; set; }
        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="info"></param>
        /// <param name="settleAccount"></param>
        /// <param name="account"></param>
        public JdACreateShopInfoData(JdaShopApplyMentsInfo info, Entity.Apply.JdaApplyAccount account)
        {
            AgentNum = account.AgentNum;
            CustomerNum = info.CustomerNum;
            ShopName = info.ShopName;
            Address = info.Address;
            OneIndustry = info.OneIndustry;
            TwoIndustry = info.TwoIndustry;
            MobilePhone = info.MobilePhone;
            MapLng = info.MapLng;
            MapLat = info.MapLat;
            if (info.CustomerType ==JdACustomerType.PERSON)
            {
                MicroBizType=   System.Enum.GetName(typeof(JdAMicroBizType), info.MicroBizType);
            }
            if (account.ApplyChannel == Enum.ApplyChannelType.JdaWhiteBill)
            {
                Province = info.Province;
                City = info.City;
                District = info.District;
            }
        }

        /// <summary>
        /// 关联商户加载数据
        /// </summary>
        /// <param name="info"></param>
        /// <param name="account"></param>
        public JdACreateShopInfoData(Entity.JdaRelateAccount account,JdaShopApplyMentsInfo info)
        {
            AgentNum = account.AgentNum;
            CustomerNum = info.CustomerNum;
            ShopName = info.ShopName;
            Address = info.Address;
            OneIndustry = info.OneIndustry;
            TwoIndustry = info.TwoIndustry;
            MobilePhone = info.MobilePhone;
            MapLng = info.MapLng;
            MapLat = info.MapLat;
            Province = info.Province;
            City = info.City;
            District = info.District;
            if (info.CustomerType == JdACustomerType.PERSON)
            {
                MicroBizType = System.Enum.GetName(typeof(JdAMicroBizType), info.MicroBizType);
            }
        }
        /// <summary>
        /// 管理商户创建店铺
        /// </summary>
        /// <param name="account"></param>
        /// <param name="info"></param>
        /// <param name="relateInfo"></param>
        public JdACreateShopInfoData(Entity.JdaRelateAccount account, JdaShopApplyMentsInfo info, JdaShopApplyMentsInfo relateInfo)
        {
            AgentNum = account.AgentNum;
            CustomerNum = relateInfo.CustomerNum;
            ShopName = info.ShopName;
            Address = info.Address;
            OneIndustry = info.OneIndustry;
            TwoIndustry = info.TwoIndustry;
            MobilePhone = info.MobilePhone;
            MapLng = info.MapLng;
            MapLat = info.MapLat;
            Province = relateInfo.Province;
            City = relateInfo.City;
            District = relateInfo.District;
            if (relateInfo.CustomerType == JdACustomerType.PERSON)
            {
                MicroBizType = System.Enum.GetName(typeof(JdAMicroBizType), relateInfo.MicroBizType);
            }
        }
    }
}
