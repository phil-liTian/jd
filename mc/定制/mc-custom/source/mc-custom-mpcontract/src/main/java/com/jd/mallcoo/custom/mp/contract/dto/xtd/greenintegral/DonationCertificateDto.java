package com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-08-16
 */
public class DonationCertificateDto {
    /**
     * 用户id
     */
    @JsonProperty(value = "UserId")
    private long userId;
    /**
     * 项目id
     */
    @JsonProperty(value = "ProjectId")
    private long projectId;
    /**
     * 项目id
     */
    @JsonProperty(value = "ProjectName")
    private long projectName;

    /**
     * 积分
     */
    @JsonProperty(value = "Integral")
    private long integral;
    /**
     * 累计人数
     */
    @JsonProperty(value = "Certificate")
    private String certificate;

}
