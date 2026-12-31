package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 支付宝会员页面组件
 * 对应C#: AlipayMemberPageItem
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "AlipayMemberPageItem")
public class AlipayMemberPageItem extends BasePageItem {

    public AlipayMemberPageItem() {
        setPageAsse(PageAsse.AlipayMember.getCode());
    }

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;


    /**
     * 支持的应用集合
     */
    @Field("SupportApplyList")
    @JsonProperty("SupportApplyList")
    private List<Integer> supportApplyList;

    /**
     * 会员卡图像
     */
    @Field("UserCardAvatar")
    @JsonProperty("UserCardAvatar")
    private String userCardAvatar;

    /**
     * 会员卡名称
     */
    @Field("UserCardName")
    @JsonProperty("UserCardName")
    private String userCardName;

    /**
     * 展示效果【1、颜色；2、图片】
     */
    @Field("DisplayEffect")
    @JsonProperty("DisplayEffect")
    private Integer displayEffect=1;

    /**
     * 卡片颜色
     */
    @Field("UserCardColor")
    @JsonProperty("UserCardColor")
    private String userCardColor;

    /**
     * 卡片背景图
     */
    @Field("UserCardBgImg")
    @JsonProperty("UserCardBgImg")
    private String userCardBgImg;

}
