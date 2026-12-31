using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 阿里云图片检测返回结果返回值
    /// </summary>
    public class ALiGreenImageScanModel
    {
        /// <summary>
        /// 错误码，和HTTP的status code一致。
        /// </summary>
        public string code { get; set; }
        /// <summary>
        ///错误描述信息。
        /// </summary>
        public string msg { get; set; }
        /// <summary>
        /// 对应请求中的dataId
        /// </summary>
        public string dataId { get; set; }
        /// <summary>
        ///   该检测任务的ID
        /// </summary>
        public string taskId { get; set; }
        /// <summary>
        /// 对应请求中的URL
        /// </summary>
        public string url { get; set; }
        /// <summary>
        /// 返回结果
        /// </summary>
        public List<ResultItem> results { get; set; }
    }
    /// <summary>
    /// result实体结构
    /// </summary>
    public class ResultItem
    {
        /// <summary>
        /// 图片检测场景，和调用请求中的场景（scenes）对应
        /// 文字检测场景，和调用请求中的场景（scenes）对应
        /// </summary>
        public string scene { get; set; }
        /// <summary>
        /// 检测结果的分类，与具体的scene对应。取值范围参见scene和label说明
        /// 图片接口文档：https://help.aliyun.com/document_detail/70292.html?spm=a2c4g.11186623.6.616.307c2cddScKFXN#hintWordsInfo
        /// 文本接口文档：https://help.aliyun.com/document_detail/70439.html?spm=a2c4g.11186623.6.666.69c93db3hSp4gB#section-y2r-4nz-gfb
        /// </summary>
        public string label { get; set; }
        /// <summary>
        /// 图片建议您执行的操作，取值范围：
        ///pass：图片正常，无需进行其余操作；或者未识别出目标对象
        ///review：检测结果不确定，需要进行人工审核；或者识别出目标对象
        ///block：图片违规，建议执行进一步操作（如直接删除或做限制处理）
        ///文本建议用户执行的操作，取值范围：
       /// pass：文本正常
       /// review：需要人工审核
        ///block：文本违规，可以直接删除或者做限制处理
        /// </summary>
        public string suggestion { get; set; }
        /// <summary>
        /// 结果为该分类的概率，取值范围为[0.00-100.00]。值越高，表示越有可能属于该分类
        /// </summary>
        public float rate { get; set; }
    }
    /// <summary>
    /// 阿里云图片检测图片返回结果返回值
    /// </summary>
    public class ALiGreenTextScanModel
    {

        /// <summary>
        /// 错误码，和HTTP的status code一致。
        /// </summary>
        public string code { get; set; }
        /// <summary>
        ///错误描述信息。
        /// </summary>
        public string msg { get; set; }
        /// <summary>
        /// 对应请求中的dataId
        /// </summary>
        public string dataId { get; set; }
        /// <summary>
        ///   该检测任务的ID
        /// </summary>
        public string taskId { get; set; }
        /// <summary>
        /// 对应请求中的文本
        /// </summary>
        public string content { get; set; }
        /// <summary>
        /// 返回结果
        /// </summary>
        public List<ResultItem> results { get; set; }
    }

}
