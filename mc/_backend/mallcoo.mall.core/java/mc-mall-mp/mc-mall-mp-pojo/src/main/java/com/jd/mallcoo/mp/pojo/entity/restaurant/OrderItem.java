package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 排序项
 */
@Data
public class OrderItem {

    @Field("Key")
    private Integer key;

    @Field("Name")
    private String name;

    @Field("IsSelected")
    private Boolean isSelected;

    @Field("IsDefault")
    private Boolean isDefault;

    public OrderItem() {
        this.isSelected = true;
    }
}
