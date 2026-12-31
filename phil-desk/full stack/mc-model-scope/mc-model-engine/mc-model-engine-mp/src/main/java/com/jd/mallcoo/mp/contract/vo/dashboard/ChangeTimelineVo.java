package com.jd.mallcoo.mp.contract.vo.dashboard;

import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * ④ 变更时间线返回体
 *
 * @author mallcoo
 */
public class ChangeTimelineVo {

    /** 近 50 条变更记录（按 create_time DESC） */
    @Schema(description = "近 50 条变更记录")
    private List<ChangeItemVo> items;

    public List<ChangeItemVo> getItems() {
        return items;
    }

    public void setItems(List<ChangeItemVo> items) {
        this.items = items;
    }
}
