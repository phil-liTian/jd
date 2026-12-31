package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 指定可用日期段【年月日】
 */
@ApiModel("指定可用日期段【年月日】")
public class PartDate {

    @ApiModelProperty(value = "适用日期[开始]", required = false)
    private LocalDateTime DateBegin;

    @ApiModelProperty(value = "适用日期[结束]", required = false)
    private LocalDateTime DateEnd;

    public LocalDateTime getDateBegin() {
        return DateBegin;
    }

    public void setDateBegin(LocalDateTime dateBegin) {
        DateBegin = dateBegin;
    }

    public LocalDateTime getDateEnd() {
        return DateEnd;
    }

    public void setDateEnd(LocalDateTime dateEnd) {
        DateEnd = dateEnd;
    }
}
