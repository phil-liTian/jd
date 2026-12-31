package com.jd.mallcoo.custom.mp.contract.request.xtd;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 朗廷活动记录删除请求
 */
public class DeleteActivityRecordRequest extends BaseMallIDRequest {

    /**
     * 记录ID
     */
    @ApiModelProperty(value = "记录编号")
    private String recordNo;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }
}