using Mallcoo.Lib.Enum;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 下载中心帮助类
    /// </summary>
    public class DownLoadrHelper
    {
        /// <summary>
        /// 获取导出类型
        /// </summary>
        /// <param name="isGroup">是否集团订单</param>
        /// <param name="type">1|订单 2|退单</param>
        /// <returns></returns>
        public static DownLoadType GetDownLoadType(bool isGroup, int type)
        {
            //订单导出
            if (type == 1)
            {
                if (isGroup)
                {
                    return DownLoadType.GroupOrderList;
                }
                else
                {
                    return DownLoadType.OrderList;
                }
            }
            else if (type == 2)
            {
                if (isGroup)
                {
                    return DownLoadType.GroupReturnOrderList;
                }
                else
                {
                    return DownLoadType.ReturnOrderList;
                }
            }
            else
            {
                return DownLoadType.None;
            }
        }


        /// <summary>
        /// 文件下载 Response方式
        /// </summary>
        /// <param name="Response"></param>
        /// <param name="DownloadUrl">下载地址</param>
        public static void DownloadFile(HttpResponseBase Response, string DownloadUrl)
        {
            Mc.MultiMedia.OSS.Client.FW.PubUtil.Download(Response, DownloadUrl);
        }

        /// <summary>
        /// 下载地址 返回byte方式
        /// </summary>
        /// <param name="DownloadUrl"></param>
        /// <returns></returns>
        public static byte[] DownloadFile(string DownloadUrl)
        {
            return Mc.MultiMedia.OSS.Client.FW.PubUtil.Download(DownloadUrl);
        }
    }
}
