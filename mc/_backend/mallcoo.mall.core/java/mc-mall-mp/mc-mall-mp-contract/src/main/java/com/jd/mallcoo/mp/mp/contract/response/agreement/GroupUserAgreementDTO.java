package com.jd.mallcoo.mp.mp.contract.response.agreement;

import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 集团用户协议DTO
 * 用于API响应，JSON字段使用小驼峰命名
 */
@Data
public class GroupUserAgreementDTO {

    private Long id;

    private Long groupId;

    private String agreementName;

    private String agreementVersionName;

    private Integer agreementShowType;

    private String agreementContent;

    private Boolean isEnable;

    private String agreementDiyContent;

    private Boolean isForcedConfirmation;

    private Boolean isDefultChecked;

    private Boolean isPrivacy;

    private String privacyAgreementName;

    private String privacyAgreementContent;

    private Integer status;

    private String statusDesc;

    private Long creatorId;

    private String creator;

    private LocalDateTime createTime;

    private Long updatorId;

    private String updator;

    private LocalDateTime updateTime;

    /**
     * 自定义2.0协议子项列表（仅 agreementShowType == 2 时有值）
     */
    private List<GroupCustomAgreementDTO> customAgreementList;
}