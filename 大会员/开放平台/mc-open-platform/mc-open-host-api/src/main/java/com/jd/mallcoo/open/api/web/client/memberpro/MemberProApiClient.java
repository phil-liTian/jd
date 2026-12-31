package com.jd.mallcoo.open.api.web.client.memberpro;

import com.jd.mallcoo.open.api.web.client.ApiResponse;
import lombok.Data;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestTemplate;

import javax.annotation.PostConstruct;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 付费会员服务API客户端
 *
 * @author converted from C#
 */
@Slf4j
@Component
public class MemberProApiClient {

    @Value("${api.memberpro.base-url:http://memberpro-service}")
    private String baseUrl;

    private RestTemplate restTemplate;

    @PostConstruct
    public void init() {
        this.restTemplate = new RestTemplate();
    }

    /**
     * POST请求
     */
    private <T> T post(String path, Object request, Class<T> responseType) {
        try {
            String url = baseUrl + path;
            return restTemplate.postForObject(url, request, responseType);
        } catch (Exception e) {
            log.error("MemberProApiClient POST error: {}", path, e);
            return null;
        }
    }

    // ========== 付费会员信息接口 ==========

    /**
     * 获取某个用户的付费会员信息
     */
    public ApiResponse<GetInfoByUIDModel> getInfoByUID(GetInfoByUIDRequest request) {
        return post("/MemberPlus/info/v1/GetInfo/ByUID", request,
            (Class<ApiResponse<GetInfoByUIDModel>>) (Class<?>) ApiResponse.class);
    }

    /**
     * 权益发放记录上传
     */
    public ApiResponse<Void> privilegeRecordUploadData(UploadDataRequest request) {
        return post("/Privilege/info/v1/UploadData", request,
            (Class<ApiResponse<Void>>) (Class<?>) ApiResponse.class);
    }

    /**
     * 冻结/解冻 指定的一个付费会员
     */
    public ApiResponse<Void> freeze(FreezeRequest request) {
        return post("/MemberPlus/Operate/v1/Freeze", request,
            (Class<ApiResponse<Void>>) (Class<?>) ApiResponse.class);
    }

    /**
     * 获取指定商场的付费会员相关配置信息
     */
    public ApiResponse<GetConfigByMallIDModel> getConfigByMallID(GetConfigByMallIDRequest request) {
        return post("/MemberPlus/Config/v1/GetConfig/ByMallID", request,
            (Class<ApiResponse<GetConfigByMallIDModel>>) (Class<?>) ApiResponse.class);
    }

    // ========== 请求/响应模型 ==========

    @Data
    public static class GetInfoByUIDRequest {
        /**
         * 商场ID
         */
        private Long mallID;

        /**
         * 用户ID
         */
        private Long userID;
    }

    @Data
    public static class GetInfoByUIDModel {
        /**
         * 用户手机号
         */
        private String mobile;

        /**
         * 身份证号
         */
        private String idNumber;

        /**
         * 真实姓名
         */
        private String realName;

        /**
         * 生效时间
         */
        private LocalDateTime enableTime;

        /**
         * 到期时间
         */
        private LocalDateTime expireTime;

        /**
         * 首次购买时间
         */
        private LocalDateTime firstBuyTime;

        /**
         * 付费会员状态 (0: Never, 1: Active, 2: Expired, 3: Frozen)
         */
        private Integer memberPlusStatus;

        /**
         * 当前卡级ID
         */
        private Long cardLevelID;

        /**
         * 当前卡级名称
         */
        private String cardLevelName;

        /**
         * 一年预计可省金额
         */
        private Double estSavedMoney;

        /**
         * 卡样图片
         */
        private String photo;

        /**
         * 当前生效中周期的开始时间
         */
        private LocalDateTime currentPeriodEnableTime;

        /**
         * 当前生效中周期的结束时间
         */
        private LocalDateTime currentPeriodExpireTime;
    }

    @Data
    public static class UploadDataRequest {
        /**
         * 请求ID（做幂等验证）
         */
        private String requestID;

        /**
         * 营销规则ID
         */
        private String ruleID;

        /**
         * 权益ID
         */
        private Long privilegeID;

        /**
         * 商场ID
         */
        private Long mallID;

        /**
         * 用户ID
         */
        private Long userID;

        /**
         * 发放渠道 (1: API, 2: Platform)
         */
        private Integer grantChannel;

        /**
         * 权益类型
         */
        private Integer type;

        /**
         * 权益发放类型
         */
        private Integer grantType;

        /**
         * 本次权益发放对应的优惠价值
         */
        private Double cost;

        /**
         * 权益发放详情描述
         */
        private String grantContent;

        /**
         * 权益发放时间
         */
        private LocalDateTime grantTime;

        /**
         * 发放的营销资源内容
         */
        private List<ResourceContent> resourceContentList;
    }

    @Data
    public static class ResourceContent {
        private String resourceType;
        private String resourceId;
        private Integer count;
    }

    @Data
    public static class FreezeRequest {
        /**
         * 商场ID
         */
        private Long mallID;

        /**
         * 用户ID
         */
        private Long userID;

        /**
         * 是否冻结 true:冻结 false:解冻
         */
        private Boolean isFreeze;

        /**
         * 操作原因
         */
        private String reason;
    }

    @Data
    public static class GetConfigByMallIDRequest {
        /**
         * 商场ID
         */
        private Long mallID;
    }

    @Data
    public static class GetConfigByMallIDModel {
        /**
         * 是否开启付费会员
         */
        private Boolean isEnabled;

        /**
         * 商场名称
         */
        private String mallName;

        /**
         * 配置信息
         */
        private Object config;
    }
}
