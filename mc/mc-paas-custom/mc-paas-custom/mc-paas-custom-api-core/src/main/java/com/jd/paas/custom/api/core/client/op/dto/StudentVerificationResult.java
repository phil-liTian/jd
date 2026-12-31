package com.jd.paas.custom.api.core.client.op.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 12:00
 * @Desc 学生身份验证结果类
 */
@Data
public class StudentVerificationResult {

    /**
     * 错误码
     * 0为接口调用成功
     * -1：系统错误
     * 61007/48001：无api权限
     * 43002：非POST方法
     * 40097：check_code和openid不匹配；check_code不存在
     * 83400：check_code过期
     * 83401：本日该用户信息查询次数已达上限
     * 83402：code不匹配，快查接口只能用快查code查询
     */
    @JsonProperty("errcode")
    private int errCode;

    /**
     * 错误信息
     * 失败时的错误提示
     */
    @JsonProperty("errmsg")
    private String errMsg;

    /**
     * 绑定状态
     * 1-未绑定
     * 2-审核中
     * 3-已绑定
     */
    @JsonProperty("bind_status")
    private int bindStatus;

    /**
     * 是否为学生
     * true-是学生，false-不是学生
     */
    @JsonProperty("is_student")
    private boolean isStudent;
}
