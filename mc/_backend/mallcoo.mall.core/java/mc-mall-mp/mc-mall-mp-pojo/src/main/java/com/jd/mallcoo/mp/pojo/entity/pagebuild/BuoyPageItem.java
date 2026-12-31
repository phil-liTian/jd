package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.MenuItem;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 浮标页面组件
 * 对应C#: BuoyPageItem
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "BuoyPageItem")
public class BuoyPageItem extends BasePageItem {

    public BuoyPageItem() {
        setPageAsse(PageAsse.Buoy.getCode());
    }

    /**
     * 浮标菜单项（对应C# BuoyPageItem.BuoyMenuItem，类型为共享的 MenuItem）
     */
    @Field("BuoyMenuItem")
    @JsonProperty("BuoyMenuItem")
    private MenuItem buoyMenuItem;
}
