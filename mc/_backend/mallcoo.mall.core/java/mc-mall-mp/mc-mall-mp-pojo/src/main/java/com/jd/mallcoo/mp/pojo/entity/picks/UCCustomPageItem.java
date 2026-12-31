package com.jd.mallcoo.mp.pojo.entity.picks;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 自定义组件
 */
@Data
public class UCCustomPageItem extends UCBasePageItem {

    /**
     * CustomPageItem表的ID
     */
    @Field("ID")
    private Long id;
}