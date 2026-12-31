package com.jd.mallcoo.mp.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 批量获取系统功能URL请求
 */
@Data
@Schema(description = "批量获取系统功能URL请求")
public class GetSysfunctionUrlListRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 系统功能资源ID列表
     */
    @Schema(description = "系统功能资源ID列表")
    private List<Long> sysfunctionResIDList;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public List<Long> getSysfunctionResIDList() {
        return sysfunctionResIDList;
    }

    public void setSysfunctionResIDList(List<Long> sysfunctionResIDList) {
        this.sysfunctionResIDList = sysfunctionResIDList;
    }
}
