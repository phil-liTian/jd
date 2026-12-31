package com.jd.mallcoo.open.api.web.service.returns;

import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.ConsBonusFullGiftRequest;
import com.jd.mallcoo.open.api.web.client.user.request.GetConsumeBonusRequest;
import com.jd.mallcoo.open.api.web.client.user.request.ReturnConsumeForOpenRequest;
import com.jd.mallcoo.open.api.web.client.user.request.SerialNumberWeak;
import com.jd.mallcoo.open.api.web.client.user.response.ConsBonusFullGiftResponse;
import com.jd.mallcoo.open.api.web.client.user.response.ConsumeBonus;
import com.jd.mallcoo.open.api.web.client.user.response.ConsumeBonusListResponse;
import com.jd.mallcoo.open.api.web.client.user.response.ReturnConsumeResponse;
import com.jd.mallcoo.open.api.web.client.ims.IMSClient;
import com.jd.mallcoo.open.api.web.client.ims.request.GetConsumeRecordsRequest;
import com.jd.mallcoo.open.api.web.client.ims.response.GetConsumeRecordsResponse;
import com.jd.mallcoo.open.api.web.client.ims.response.SendCouponUnit;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.Data;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 退货服务
 * 转换自 C# ReturnService
 */
@Slf4j
@Service
public class ReturnService {

    @Autowired
    private UserApiClient userApiClient;

    @Autowired
    private IMSClient imsClient;

    // #region 查询消费记录

    /**
     * 查询消费记录
     * 单日117次
     *
     * @param basicInfo 基本信息
     * @param shopID    商户ID
     * @param param     查询参数
     * @param type      查询类型 1-手机号 2-其他
     * @return 消费记录响应模型
     */
    public APIResponse<ConsumeRecordResponseModel> getConsumeRecords(BasicInfo basicInfo, Long shopID,
            ConsumeRecordsParam param, Integer type) {
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        try {
            GetConsumeBonusRequest request = new GetConsumeBonusRequest();
            request.setMallID(basicInfo.getMallID());
            request.setShopID(shopID);
            request.setMobile(type == 1 ? param.getMobile() : "");
            request.setConsumeStartTime(parseDate(param.getTradeStartTime()));
            request.setConsumeEndTime(parseDate(param.getTradeEndTime()));
            request.setConsumeAmount(param.getAmount() != null ? param.getAmount().doubleValue() : null);
            request.setDeviceID(param.getPosID());
            request.setTradeSerialNo(param.getTradeSerialNo());
            request.setPagingID(param.getPagingID());
            request.setPageSize(param.getPageSize());

            ConsumeBonusListResponse response = userApiClient.getConsumeBonusList(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.FAIL);
            }

            if (response.getConsBonusDetailList() == null || response.getConsBonusDetailList().isEmpty()) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
            }

