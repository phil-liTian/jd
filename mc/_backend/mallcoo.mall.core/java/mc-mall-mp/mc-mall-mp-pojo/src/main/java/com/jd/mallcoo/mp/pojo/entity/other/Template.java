package com.jd.mallcoo.mp.pojo.entity.other;

import com.jd.mallcoo.mp.pojo.entity.BaseClass;
import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 模版
 */
@Data
@Document(collection = "Template")
public class Template extends BaseClass implements IAutoIncr<Long> {

    /**
     * 主键ID
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 模版ID【模版ID唯一】【通过模版ID读取内容数据】
     */
    @Field("TemplateID")
    private String templateID;

    /**
     * 名称【描述这个是干什么用的】
     */
    @Field("Title")
    private String title;

    /**
     * 原始模版内容
     */
    @Field("TempContent")
    private String tempContent;

    /**
     * 内容
     */
    @Field("Content")
    private String content;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;
}