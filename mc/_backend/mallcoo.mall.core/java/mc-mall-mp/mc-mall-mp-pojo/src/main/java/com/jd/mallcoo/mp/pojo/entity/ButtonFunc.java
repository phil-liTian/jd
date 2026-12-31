package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 功能按钮信息
 */
@Data
public class ButtonFunc {

    /**
     * 按钮类型（功能按钮1|1，功能按钮2|2）
     */
    @Field("ButtonType")
    private Integer buttonType;

    /**
     * 功能类别（常用功能|1，自定义功能|2）
     */
    @Field("FuncType")
    private Integer funcType;

    /**
     * 操作类别（系统功能|1，自定义链接|2，扫码|3，地区选择|4）
     */
    @Field("OperationType")
    private Integer operationType;

    /**
     * Logo
     */
    @Field("Logo")
    private String logo;

    /**
     * 链接ID
     */
    @Field("LinkID")
    private Long linkID;

    /**
     * 链接地址
     */
    @Field("Link")
    private String link;
}