package com.jd.paas.custom.api.core.client.custom.dto;

import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 15:31
 * @Desc 实名认证
 */
@Data
public class PersonalCheckRequest {
    /**
     * 用户名
     */
    private String userName;

    /**
     * 身份证号
     */
    private String idCard;
}
