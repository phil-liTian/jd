package com.jd.mallcoo.custom.contract.dto.hj;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.PageModel;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2024/3/28 15:37
 * @desc : 文件描述
 */
public class ParkInvoiceOrderListRequest extends PageModel {
    /**
     * 商场ID
     */
    private long mallId;

    /**
     * 开始时间
     */
    private String startTime;

    /**
     * 结束时间
     */
    private String endTime;

    /**
     * 车牌号
     */
    private String plateNo;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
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

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }
}
