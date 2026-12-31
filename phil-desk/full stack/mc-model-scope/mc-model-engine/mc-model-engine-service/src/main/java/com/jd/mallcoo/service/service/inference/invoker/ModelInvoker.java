package com.jd.mallcoo.service.service.inference.invoker;

import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.contract.InferenceRequest;

/**
 * 模型调用器接口：按 {@link ModelEngineVersion#getApiClientType()} 分发。
 * 调用与提取参数全部由 version 承载（apiClientType/valueExtractType/userMessage/systemMessage/fieldCodes）。
 *
 * @author mallcoo
 */
public interface ModelInvoker {

    /**
     * 该调用器处理的接口协议类型。
     *
     * @return 协议类型枚举
     */
    ApiClientTypeEnum apiClientType();

    /**
     * 调用模型，返回单版本结果（成功 content / 失败 errorCode，fail-soft 不抛异常）。
     *
     * @param version        模型版本（含调用与提取参数）
     * @param request        推理请求
     * @param capabilityCode 能力域 code（供 mallcoo 调用器区分 category/similarity 二次路由，openai 系忽略）
     * @return 单版本调用结果
     */
    VersionInvokeResult invoke(ModelEngineVersion version, InferenceRequest request, String capabilityCode);
}
