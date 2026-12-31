package com.jd.mallcoo.mp.pojo.entity.common;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field; /**
 * 子类
 */
@Data
public class SysFunctionNode {

    /**
     * 站点Id
     */
    @Field("SiteId")
    private Long siteId;

    /**
     * function 名称
     */
    @Field("Name")
    private String name;

    /**
     * function Code
     */
    @Field("Code")
    private String code;

    /**
     * 跳转地址
     */
    @Field("Url")
    private String url;

    /**
     * 排序
     */
    @Field("Sort")
    private Long sort;
}
