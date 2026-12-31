package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.common.utils.DateUtil;
import com.jd.mallcoo.open.contract.openapi.AddCallbackRequest;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.contract.openapi.res.entity.OpenApiResponse;
import com.jd.mallcoo.open.contract.proxy.client.CallbackClient;
import com.jd.mallcoo.open.contract.proxy.request.ReactionRequest;
import com.jd.mallcoo.open.contract.proxy.response.ReactionResponse;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiConfig;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;

/**
 * 回调服务
 * <p>
 * 回调基本流程
 * 1、第三方调用开放平台接口，开放平台记录需要回调的第三方信息，并告知业务系统需要回调
 * 2、业务系统回调开放平台
 * 3、开放平台对业务系统传过来的数据进行加密并回调第三方
 *
 * @author zhangzhiheng19
 */
@Service
public class CallbackService extends BaseNoticeService {

    @Autowired
    private CallbackClient callbackClient;

    /**
     * 记录第三方回调信息
     */
    public String recordCallbackInfo(BasicInfo basicInfo, ApiConfig apiConfig, String callbackUrl) {

        var uniqueId = generateUniqueId();
        var apiReaction = new ApiReaction();
        apiReaction.setAppId(basicInfo.getAppID());
        apiReaction.setMallId(basicInfo.getMallID());
        apiReaction.setGroupId(basicInfo.getMallGroupID());
        apiReaction.setOpenApiUrl(apiConfig.getApiUrl());
        apiReaction.setCallbackUrl(callbackUrl);
        apiReaction.setUniqueId(uniqueId);
        apiReaction.setTraceId(MyThreadLocalHelper.getTraceId());
        apiReaction.setType(0);
        apiReactionRepository.addApiReaction(apiReaction);
        return uniqueId;
    }

    /**
     * 调用方为业务系统
     * 业务系统回调开放平台，开放平台将回调信息写入Mongo待处理队列
     */
    public OpenApiResponse addQueue(AddCallbackRequest request) {

        // 根据uniqueId获取回调信息
        var apiReaction = getApiReaction(request.getUniqueId());
        if (apiReaction == null) {
            return OpenApiResponse.Create(BizCodeEnum.DATA_IS_NULL);
        }

        apiReaction.setBizCallbackUrl(request.getUrl());
        apiReaction.setRequestJson(request.getBizData());

        // 回调地址为空
        if (!StringUtils.hasLength(request.getUrl()) && !StringUtils.hasLength(apiReaction.getCallbackUrl())) {
            return OpenApiResponse.Create(BizCodeEnum.CALLBACK_URL_NOT_FOUND);
        }

        // Mongo表即队列，入库时直接置为待处理
        apiReaction.setStatus(0);
        apiReaction.setNextRunTime(LocalDateTime.now());
        apiReaction.setRetryCount(0);
        apiReaction.setLastProcessTime(null);
        apiReactionRepository.updateBizInfo(apiReaction);
        logger.info("写入Mongo回调队列成功,id:{}", apiReaction.getId());
        return OpenApiResponse.Success(Boolean.TRUE);
    }

    /**
     * 请求第三方之前的准备工作，包括对数据进行加密和签名
     *
     * @param apiReaction
     */
    @Override
    protected BizResult<ReactionRequest> prepare(ApiReaction apiReaction) {

        var now = LocalDateTime.now();
        var reactionRequest = new ReactionRequest();
        reactionRequest.setId(apiReaction.getUniqueId());
        reactionRequest.setRequestTime(DateUtil.dateTimeToStr(now, DateUtil.STD_TIMESTAMP));

        // 对消息体进行加密
        var encryptBizResult = encrypt(apiReaction, reactionRequest);
        if (encryptBizResult.bizCode != 1) {
            return encryptBizResult;
        }

        // 生成签名
        var signBizResult = generateSign(apiReaction, reactionRequest, now);
        if (signBizResult.bizCode != 1) {
            return signBizResult;
        }

        return BizResultBuilder.Success(reactionRequest);
    }

    /**
     * 实际发起回调或通知
     */
    @Override
    public ReactionResponse doSubmit(ApiReaction apiReaction, ReactionRequest reactionRequest) {

        var url = StringUtils.hasLength(apiReaction.getBizCallbackUrl()) ? apiReaction.getBizCallbackUrl() : apiReaction.getCallbackUrl();
        return callbackClient.callback(url, reactionRequest);
    }

}
