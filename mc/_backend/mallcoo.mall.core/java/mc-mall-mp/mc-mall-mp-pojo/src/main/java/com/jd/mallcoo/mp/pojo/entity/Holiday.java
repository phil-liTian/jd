package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 节假日
 * 对应 .NET: Mc.Mall.GeneralEntity.Holiday
 */
@Data
@Document(collection = "Holiday")
public class Holiday implements IEntity<String> {

    /**
     * ID
     */
    @Id
    private String id;

    

    /**
     * 是否工作日
     */
    @Field("isWeekday")
    private Boolean isWeekday;

    /**
     * 是否周末
     */
    @Field("isWeekend")
    private Boolean isWeekend;

    /**
     * 节假日名称
     */
    @Field("holidayName")
    private String holidayName;

    /**
     * 节假日类型
     */
    @Field("holidayType")
    private String holidayType;

    /**
     * 星期几
     */
    @Field("dayOfWeek")
    private String dayOfWeek;
}
