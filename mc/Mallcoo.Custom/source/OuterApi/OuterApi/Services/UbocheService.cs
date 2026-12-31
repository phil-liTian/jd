using Mc.Custom.BIAPIClient.ContractModel;
using Newtonsoft.Json;
using OuterApi.Common;
using OuterApi.Models.Uboche;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace OuterApi.Services
{
    public class UbocheService
    {
        public async Task API(long mallId, string statusDataJson)
        {
            try
            {
                SPLBIResponse res = null;
                var statusData = Newtonsoft.Json.JsonConvert.DeserializeObject<RequestStatusData>(statusDataJson);
                switch (statusData.status)
                {
                    case "400":
                        res = await ParkingIn(mallId, statusData);
                        break;
                    case "800":
                        res = await ValetParking(mallId, statusData);
                        break;
                }
                if (res != null)
                {
                    if (res.code == 1)
                    {
                        await Util.LoggerHelper.GetInstance.LogInfo(JsonConvert.SerializeObject(res));
                    }
                    else
                    {
                        await Util.LoggerHelper.GetInstance.LogWaring(JsonConvert.SerializeObject(res));
                    }
                }
            }
            catch (Exception ex)
            {
                await Util.LoggerHelper.GetInstance.LogError($"{ex.Message} | {ex.StackTrace}");
            }
        }

        public async Task<SPLBIResponse> ParkingIn(long mallId, RequestStatusData statusData)
        {
            if (string.IsNullOrWhiteSpace(statusData.user?.mobile))
            {
                return null;
            }
            var biEvent = new Mc.Custom.BIAPIClient.ContractModel.SPLBI.ParkingInEven()
            {
                unique_id = $"{statusData.order_id}",
                sys_source_code = "youbo",
                mobile_number = statusData.user.mobile,
                plate_number = statusData.car?.plate,
                order_number = statusData.order_id,
                car_model = statusData.car?.car_style,
                service_station = statusData.station_name,
                parking_time = statusData.status_log?.FirstOrDefault(o => o.status == "400")?.created.TimeStampToDateTime(),
            };
            //获取用户信息
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = mallId,
                Mobile = statusData.user?.mobile
            });
            if (mallcardRes.Code == 1)
            {
                biEvent.membership_id = mallcardRes.Data?.CardNo;
                biEvent.membership_tier = mallcardRes.Data?.CardTitle;
            }
            biEvent.SetTime(statusData.event_time.TimeStampToDateTime());
            return await Mc.Custom.BIAPIClient.APIClient.GetInstance.SPLBIEventImport(biEvent, mallId, "EventImportParkingIn");
        }
        public async Task<SPLBIResponse> ValetParking(long mallId, RequestStatusData statusData)
        {
            if (string.IsNullOrWhiteSpace(statusData.user?.mobile))
            {
                return null;
            }
            var biEvent = new Mc.Custom.BIAPIClient.ContractModel.SPLBI.ValetParkingEvent()
            {
                unique_id = $"{statusData.order_id}",
                sys_source_code = "youbo",
                mobile_number = statusData.user.mobile,
                plate_number = statusData.car?.plate,
                order_number = statusData.order_id,
                amount_payable = statusData.parking_bill_info?.amounts_payable ?? 0,
                paid_amount = statusData.parking_bill_info?.total ?? 0,
                discount_amount = statusData.parking_bill_info?.discounted ?? 0,
                service_station = statusData.station_name,
                car_model = statusData.car?.car_style,
                car_brand = statusData.car?.car_style,
                parking_position = statusData.parking_location,
                user_name = statusData.user?.name,
                balance = statusData.user.account_balance,
                //add_on_service = statusData.
                //add_on_service_price =
                one_click_parking_time = statusData.status_log?.FirstOrDefault(o => o.status == "80")?.created.TimeStampToDateTime(),
                parking_start_time = statusData.status_log?.FirstOrDefault(o => o.status == "300")?.created.TimeStampToDateTime(),
                pickup_time = statusData.status_log?.FirstOrDefault(o => o.status == "500")?.created.TimeStampToDateTime(),
                confirm_time = statusData.status_log?.FirstOrDefault(o => o.status == "600")?.created.TimeStampToDateTime(),
                parking_time = statusData.status_log?.FirstOrDefault(o => o.status == "400")?.created.TimeStampToDateTime(),
                //parking_out_time = statusData.status_log?.FirstOrDefault(o => o.status == "")?.created.TimeStampToDateTime(),
                parking_driver = statusData.parking_driver?.name,
                delivery_driver = statusData.delivery_driver?.name,
            };
            //获取用户信息
            var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = mallId,
                Mobile = statusData.user?.mobile
            });
            if (mallcardRes.Code == 1)
            {
                biEvent.membership_id = mallcardRes.Data?.CardNo;
                biEvent.membership_tier = mallcardRes.Data?.CardTitle;
            }
            biEvent.SetTime(statusData.event_time.TimeStampToDateTime());
            if (biEvent.parking_start_time.HasValue)
            {
                biEvent.duration = (biEvent.GetTime() - biEvent.parking_start_time.Value).TotalMinutes;
            }
            return await Mc.Custom.BIAPIClient.APIClient.GetInstance.SPLBIEventImport(biEvent, mallId, "EventImportValetParking");
        }

        private async Task SaveOrder() { }
        private async Task QueryOrder() { }
    }
}