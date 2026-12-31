package com.jd.mallcoo.settlement.contract.service.request;

import java.time.LocalDateTime;
import java.util.List;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取券结算明细分页列表接口 入参
 */
@ApiModel("获取券结算明细分页列表接口 入参")
public class GetCouponListRequest {

    /**
     * 主数据项目ID集合
     */
    @ApiModelProperty(value = "主数据项目ID集合", required = false)
    private List<String> MallMainIDList;

    /**
     * 起始时间
     */
    @ApiModelProperty(value = "起始时间", required = false)
    private LocalDateTime StartTime;

    /**
     * 截止时间
     */
    @ApiModelProperty(value = "截止时间", required = false)
    private LocalDateTime EndTime;

    /**
     * 核销商户主数据ID
     */
    @ApiModelProperty(value = "核销商户主数据ID", required = false)
    private String OperatorShopID;

    /**
     * 卡券模板ID（券中心的模板ID）
     */
    @ApiModelProperty(value = "卡券模板ID（券中心的模板ID）", required = false)
    private long CCRuleID;

    /**
     * 第三方ID
     */
    @ApiModelProperty(value = "第三方ID", required = false)
    private String ThirdPartyID;

    /**
     * 券码
     */
    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    /**
     * 每页条数（最多可一次查1000条）
     */
    @ApiModelProperty(value = "每页条数（最多可一次查1000条）", required = false)
    private int PageSize;

    /**
     * 当前页码（从1开始）
     */
    @ApiModelProperty(value = "当前页码（从1开始）", required = false)
    private int PageIndex;

    public List<String> getMallMainIDList() {
        return MallMainIDList;
    }

    public void setMallMainIDList(List<String> MallMainIDList) {
        this.MallMainIDList = MallMainIDList;
    }

    public LocalDateTime getStartTime() {
        return StartTime;
    }

    public void setStartTime(LocalDateTime StartTime) {
        this.StartTime = StartTime;
    }

    public LocalDateTime getEndTime() {
        return EndTime;
    }

    public void setEndTime(LocalDateTime EndTime) {
        this.EndTime = EndTime;
    }

    public String getOperatorShopID() {
        return OperatorShopID;
    }

    public void setOperatorShopID(String OperatorShopID) {
        this.OperatorShopID = OperatorShopID;
    }

    public long getCCRuleID() {
        return CCRuleID;
    }

    public void setCCRuleID(long CCRuleID) {
        this.CCRuleID = CCRuleID;
    }

    public String getThirdPartyID() {
        return ThirdPartyID;
    }

    public void setThirdPartyID(String ThirdPartyID) {
        this.ThirdPartyID = ThirdPartyID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public int getPageSize() {
        return PageSize;
    }

    public void setPageSize(int PageSize) {
        this.PageSize = PageSize;
    }

    public int getPageIndex() {
        return PageIndex;
    }

    public void setPageIndex(int PageIndex) {
        this.PageIndex = PageIndex;
    }
}
