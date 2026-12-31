package com.jd.mallcoo.invitelease.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 邀请记录列表查询请求
 */
@Schema(description = "邀请记录列表查询请求")
public class InvitingRecordListRequest {

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "活动名称")
    private String name;

    @Schema(description = "邀请状态")
    private Integer status;

    @Schema(description = "邀请人ID")
    private Long iuid;

    @Schema(description = "邀请人手机号")
    private String imobile;

    @Schema(description = "邀请类型")
    private Integer inviteType;

    @Schema(description = "邀请活动ID")
    private Long iid;

    @Schema(description = "开始时间")
    private String startDate;

    @Schema(description = "结束时间")
    private String endDate;

    @Schema(description = "页码")
    private Integer pageIndex;

    @Schema(description = "页大小")
    private Integer pageSize;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getIuid() {
        return iuid;
    }

    public void setIuid(Long iuid) {
        this.iuid = iuid;
    }

    public String getImobile() {
        return imobile;
    }

    public void setImobile(String imobile) {
        this.imobile = imobile;
    }

    public Integer getInviteType() {
        return inviteType;
    }

    public void setInviteType(Integer inviteType) {
        this.inviteType = inviteType;
    }

    public Long getIid() {
        return iid;
    }

    public void setIid(Long iid) {
        this.iid = iid;
    }

    public String getStartDate() {
        return startDate;
    }

    public void setStartDate(String startDate) {
        this.startDate = startDate;
    }

    public String getEndDate() {
        return endDate;
    }

    public void setEndDate(String endDate) {
        this.endDate = endDate;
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