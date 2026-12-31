package com.jd.mallcoo.mp.user.contract.auth.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 18:46
 */
@Data
public class WeixinContentDTO {

    /**
     * Text|文本，News|图文 ResponseMsgTypeEnum
     */
    @JsonProperty("MsgType")
    private int msgType ;

    /**
     * 文本内容（MsgType=Text时使用此字段）
     */
    @JsonProperty("Content")
    private String content  ;

    /**
     * 图文列表（MsgType=News时使用此字段）
     */
    @JsonProperty("ArticleList")
    private List<ArticleDTO> articleList  ;
}
