package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.open.common.utils.DateUtil;
import com.jd.mallcoo.open.common.utils.EncryptionUtil;
import com.jd.mallcoo.open.common.utils.MD5Util;
import com.jd.mallcoo.open.common.utils.UniqueIdUtil;
import com.jd.mallcoo.open.contract.proxy.request.ReactionRequest;
import com.jd.mallcoo.open.contract.proxy.response.ReactionResponse;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.repository.open.ApiReactionErrorRepository;
import com.jd.mallcoo.open.repository.open.ApiReactionLogRepository;
import com.jd.mallcoo.open.repository.open.ApiReactionRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReactionError;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReactionLog;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.time.Duration;
import java.time.format.DateTimeFormatter;

/**
 * @author zhangzhiheng19
 */
public abstract class BaseNoticeService {

    private static final int MAX_LENGTH = 1024;
    protected static final int STATUS_WAITING = 0;
    protected static final int STATUS_SUCCESS = 1;
    protected static final int STATUS_SUBMIT_FAILED = 3;
    protected static final int STATUS_PREPARE_FAILED = 4;
    protected static final int STATUS_PROCESSING = 5;
    private static final String APP_ID = "AppID";
    private static final String TIMESTAMP = "TimeStamp";
    private static final String PUBLIC_KEY = "PublicKey";
    private static final String SIGN = "Sign";

    protected Logger logger = LoggerFactory.getLogger(getClass());

    @Autowired
    protected ApiReactionRepository apiReactionRepository;

    @Autowired
    protected ApiReactionLogRepository apiReactionLogRepository;

    @Autowired
    protected ApiReactionErrorRepository apiReactionErrorRepository;

    @Autowired
    protected AppService appService;

    /**
     * 生成唯一id
     *
     * @return
     */
    protected String generateUniqueId() {

        return UniqueIdUtil.generateUniqueId();
    }

    /**
     * 获取当前链路TraceId
     */
    protected String getTraceId() {
        return MyThreadLocalHelper.getTraceId();
    }

    /**
     * 获取回调/通知信息
     *
     * @param uniqueId
     * @return
     */
    protected ApiReaction getApiReaction(String uniqueId) {

        return apiReactionRepository.getByUniqueId(uniqueId);
    }

    /**
     * 获取回调/通知信息
     *
     * @param id
     * @return
     */
    protected ApiReaction getApiReaction(long id) {

        return apiReactionRepository.getById(id);
    }

    /**
     * 请求第三方之前的准备工作，包括对数据进行加密和签名
     *
     * @param apiReaction
     * @return
     */
    protected abstract BizResult<ReactionRequest> prepare(ApiReaction apiReaction);

    /**
     * 实际发起回调或通知
     *
     * @param apiReaction
     * @param reactionRequest
     * @return
     */
    protected abstract ReactionResponse doSubmit(ApiReaction apiReaction, ReactionRequest reactionRequest);

    /**
     * Mongo队列Worker直接处理一条已被原子领取的回调/通知记录
     */
    public BizResult<Boolean> process(ApiReaction apiReaction, int maxRetryCount, Duration retryDelay) {
        if (apiReaction == null || apiReaction.getStatus() != STATUS_PROCESSING) {
            return BizResultBuilder.Success(Boolean.FALSE);
        }

        var prepareResult = prepare(apiReaction);
        if (prepareResult.bizCode != 1) {
            apiReaction.setStatus(STATUS_PREPARE_FAILED);
            completeFailure(apiReaction, maxRetryCount, retryDelay, null, "{}", null);
            return BizResultBuilder.Fail();
        }

        var reactionRequest = prepareResult.getData();
        String exceptionMsg = "";
        String responseJson = "{}";
        int failureStatus = STATUS_SUBMIT_FAILED;

        try {
            var response = doSubmit(apiReaction, reactionRequest);
            responseJson = JsonUtil.serialize(response);
            if (response != null && response.getCode() == 1) {
                apiReaction.setStatus(STATUS_SUCCESS);
                apiReactionRepository.markSuccess(apiReaction);
                addApiLog(apiReaction, reactionRequest, responseJson, exceptionMsg);
                return BizResultBuilder.Success(Boolean.TRUE);
            }
        } catch (Exception e) {
            logger.error("doSubmit error", e);
            exceptionMsg = truncateMessage(e.getMessage());
        }

        apiReaction.setStatus(failureStatus);
        completeFailure(apiReaction, maxRetryCount, retryDelay, reactionRequest, responseJson, exceptionMsg);
        return BizResultBuilder.Fail();
    }

    private void completeFailure(ApiReaction apiReaction,
                                 int maxRetryCount,
                                 Duration retryDelay,
                                 ReactionRequest reactionRequest,
                                 String responseJson,
                                 String exceptionMsg) {
        LocalDateTime nextRunTime = apiReaction.getRetryCount() < maxRetryCount
                ? calculateNextRunTime(LocalDateTime.now(), retryDelay)
                : null;
        apiReactionRepository.markRetry(apiReaction, apiReaction.getStatus(), nextRunTime, maxRetryCount);

        if (reactionRequest != null) {
            addApiLog(apiReaction, reactionRequest, responseJson, exceptionMsg);
        }
        addErrorRecord(apiReaction, exceptionMsg, responseJson);
    }

    LocalDateTime calculateNextRunTime(LocalDateTime now, Duration retryDelay) {
        return now.plus(retryDelay);
    }

    private String truncateMessage(String message) {
        if (message == null) {
            return "";
        }
        return message.length() > MAX_LENGTH ? message.substring(0, MAX_LENGTH) : message;
    }

