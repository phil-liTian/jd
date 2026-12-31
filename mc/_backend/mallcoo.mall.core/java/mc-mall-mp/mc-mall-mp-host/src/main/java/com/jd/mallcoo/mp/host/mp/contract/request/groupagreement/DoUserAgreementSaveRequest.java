package com.jd.mallcoo.mp.host.mp.contract.request.groupagreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 保存集团用户协议请求
 */
@Data
@Schema(description = "保存集团用户协议请求")
public class DoUserAgreementSaveRequest {

    @Schema(description = "协议ID（为空或0表示新增）")
    private Long id;

    @Schema(description = "集团ID", required = true)
    private Long groupId;

    @Schema(description = "协议名称")
    private String agreementName;

    @Schema(description = "协议版本名称")
    private String agreementVersionName;

    @Schema(description = "协议展示类型：0-注册协议，1-自定义提示，2-自定义2.0")
    private Integer agreementShowType;

    @Schema(description = "是否启用")
    private Boolean isEnable;

    @Schema(description = "自定义提示文案")
    private String agreementDiyContent;

    @Schema(description = "是否强制确认")
    private Boolean isForcedConfirmation;

    @Schema(description = "是否默认勾选")
    private Boolean isDefultChecked;

    @Schema(description = "隐私协议名称")
    private String privacyAgreementName;

    @Schema(description = "隐私提示文案")
    private String privacyTipsContent;

    @Schema(description = "是否需要隐私授权")
    private Boolean isPrivacy;

    @Schema(description = "协议内容（HTML）")
    private String agreementContent;

    @Schema(description = "隐私协议内容（HTML）")
    private String privacyAgreementContent;

    @Schema(description = "自定义2.0协议列表")
    private List<CustomAgreementItem> customAgreementList;

    /**
     * 自定义2.0协议项
     */
    @Data
    @Schema(description = "自定义2.0协议项")
    public static class CustomAgreementItem {

        @Schema(description = "协议ID")
        private Long id;

        @Schema(description = "协议名称")
        private String agreementName;

        @Schema(description = "协议内容（HTML）")
        private String agreementContent;

        @Schema(description = "提示文案前缀")
        private String tipsCopywritingPrefix;

        @Schema(description = "是否包含协议内容")
        private Boolean isAgreementContent;

        @Schema(description = "是否强制确认")
        private Boolean isForcedConfirmation;

        @Schema(description = "是否默认勾选")
        private Boolean isDefultChecked;

        @Schema(description = "是否需要隐私授权")
        private Boolean isPrivacy;

        @Schema(description = "权重（排序）")
        private Integer weight;

        @Schema(description = "标题")
        private String title;

        @Schema(description = "内容")
        private String content;
    }
}
