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
@Document(collection = "VipInterestsPageItem")
public class VipInterestsPageItem extends BasePageItem {

    @Field("MemberCardStyle")
    @JsonProperty("MemberCardStyle")
    private Integer memberCardStyle = 1;

    @Field("ShowCountByLine")
    @JsonProperty("ShowCountByLine")
    private Integer showCountByLine = 3;

    @Field("Showeffect")
    @JsonProperty("Showeffect")
    private Integer showeffect = 1;

    @Field("RevealRows")
    @JsonProperty("RevealRows")
    private Integer revealRows = 2;

    @Field("TitleStyle")
    @JsonProperty("TitleStyle")
    private Integer titleStyle = 1;

    @Field("TitleColer")
    @JsonProperty("TitleColer")
    private String titleColer;

    @Field("TitleImg")
    @JsonProperty("TitleImg")
    private String titleImg;

    @Field("NameColor")
    @JsonProperty("NameColor")
    private String nameColor;

    @Field("DescColor")
    @JsonProperty("DescColor")
    private String descColor;

    @Field("SplitLineColor")
    @JsonProperty("SplitLineColor")
    private String splitLineColor;

    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;

    public VipInterestsPageItem() {
        setPageAsse(PageAsse.VipMemberInterests.getCode());
    }
}