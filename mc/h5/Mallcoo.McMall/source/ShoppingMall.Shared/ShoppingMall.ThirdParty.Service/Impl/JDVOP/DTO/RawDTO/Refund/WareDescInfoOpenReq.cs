using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class WareDescInfoOpenReq
    {
        /// <summary>
        /// 是否需要检测报告
        /// </summary>
        public bool isNeedDetectionReport { get; set; }

        /// <summary>
        /// 是否有防损吊牌
        /// </summary>
        public bool lossPreventionTagFlag { get; set; }

        /// <summary>
        /// 是否有包装
        /// </summary>
        public bool isHasPackage { get; set; }

        /// <summary>
        /// 问题描述文字
        /// </summary>
        public string questionDesc { get; set; }

        /// <summary>
        /// 包装描述
        /// </summary>
        public int packageDesc { get; set; }

        /// <summary>
        /// 问题描述图片，最多2000字符，支持多张图片，用逗号分隔（英文逗号）
        /// </summary>
        public string questionPic { get; set; }

    }
}
