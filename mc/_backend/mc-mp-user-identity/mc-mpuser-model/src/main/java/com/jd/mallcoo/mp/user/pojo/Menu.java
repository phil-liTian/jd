package com.jd.mallcoo.mp.user.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import com.mongodb.lang.Nullable;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 菜单信息表
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 10:28
 */
@Data
@Document(collection = "Menu")
public class Menu {
    /**
     * 主键
     */
    @Id
    @AutoIncKey(db = DBConsts.SP_Mall_MPUserIdentity, sequenceTable = "Sequence")
    private long id;

    /**
     * 菜单节点名称
     */
    @Field("MenuName")
    private String menuName;

    /**
     * AppID
     */
    @Field("AppID")
    private int appId;

    /**
     * SiteID
     */
    @Field("SiteID")
    private int siteId;

    /**
     * MenuXml
     */
    @Field("MenuXML")
    private String menuXml;

    /**
     * 创建日期
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新日期(数据同步依赖字段)
     */
    @Nullable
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
     * 菜单构造函数
     */
    public Menu() {
        updateTime = LocalDateTime.now();
        createTime = LocalDateTime.now();
    }

}
