package com.jd.mallcoo.open.api.web.service.message;

import cn.hutool.core.util.NumberUtil;
import com.jd.mallcoo.open.api.web.client.message.MessageApiClient;
import com.jd.mallcoo.open.api.web.client.message.request.SendTemplateMessageRequest;
import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.MallCardGetRequest;
import com.jd.mallcoo.open.api.web.client.user.response.MallCardModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.Data;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;
import java.util.Date;
import java.util.HashMap;
import java.util.Map;

@Slf4j
@Service
public class MessageService {

    @Autowired
    private MessageApiClient messageClient;

    @Autowired
    private UserApiClient userApiClient;

    private static final DateTimeFormatter DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy年MM月dd日 HH:mm:ss");

    /**
     * 积分变更消息推送
     * 单日150000次
     */
    public APIResponse<Void> changeScore(Long mallID, ChangeScoreParam param) {
        try {
            if (mallID <= 0 || (StringUtils.isBlank(param.getMobile()) && StringUtils.isBlank(param.getMallCardNo()))
                    || NumberUtil.equals(param.getChangeScore(), BigDecimal.ZERO)) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
            }

            // 获取用户信息
            MallCardGetRequest userRequest = new MallCardGetRequest();
            userRequest.setMallID(mallID);
            userRequest.setMobile(param.getMobile());
            userRequest.setCardNO(param.getMallCardNo());
            userRequest.setIsCardDegree(false);
            userRequest.setIsRealBonus(false);

            MallCardModel userResponse = userApiClient.getMallCard(userRequest);

            if (userResponse == null) {
                return ResponseBuilder.create(ClientCode.NOT_MEMBER);
            }

            Long userId = userResponse.getUid();

            // 发送消息
            Map<String, String> parameters = new HashMap<>();
            parameters.put("curScore", String.valueOf(param.getCurScore()));
            parameters.put("changeScore", String.valueOf(param.getChangeScore()));
            parameters.put("changeTime", formatDateTime(param.getChangeTime()));
            parameters.put("scoreType", param.getScoreEvent() != null ? param.getScoreEvent() : "");
            parameters.put("changeRemark", decodeUrl(param.getChangeRemark()));

            SendTemplateMessageRequest msgRequest = new SendTemplateMessageRequest();
            msgRequest.setModule("point");
            msgRequest.setEvent("pointchange");
            msgRequest.setMallId(mallID);
            msgRequest.setParameters(parameters);
            msgRequest.setUserId(userId);
            if (param.getSendTime() != null) {
                msgRequest.setSendTime(param.getSendTime());
            }

            messageClient.sendTemplateMessage(msgRequest);

            log.info("积分变更消息发送成功: mallID={}, userId={}", mallID, userId);
            return ResponseBuilder.success();
        } catch (Exception ex) {
            log.error("积分变更消息发送异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 消费积分变更消息推送
     * 单日900次
     */
    public APIResponse<Void> consumeChangeScore(BasicInfo basicInfo, ConsumeChangeScoreParam param) {
        try {
            if (basicInfo.getMallID() <= 0
                    || (StringUtils.isBlank(param.getMobile()) && StringUtils.isBlank(param.getMallCardNo()))
                    || param.getAmount() <= 0 || param.getTradeTime() == null || NumberUtil.equals(param.getChangeScore(), BigDecimal.ZERO)) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
            }

            // 获取用户信息
            MallCardGetRequest userRequest = new MallCardGetRequest();
            userRequest.setMallID(basicInfo.getMallID());
            userRequest.setMobile(param.getMobile());
            userRequest.setCardNO(param.getMallCardNo());

            MallCardModel userResponse = userApiClient.getMallCard(userRequest);

            if (userResponse == null) {
                return ResponseBuilder.create(ClientCode.NOT_MEMBER);
            }

            Long userId = userResponse.getUid();

            // 发送消息
            Map<String, String> parameters = new HashMap<>();
            parameters.put("money", String.valueOf(param.getAmount()));
            parameters.put("ShopName", param.getShopName() != null ? param.getShopName() : "");
            parameters.put("changeTime", formatDateTime(param.getTradeTime()));
            parameters.put("curScore", String.valueOf(param.getCurScore()));
            parameters.put("changeScore", String.valueOf(param.getChangeScore()));
            parameters.put("changeRemark", decodeUrl(param.getChangeRemark()));
            parameters.put("tradeTime", formatDateTime(param.getTradeTime()));

            SendTemplateMessageRequest msgRequest = new SendTemplateMessageRequest();
            msgRequest.setModule("point");
            msgRequest.setEvent("pointchange_consume");
            msgRequest.setMallId(basicInfo.getMallID());
            msgRequest.setParameters(parameters);
            msgRequest.setUserId(userId);

            messageClient.sendTemplateMessage(msgRequest);

            log.info("消费积分变更消息发送成功: mallID={}, userId={}", basicInfo.getMallID(), userId);
            return ResponseBuilder.success();
        } catch (Exception ex) {
            log.error("消费积分变更消息发送异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    /**
     * 积分过期提醒消息推送
     * 单日300000次
     */
    public APIResponse<Void> expireScore(Long mallID, ExpireScoreParam param) {
        try {
            if (mallID <= 0 || (StringUtils.isBlank(param.getMobile()) && StringUtils.isBlank(param.getMallCardNo()))) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
            }

            // 获取用户信息
            MallCardGetRequest userRequest = new MallCardGetRequest();
            userRequest.setMallID(mallID);
            userRequest.setMobile(param.getMobile());
            userRequest.setCardNO(param.getMallCardNo());
            userRequest.setIsCardDegree(false);
            userRequest.setIsRealBonus(false);

            MallCardModel userResponse = userApiClient.getMallCard(userRequest);

            if (userResponse == null) {
                return ResponseBuilder.create(ClientCode.NOT_MEMBER);
            }

            Long userId = userResponse.getUid();
            Double curScore = userResponse.getBonus();

            // 发送消息
            Map<String, String> parameters = new HashMap<>();
            parameters.put("ExpirePoint", String.valueOf(param.getCurExpireScore()));
            parameters.put("ExpirePointTotal", String.valueOf(param.getTotalExpireScore()));
            parameters.put("ExpireTime", formatDateTime(param.getExpireTime()));
            parameters.put("curScore", String.valueOf(curScore != null ? curScore : 0));

            SendTemplateMessageRequest msgRequest = new SendTemplateMessageRequest();
            msgRequest.setModule("point");
            msgRequest.setEvent("PointExpireRemind");
            msgRequest.setMallId(mallID);
            msgRequest.setParameters(parameters);
            msgRequest.setUserId(userId);
            if (param.getSendTime() != null) {
                msgRequest.setSendTime(param.getSendTime());
            }

            messageClient.sendTemplateMessage(msgRequest);

            log.info("积分过期提醒消息发送成功: mallID={}, userId={}", mallID, userId);
            return ResponseBuilder.success();
        } catch (Exception ex) {
            log.error("积分过期提醒消息发送异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
        }
    }

    private String formatDateTime(Date date) {
        if (date == null) return "";
        LocalDateTime ldt = date.toInstant().atZone(ZoneId.systemDefault()).toLocalDateTime();
        return ldt.format(DATE_FORMATTER);
    }

    private String decodeUrl(String value) {
        if (StringUtils.isBlank(value)) return "";
        try {
            return URLDecoder.decode(value, StandardCharsets.UTF_8.name());
        } catch (Exception e) {
            return value;
        }
    }

    // ========== 参数模型 ==========

    @Data
    public static class ChangeScoreParam {
        private String mobile;
        private String mallCardNo;
        private BigDecimal curScore;
        private BigDecimal changeScore;
        private Date changeTime;
        private String scoreEvent;
        private String changeRemark;
        private Date sendTime;
    }

    @Data
    public static class ConsumeChangeScoreParam {
        private String mobile;
        private String mallCardNo;
        private Double amount;
        private Date tradeTime;
        private BigDecimal curScore;
        private BigDecimal changeScore;
        private String changeRemark;
        private String shopName;
        private Long mcShopID;
        private String crmShopID;
        private String devShopID;
    }

    @Data
    public static class ExpireScoreParam {
        private String mobile;
        private String mallCardNo;
        private Double curExpireScore;
        private Double totalExpireScore;
        private Date expireTime;
        private Date sendTime;
    }
}