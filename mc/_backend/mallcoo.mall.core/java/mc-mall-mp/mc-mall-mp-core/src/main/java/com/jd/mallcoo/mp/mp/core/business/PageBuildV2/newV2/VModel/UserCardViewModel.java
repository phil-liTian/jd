package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.UserCardPageItem;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 用户卡视图模型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class UserCardViewModel extends UserCardPageItem {
    
    @JsonProperty("_ImgKoubei")
    private String imgKoubei;
    @JsonProperty("_ImgLoading")
    private String imgLoading;
}
