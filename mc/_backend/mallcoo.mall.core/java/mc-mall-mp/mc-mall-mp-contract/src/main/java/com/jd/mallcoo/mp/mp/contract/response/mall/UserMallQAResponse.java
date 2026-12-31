package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 用户商场QA列表响应
 * 对应 .NET: UserMallQAList ViewBag
 *
 * @author mallcoo
 */
@Data
@Schema(description = "用户商场QA列表响应")
public class UserMallQAResponse {

    @JsonProperty("Phone")
    @Schema(description = "用户手机号")
    private String phone;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("Uid")
    @Schema(description = "用户ID")
    private Long uid;

    @JsonProperty("UserNickName")
    @Schema(description = "用户昵称")
    private String userNickName;

    @JsonProperty("FastReplyList")
    @Schema(description = "快捷回复列表")
    private List<MallQAFastReplyDto> fastReplyList;
}
