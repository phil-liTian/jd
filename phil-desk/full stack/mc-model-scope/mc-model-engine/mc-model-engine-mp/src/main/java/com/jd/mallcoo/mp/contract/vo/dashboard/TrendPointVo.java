package com.jd.mallcoo.mp.contract.vo.dashboard;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 趋势图单个数据点（按天聚合）
 *
 * @author mallcoo
 */
public class TrendPointVo {

    /** 日期，格式 yyyy-MM-dd */
    @Schema(description = "日期 yyyy-MM-dd")
    private String date;

    /** 当日总调用数 */
    @Schema(description = "当日总调用数")
    private Long total;

    /** 当日成功数（status=1） */
    @Schema(description = "当日成功数")
    private Long success;

    /** 当日部分成功数（status=2） */
    @Schema(description = "当日部分成功数")
    private Long partial;

    /** 当日失败数（status=3） */
    @Schema(description = "当日失败数")
    private Long failed;

    public String getDate() {
        return date;
    }

    public void setDate(String date) {
        this.date = date;
    }

    public Long getTotal() {
        return total;
    }

    public void setTotal(Long total) {
        this.total = total;
    }

    public Long getSuccess() {
        return success;
    }

    public void setSuccess(Long success) {
        this.success = success;
    }

    public Long getPartial() {
        return partial;
    }

    public void setPartial(Long partial) {
        this.partial = partial;
    }

    public Long getFailed() {
        return failed;
    }

    public void setFailed(Long failed) {
        this.failed = failed;
    }
}
