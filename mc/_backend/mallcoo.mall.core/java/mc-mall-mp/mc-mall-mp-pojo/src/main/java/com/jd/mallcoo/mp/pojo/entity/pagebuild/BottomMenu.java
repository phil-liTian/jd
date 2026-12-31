package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.common.MSysfunctionList;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 固底菜单
 * 对应C#: BottomMenu
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "BottomMenu")
public class BottomMenu extends BasePageItem implements ISysfunctionRes {

    /**
     * 名称
     */
    @Field("Name")
    @JsonProperty("Name")
    private String name;

    /**
     * 图片URL
     */
    @Field("Photo")
    @JsonProperty("Photo")
    private String photo;

    /**
     * 宽
     */
    @Field("PhotoWidth")
    @JsonProperty("PhotoWidth")
    private Integer photoWidth;

    /**
     * 高
     */
    @Field("PhotoHeight")
    @JsonProperty("PhotoHeight")
    private Integer photoHeight;

    /**
     * 系统功能资源ID
     */
    @Field("SysfunctionResID")
    @JsonProperty("SysfunctionResID")
    private Long sysfunctionResID;

    /**
     * 系统功能结果描述
     */
    @Field("ResDesc")
    @JsonProperty("ResDesc")
    private String resDesc;

    /**
     * URL
     */
    @Field("Url")
    @JsonProperty("Url")
    private String url;

    /**
     * 打开方式
     *
     * <p>枚举类型: MSysfunctionList</p>
     */
    @Field("TarOption")
    @JsonProperty("TarOption")
    private Integer tarOption;

    /**
     * 列表项
     */
    @Field("ItemList")
    @JsonProperty("ItemList")
    private List<BottomMenu> itemList;

    /**
     * 构造函数，初始化页面组件类型为固底菜单
     */
    public BottomMenu() {
        this.setPageAsse(PageAsse.BottomMenu.getCode());
    }

    @Override
    public Long getSysfunctionResID() {
        return sysfunctionResID;
    }

    @Override
    public String getResDesc() {
        return resDesc;
    }

    @Override
    public String getUrl() {
        return url;
    }

    public Integer getTarOption() {
        return tarOption;
    }

    public void setTarOption(Integer tarOption) {
        this.tarOption = tarOption;
    }
}
