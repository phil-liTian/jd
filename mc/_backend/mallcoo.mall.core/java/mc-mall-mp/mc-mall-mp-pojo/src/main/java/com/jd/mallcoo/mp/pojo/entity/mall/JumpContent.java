package com.jd.mallcoo.mp.pojo.entity.mall;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 跳转内容
 * 对应C#: JumpContent（Type/OneID/TowID）
 */
@Data
public class JumpContent {

    /** 打开类型 1：列表 2：详情 */
    @Field("Type")
    private Integer type;

    /** 一级分类ID */
    @Field("OneID")
    private Integer oneID;

    /** 二级分类ID */
    @Field("TowID")
    private Integer towID;

    public JumpContent() {
    }
}
