package com.jd.mallcoo.mp.pojo.entity.picks;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 个人中心页面组件
 */
@Data
public class UCBasePageItem implements IPageItem {

    @Field("PageAsse")
    private Integer pageAsse;

    /**
     * 组件ID
     */
    @Field("PageAsseID")
    private Long pageAsseID;

    /**
     * 个人中心页面组件类型
     */
    @Field("PageItemType")
    private Integer pageItemType;

    /**
     * 背景色
     */
    @Field("BgColor")
    private String bgColor;

    /**
     * 文字颜色
     */
    @Field("FontColor")
    private String fontColor;

    /**
     * 上边距
     */
    @Field("MarginTop")
    private Integer marginTop;

    /**
     * 左边距
     */
    @Field("MarginLeft")
    private Integer marginLeft;

    /**
     * 右边距
     */
    @Field("MarginRight")
    private Integer marginRight;
}