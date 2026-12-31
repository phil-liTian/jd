package com.jd.mallcoo.custom.contract.request.bandao;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取拍照申请记录列表V2请求参数
 *
 * @author system
 * @date 2025-12-18
 */
public class GetPosTicketBonusRequest extends BaseMallIDRequest {
    
    /**
     * 日期类型：1-去年，2-今年
     */
    @ApiModelProperty(value = "日期类型：1-去年，2-今年", name = "dateType")
    private Integer dateType = 2;
    
    /**
     * 页码
     */
    @ApiModelProperty(value = "页码", name = "pageIndex")
    private Integer pageIndex;
    
    /**
     * 页数
     */
    @ApiModelProperty(value = "页数", name = "pageSize")
    private Integer pageSize;

    public Integer getDateType() {
        return dateType;
    }

    public void setDateType(Integer dateType) {
        this.dateType = dateType;
    }

    public Integer getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
    }

    public Integer getPageSize() {
        return pageSize;
    }

    public void setPageSize(Integer pageSize) {
        this.pageSize = pageSize;
    }
}