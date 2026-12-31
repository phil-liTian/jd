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
@Document(collection = "VipMemberBottomMenuPageItem")
public class VipMemberBottomMenuPageItem extends BasePageItem {

    @Field("CardStyle")
    @JsonProperty("CardStyle")
    private Integer cardStyle = 1;

    @Field("LeftBtnBGColor")
    @JsonProperty("LeftBtnBGColor")
    private String leftBtnBGColor;

    @Field("LeftBtnFontColor")
    @JsonProperty("LeftBtnFontColor")
    private String leftBtnFontColor;

    @Field("BtnBGColor")
    @JsonProperty("BtnBGColor")
    private String btnBGColor;

    @Field("BtnFontColor")
    @JsonProperty("BtnFontColor")
    private String btnFontColor;

    @Field("BottomColor")
    @JsonProperty("BottomColor")
    private String bottomColor;

    @Field("ShareBtnImg")
    @JsonProperty("ShareBtnImg")
    private String shareBtnImg;

    @Field("ExchangeBtnImg")
    @JsonProperty("ExchangeBtnImg")
    private String exchangeBtnImg;

    @Field("ShareImg")
    @JsonProperty("ShareImg")
    private String shareImg;

    @Field("ShareContent")
    @JsonProperty("ShareContent")
    private String shareContent;

    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;

    public VipMemberBottomMenuPageItem() {
        setPageAsse(PageAsse.VipMemberBottomMenu.getCode());
    }
}