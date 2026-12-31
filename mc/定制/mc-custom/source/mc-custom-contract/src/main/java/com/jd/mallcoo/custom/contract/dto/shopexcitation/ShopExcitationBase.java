package com.jd.mallcoo.custom.contract.dto.shopexcitation;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;

public class ShopExcitationBase implements ICustomValidate {
    public ShopExcitationBase(Long userId) {
        this.userId = userId;
    }

    public ShopExcitationBase() {
    }

    private Long userId;
    private String token;

    private Long taskId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getToken() {
        return token;
    }

    public void setToken(String token) {
        this.token = token;
    }

    public Long getTaskId() {
        return taskId;
    }

    public void setTaskId(Long taskId) {
        this.taskId = taskId;
    }

    @Override
    public String validate() {
        if (StrUtil.isEmpty(token)) {
            return "token错误";
        }
        return null;
    }
}
