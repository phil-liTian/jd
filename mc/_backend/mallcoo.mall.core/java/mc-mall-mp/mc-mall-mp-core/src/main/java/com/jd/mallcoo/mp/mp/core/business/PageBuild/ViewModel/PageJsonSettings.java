package com.jd.mallcoo.mp.mp.core.business.PageBuild.ViewModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 页面JSON设置
 */
@Data
public class PageJsonSettings {

    @JsonProperty("ImageDomain")
    private String imageDomain;
    @JsonProperty("NoImageSrc")
    private String noImageSrc;
    @JsonProperty("UcSiteDomain")
    private String ucSiteDomain;
    @JsonProperty("ImgKoubei")
    private String imgKoubei;
    @JsonProperty("ImgLoading")
    private String imgLoading;
}
