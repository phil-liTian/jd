package com.jd.mallcoo.mp.user.contract.auth.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.Date;
import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 14:31
 */
@Data
public class RoleDTO {

    /**
    *自增主键
    */
    @JsonProperty("ID")
    private Long id ;

    /**
    *角色名称
    */
    @JsonProperty("Name")
    private String name ;

    /**
    *描述
    */
    @JsonProperty("Desc")
    private String desc ;

    /**
    * 所在商场ID（为0表示：通用角色）
    */
    @JsonProperty("MallID")
    private Long mallId ;

    /**
    * 所在商场名称（老版本里面冗余字段）
    */
    @JsonProperty("MallName")
    private String mallName ;

    /**
    * 自定义角色的用户ID
    */
    @JsonProperty("CmsUserID")
    private Long cmsUserId ;

    /**
    * 自定义角色的用户名称
    */
    @JsonProperty("CmsUserName")
    private String cmsUserName ;

    /**
    *权限列表
    */
    @JsonProperty("PermissionIDList")
    private List<Long> permissionIdList ;

    /**
    * 创建日期
    */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern="yyyy-MM-dd HH:mm:ss",timezone="GMT+8")
    private Date createTime ;

    /**
    * 更新日期(数据同步依赖字段)
    */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern="yyyy-MM-dd HH:mm:ss",timezone="GMT+8")
    private Date updateTime ;

    /**
    *修改人ID
    */
    @JsonProperty("UpdatorID")
    private Long updatorId ;

    /**
    *修改人
    */
    @JsonProperty("Updator")
    private String updator ;

}
