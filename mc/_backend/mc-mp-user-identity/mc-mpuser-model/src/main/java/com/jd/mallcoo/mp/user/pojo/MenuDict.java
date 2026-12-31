package com.jd.mallcoo.mp.user.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import com.mongodb.lang.Nullable;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 菜单Dict表
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 10:31
 */
@Data
@Document(collection = "MenuDict")
public class MenuDict {

    /**
     * 主键
     */
    @Id
    @AutoIncKey(db = DBConsts.SP_Mall_MPUserIdentity, sequenceTable = "Sequence")
    private long id;

    /**
     * 字典描述
     */
    @Field("MenuDictDesc")
    private String menuDictDesc;

    /**
     * TypeID
     */
    @Field("TypeID")
    private int typeId;

    /**
     * TypeValue
     */
    @Field("TypeValue")
    private String typeValue;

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
     * 字典构造函数
     */
    public MenuDict() {

        updateTime = LocalDateTime.now();
        createTime = LocalDateTime.now();

    }
}
