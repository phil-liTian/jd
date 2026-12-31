package com.jd.mallcoo.mp.user.contract.pmsn;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * 查询用户详情
 */
public class GetUserDetailRequest {

    @NotNull(message = "ID为空")
    @Min(value = 1, message = "用户ID必须大于0")
    private Long userId;
    @NotBlank(message = "请传入用户账号")
    private String userName;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }
}
