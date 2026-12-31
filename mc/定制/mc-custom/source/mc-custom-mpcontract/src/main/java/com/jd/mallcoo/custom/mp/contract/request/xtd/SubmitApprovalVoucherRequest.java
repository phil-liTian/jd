package com.jd.mallcoo.custom.mp.contract.request.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-01-12
 */
public class SubmitApprovalVoucherRequest
{
    /**
     * 商场mallId
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 记录ID
     */
    private  long recordId;

    /**
     * 审批文件地址
     */
    private String approvalFileUrl;
    /**
     * 审批文件名称
     */
    private String approvalFileName;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getRecordId() {
        return recordId;
    }

    public void setRecordId(long recordId) {
        this.recordId = recordId;
    }

    public String getApprovalFileUrl() {
        return approvalFileUrl;
    }

    public void setApprovalFileUrl(String approvalFileUrl) {
        this.approvalFileUrl = approvalFileUrl;
    }

    public String getApprovalFileName() {
        return approvalFileName;
    }

    public void setApprovalFileName(String approvalFileName) {
        this.approvalFileName = approvalFileName;
    }
}
