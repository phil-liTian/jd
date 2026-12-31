package com.jd.mallcoo.mall.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Data
@Document(collection = "MallGroup")
public class MallGroup extends EntityBase{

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
    private String telephone;

    /**
     * LOGO
     */
    @Field("Logo")
    private String logo;

    /**
     * 集团类型 1|单项目集团  2|集团项目
     */
    @Field("ProjectType")
    private Integer projectType;

    /**
     * 简介
     */
    @Field("Desc")
    private String desc;

    /**
     * 集团商场（商场集团关系表）信息ID
     */
    @Field("ProjectConfigID")
    private long projectConfigId;


}
