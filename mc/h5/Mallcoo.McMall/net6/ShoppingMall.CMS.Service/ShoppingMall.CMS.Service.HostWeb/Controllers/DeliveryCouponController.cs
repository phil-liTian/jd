using Mc.MPUserIdentity.ContractModel;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Core;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    ///  提货券
    /// </summary>
    public class DeliveryCouponController : BaseApiController
    {
        /// <summary>
        /// 查询整个提货券列表
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DeliveryCouponList)]
        [CheckUltraVires]
        public Result<DeliveryCouponDomain> Search(DeliveryCouponSearch model)
        {
            return DeliveryCouponBusiness.GetInstance.Search(model, CurrentCMSUser);
        }

        /// <summary>
        /// 查询单提货券明细
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.DeliveryCouponDetail)]
        [CheckUltraVires]
        public Result<DeliveryDetail> DeliveryDetail(DeliveryCouponSearch model)
        {
            return DeliveryCouponBusiness.GetInstance.DeliveryDetail(model);
        }

        /// <summary>
        /// 验证
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DeliveryCouponVerify)]
        [HttpPost]
        [CheckUltraVires]
        public Result Verify(DeliveryCouponVerify model)
        {
            return DeliveryCouponBusiness.GetInstance.Verify(model, this.CurrentCMSUser);
        }

        //#region 提供给猫管家的提货券核销接口

        //private static string MallcooDesPrivateKey = "maoku!@#";

        ///// <summary>
        ///// 查询单提货券明细
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="shopID">商户ID</param>
        ///// <param name="vcode">提货券码</param>
        ///// <param name="userID">用户ID</param>
        ///// <param name="userName">用户名</param>
        ///// <param name="from">来源</param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.DeliveryCouponDetail)]
        //[HttpGet]
        //public Result<CouponModel> VerifyQuery_ForMg(long mallID, long shopID, string vcode, long userID, string userName, string from = "mgapi")
        //{
        //    //从猫管家接口过来直接调用时，需要做base64解码，自己的核销接口调用时则无需再解码
        //    if (from == "mgapi")
        //    {
        //        vcode = WyDesDecrypt(vcode, MallcooDesPrivateKey);
        //    }
        //    Result<CouponModel> result = null;
        //    if (CheckLoginUtil.IsAppointHasPermission(userID, PermissionType.DeliveryCouponDetail))
        //    {
        //        DeliveryCouponSearch model = new DeliveryCouponSearch()
        //        {
        //            MallID = mallID,
        //            ShopID = shopID,
        //            SVCode = vcode
        //        };
        //        var delivertDetail = DeliveryCouponBusiness.GetInstance.DeliveryDetail(model);
        //        if (delivertDetail.Data != null && delivertDetail.Data.DeliveryCoupon != null)
        //        {
        //            var dc = delivertDetail.Data.DeliveryCoupon;
        //            //核销券状态
        //            int status = 0;
        //            switch (dc.UseStatus)
        //            {
        //                case DeliveryCouponUseStatus.NotUse:
        //                    status = -2;
        //                    break;
        //                case DeliveryCouponUseStatus.Out:
        //                    status = 0;
        //                    break;
        //                case DeliveryCouponUseStatus.UnUse:
        //                    status = 1;
        //                    break;
        //                case DeliveryCouponUseStatus.Used:
        //                    status = -1;
        //                    break;
        //            }
        //            CouponModel cm = new CouponModel()
        //            {
        //                CanVerifyOutDate = false,
        //                EffectTime = dc.StartValidityTime.ToString("yyyy-MM-dd HH:mm:ss"),
        //                ID = dc.ID,
        //                IsOutDate = dc.EndValidityTime < DateTime.Now,
        //                Name = dc.Name,
        //                Operator = dc.OperatorName,
        //                Status = status,
        //                VCode = dc.VCode
        //            };
        //            if (dc.EndValidityTime.HasValue)
        //            {
        //                cm.ExpireTime = dc.EndValidityTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
        //            }
        //            else
        //            {
        //                //因为猫管家必须要有过期时间的，若电商提货券没有，则在有限期开始时间上加一年当作过期时间
        //                cm.ExpireTime = dc.StartValidityTime.AddYears(1).ToString("yyyy-MM-dd HH:mm:ss");
        //            }
        //            if (dc.UsedTime.HasValue)
        //            {
        //                cm.UsedTime = dc.UsedTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
        //            }
        //            if (dc.UsedShopID.HasValue)
        //            {
        //                var shopInfo = MallShopBusiness.GetInstance.GetShopCompact(mallID, dc.UsedShopID.Value);
        //                if (shopInfo != null)
        //                {
        //                    cm.UsedMerchant = shopInfo.Data.Name;
        //                }
        //            }
        //            result = new Result<CouponModel>() { Code = CodeEnum.Success, Data = cm };
        //        }
        //        else
        //        {
        //            result = new Result<CouponModel>() { Code = CodeEnum.Error, Message = "没有获取到提货券数据" };
        //        }
        //        return result;
        //    }
        //    else
        //    {
        //        result = new Result<CouponModel>() { Code = CodeEnum.PermissionDenied, Message = "没有登陆或没有该操作的权限" };
        //        return result;
        //    }
        //}

        ///// <summary>
        ///// 验证单提货券
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="shopID">商户ID</param>
        ///// <param name="vcode">提货券码</param>
        ///// <param name="userID">用户ID</param>
        ///// <param name="userName">用户名</param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.DeliveryCouponVerify)]
        //[HttpGet]
        //public Result<CouponModel> Verify_ForMg(long mallID, long shopID, string vcode, long userID, string userName)
        //{
        //    vcode = WyDesDecrypt(vcode, MallcooDesPrivateKey);
        //    Result<CouponModel> result = null;
        //    if (CheckLoginUtil.IsAppointHasPermission(userID, PermissionType.DeliveryCouponVerify))
        //    {
        //        DeliveryCouponVerify model = new DeliveryCouponVerify()
        //        {
        //            MallID = mallID,
        //            ShopID = shopID,
        //            SVCode = vcode
        //        };
        //        CMSUserSModel user = new CMSUserSModel() { ID = userID, Name = userName };
        //        var deliveryCoupon = DeliveryCouponBusiness.GetInstance.Verify(model, user);

        //        //只要券存在，不管是过期还是已使用的，都需要给猫管家返回
        //        result = VerifyQuery_ForMg(mallID, shopID, vcode, userID, userName, "mpapi");

        //        if (deliveryCoupon.Code == CodeEnum.Success)
        //        {
        //            result.Message = "提货券已成功核销";
        //        }
        //        else
        //        {
        //            result.Code = deliveryCoupon.Code;
        //            result.Message = deliveryCoupon.Message;
        //        }
        //        return result;
        //    }
        //    else
        //    {
        //        result = new Result<CouponModel>() { Code = CodeEnum.PermissionDenied, Message = "没有登陆或没有该操作的权限" };
        //        return result;
        //    }
        //}

        //#region 猫管家提货 - 用于新版猫管家，直接通过订单详情页提货

        ///// <summary>
        ///// 查询单提货券明细
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="shopID">商户ID</param>
        ///// <param name="orderNo">orderNo</param>
        ///// <param name="vcode">提货券码</param>
        ///// <param name="userID">用户ID</param>
        ///// <param name="userName">用户名</param>
        ///// <param name="from">来源</param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.DeliveryCouponDetail)]
        //[HttpGet]
        //public Result<CouponModel> VerifyQuery_ForMgByOrderIDOrVcode(long mallID, long shopID, string orderNo,string vcode, long userID, string userName, string from = "mgapi")
        //{
        //    Result<CouponModel> result = null;
        //    if (CheckLoginUtil.IsAppointHasPermission(userID, PermissionType.DeliveryCouponDetail))
        //    {
        //        DeliveryCouponSearch model = new DeliveryCouponSearch()
        //        {
        //            MallID = mallID,
        //            ShopID = shopID,
        //            OrderNo = orderNo,
        //            SVCode= vcode
        //        };
        //        var delivertDetail = DeliveryCouponBusiness.GetInstance.DeliveryDetail(model);
        //        if (delivertDetail.Data != null && delivertDetail.Data.DeliveryCoupon != null)
        //        {
        //            var dc = delivertDetail.Data.DeliveryCoupon;
        //            //核销券状态
        //            int status = 0;
        //            switch (dc.UseStatus)
        //            {
        //                case DeliveryCouponUseStatus.NotUse:
        //                    status = -2;
        //                    break;
        //                case DeliveryCouponUseStatus.Out:
        //                    status = 0;
        //                    break;
        //                case DeliveryCouponUseStatus.UnUse:
        //                    status = 1;
        //                    break;
        //                case DeliveryCouponUseStatus.Used:
        //                    status = -1;
        //                    break;
        //            }
        //            CouponModel cm = new CouponModel()
        //            {
        //                CanVerifyOutDate = false,
        //                EffectTime = dc.StartValidityTime.ToString("yyyy-MM-dd HH:mm:ss"),
        //                ID = dc.ID,
        //                IsOutDate = dc.EndValidityTime < DateTime.Now,
        //                Name = dc.Name,
        //                Operator = dc.OperatorName,
        //                Status = status,
        //                VCode = dc.VCode,
        //                OrderID = dc.OrderID,
        //            };
        //            if (dc.EndValidityTime.HasValue)
        //            {
        //                cm.ExpireTime = dc.EndValidityTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
        //            }
        //            else
        //            {
        //                //因为猫管家必须要有过期时间的，若电商提货券没有，则在有限期开始时间上加一年当作过期时间
        //                cm.ExpireTime = dc.StartValidityTime.AddYears(1).ToString("yyyy-MM-dd HH:mm:ss");
        //            }
        //            if (dc.UsedTime.HasValue)
        //            {
        //                cm.UsedTime = dc.UsedTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
        //            }
        //            if (dc.UsedShopID.HasValue)
        //            {
        //                var shopInfo = MallShopBusiness.GetInstance.GetShopCompact(mallID,dc.UsedShopID.Value);
        //                if (shopInfo != null)
        //                {
        //                    cm.UsedMerchant = shopInfo.Data.Name;
        //                }
        //            }
        //            result = new Result<CouponModel>() { Code = CodeEnum.Success, Data = cm };
        //        }
        //        else
        //        {
        //            result = new Result<CouponModel>() { Code = CodeEnum.Error, Message = "没有获取到提货券数据" };
        //        }
        //        return result;
        //    }
        //    else
        //    {
        //        result = new Result<CouponModel>() { Code = CodeEnum.PermissionDenied, Message = "没有登陆或没有该操作的权限" };
        //        return result;
        //    }
        //}

        ///// <summary>
        ///// 验证单提货券
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="shopID">商户ID</param>
        ///// <param name="vcode">提货券码</param>
        ///// <param name="userID">用户ID</param>
        ///// <param name="userName">用户名</param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.DeliveryCouponVerify)]
        //[HttpGet]
        //public Result<CouponModel> Verify_ForMgByOrderIDOrVcode(long mallID, long shopID, string orderNo,string vcode, long userID, string userName)
        //{
        //    Result<CouponModel> result = null;
        //    if (CheckLoginUtil.IsAppointHasPermission(userID, PermissionType.DeliveryCouponVerify))
        //    {
        //        DeliveryCouponVerify model = new DeliveryCouponVerify()
        //        {
        //            MallID = mallID,
        //            ShopID = shopID,
        //            OrderNo = orderNo,
        //            SVCode=vcode
        //        };
        //        CMSUserSModel user = new CMSUserSModel() { ID = userID, Name = userName };
        //        var deliveryCoupon = DeliveryCouponBusiness.GetInstance.Verify(model, user);

        //        //只要券存在，不管是过期还是已使用的，都需要给猫管家返回
        //        result = VerifyQuery_ForMgByOrderIDOrVcode(mallID, shopID, orderNo, vcode, userID, userName, "mpapi");

        //        if (deliveryCoupon.Code == CodeEnum.Success)
        //        {
        //            result.Message = "提货券已成功核销";
        //        }
        //        else
        //        {
        //            result.Code = deliveryCoupon.Code;
        //            result.Message = deliveryCoupon.Message;
        //        }
        //        return result;
        //    }
        //    else
        //    {
        //        result = new Result<CouponModel>() { Code = CodeEnum.PermissionDenied, Message = "没有登陆或没有该操作的权限" };
        //        return result;
        //    }
        //}
        
        //#endregion

        /// <summary>
        /// DES解密
        /// </summary>
        /// <param name="value">要解密的以Base64</param>
        /// <param name="key">密钥，且必须为8位。</param>
        /// <returns>已解密的字符串。</returns>
        //public static string WyDesDecrypt(string value, string key)
        //{
        //    value = value.Replace(" ", "+");
        //    byte[] inputByteArray = Convert.FromBase64String(value);
        //    using (System.Security.Cryptography.DESCryptoServiceProvider des = new System.Security.Cryptography.DESCryptoServiceProvider())
        //    {
        //        byte[] keyByteArray = new byte[8];

        //        byte[] inputKeyByteArray = ASCIIEncoding.ASCII.GetBytes(key);

        //        for (int i = 0; i < 8; i++)
        //        {
        //            if (inputKeyByteArray.Length > i)
        //                keyByteArray[i] = inputKeyByteArray[i];
        //            else
        //                keyByteArray[i] = 0;
        //        }

        //        des.Key = keyByteArray;
        //        des.IV = keyByteArray;
        //        System.IO.MemoryStream ms = new System.IO.MemoryStream();
        //        using (System.Security.Cryptography.CryptoStream cs = new System.Security.Cryptography.CryptoStream(ms, des.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write))
        //        {
        //            cs.Write(inputByteArray, 0, inputByteArray.Length);
        //            cs.FlushFinalBlock();
        //            cs.Close();
        //        }
        //        string str = Encoding.UTF8.GetString(ms.ToArray());
        //        ms.Close();
        //        return str;
        //    }
        //}

        //#endregion

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.DeliveryCouponExport)]
        [HttpPost]
        [CheckUltraVires]
        public async Task<Result> Export(DeliveryCouponSearch model)
        {
            return await DeliveryCouponBusiness.GetInstance.Export(model, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }


        /// <summary>
        /// 获取单个Sku的操作日志
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.DeliveryCouponList)]
        [CheckUltraVires]
        public Result<List<DeliveryLog>> GetDeliveryLog(long orderId,long orderDetailId,long mallId) {
            var result = new Result<List<DeliveryLog>>();
            result.Data = DeliveryCouponBusiness.GetInstance.GetDeliveryLogs(orderId, orderDetailId, mallId);
            return result;
        }
    }
}
