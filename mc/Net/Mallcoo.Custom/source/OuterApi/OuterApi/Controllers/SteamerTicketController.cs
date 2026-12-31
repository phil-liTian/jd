using EmitMapper;
using Mc.Custom.ClientApp.Service.ContractModel.CustomMemberRights;
using Mc.Custom.ClientApp.Service.ContractModel.IFS;
using Mc.OuterAPI.AllClient.Entity.SteamerTicket;
using OuterApi.Models.HengLong;
using OuterApi.Models.SteamerTicket;
using OuterApi.Models.WeBank;
using OuterApi.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace OuterApi.Controllers
{
    /// <summary>
    /// 船票 客运系统对接
    /// </summary>
    public class SteamerTicketController : BaseApiController
    {

        /// <summary>
        /// 船票信息变更通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Information/Notify")]
        [HttpPost]
        public async Task<SteamerTicketResponse> InformationNotify([FromBody]SteamerTicketFromRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.data))
            {
                return new SteamerTicketResponse
                {
                    Code = 1006,
                    Message = "data格式无效",
                    Successful = false
                };
            }
            // 解析XML数据
            SteamerTicketFromData fromData = null;
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(SteamerTicketFromData));
                using (StringReader reader = new StringReader(request.data))
                {
                    fromData = (SteamerTicketFromData)serializer.Deserialize(reader);
                }
            }
            catch (Exception ex){ }

            //if (fromData == null)
            //{
            //    return new SteamerTicketResponse
            //    {
            //        Code = 1006,
            //        Message = "data格式无效",
            //        Successful = false
            //    };
            //}

            var requestData = ObjectMapperManager.DefaultInstance.GetMapper<SteamerTicketFromData, SteamerTicketRequest>().Map(fromData);
            if (requestData == null)
            {
                return new SteamerTicketResponse
                {
                    Code = 1006,
                    Message = "data格式无效",
                    Successful = false
                };
            }

            requestData.AppKey = request.app_key;
            requestData.ADDate = request.date;
            requestData.IePort = request.ie_port;
            requestData.IeFlag = request.ie_flag;
            requestData.ShipCode = request.ship_code;
            requestData.ShipType = request.ship_type;
            requestData.Voyage = request.voyage;

            var result = await Mc.OuterAPI.AllClient.APIClientV3.GetInstance.SteamerTicketInformationNotify(requestData);
            if (result.Code == 1 && result.Data != null)
            {
                return new SteamerTicketResponse
                {
                    Code = result.Data.bizCode,
                    Message = result.Data.msg,
                    Successful = result.Data.bizCode == 1000 ? true : false,
                };
            }
            return new SteamerTicketResponse
            {
                Code = 1007,
                Message = "数据上传失败",
                Successful = false
            };
        }


    }
}