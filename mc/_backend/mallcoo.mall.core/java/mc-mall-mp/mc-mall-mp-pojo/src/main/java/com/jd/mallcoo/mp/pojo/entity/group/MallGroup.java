package com.jd.mallcoo.mp.pojo.entity.group;

import com.jd.mallcoo.mp.common.enums.Status;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 集团商场
 */
@Data
@Document(collection = "MallGroup")
public class MallGroup implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 组织名称
     */
    @Field("Name")
    private String name;

    /**
     * 英文名称
     */
    @Field("ENName")
    private String enName;

    /**
     * 地址
     */
    @Field("Address")
    private String address;

    /**
     * 所在城市
     */
    @Field("City")
    private String city;

    /**
     * 所在区县
     */
    @Field("District")
    private String district;

    /**
     * 联系电话
     */
    @Field("Telphone")
    private String telphone;

    /**
     * LOGO
     */
    @Field("Logo")
    private String logo;

    /**
     * 简介
     */
    @Field("Desc")
    private String desc;

    /**
     * 项目类型 1|单项目 2|集团项目
     */
    @Field("ProjectType")
    private Integer projectType;

    /**
     * 集团CRM类型
     */
    @Field("CRMType")
    private Integer crmType;

    /**
     * 私有化CRM集团id
     */
    @Field("PrivateCRMGroupID")
    private Long privateCRMGroupID;

    /**
     * 集团会员积分模式
     */
    @Field("GroupBonusType")
    private Integer groupBonusType;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 集团商场（商场集团关系表）信息ID
     */
    @Field("ProjectConfigID")
    private Long projectConfigID;

    public MallGroup() {
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.status = Status.Normal.getCode();
    }
}
