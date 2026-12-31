package com.jd.mallcoo.mp.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 首页数据(按日期)请求
 *
 * @author mallcoo
 */
@Schema(description = "首页数据(按日期)请求")
public class IndexDataByDateRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 类型 1|用户增长 2|会员增长 3|卡券发放张数 4|卡券核销张数 5|车场缴费笔数 6|团购订单人数 7|活动参与人数 8|优惠领取人数
     */
    @Schema(description = "类型 1|用户增长 2|会员增长 3|卡券发放张数 4|卡券核销张数 5|车场缴费笔数 6|团购订单人数 7|活动参与人数 8|优惠领取人数")
    private Integer type;

    /**
     * 开始时间
     */
    @Schema(description = "开始时间")
    private String startTime;

    /**
     * 结束时间
     */
    @Schema(description = "结束时间")
    private String endTime;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getStartTime() {
        return startTime;
    }

    public void setStartTime(String startTime) {
        this.startTime = startTime;
    }

    public String getEndTime() {
        return endTime;
    }

    public void setEndTime(String endTime) {
        this.endTime = endTime;
    }
}
