package com.jd.mallcoo.mp.pojo.entity.pqr;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * PQRTemplateMessage
 */
@Data
public class PQRTemplateMessage {

    /**
     * 模板ID
     */
    @Field("TemplateID")
    private String templateID;

    /**
     * 模板标题
     */
    @Field("Title")
    private String title;

    /**
     * 示例
     */
    @Field("Demo")
    private String demo;

    /**
     * 参数列表
     */
    @Field("PQRTemplateParamList")
    private List<PQRTemplateParam> pqrTemplateParamList;
}