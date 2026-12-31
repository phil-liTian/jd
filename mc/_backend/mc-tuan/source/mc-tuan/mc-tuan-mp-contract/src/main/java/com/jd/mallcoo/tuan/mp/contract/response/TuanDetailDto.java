package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.mp.contract.base.BaseDTO;
import lombok.Data;
import lombok.EqualsAndHashCode;

@EqualsAndHashCode(callSuper = true)
@Data
public class TuanDetailDto extends BaseDTO {
    /**
     * 详情
     */
    @JsonProperty("Detail")
    private String detail;

    /**
     * 购买须知
     */
    @JsonProperty("Readme")
    private String readme;

    /**
     * 分享图片
     */
    @JsonProperty("SharePicture")
    private String sharePicture;

    /**
     * 分享标题
     */
    @JsonProperty("ShareTitle")
    private String shareTitle;

    /**
     * 分享内容
     */
    @JsonProperty("ShareContent")
    private String shareContent;

    /**
     * H5分享图
     */
    @JsonProperty("HSharePicture")
    private String hSharePicture;

    /**
     * H5分享标题
     */
    @JsonProperty("HShareTitle")
    private String hShareTitle;

    /**
     * H5分享内容
     */
    @JsonProperty("HShareContent")
    private String hShareContent;
}
