//package com.jd.mallcoo.crm.business;
//
//import com.google.common.collect.ImmutableMap;
//import com.jd.mallcoo.common.core.client.OpenApiClientProxy;
//import com.jd.mallcoo.common.core.repository.ApiInvokeTaskRepository;
//import com.jd.mallcoo.common.core.repository.OpenConfigRepository;
//import com.jd.mallcoo.common.core.repository.SmsSenderConfigRepository;
//import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
//import com.jd.mallcoo.crm.common.utils.FastJsonUtil;
//import com.jd.mallcoo.crm.common.utils.UrlUtil;
//import com.jd.mallcoo.crm.enums.BizStatusEnum;
//import com.jd.mallcoo.crm.enums.CodeEnum;
//import com.jd.mallcoo.crm.enums.MessageTypeEnum;
//import com.jd.mallcoo.crm.enums.TaskStatusEnum;
//import com.jd.mallcoo.crm.exception.BizException;
//import com.jd.mallcoo.crm.message.api.BonusDiscardApiEvent;
//import com.jd.mallcoo.crm.message.mq.BonusDiscardMqEvent;
//import com.jd.mallcoo.crm.message.mq.GradeChangeMqEvent;
//import com.jd.mallcoo.crm.mq.model.AddOrUpdateMemberMsg;
//import com.jd.mallcoo.crm.mq.model.RiskReviewMsg;
//import com.jd.mallcoo.crm.openapi.contract.RiskReviewRequest;
//import com.jd.mallcoo.crm.openapi.contract.UpdateGradeInfoRequest;
//import com.jd.mallcoo.crm.openapi.contract.UpdateMemberInfoRequest;
//import com.jd.mallcoo.crm.pojo.*;
//import com.jd.mallcoo.crm.pojo.json.OpenConfigItem;
//import com.jd.mallcoo.crm.pojo.json.SmsSenderConfigItem;
//import com.jd.mallcoo.framework.utils.JsonUtil;
//import org.apache.commons.lang3.StringUtils;
//import org.slf4j.Logger;
//import org.slf4j.LoggerFactory;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.beans.factory.annotation.Value;
//import org.springframework.stereotype.Service;
//
//import javax.annotation.Resource;
//import java.net.URLEncoder;
//import java.nio.charset.StandardCharsets;
//import java.time.LocalDateTime;
//import java.time.format.DateTimeFormatter;
//import java.time.temporal.ChronoUnit;
//import java.util.List;
//import java.util.Map;
//import java.util.Optional;
//
///**
// * @author zzc
// */
//@Service
//public class ApiInvokeTaskBiz {
//
//    private static final Logger logger = LoggerFactory.getLogger(ApiInvokeTaskBiz.class);
//
//    private DateTimeFormatter dtFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
//
//    @Resource
//    private ApiInvokeTaskRepository apiInvokeTaskRepo;
//
//    @Resource(name = "openConfigRepositorySecond")
//    private OpenConfigRepository openConfigRepository;
//    @Resource(name = "smsSenderConfigRepositorySecond")
//    private SmsSenderConfigRepository smsSenderConfigRepo;
//    @Autowired
//    private OpenApiClientProxy clientProxy;
//
//    @Value("${open.api.host}")
//    private String openApiHost;
//
//    @Value("${async.task.call.type:1}")
//    private int callType;
//
//    public final Map<Integer, String> callApiConfigMap = new ImmutableMap.Builder<Integer, String>()
//            .put(MessageTypeEnum.MEMBER_GRADE_UPDATE_EVENT.getCode(), "/User/AdvancedInfo/v1/UpdateGrade/Inform/")
//            .put(MessageTypeEnum.ADD_OR_UPDATE_MEMBER_MSG.getCode(), "/User/AdvancedInfo/v1/Update/Notice")
//            .put(MessageTypeEnum.BONUS_CLEAR_REMIND_BIZ_MSG.getCode(), "/Message/User/V1/ExpireScore/")
//            .put(MessageTypeEnum.BONUS_UPDATE_BIZ_MSG.getCode(), "/Message/User/V1/ChangeScore/")
//            .put(MessageTypeEnum.BONUS_OUTLIMIT_EVENT.getCode(), "/Score/v1/OverLimit/Inform")
//            .put(MessageTypeEnum.MEMBER_DEGRADE_REMIND_BIZ_MSG.getCode(), "/Message/Member/v1/DownGrade/")
//            .put(MessageTypeEnum.MEMBER_UPGRADE_REMIND_BIZ_MSG.getCode(), "/Message/Member/v1/UpGrade/")
//            .put(MessageTypeEnum.SMS_BIZ_MSG.getCode(), "/SMS/v1/Send/Msg/")
//            .put(MessageTypeEnum.BONUS_AUDIT_EVENT.getCode(), "/Score/v1/Verify/Inform")
//            .put(MessageTypeEnum.CONSUME_BONUS_DISCARD_EVENT.getCode(), "/Score/v1/Invalid/Inform/")
//            .put(MessageTypeEnum.BONUS_UPDATE_EVENT.getCode(), "/Score/v1/VipBonus/Change/")
//            .put(MessageTypeEnum.MOBILE_UPDATE_EVENT.getCode(), "/User/AdvancedInfo/v1/ChangeOnlineUserMobile")
//            .build();
//
//    public int updateReady2Running(ApiInvokeTask task) {
//        task.setTaskStatus(TaskStatusEnum.RUNNING.getCode());
//        //return apiInvokeTaskRepo.updateReady2Running(task);
//        // TODO
//        return 1;
//    }
//
//    public ApiInvokeTask getLastTask(Integer requestType) {
//        return apiInvokeTaskRepo.getLastTask(requestType);
//    }
//
//    public boolean callApi(Long groupId, Long projectId, MessageTypeEnum openApiEnum, String requestStr) {
//        String appId;
//        String publicKey;
//        String privateKey;
//
//        if (openApiEnum.equals(MessageTypeEnum.SMS_BIZ_MSG)) {
//            List<SmsSenderConfig> configs = smsSenderConfigRepo.getByGroupId(groupId);
//            SmsSenderConfigItem configItem;
//            if (projectId > 0L) {
//                configItem = configs.stream().filter(p -> p != null && p.getConfigItems() != null && p.getProjectId().longValue() == projectId)
//                        .map(p -> p.getConfigItems()).findFirst().orElseThrow(() -> {
//                            throw new BizException(CodeEnum.SIGN_ERR.getCode(), "验签配置未设置");
//                        });
//            } else {
//                configItem = configs.stream().filter(p -> p != null && p.getConfigItems() != null)
//                        .map(p -> p.getConfigItems()).findFirst().orElseThrow(() -> {
//                            throw new BizException(CodeEnum.SIGN_ERR.getCode(), "验签配置未设置");
//                        });
//            }
//            appId = configItem.getAppId();
//            publicKey = configItem.getPublicKey();
//            privateKey = configItem.getPrivateKey();
//        } else {
//            OpenConfig cfg = openConfigRepository.getByGroupIdAndProjectId(groupId, projectId);
//            OpenConfigItem configItem = Optional.ofNullable(cfg).filter(p -> p != null
//                    && p.getConfigItems() != null
//                    && p.getBizStatus() == BizStatusEnum.NORMAL.getCode())
//                    .map(p -> p.getConfigItems()).orElseThrow(() -> {
//                        throw new BizException(CodeEnum.SIGN_ERR.getCode(), "验签配置未设置或已冻结");
//                    });
//            appId = configItem.getAppId();
//            publicKey = configItem.getPublicKey();
//            privateKey = configItem.getPrivateKey();
//        }
//
//        String newRequestStr = processRequest(openApiEnum, requestStr);
//        if (newRequestStr == null) {
//            throw new BizException(MpBizCodeEnum.OPENAPI_REQUEST_CONTENT_IS_EMPTY);
//        }
//
//        String url = openApiHost + callApiConfigMap.get(openApiEnum.getCode());
//        if (callApiConfigMap.containsKey(openApiEnum.getCode())) {
//            try {
//                String responseJson = clientProxy.post(url, newRequestStr, appId, publicKey, privateKey);
//                if (StringUtils.isNotBlank(responseJson)) {
//                    Integer code = FastJsonUtil.eval(responseJson, "$.Code", Integer.class);
//                    String msg = FastJsonUtil.eval(responseJson, "$.Message", String.class);
//                    if (code != null && code == 1) {
//                        return true;
//                        //调用成功删除任务
//                    } else {
//                        throw new BizException(code, msg);
//                    }
//                }
//            } catch (Exception ex) {
//                logger.error("runErr", ex);
//                throw ex;
//            }
//        }
//
//        return false;
//    }
//
//    /**
//     * 处理请求
//     *
//     * @param task
//     * @return
//     */
//    public ApiInvokeLog processRequest(ApiInvokeTask task) {
//        ApiInvokeLog log = new ApiInvokeLog();
//        log.setTaskId(task.getId());
//        log.setStartTime(LocalDateTime.now());
//        if (task.getRequestType() != null) {
//            log.setCreaterId(task.getRequestType().longValue());
//        }
//        String requestJson = task.getCallRequest();
//        if (task.getRequestType() == MessageTypeEnum.ADD_OR_UPDATE_MEMBER_MSG.getCode()) {
//            AddOrUpdateMemberMsg msg = JsonUtil.parseObject(requestJson, AddOrUpdateMemberMsg.class);
//            UpdateMemberInfoRequest request = new UpdateMemberInfoRequest();
//            request.mobile = msg.mobile;
//            request.thirdPartyCardId = msg.userId.toString();
//            log.setCallRequest(JsonUtil.serialize(request));
//            log.setCallUrl(callApiConfigMap.get(task.getRequestType()));
//            return log;
//        } else if (task.getRequestType() == MessageTypeEnum.MEMBER_GRADE_UPDATE_EVENT.getCode()) {
//            GradeChangeMqEvent msg = JsonUtil.parseObject(requestJson, GradeChangeMqEvent.class);
//            UpdateGradeInfoRequest request = new UpdateGradeInfoRequest();
//            request.remark = UrlUtil.urlEncode(msg.getRemark());
//            request.gradeChangeRuleId = msg.getGradeChangeRuleId();
//            request.gradeChangeType = msg.getGradeChangeType();
//            request.beforeCardCode = msg.getBeforeCardTypeId().toString();
//            request.afterCardCode = msg.getAfterCardTypeId().toString();
//            request.changeTime = LocalDateTime.now();
//            request.changeType = msg.getChangeType();
//            request.triggerMallID = msg.getTriggerMallId();
//            request.thirdPartyCardId = String.valueOf(msg.getUserId());
//            String callRequestStr = JsonUtil.serialize(request);
//            logger.info("GradeChange:{}", callRequestStr);
//            log.setCallRequest(callRequestStr);
//            log.setCallUrl(callApiConfigMap.get(task.getRequestType()));
//            return log;
//        } else if (task.getRequestType() == MessageTypeEnum.SMS_BIZ_MSG.getCode()) {
//            SmsCode sms = FastJsonUtil.parseObject(requestJson, SmsCode.class);
//            sms.setContent(UrlUtil.urlEncode(sms.getContent()));
//            log.setCallRequest(FastJsonUtil.toJsonString(sms));
//            log.setCallUrl(callApiConfigMap.get(task.getRequestType()));
//            return log;
//        } else if (task.getRequestType() == MessageTypeEnum.BONUS_UPDATE_BIZ_MSG.getCode()
//                || task.getRequestType() == MessageTypeEnum.BONUS_CLEAR_REMIND_BIZ_MSG.getCode()) {
//            String sendTimeStr = FastJsonUtil.eval(task.getCallRequest(), "$.SendTime", String.class);
//            if (StringUtils.isNotBlank(sendTimeStr)) {
//                try {
//                    LocalDateTime sendTime = LocalDateTime.parse(sendTimeStr, dtFormatter);
//                    if (sendTime.plus(1, ChronoUnit.MILLIS).isBefore(LocalDateTime.now())) {
//                        requestJson = FastJsonUtil.replace(task.getCallRequest(), "$.SendTime", null);
//                    }
//                } catch (Exception ex) {
//                    logger.warn("parseDateTimeErr", ex);
//                    requestJson = FastJsonUtil.replace(task.getCallRequest(), "$.SendTime", null);
//                }
//            } else {
//                requestJson = FastJsonUtil.replace(task.getCallRequest(), "$.SendTime", null);
//            }
//            log.setCallRequest(requestJson);
//            log.setCallUrl(callApiConfigMap.get(task.getRequestType()));
//            return log;
//        } else if (task.getRequestType() == MessageTypeEnum.MEMBER_DEGRADE_REMIND_BIZ_MSG.getCode()) {
//            log.setCallRequest(requestJson);
//            log.setCallUrl(callApiConfigMap.get(task.getRequestType()));
//            return log;
//        } else if (task.getRequestType() == MessageTypeEnum.MEMBER_UPGRADE_REMIND_BIZ_MSG.getCode()) {
//            log.setCallRequest(requestJson);
//            log.setCallUrl(callApiConfigMap.get(task.getRequestType()));
//            return log;
//        } else if (task.getRequestType() == MessageTypeEnum.BONUS_OUTLIMIT_EVENT.getCode()) {
//            log.setCallRequest(requestJson);
//            log.setCallUrl(callApiConfigMap.get(task.getRequestType()));
//            return log;
//        } else if (task.getRequestType() == MessageTypeEnum.BONUS_AUDIT_EVENT.getCode()) {
//            RiskReviewMsg msg = JsonUtil.parseObject(requestJson, RiskReviewMsg.class);
//            RiskReviewRequest request = new RiskReviewRequest();
//            request.mallId = msg.getProjectId();
//            request.refID = msg.getRefID();
//            request.bonus = msg.getBonus();
//            request.currentBonus = msg.getCurrentBonus();
//            request.bonusAction = msg.getBonusAction();
//            request.auditStatus = msg.getAuditStatus();
//            //转换线上状态
//            switch (msg.getAuditStatus()) {
//                case 0:
//                    request.auditStatus = 0;
//                    break;
//                case 1:
//                    request.auditStatus = 1;
//                    break;
//                case 2:
//                    request.auditStatus = -1;
//                    break;
//                case 3:
//                    request.auditStatus = 2;
//                    break;
//                default:
//                    request.auditStatus = msg.getAuditStatus();
//                    break;
//            }
//            request.auditTime = msg.getAuditTime();
//            //request.auditRemark=msg.getAuditRemark();
//            request.auditRemark = msg.getAuditRemark() == null ? null : URLEncoder.encode(msg.getAuditRemark(), StandardCharsets.UTF_8);
//            log.setCallRequest(JsonUtil.serialize(request));
//            log.setCallUrl(callApiConfigMap.get(task.getRequestType()));
//            return log;
//        } else if (task.getRequestType() == MessageTypeEnum.CONSUME_BONUS_DISCARD_EVENT.getCode()) {
//            BonusDiscardMqEvent msg = JsonUtil.parseObject(requestJson, BonusDiscardMqEvent.class);
//            BonusDiscardApiEvent request = new BonusDiscardApiEvent();
//            request.setRefId(msg.getRefId());
//            request.setBonusAction(msg.getBonusAction());
//            request.setRemark(msg.getRemark() == null ? null : URLEncoder.encode(msg.getRemark(), StandardCharsets.UTF_8));
//
//            log.setCallRequest(JsonUtil.serialize(request));
//            log.setCallUrl(callApiConfigMap.get(task.getRequestType()));
//            return log;
//        } else if (task.getRequestType() == MessageTypeEnum.MOBILE_UPDATE_EVENT.getCode()) {
//            log.setCallRequest(requestJson);
//            log.setCallUrl(callApiConfigMap.get(task.getRequestType()));
//            return log;
//        }
//        return null;
//    }
//
//    /**
//     * 处理请求
//     *
//     * @return
//     */
//    public String processRequest(MessageTypeEnum openApiEnum, String requestJson) {
//        if (openApiEnum.equals(MessageTypeEnum.ADD_OR_UPDATE_MEMBER_MSG)) {
//            AddOrUpdateMemberMsg msg = JsonUtil.parseObject(requestJson, AddOrUpdateMemberMsg.class);
//            UpdateMemberInfoRequest request = new UpdateMemberInfoRequest();
//            request.mobile = msg.mobile;
//            request.thirdPartyCardId = msg.userId.toString();
//            return JsonUtil.serialize(request);
//        }
//        if (openApiEnum.equals(MessageTypeEnum.MEMBER_GRADE_UPDATE_EVENT)) {
//            GradeChangeMqEvent msg = JsonUtil.parseObject(requestJson, GradeChangeMqEvent.class);
//            UpdateGradeInfoRequest request = new UpdateGradeInfoRequest();
//            request.remark = UrlUtil.urlEncode(msg.getRemark());
//            request.gradeChangeRuleId = msg.getGradeChangeRuleId();
//            request.gradeChangeType = msg.getGradeChangeType();
//            request.beforeCardCode = msg.getBeforeCardTypeId().toString();
//            request.afterCardCode = msg.getAfterCardTypeId().toString();
//            request.changeTime = LocalDateTime.now();
//            request.changeType = msg.getChangeType();
//            request.triggerMallID = msg.getTriggerMallId();
//            request.thirdPartyCardId = String.valueOf(msg.getUserId());
//            return JsonUtil.serialize(request);
//        }
//        if (openApiEnum.equals(MessageTypeEnum.SMS_BIZ_MSG)) {
//            SmsCode sms = FastJsonUtil.parseObject(requestJson, SmsCode.class);
//            sms.setContent(UrlUtil.urlEncode(sms.getContent()));
//            return FastJsonUtil.toJsonString(sms);
//        }
//        if (openApiEnum.equals(MessageTypeEnum.BONUS_UPDATE_BIZ_MSG) || openApiEnum.equals(MessageTypeEnum.BONUS_CLEAR_REMIND_BIZ_MSG)) {
//            String sendTimeStr = FastJsonUtil.eval(requestJson, "$.SendTime", String.class);
//            if (StringUtils.isNotBlank(sendTimeStr)) {
//                try {
//                    LocalDateTime sendTime = LocalDateTime.parse(sendTimeStr, dtFormatter);
//                    if (sendTime.plus(1, ChronoUnit.MILLIS).isBefore(LocalDateTime.now())) {
//                        requestJson = FastJsonUtil.replace(requestJson, "$.SendTime", null);
//                    }
//                } catch (Exception ex) {
//                    logger.warn("parseDateTimeErr", ex);
//                    requestJson = FastJsonUtil.replace(requestJson, "$.SendTime", null);
//                }
//            } else {
//                requestJson = FastJsonUtil.replace(requestJson, "$.SendTime", null);
//            }
//            return requestJson;
//        }
//        if (openApiEnum.equals(MessageTypeEnum.MEMBER_DEGRADE_REMIND_BIZ_MSG)) {
//            return requestJson;
//        }
//        if (openApiEnum.equals(MessageTypeEnum.MEMBER_UPGRADE_REMIND_BIZ_MSG)) {
//            return requestJson;
//        }
//        if (openApiEnum.equals(MessageTypeEnum.BONUS_OUTLIMIT_EVENT)) {
//            return requestJson;
//        }
//        if (openApiEnum.equals(MessageTypeEnum.BONUS_AUDIT_EVENT)) {
//            RiskReviewMsg msg = JsonUtil.parseObject(requestJson, RiskReviewMsg.class);
//            RiskReviewRequest request = new RiskReviewRequest();
//            request.mallId = msg.getProjectId();
//            request.refID = msg.getRefID();
//            request.bonus = msg.getBonus();
//            request.currentBonus = msg.getCurrentBonus();
//            request.bonusAction = msg.getBonusAction();
//            request.auditStatus = msg.getAuditStatus();
//            //转换线上状态
//            switch (msg.getAuditStatus()) {
//                case 0:
//                    request.auditStatus = 0;
//                    break;
//                case 1:
//                    request.auditStatus = 1;
//                    break;
//                case 2:
//                    request.auditStatus = -1;
//                    break;
//                case 3:
//                    request.auditStatus = 2;
//                    break;
//                default:
//                    request.auditStatus = msg.getAuditStatus();
//                    break;
//            }
//            request.auditTime = msg.getAuditTime();
//            //request.auditRemark=msg.getAuditRemark();
//            request.auditRemark = msg.getAuditRemark() == null ? null : URLEncoder.encode(msg.getAuditRemark(), StandardCharsets.UTF_8);
//            return JsonUtil.serialize(request);
//        }
//        if (openApiEnum.equals(MessageTypeEnum.CONSUME_BONUS_DISCARD_EVENT)) {
//            BonusDiscardMqEvent msg = JsonUtil.parseObject(requestJson, BonusDiscardMqEvent.class);
//            BonusDiscardApiEvent request = new BonusDiscardApiEvent();
//            request.setRefId(msg.getRefId());
//            request.setBonusAction(msg.getBonusAction());
//            request.setRemark(msg.getRemark() == null ? null : URLEncoder.encode(msg.getRemark(), StandardCharsets.UTF_8));
//
//            return JsonUtil.serialize(request);
//        }
//        if (openApiEnum.equals(MessageTypeEnum.MOBILE_UPDATE_EVENT)) {
//            return requestJson;
//        }
//
//        return null;
//    }
//}
