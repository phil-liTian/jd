package com.jd.mallcoo.open.contract.service;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class GetOpenUserByDevIDRequest {

    /**
     * 项目ID（必传）
     */
    @NotNull(message = "参数不能为空")
    @Min(value = 1, message = "参数错误")
    private Long mallId;

    /**
     * 用户ID（必传）
     */
    @NotNull(message = "参数不能为空")
    @Min(value = 1, message = "参数错误")
    private Long userId;

    /**
     * 开发者ID（必传）
     */
    @NotNull(message = "参数不能为空")
    @Min(value = 1, message = "参数错误")
    private Long devId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }
}
