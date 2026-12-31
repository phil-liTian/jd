package com.jd.mallcoo.mp.contract.vo;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 项目基础信息
 *
 * @author mallcoo
 */
public class MallSimple {

    /** 项目ID */
    @Schema(description = "项目ID")
    private Long mallId;

    /** 项目名 */
    @Schema(description = "项目名")
    private String mallName;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }
}
