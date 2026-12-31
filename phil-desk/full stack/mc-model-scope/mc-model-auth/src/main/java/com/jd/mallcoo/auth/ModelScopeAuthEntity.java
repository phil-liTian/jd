package com.jd.mallcoo.auth;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/** model_scope_auth 集合的共享权限实体。 */
@Document(collection = "model_scope_auth")
public class ModelScopeAuthEntity {
    @Id
    @AutoIncKey
    private Long id;
    @Field("username")
    private String username;
    @Field("permissions")
    private List<ModelScopePermission> permissions;
    @Field("creator_id")
    private Long creatorId;
    @Field("creator")
    private String creator;
    @Field("create_time")
    private LocalDateTime createTime;
    @Field("updator_id")
    private Long updatorId;
    @Field("updator")
    private String updator;
    @Field("update_time")
    private LocalDateTime updateTime;
    @Field("biz_status")
    private Integer bizStatus;

    public ModelScopeAuthEntity() {
        this.bizStatus = 1;
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.permissions = new ArrayList<>();
    }

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    public List<ModelScopePermission> getPermissions() { return permissions; }
    public void setPermissions(List<ModelScopePermission> permissions) { this.permissions = permissions; }
    public Long getCreatorId() { return creatorId; }
    public void setCreatorId(Long creatorId) { this.creatorId = creatorId; }
    public String getCreator() { return creator; }
    public void setCreator(String creator) { this.creator = creator; }
    public LocalDateTime getCreateTime() { return createTime; }
    public void setCreateTime(LocalDateTime createTime) { this.createTime = createTime; }
    public Long getUpdatorId() { return updatorId; }
    public void setUpdatorId(Long updatorId) { this.updatorId = updatorId; }
    public String getUpdator() { return updator; }
    public void setUpdator(String updator) { this.updator = updator; }
    public LocalDateTime getUpdateTime() { return updateTime; }
    public void setUpdateTime(LocalDateTime updateTime) { this.updateTime = updateTime; }
    public Integer getBizStatus() { return bizStatus; }
    public void setBizStatus(Integer bizStatus) { this.bizStatus = bizStatus; }
}
