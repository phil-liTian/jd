package com.jd.mallcoo.mp.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取系统功能URL请求
 */
@Data
@Schema(description = "获取系统功能URL请求")
public class GetSysfunctionUrlRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 系统功能资源ID
     */
    @Schema(description = "系统功能资源ID")
    private Long sysfunctionResID;

    /**
     * 系统功能资源对象（当sysfunctionResID为0时使用）
     */
    @Schema(description = "系统功能资源对象")
    private Object sysResObj;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getSysfunctionResID() {
        return sysfunctionResID;
    }

    public void setSysfunctionResID(Long sysfunctionResID) {
        this.sysfunctionResID = sysfunctionResID;
    }

    public Object getSysResObj() {
        return sysResObj;
    }

    public void setSysResObj(Object sysResObj) {
        this.sysResObj = sysResObj;
    }
}