            ConsumeRecordResponseModel result = new ConsumeRecordResponseModel();
            result.setCount(response.getCount() != null ? response.getCount().intValue() : 0);
            result.setPagingID(response.getPagingID());
            result.setConsumeRecordList(response.getConsBonusDetailList().stream()
                .map(t -> {
                    ConsumeRecordModel model = new ConsumeRecordModel();
                    model.setTransID(t.getTradeNo());
                    model.setMobile(filterSensitiveInfo(basicInfo, t.getMobile()));
                    model.setMcShopID(t.getShopID());
                    model.setCrmShopID(t.getShopCode());
                    model.setTradeSerialNo(t.getTradeSerialNo());
                    model.setPosID(t.getDeviceID());
                    model.setTradeTime(formatDate(t.getTradeTime()));
                    model.setAmount(t.getAmount() != null ? t.getAmount().intValue() : null);
                    model.setScore(t.getBonus() != null ? t.getBonus().intValue() : null);
                    model.setReturnAmount(t.getRealAmount() != null ? t.getRealAmount().intValue() : null);
                    return model;
                })
                .collect(Collectors.toList()));

            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("查询消费记录失败: mallID={}, shopID={}", basicInfo.getMallID(), shopID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    /**
     * 通过OpenUserID查询消费记录
     * 单日2800次
     *
     * @param basicInfo 基本信息
     * @param userID    用户ID
     * @param param     查询参数
     * @return 消费记录响应模型
     */
    public APIResponse<ConsumeRecordsByOpenUserIDResponseModel> getConsumeRecordsByOpenUserID(
            BasicInfo basicInfo, Long userID, ConsumeRecordsByOpenUserIDParam param) {
        if (basicInfo == null || basicInfo.getMallID() == null || basicInfo.getMallID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        try {
            GetConsumeBonusRequest request = new GetConsumeBonusRequest();
            request.setMallID(basicInfo.getMallID());
            request.setConsumeStartTime(parseDate(param.getStartTime()));
            request.setConsumeEndTime(parseDate(param.getEndTime()));
            request.setUserID(userID);
            request.setPagingID(param.getPagingID());
            request.setPageSize(param.getPageSize());

            ConsumeBonusListResponse response = userApiClient.getConsumeBonusList(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.FAIL);
            }

            if (response.getConsBonusDetailList() == null || response.getConsBonusDetailList().isEmpty()) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
            }

            ConsumeRecordsByOpenUserIDResponseModel result = new ConsumeRecordsByOpenUserIDResponseModel();
            result.setCount(response.getCount() != null ? response.getCount().intValue() : 0);
            result.setPagingID(response.getPagingID());
            result.setConsumeList(response.getConsBonusDetailList().stream()
                .map(t -> {
                    ConsumeInfoModel model = new ConsumeInfoModel();
                    model.setShopName(t.getShopName());
                    model.setMcShopID(t.getShopID());
                    model.setCrmShopID(t.getShopCode());
                    model.setTradeSerialNo(t.getTradeSerialNo());
                    model.setTradeTime(formatDate(t.getTradeTime()));
                    model.setAmount(t.getAmount() != null ? t.getAmount().intValue() : null);
                    return model;
                })
                .collect(Collectors.toList()));

            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("通过OpenUserID查询消费记录失败: mallID={}, userID={}", basicInfo.getMallID(), userID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // #region 查询消费数据是否参与消费积分或满赠

    /**
     * 查询消费数据是否参与消费积分或满赠
     * 单日166次
     *
     * @param basicInfo 基本信息
     * @param shopID    商户ID
     * @param param     查询参数
     * @return 消费订单检查模型
     */
    public APIResponse<ConsumeOrderCheckModel> consumeCheck(BasicInfo basicInfo, Long shopID,
            ConsumeOrderCheckParam param) {
        try {
            ConsBonusFullGiftRequest request = new ConsBonusFullGiftRequest();
            SerialNumberWeak serialNumberWeak = new SerialNumberWeak();
            serialNumberWeak.setMallID(basicInfo.getMallID());
            serialNumberWeak.setShopID(shopID);
            serialNumberWeak.setShopCode(shopID == 0 ? param.getCrmShopID() : "");
            serialNumberWeak.setAmount(param.getAmount() != null ? param.getAmount().doubleValue() : null);
            serialNumberWeak.setTradeTime(parseDate(param.getTradeTime()));
            serialNumberWeak.setDeviceID(param.getPosID());
            request.setSerialNumberWeak(serialNumberWeak);

            ConsBonusFullGiftResponse response = userApiClient.checkIsConsBonusOrFullGift(request);

            if (response == null) {
                return new APIResponse<>(ClientCode.FAIL.getCode(), "调用用户服务失败", null);
            }

            ConsumeOrderCheckModel result = new ConsumeOrderCheckModel();
            result.setHasScore(response.getIsConsBonus());
            result.setHasGift(response.getIsFullGift());

            if (Boolean.TRUE.equals(response.getIsConsBonus()) && response.getConsumeBonus() != null) {
                ConsumeBonus cb = response.getConsumeBonus();
                ConsumeScoreModel scoreModel = new ConsumeScoreModel();
                scoreModel.setMallCardNo(cb.getCardNo());
                scoreModel.setMobile(filterSensitiveInfo(basicInfo, cb.getMobile()));
                scoreModel.setMcShopID(cb.getShopID());
                scoreModel.setCrmShopID(cb.getShopCode());
                scoreModel.setTradeTime(formatDate(cb.getTradeTime()));
                scoreModel.setScore(cb.getBonus() != null ? cb.getBonus().intValue() : null);
                scoreModel.setAmount(cb.getAmount() != null ? cb.getAmount().intValue() : null);
                scoreModel.setReturnAmount(cb.getRealAmount() != null ? cb.getRealAmount().intValue() : null);
                scoreModel.setReturnScore(cb.getRealBonus() != null ? cb.getRealBonus().intValue() : null);
                result.setConsumeScore(scoreModel);
            }

            return new APIResponse<>(ClientCode.SUCCESS.getCode(), "成功", result);
        } catch (Exception ex) {
            log.error("查询消费数据是否参与消费积分或满赠失败: mallID={}, shopID={}", basicInfo.getMallID(), shopID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // #region 查询消费是否参与IMS满赠

    /**
     * 查询消费是否参与IMS满赠
     *
     * @param basicInfo 基本信息
     * @param shopID    商户ID
     * @param param     查询参数
     * @return IMS满赠检查响应模型
     */
    public APIResponse<ConsumeCheckIMSResponseModel> consumeCheckIMS(BasicInfo basicInfo, Long shopID,
            ConsumeCheckIMSParam param) {
        try {
            // 先取消费记录
            ConsBonusFullGiftRequest request = new ConsBonusFullGiftRequest();
            SerialNumberWeak serialNumberWeak = new SerialNumberWeak();
            serialNumberWeak.setMallID(basicInfo.getMallID());
            serialNumberWeak.setShopID(shopID);
            serialNumberWeak.setShopCode(shopID == 0 ? param.getCrmShopID() : "");
            serialNumberWeak.setAmount(param.getAmount() != null ? param.getAmount().doubleValue() : null);
            serialNumberWeak.setTradeTime(parseDate(param.getTradeTime()));
            serialNumberWeak.setDeviceID(param.getPosID());
            request.setSerialNumberWeak(serialNumberWeak);

            ConsBonusFullGiftResponse response = userApiClient.checkIsConsBonusOrFullGift(request);

            if (response == null) {
                return new APIResponse<>(ClientCode.FAIL.getCode(), "调用用户服务失败", null);
            }

            if (response.getConsumeBonus() == null || StringUtils.isEmpty(response.getConsumeBonus().getTradeID())) {
                return new APIResponse<>(0, "没有查询到消费记录", null);
            }

            // 调用IMS服务接口
            GetConsumeRecordsRequest imsRequest = new GetConsumeRecordsRequest();
            imsRequest.setTradeID(response.getConsumeBonus().getTradeID());
            imsRequest.setMallId(basicInfo.getMallID());

            GetConsumeRecordsResponse imsResponse = imsClient.getConsumeRecords(imsRequest);

            if (imsResponse == null || imsResponse.getCode() != 1 || imsResponse.getList() == null) {
                return new APIResponse<>(ClientCode.FAIL.getCode(), "调用IMS服务失败", null);
            }

            ConsumeCheckIMSResponseModel result = new ConsumeCheckIMSResponseModel();
            result.setHasImsFullGift(imsResponse.getTotalCount() != null && imsResponse.getTotalCount() > 0);
            result.setImsFullGiftData(imsResponse.getList().stream()
                .map(t -> {
                    ImsFullGiftModel model = new ImsFullGiftModel();
                    model.setPlanId(t.getPlanId() != null ? String.valueOf(t.getPlanId()) : null);
                    model.setPlanName(t.getPlanName());
                    model.setEventType(t.getEventType());
                    model.setBonus(t.getBonus() != null ? t.getBonus().intValue() : null);
                    // 简化处理券和抽奖信息
                    if (t.getCoupons() != null && !t.getCoupons().isEmpty()) {
                        model.setCoupons(t.getCoupons());
                    }
                    if (t.getLotteryChance() != null) {
                        model.setLotteryChance(t.getLotteryChance().getCount());
                    }
                    return model;
                })
                .collect(Collectors.toList()));

            return new APIResponse<>(ClientCode.SUCCESS.getCode(), "成功", result);
        } catch (Exception ex) {
            log.error("查询消费是否参与IMS满赠失败: mallID={}, shopID={}", basicInfo.getMallID(), shopID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // #region 执行退货（退积分）

    /**
     * 执行退货（退积分）
     * 单日16万次
     *
     * @param basicInfo 基本信息
     * @param shopID    商户ID
     * @param param     执行参数
     * @return 消费订单执行模型
     */
    public APIResponse<ConsumeOrderExecuteModel> execute(BasicInfo basicInfo, Long shopID,
            ConsumeOrderExecuteParam param) {
        try {
            ReturnConsumeForOpenRequest request = new ReturnConsumeForOpenRequest();
            SerialNumberWeak serialNumberWeak = new SerialNumberWeak();
            serialNumberWeak.setMallID(basicInfo.getMallID());
            serialNumberWeak.setShopID(shopID);
            serialNumberWeak.setShopCode(shopID == 0 ? param.getCrmShopID() : "");
            serialNumberWeak.setAmount(param.getAmount() != null ? param.getAmount().doubleValue() : null);
            serialNumberWeak.setTradeTime(parseDate(param.getTradeTime()));
            serialNumberWeak.setDeviceID(param.getPosID());
            serialNumberWeak.setTradeSerialNo(param.getTradeSerialNo());
            request.setSerialNumberWeak(serialNumberWeak);
            request.setReturnSerialNo(param.getReturnTradeID());
            request.setReturnAmount(param.getReturnAmount() != null ? param.getReturnAmount().doubleValue() : null);
            request.setChannel(3); // OpenInterface
            request.setThirdPartyID(basicInfo.getAppID());
            request.setThirdPartyName("");
            request.setIsAmountDifference(false);
            request.setIsCheckFullGift(param.getIsCheckFullGift());

            ReturnConsumeResponse response = userApiClient.returnConsumeForOpen(request);

            if (response == null) {
                return new APIResponse<>(ClientCode.FAIL.getCode(), "调用用户服务失败", null);
            }

            ConsumeOrderExecuteModel result = new ConsumeOrderExecuteModel();
            result.setReturnScore(response.getRealBonus() != null ? response.getRealBonus().intValue() : null);

            return new APIResponse<>(ClientCode.SUCCESS.getCode(), "成功", result);
        } catch (Exception ex) {
            log.error("执行退货失败: mallID={}, shopID={}", basicInfo.getMallID(), shopID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // #region 退货退积分预计算接口

    /**
     * 退货退积分预计算接口
     * 单日292次
     *
     * @param basicInfo 基本信息
     * @param shopID    商户ID
     * @param param     执行参数
     * @return 消费订单执行模型
     */
    public APIResponse<ConsumeOrderExecuteModel> preCalculate(BasicInfo basicInfo, Long shopID,
            ConsumeOrderExecuteParam param) {
        try {
            ReturnConsumeForOpenRequest request = new ReturnConsumeForOpenRequest();
            SerialNumberWeak serialNumberWeak = new SerialNumberWeak();
            serialNumberWeak.setMallID(basicInfo.getMallID());
            serialNumberWeak.setShopID(shopID);
            serialNumberWeak.setShopCode(shopID == 0 ? param.getCrmShopID() : "");
            serialNumberWeak.setAmount(param.getAmount() != null ? param.getAmount().doubleValue() : null);
            serialNumberWeak.setTradeTime(parseDate(param.getTradeTime()));
            serialNumberWeak.setDeviceID(param.getPosID());
            serialNumberWeak.setTradeSerialNo(param.getTradeSerialNo());
            request.setSerialNumberWeak(serialNumberWeak);
            request.setReturnSerialNo(param.getReturnTradeID());
            request.setReturnAmount(param.getReturnAmount() != null ? param.getReturnAmount().doubleValue() : null);
            request.setChannel(3); // OpenInterface
            request.setThirdPartyID(basicInfo.getAppID());
            request.setThirdPartyName("");
            request.setIsAmountDifference(false);
            request.setIsOnlyCheck(true); // 预计算模式
            request.setIsCheckFullGift(param.getIsCheckFullGift());

            ReturnConsumeResponse response = userApiClient.returnConsumeForOpen(request);

            if (response == null) {
                return new APIResponse<>(ClientCode.FAIL.getCode(), "调用用户服务失败", null);
            }

            ConsumeOrderExecuteModel result = new ConsumeOrderExecuteModel();
            result.setReturnScore(response.getRealBonus() != null ? response.getRealBonus().intValue() : null);
            result.setDifferentScore(response.getBonusDifference() != null ? response.getBonusDifference().intValue() : null);

            return new APIResponse<>(ClientCode.SUCCESS.getCode(), "成功", result);
        } catch (Exception ex) {
            log.error("退货退积分预计算失败: mallID={}, shopID={}", basicInfo.getMallID(), shopID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // ========== 私有辅助方法 ==========

    private String filterSensitiveInfo(BasicInfo basicInfo, String mobile) {
        // TODO: 实现敏感信息过滤逻辑
        // SensitiveInfoTools.FilterData(basicInfo.IsCheckSensitiveInfo, basicInfo.DisableOutputMobile, mobile)
        return mobile;
    }

    private Date parseDate(String dateStr) {
        if (dateStr == null || dateStr.isEmpty()) {
            return null;
        }
        try {
            SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
            return sdf.parse(dateStr);
        } catch (ParseException e) {
            return null;
        }
    }

    private String formatDate(Date date) {
        if (date == null) {
            return null;
        }
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        return sdf.format(date);
    }

    // ========== 内部模型类 ==========

    /**
     * 消费记录查询参数
     */
    @Data
    public static class ConsumeRecordsParam {
        private String mobile;
        private String tradeStartTime;
        private String tradeEndTime;
        private Integer amount;
        private String posID;
        private String tradeSerialNo;
        private Long pagingID;
        private Integer pageSize;
    }

    /**
     * 消费记录响应模型
     */
    @Data
    public static class ConsumeRecordResponseModel {
        private Integer count;
        private Long pagingID;
        private List<ConsumeRecordModel> consumeRecordList;
    }

    /**
     * 消费记录模型
     */
    @Data
    public static class ConsumeRecordModel {
        private String transID;
        private String mobile;
        private String mallCardNo;
        private Long mcShopID;
        private String crmShopID;
        private String tradeSerialNo;
        private String posID;
        private String tradeTime;
        private Integer amount;
        private Integer score;
        private Integer returnAmount;
    }

    /**
     * 通过OpenUserID查询消费记录参数
     */
    @Data
    public static class ConsumeRecordsByOpenUserIDParam {
        private String startTime;
        private String endTime;
        private Long pagingID;
        private Integer pageSize;
    }

    /**
     * 通过OpenUserID查询消费记录响应模型
     */
    @Data
    public static class ConsumeRecordsByOpenUserIDResponseModel {
        private Integer count;
        private Long pagingID;
        private List<ConsumeInfoModel> consumeList;
    }

    /**
     * 消费信息模型
     */
    @Data
    public static class ConsumeInfoModel {
        private String shopName;
        private Long mcShopID;
        private String crmShopID;
        private String tradeSerialNo;
        private String tradeTime;
        private Integer amount;
    }

    /**
     * 消费订单检查参数
     */
    @Data
    public static class ConsumeOrderCheckParam {
        private String crmShopID;
        private Integer amount;
        private String tradeTime;
        private String posID;
    }

    /**
     * 消费订单检查模型
     */
    @Data
    public static class ConsumeOrderCheckModel {
        private Boolean hasScore;
        private ConsumeScoreModel consumeScore;
        private Boolean hasGift;
    }

    /**
     * 消费积分模型
     */
    @Data
    public static class ConsumeScoreModel {
        private String mallCardNo;
        private String mobile;
        private Long mcShopID;
        private String crmShopID;
        private String tradeTime;
        private Integer score;
        private Integer amount;
        private Integer returnAmount;
        private Integer returnScore;
    }

    /**
     * IMS满赠检查参数
     */
    @Data
    public static class ConsumeCheckIMSParam {
        private String crmShopID;
        private Integer amount;
        private String tradeTime;
        private String posID;
    }

    /**
     * IMS满赠检查响应模型
     */
    @Data
    public static class ConsumeCheckIMSResponseModel {
        private Boolean hasImsFullGift;
        private List<ImsFullGiftModel> imsFullGiftData;
    }

    /**
     * IMS满赠模型
     */
    @Data
    public static class ImsFullGiftModel {
        private String planId;
        private String planName;
        private String eventType;
        private Integer bonus;
        private List<SendCouponUnit> coupons;
        private Integer lotteryChance;
    }

    /**
     * 消费订单执行参数
     */
    @Data
    public static class ConsumeOrderExecuteParam {
        private String crmShopID;
        private Integer amount;
        private String tradeTime;
        private String posID;
        private String tradeSerialNo;
        private String returnTradeID;
        private Integer returnAmount;
        private Boolean isCheckFullGift;
        private List<String> consumePayList;
    }

    /**
     * 消费订单执行模型
     */
    @Data
    public static class ConsumeOrderExecuteModel {
        private Integer returnScore;
        private Integer differentScore;
    }
}
