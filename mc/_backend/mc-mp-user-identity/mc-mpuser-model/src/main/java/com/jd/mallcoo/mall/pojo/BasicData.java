package com.jd.mallcoo.mall.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @Author: xyy
 * @Date: 2021/1/26 17:51
 */
@Data
@Document(collection = "BasicData")
public class BasicData extends EntityBase {
    /**
     * 编号
     */
    @Field("Code")
    private String code;

    /**
     * 名称
     */
    @Field("Name")
    public String name;
    /**
     * 图标
     */
    @Field("Icon")
    public String icon;

    /**
     * 父节点ID
     */
    @Field("ParentID")
    public long parentId;

    /**
     * 排序编号
     */
    @Field("SortNum")
    public long sortNum;

    /**
     * 描述
     */
    @Field("Desc")
    public String desc;
}
