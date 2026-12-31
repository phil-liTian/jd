package com.jd.mallcoo.service.contract.dto.v1.custom.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据指定券模板分页获取其所有的指定使用状态的券信息 接口入参
 */
@ApiModel("根据指定券模板分页获取其所有的指定使用状态的券信息 接口入参")
public class GetCouponListByRuleRequest {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "券模板编号【与 RuleID 二选一】", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "券模板ID【与 RuleNo 二选一】", required = false)
    private long RuleID;

    @ApiModelProperty(value = "券使用状态（UseCouponState枚举）", required = false)
    private int UseState;

    @ApiModelProperty(value = "上一批次的分页ID（用于分页，第一次调用传0，后续调用使用上一次调用返回的PageID即可）", required = false)
    private long PageID;

    @ApiModelProperty(value = "每页大小（强制限定：小于等于 300）", required = false)
    private int PageSize;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        RuleNo = ruleNo;
    }

    public long getRuleID() {
        return RuleID;
    }

    public void setRuleID(long ruleID) {
        RuleID = ruleID;
    }

    public int getUseState() {
        return UseState;
    }

    public void setUseState(int useState) {
        UseState = useState;
    }

    public long getPageID() {
        return PageID;
    }

    public void setPageID(long pageID) {
        PageID = pageID;
    }

    public int getPageSize() {
        return PageSize;
    }

    public void setPageSize(int pageSize) {
        PageSize = pageSize;
    }
}
