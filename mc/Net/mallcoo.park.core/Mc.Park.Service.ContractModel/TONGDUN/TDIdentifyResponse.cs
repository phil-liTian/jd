using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Service.ContractModel.TONGDUN
{
    /// <summary>
    /// 身份风险验证结果
    /// </summary>
    public class FraudIdentityResponse
    {
        /// <summary>
        /// 请求状态（1为成功，其他为失败）
        /// code	含义
        /// 200	成功
        /// 301	未购买此服务
        /// 302	流量已被禁用
        /// 303	流量不足
        /// 304	服务已过期
        /// 305	日流量已封顶
        /// 9001	{字段名}为空
        /// 9002	{字段名}参数校验错误
        /// 9003    { 字段名}参数长度或者大小超过1024
        /// 9004    black_box或ip至少存在一个
        /// 9200    系统异常
        /// 9201    未知异常
        /// 9202    content - type不合法
        /// 9203    没有对应的策略配置 
        /// </summary>
        public int code { get; set; }

        /// <summary>
        /// 在 API 异常状态下会输出具体的异常原因
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// 用于跟踪每次请求记录的唯一标识
        /// </summary>
        public string sequence_id { get; set; }

        /// <summary>
        /// 范围为 0 - 100
        /// </summary>
        public int score { get; set; }

        /// <summary>
        /// 决策结果
        /// </summary>
        public string result { get; set; }

        /// <summary>
        /// 决策结果
        /// </summary>
        public List<FraudIdentityReason> reasons { get; set; }

    }

    public class FraudIdentityReason
    {
        public string id { get; set; }

        public string reason { get; set; }
    }
}