    /**
     * 消息体加密
     *
     * @param apiReaction
     * @return
     */
    protected BizResult encrypt(ApiReaction apiReaction, ReactionRequest reactionRequest) {

        var appKey = appService.getSecretKey(apiReaction.getAppId());

        if (appKey == null) {
            return BizResultBuilder.Create(BizCodeEnum.SECRET_KEY_NOT_FOUND);
        }

        // 判断此公钥是否为临时公钥，且是否已经过期
        if (appKey.getIsTemporary() && appKey.getAnnulTime().isBefore(LocalDateTime.now())) {
            return BizResultBuilder.Create(BizCodeEnum.SECRET_KEY_EXPIRED);
        }

        if (appKey.getBodyKeyType() == 0) {
            var nonce = EncryptionUtil.getRandomNonce(12);
            reactionRequest.setNonce(nonce);
            try {
                String ciphertext = EncryptionUtil.aesGcmEncrypt(apiReaction.getRequestJson(), appKey.getBodyKey(), nonce);
                reactionRequest.setCiphertext(ciphertext);
            } catch (Exception e) {
                // AES加密异常
                logger.error("aesGcmEncrypt error", e);
                return BizResultBuilder.Create(BizCodeEnum.ENCRYPT_ERROR);
            }
        } else {
            return BizResultBuilder.Create(BizCodeEnum.NOT_SUPPORT_ENCRYPT_TYPE);
        }

        return BizResultBuilder.Success();
    }

    /**
     * 生成签名
     */
    protected BizResult generateSign(ApiReaction apiReaction, ReactionRequest reactionRequest, LocalDateTime sendTime) {

        var appKey = appService.getSecretKey(apiReaction.getAppId());

        if (appKey == null) {
            return BizResultBuilder.Create(BizCodeEnum.PUBLIC_KEY_ERROR);
        }

        // 判断此公钥是否为临时公钥，且是否已经过期
        if (appKey.getIsTemporary() && appKey.getAnnulTime().isBefore(LocalDateTime.now())) {
            return BizResultBuilder.Create(BizCodeEnum.PUBLIC_KEY_EXPIRED);
        }

        var jsonStr = JsonUtil.serialize(reactionRequest);
        var timeStampStr = DateTimeFormatter.ofPattern("yyyyMMddHHmmss").format(sendTime);

        String encryptString = "{publicKey:" + appKey.getPublicKey() + ",timeStamp:" + timeStampStr
                + ",data:" + jsonStr + ",privateKey:" + appKey.getPrivateKey() + "}";

        // 设置当前线程上下文数据
        MyThreadLocalHelper.set(APP_ID, apiReaction.getAppId());
        MyThreadLocalHelper.set(PUBLIC_KEY, appKey.getPublicKey());
        MyThreadLocalHelper.set(TIMESTAMP, timeStampStr);

        //md5加密
        try {
            MyThreadLocalHelper.set(SIGN, MD5Util.getMD5(encryptString));
        } catch (Exception e) {
            logger.error("getMD5 exception", e);
            return BizResultBuilder.Create(BizCodeEnum.ENCRYPT_ERROR);
        }

        return BizResultBuilder.Success();
    }

    /**
     * 记录请求第三方的接口日志
     *
     * @param apiReaction
     */
    private void addApiLog(ApiReaction apiReaction, ReactionRequest reactionRequest, String responseJsonStr, String exceptionStr) {

        var apiReactionLog = new ApiReactionLog();
        apiReactionLog.setRefId(apiReaction.getId());
        apiReactionLog.setType(apiReaction.getType());
        apiReactionLog.setStatus(apiReaction.getStatus() == 1 ? 1 : 0);
        apiReactionLog.setCipherJson(JsonUtil.serialize(reactionRequest));
        apiReactionLog.setRequestJson(apiReaction.getRequestJson());
        apiReactionLog.setRequestTime(DateUtil.strToLocalDateTime(reactionRequest.getRequestTime(), DateUtil.STD_TIMESTAMP));
        apiReactionLog.setResponseJson(responseJsonStr);
        apiReactionLog.setExceptionDesc(exceptionStr);
        apiReactionLog.setCreateTime(LocalDateTime.now());
        apiReactionLog.setPublicKey((String) MyThreadLocalHelper.get(PUBLIC_KEY));
        apiReactionLog.setSign((String) MyThreadLocalHelper.get(SIGN));
        apiReactionLog.setTimeStampStr((String) MyThreadLocalHelper.get(TIMESTAMP));
        apiReactionLog.setAppId(apiReaction.getAppId());
        apiReactionLog.setTraceId(apiReaction.getTraceId());
        apiReactionLog.setSourceSystem(apiReaction.getSourceSystem());
        apiReactionLog.setNotifyCode(apiReaction.getNotifyCode());
        apiReactionLogRepository.addApiReactionLog(apiReactionLog);
    }

    /**
     * 记录直接处理失败信息
     */
    private void addErrorRecord(ApiReaction apiReaction, String exceptionMsg, String responseJson) {
        var apiReactionError = new ApiReactionError();
        apiReactionError.setRefId(apiReaction.getId());
        apiReactionError.setType(apiReaction.getType());
        String errorDesc = StringUtils.hasLength(exceptionMsg) ? exceptionMsg : responseJson;
        apiReactionError.setErrorDesc(errorDesc);
        apiReactionError.setCreateTime(LocalDateTime.now());
        apiReactionErrorRepository.addApiReactionError(apiReactionError);
    }

}
