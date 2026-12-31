package com.jd.mallcoo.mp.contract.vo.dashboard;

import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * ③ 模型维度返回体
 *
 * @author mallcoo
 */
public class ModelStatVo {

    /** 近 7 天调用次数 Top20 模型 */
    @Schema(description = "近 7 天调用次数 Top20 模型")
    private List<ModelUsageVo> topByCalls;

    public List<ModelUsageVo> getTopByCalls() {
        return topByCalls;
    }

    public void setTopByCalls(List<ModelUsageVo> topByCalls) {
        this.topByCalls = topByCalls;
    }
}
