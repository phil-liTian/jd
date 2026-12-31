package com.jd.mallcoo.custom.mp.contract.response.xtd3auth;

import java.util.List;

/**
 * 新天地V3 社区身份认证 — 操作日志查询响应
 */
public class Xtd3AuthLogQueryResponse {

    private List<LogItem> list;
    private Integer total;
    private Integer pageIndex;
    private Integer pageSize;

    public List<LogItem> getList() { return list; }
    public void setList(List<LogItem> list) { this.list = list; }
    public Integer getTotal() { return total; }
    public void setTotal(Integer total) { this.total = total; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }

    public static class LogItem {
        /** 日志 ID */
        private Long id;
        /** 关联认证记录 ID */
        private Long authId;
        /** C端用户 ID */
        private Long userId;
        /** C端用户名 */
        private String userName;
        /** C端用户手机号（脱敏） */
        private String mobile;
        /** 公司名称 */
        private String companyName;
        /** 认证类型 */
        private String authType;
        /** 操作类型：1=提交申请 2=审核通过 3=审核驳回 4=解除认证 */
        private Integer operationType;
        /** 操作类型文本 */
        private String operationTypeText;
        /** 操作人类型：1=C端用户 2=MP后台用户 */
        private Integer operatorType;
        /** 操作人类型文本 */
        private String operatorTypeText;
        /** 操作人 ID */
        private Long operatorId;
        /** 操作人名称 */
        private String operatorName;
        /** 备注（如驳回原因） */
        private String remark;
        /** 操作时间 */
        private String operationTime;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public Long getAuthId() { return authId; }
        public void setAuthId(Long authId) { this.authId = authId; }
        public Long getUserId() { return userId; }
        public void setUserId(Long userId) { this.userId = userId; }
        public String getUserName() { return userName; }
        public void setUserName(String userName) { this.userName = userName; }
        public String getMobile() { return mobile; }
        public void setMobile(String mobile) { this.mobile = mobile; }
        public String getCompanyName() { return companyName; }
        public void setCompanyName(String companyName) { this.companyName = companyName; }
        public String getAuthType() { return authType; }
        public void setAuthType(String authType) { this.authType = authType; }
        public Integer getOperationType() { return operationType; }
        public void setOperationType(Integer operationType) { this.operationType = operationType; }
        public String getOperationTypeText() { return operationTypeText; }
        public void setOperationTypeText(String operationTypeText) { this.operationTypeText = operationTypeText; }
        public Integer getOperatorType() { return operatorType; }
        public void setOperatorType(Integer operatorType) { this.operatorType = operatorType; }
        public String getOperatorTypeText() { return operatorTypeText; }
        public void setOperatorTypeText(String operatorTypeText) { this.operatorTypeText = operatorTypeText; }
        public Long getOperatorId() { return operatorId; }
        public void setOperatorId(Long operatorId) { this.operatorId = operatorId; }
        public String getOperatorName() { return operatorName; }
        public void setOperatorName(String operatorName) { this.operatorName = operatorName; }
        public String getRemark() { return remark; }
        public void setRemark(String remark) { this.remark = remark; }
        public String getOperationTime() { return operationTime; }
        public void setOperationTime(String operationTime) { this.operationTime = operationTime; }
    }
}
