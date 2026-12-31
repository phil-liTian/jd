package com.jd.mallcoo.pojo.mongo.auth;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/** ModelScope 权限变更审计记录。 */
@Document(collection = "model_scope_auth_change_log")
public class ModelScopeAuthChangeLog extends BaseEntity {
    /** 被操作用户名。 */
    @Field("target_username")
    private String targetUsername;
    /** 操作类型。 */
    @Field("operation_type")
    private Integer operationType;
    /** 操作人用户名。 */
    @Field("operator_username")
    private String operatorUsername;
    /** 变更前权限快照，首次授权时为空。 */
    @Field("before_snapshot")
    private ModelScopeAuthSnapshot beforeSnapshot;
    /** 变更后权限快照，撤销权限时为空。 */
    @Field("after_snapshot")
    private ModelScopeAuthSnapshot afterSnapshot;

    public String getTargetUsername() { return targetUsername; }
    public void setTargetUsername(String targetUsername) { this.targetUsername = targetUsername; }
    public Integer getOperationType() { return operationType; }
    public void setOperationType(Integer operationType) { this.operationType = operationType; }
    public String getOperatorUsername() { return operatorUsername; }
    public void setOperatorUsername(String operatorUsername) { this.operatorUsername = operatorUsername; }
    public ModelScopeAuthSnapshot getBeforeSnapshot() { return beforeSnapshot; }
    public void setBeforeSnapshot(ModelScopeAuthSnapshot beforeSnapshot) { this.beforeSnapshot = beforeSnapshot; }
    public ModelScopeAuthSnapshot getAfterSnapshot() { return afterSnapshot; }
    public void setAfterSnapshot(ModelScopeAuthSnapshot afterSnapshot) { this.afterSnapshot = afterSnapshot; }
}
