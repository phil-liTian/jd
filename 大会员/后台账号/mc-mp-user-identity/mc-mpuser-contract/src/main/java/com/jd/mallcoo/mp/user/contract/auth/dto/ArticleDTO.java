package com.jd.mallcoo.mp.user.contract.auth.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 18:53
 */
@Data
public class ArticleDTO {


    /**
     * 标题
     */
    @JsonProperty("Title")
    private String title ;

    /**
     *摘要
     */
    @JsonProperty("Description")
    private String description;

    /**
     *图片地址
     */
    @JsonProperty("PicUrl")
    private String picUrl ;

    /**
     * 跳转到url
     */
    @JsonProperty("Url")
    private String url ;
}
