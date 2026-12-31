using Mc.Tuan.Enum;
using Mc.Tuan.MP.WebSite.Filter;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.MP.WebSite.Controllers
{
    public class DevController : BaseController
    {


        private static readonly string tuanServiceName = "http://tuan.service-p.mallcoo.cn/";
        // GET: Dev
        [CheckPermission(TuanPermissionList.tuan_Edit)]
        public ActionResult ReDeliveryCoupon(string id)
        {
            try
            {
                if (!string.IsNullOrEmpty(id))//编辑
                {
                    Dictionary<string, string> request = new Dictionary<string, string>();
                    request.Add("orderId", id.ToString());

                    var couponResult = new Raven.Rpc.HttpProtocol.RpcHttpClient(tuanServiceName).Get<Raven.Rpc.IContractModel.ResponseModel<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>, int>>("Dev/ReDeliveryCoupon", request);

                    if (couponResult != null && couponResult.Code == 1)
                    {
                        if (couponResult.Data != null && couponResult.Data.Count > 0)
                        {
                            bool isSuccess = true;
                            foreach (var item in couponResult.Data)
                            {

                                Dictionary<string, string> requestItem = new Dictionary<string, string>();

                                requestItem.Add("vcode", item?.VCode);
                                requestItem.Add("cvrID", item?.CVRID.ToString());
                                requestItem.Add("mallId", item.MallID.ToString());


                                var itemResult = new Raven.Rpc.HttpProtocol.RpcHttpClient(tuanServiceName).Get<Coupon.API.ContractModel.APIResponse>("Dev/UpdateCouponReceiveState", requestItem);
                                if (itemResult == null || itemResult.Code != Coupon.API.ClientCode.APIClientCode.Success)
                                {
                                    isSuccess = false;
                                    ViewBag.Result += "更新券领取状态失败，" + itemResult.Message + "\n";
                                }
                            }
                            if (isSuccess)
                            {
                                ViewBag.Result = "发券成功";
                            }
                        }
                        else
                        {
                            ViewBag.Result = "重新发券失败，" + couponResult.Message;
                        }
                    }
                }
                else
                {
                    ViewBag.Result = "参数有误,id不能为空！";
                }
            }
            catch (Exception ex)
            {

                ViewBag.Result = "重新发券异常，" + ex.Message;
            }


            return View();
        }
    }
}