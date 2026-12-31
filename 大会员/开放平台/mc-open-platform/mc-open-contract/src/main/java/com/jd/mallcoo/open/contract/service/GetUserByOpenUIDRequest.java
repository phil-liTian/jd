package com.jd.mallcoo.open.contract.service;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class GetUserByOpenUIDRequest {

    /**
     * 项目ID（必传）
     */
    @NotNull(message = "参数不能为空")
    @Min(value = 1, message = "参数错误")
    private Long mallId;

    /**
     * 开发者ID（必传）
     */
    @NotNull(message = "参数不能为空")
    @Min(value = 1, message = "参数错误")
    private Long devId;

    /**
     * OpenUID（必传）
     */
    @NotBlank(message = "参数不能为空")
    private String openUid;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }

    public String getOpenUid() {
        return openUid;
    }

    public void setOpenUid(String openUid) {
        this.openUid = openUid;
    }
}
