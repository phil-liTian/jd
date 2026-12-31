package com.jd.mallcoo.service.contract.dto.v1.custom.model;

import com.jd.mallcoo.service.contract.dto.v1.custom.entity.GetCouponListByRule_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 根据指定券模板分页获取其所有的指定使用状态的券信息 接口回参DTO
 */
@ApiModel("根据指定券模板分页获取其所有的指定使用状态的券信息 接口回参DTO")
public class GetCouponListByRuleModel {

    @ApiModelProperty(value = "满足条件的数据总条数（只有第一页的此列值是准确的，分页后此列值不准）", required = false)
    private long TotalCount;

    @ApiModelProperty(value = "分页ID，用于下一次调用使用", required = false)
    private long PageID;

    @ApiModelProperty(value = "券信息集合", required = false)
    private List<GetCouponListByRule_Out> CouponList;

    public long getTotalCount() {
        return TotalCount;
    }

    public void setTotalCount(long totalCount) {
        TotalCount = totalCount;
    }

    public long getPageID() {
        return PageID;
    }

    public void setPageID(long pageID) {
        PageID = pageID;
    }

    public List<GetCouponListByRule_Out> getCouponList() {
        return CouponList;
    }

    public void setCouponList(List<GetCouponListByRule_Out> couponList) {
        CouponList = couponList;
    }
}
