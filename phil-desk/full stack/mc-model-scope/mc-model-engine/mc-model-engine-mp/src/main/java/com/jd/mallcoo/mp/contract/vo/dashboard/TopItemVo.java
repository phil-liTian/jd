package com.jd.mallcoo.mp.contract.vo.dashboard;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * Top 榜单单条（按某维度计数排序）
 *
 * @author mallcoo
 */
public class TopItemVo {

    /** 维度 ID（如 planId、mallId） */
    @Schema(description = "维度 ID")
    private Long id;

    /** 维度名称（如 plan.name、mallName） */
    @Schema(description = "维度名称")
    private String name;

    /** 计数 */
    @Schema(description = "计数")
    private Long count;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getCount() {
        return count;
    }

    public void setCount(Long count) {
        this.count = count;
    }
}
