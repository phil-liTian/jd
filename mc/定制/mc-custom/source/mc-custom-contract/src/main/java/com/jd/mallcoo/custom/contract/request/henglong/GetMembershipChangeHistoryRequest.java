package com.jd.mallcoo.custom.contract.request.henglong;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

public class GetMembershipChangeHistoryRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "语言代码")
    private int langId = 2052;

    @ApiModelProperty(value = "国家电话代码")
    private int phoneCountryCode = 86;

    @ApiModelProperty(value = "起始日期:格式：yyyy-MM-dd")
    private String beginDate;

    @ApiModelProperty(value = "终止日期:格式：yyyy-MM-dd")
    private String endDate;

    /**
     * 页索引，从1开始。
     */
    @Min(1)
    @ApiModelProperty(value = "页索引，从1开始", required = true)
    private int pageIndex;

    /**
     * 每页数量，最小为1.
     */
    @Min(1)
    @ApiModelProperty(value = "每页数量，最小为1", required = true)
    private int pageSize;

    public int getLangId() {
        return langId;
    }

    public void setLangId(int langId) {
        this.langId = langId;
    }

    public int getPhoneCountryCode() {
        return phoneCountryCode;
    }

    public void setPhoneCountryCode(int phoneCountryCode) {
        this.phoneCountryCode = phoneCountryCode;
    }

    public String getBeginDate() {
        return beginDate;
    }

    public void setBeginDate(String beginDate) {
        this.beginDate = beginDate;
    }

    public String getEndDate() {
        return endDate;
    }

    public void setEndDate(String endDate) {
        this.endDate = endDate;
    }

    public int getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }
}
