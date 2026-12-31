package com.jd.mallcoo.mp.contract.vo;

import com.jd.mallcoo.mp.contract.base.BaseDTO;

/** ModelScope 权限变更历史。 */
public class ModelScopeAuthChangeLogVo extends BaseDTO {
    private Long id;
    private String targetUsername;
    private Integer operationType;
    private String operatorUsername;
    private ModelScopeAuthSnapshotVo beforeSnapshot;
    private ModelScopeAuthSnapshotVo afterSnapshot;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getTargetUsername() { return targetUsername; }
    public void setTargetUsername(String targetUsername) { this.targetUsername = targetUsername; }
    public Integer getOperationType() { return operationType; }
    public void setOperationType(Integer operationType) { this.operationType = operationType; }
    public String getOperatorUsername() { return operatorUsername; }
    public void setOperatorUsername(String operatorUsername) { this.operatorUsername = operatorUsername; }
    public ModelScopeAuthSnapshotVo getBeforeSnapshot() { return beforeSnapshot; }
    public void setBeforeSnapshot(ModelScopeAuthSnapshotVo beforeSnapshot) { this.beforeSnapshot = beforeSnapshot; }
    public ModelScopeAuthSnapshotVo getAfterSnapshot() { return afterSnapshot; }
    public void setAfterSnapshot(ModelScopeAuthSnapshotVo afterSnapshot) { this.afterSnapshot = afterSnapshot; }
}
