package com.jd.mallcoo.custom.mp.contract.response.xtd3auth;

import java.util.List;

/**
 * 新天地V3 社区身份认证 — 后台审核列表分页响应
 */
public class Xtd3AuthQueryPageResponse {

    private List<AuthItem> list;
    private Integer total;
    private Integer pageIndex;
    private Integer pageSize;

    public List<AuthItem> getList() { return list; }
    public void setList(List<AuthItem> list) { this.list = list; }
    public Integer getTotal() { return total; }
    public void setTotal(Integer total) { this.total = total; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }

    public static class AuthItem {
        private Long id;
        private Long userId;
        private String userName;
        private String mobile;
        private String companyName;
        private String officeBuilding;
        private String cardImage;
        private Integer status;
        private String statusText;
        private String rejectReason;
        private String applyTime;
        private String auditTime;
        private String revokeTime;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public Long getUserId() { return userId; }
        public void setUserId(Long userId) { this.userId = userId; }
        public String getUserName() { return userName; }
        public void setUserName(String userName) { this.userName = userName; }
        public String getMobile() { return mobile; }
        public void setMobile(String mobile) { this.mobile = mobile; }
        public String getCompanyName() { return companyName; }
        public void setCompanyName(String companyName) { this.companyName = companyName; }
        public String getOfficeBuilding() { return officeBuilding; }
        public void setOfficeBuilding(String officeBuilding) { this.officeBuilding = officeBuilding; }
        public String getCardImage() { return cardImage; }
        public void setCardImage(String cardImage) { this.cardImage = cardImage; }
        public Integer getStatus() { return status; }
        public void setStatus(Integer status) { this.status = status; }
        public String getStatusText() { return statusText; }
        public void setStatusText(String statusText) { this.statusText = statusText; }
        public String getRejectReason() { return rejectReason; }
        public void setRejectReason(String rejectReason) { this.rejectReason = rejectReason; }
        public String getApplyTime() { return applyTime; }
        public void setApplyTime(String applyTime) { this.applyTime = applyTime; }
        public String getAuditTime() { return auditTime; }
        public void setAuditTime(String auditTime) { this.auditTime = auditTime; }
        public String getRevokeTime() { return revokeTime; }
        public void setRevokeTime(String revokeTime) { this.revokeTime = revokeTime; }
    }
}
