package com.jd.mallcoo.mp.mp.core.business.PageBuild.ViewModel;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import lombok.Data;

/**
 * 页面项模板视图模型
 */
@Data
public class PageItemTmplViewModel {

    @JsonProperty("CodeID")
    private String codeID;

    /**
     * 组件类型，与ExKey组成最后的Key
     */
    @JsonProperty("PageAsse")
    private PageAsse pageAsse;

    @JsonProperty("ExKey")
    private String exKey;

    @JsonProperty("Url")
    private String url;
}
