using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.WechatEnity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Wechat
{
    public class QRCodeUtil
    {
        private ILitelog log;
        public QRCodeUtil(ILitelog liteLog)
        {
            log = liteLog;
        }


        /// <summary>
        /// 增加或修改二维码规则
        /// </summary>
        /// <returns></returns>
        /// POST
        public async Task<QRCodeJumpAddResponse> QRCodeJumpAdd(QRCodeJumpAddRequest request)
        {
            string url = string.Format(WechatLiteUrl.QRCODEJUMPADD, request.access_token);
            QRCodeJumpAddResponse result = await NetUtil.NetPostRequest<QRCodeJumpAddResponse>(url,request,log);
            return result;
        }


        /// <summary>
        /// 获取已设置的二维码规则
        /// </summary>
        /// <returns></returns>
        /// POST

        public async Task<QRCodeJumpGetResponse> QRCodeJumpGet(QRCodeJumpGetRequest request)
        {
            string url = string.Format(WechatLiteUrl.QRCODEJUMPGET, request.access_token);
            QRCodeJumpGetResponse result = await NetUtil.NetPostRequest<QRCodeJumpGetResponse>(url,request, log);
            return result;
        }

        /// <summary>
        /// 获取校验文件名称及内容
        /// </summary>
        /// <returns></returns>
        /// POST

        public async Task<QRCodeJumpDownloadResponse> QRCodeJumpDownload(QRCodeJumpDownloadRequest request)
        {
            string url = string.Format(WechatLiteUrl.QRCODEJUMPDOWNLOAD, request.access_token);
            QRCodeJumpDownloadResponse result = await NetUtil.NetPostRequest<QRCodeJumpDownloadResponse>(url,request,log);
            return result;
        }


        /// <summary>
        /// 获取已设置的二维码规则
        /// </summary>
        /// <returns></returns>
        /// POST

        public async Task<QRCodeJumpDeleteResponse> GetTempleTemplate(QRCodeJumpDeleteRequest request)
        {
            string url = string.Format(WechatLiteUrl.QRCODEJUMPDELETE, request.access_token);
            QRCodeJumpDeleteResponse result = await NetUtil.NetPostRequest<QRCodeJumpDeleteResponse>(url,request, log);
            return result;
        }


        /// <summary>
        /// 发布已设置的二维码规则
        /// </summary>
        /// <returns></returns>
        /// POST

        public async Task<QRCodeJumpPublishResponse> QRCodeJumpPublish(QRCodeJumpPublishRequest request)
        {
            string url = string.Format(WechatLiteUrl.QRCODEJUMPPUBLISH, request.access_token);
            QRCodeJumpPublishResponse result = await NetUtil.NetPostRequest<QRCodeJumpPublishResponse>(url,request,log);
            return result;
        }

        /// <summary>
        /// 删除已设置的二维码规则
        /// </summary>
        /// <returns></returns>
        /// POST
        public async Task<QRCodeJumpDeleteResponse> QRCodeJumpDelete(QRCodeJumpDeleteRequest request)
        {
            string url = string.Format(WechatLiteUrl.QRCODEJUMPDELETE, request.access_token);
            QRCodeJumpDeleteResponse result = await NetUtil.NetPostRequest<QRCodeJumpDeleteResponse>(url, request, log);
            return result;
        }
    }
}
