package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 国际手机号代码
 * 对应 .NET: Mc.Mall.Entity.InternationalMobileCode
 */
@Data
@Document(collection = "InternationalMobileCode")
public class InternationalMobileCode implements IAutoIncr<Long> {

    /**
     * 主键ID
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 获取ID
     *
     * @return ID
     */
    @Override
    public Long getId() {
        return id;
    }

    /**
     * 设置ID
     *
     * @param id ID
     */
    @Override
    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 英文名称
     */
    @Field("ENName")
    private String enName;

    /**
     * 名称(国家或地区)
     */
    @Field("Name")
    private String name;

    /**
     * 名称缩写(国际域名缩写)
     */
    @Field("AbbreviationName")
    private String abbreviationName;

    /**
     * 电话代码
     */
    @Field("Code")
    private String code;

    /**
     * 时差
     */
    @Field("TimeDifference")
    private String timeDifference;

    /**
     * 排序
     */
    @Field("Order")
    private Integer order;

    /**
     * 构造函数
     */
    public InternationalMobileCode() {
        this.order = 0;
    }
}
