package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "VipMemberPageItem")
public class VipMemberPageItem extends BasePageItem {

    @Field("ChoiseStyle")
    @JsonProperty("ChoiseStyle")
    private Integer choiseStyle = 1;

    @Field("TitleColor")
    @JsonProperty("TitleColor")
    private String titleColor;

    @Field("TitleColorStyle")
    @JsonProperty("TitleColorStyle")
    private Integer titleColorStyle = 0;

    @Field("MemberFontColor")
    @JsonProperty("MemberFontColor")
    private String memberFontColor;

    @Field("PriceColor")
    @JsonProperty("PriceColor")
    private String priceColor;

    @Field("BtnBgColor")
    @JsonProperty("BtnBgColor")
    private String btnBgColor;

    @Field("BtnFontColor")
    @JsonProperty("BtnFontColor")
    private String btnFontColor;

    @Field("InterestsImg")
    @JsonProperty("InterestsImg")
    private String interestsImg;

    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;

    public VipMemberPageItem() {
        setPageAsse(PageAsse.VipMember.getCode());
    }
}