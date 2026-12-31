package com.jd.mallcoo.mp.pojo.entity.picks;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 功能模块
 */
@Data
public class FunctionModule extends UCBasePageItem {

    /**
     * 列表中的序号
     */
    @Field("ID")
    private Long id;

    /**
     * 样式
     */
    @Field("FunctionStyle")
    private Integer functionStyle;

    /**
     * 每行按钮个数
     */
    @Field("ButtonNumPerRow")
    private Integer buttonNumPerRow;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 图标URL
     */
    @Field("IconURL")
    private String iconURL;

    /**
     * 宽
     */
    @Field("IconWidth")
    private Integer iconWidth;

    /**
     * 高
     */
    @Field("IconHeight")
    private Integer iconHeight;

    /**
     * 系统功能资源ID
     */
    @Field("SysfunctionResID")
    private Long sysfunctionResID;

    /**
     * 系统功能结果描述
     */
    @Field("ResDesc")
    private String resDesc;

    @Field("Url")
    private String url;

    @Field("TarOption")
    private Integer tarOption;

    /**
     * 排序权重
     */
    @Field("Rank")
    private Integer rank;

    /**
     * 功能列表项
     */
    @Field("FuncItemList")
    private List<FunctionModule> funcItemList;
}