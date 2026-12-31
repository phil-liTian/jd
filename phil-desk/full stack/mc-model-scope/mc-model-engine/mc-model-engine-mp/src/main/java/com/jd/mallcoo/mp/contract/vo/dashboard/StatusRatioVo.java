package com.jd.mallcoo.mp.contract.vo.dashboard;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 状态占比统计
 *
 * @author mallcoo
 */
public class StatusRatioVo {

    /** 总数 */
    @Schema(description = "总数")
    private Long total;

    /** 成功数（status=1） */
    @Schema(description = "成功数")
    private Long success;

    /** 部分成功数（status=2） */
    @Schema(description = "部分成功数")
    private Long partial;

    /** 失败数（status=3） */
    @Schema(description = "失败数")
    private Long failed;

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
