package com.jd.mallcoo.mp.user.pojo;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 系统权限配置
 *
 * @author xingyuyang
 * @date 2020-04-20
 */
@Document(collection = "SysPermissionConfig")
public class SysPermissionConfig extends EntityBase {

    /**
     * 权限类型  1：标准；2:定制
     */
    @Field("PermissionType")
    private Integer permissionType;
    /**
     * 组织类型；1：集团；2：项目
     */
    @Field("ConfigType")
    private Integer configType;
    /**
     * 集团ID
     */
    @Field("MallGroupID")
    private Long mallGroupId;
    /**
     * 集团名称
     */
    @Field("MallGroupName")
    private String mallGroupName;
    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallId;
    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;


    public Integer getPermissionType() {
        return permissionType;
    }

    public void setPermissionType(Integer permissionType) {
        this.permissionType = permissionType;
    }

    public Integer getConfigType() {
        return configType;
    }

    public void setConfigType(Integer configType) {
        this.configType = configType;
    }

    public Long getMallGroupId() {
        return mallGroupId;
    }

    public void setMallGroupId(Long mallGroupId) {
        this.mallGroupId = mallGroupId;
    }

    public String getMallGroupName() {
        return mallGroupName;
    }

    public void setMallGroupName(String mallGroupName) {
        this.mallGroupName = mallGroupName;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }
}
