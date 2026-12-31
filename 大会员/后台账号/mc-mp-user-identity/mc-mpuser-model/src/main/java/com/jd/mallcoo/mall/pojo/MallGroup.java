package com.jd.mallcoo.mall.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 15:24
 */
@Data
@Document(collection = "MallGroup")
public class MallGroup {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey(db = DBConsts.SP_MALL, sequenceTable = "_Sequence")
    private long id;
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
     * 简介
     */
    @Field("Desc")
    private String desc;
    /**
     * 状态 StatusEnum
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
    private long creatorId;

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
    private long updatorId;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 集团商场（商场集团关系表）信息ID
     */
    @Field("ProjectConfigID")
    private long projectConfigId;


}
