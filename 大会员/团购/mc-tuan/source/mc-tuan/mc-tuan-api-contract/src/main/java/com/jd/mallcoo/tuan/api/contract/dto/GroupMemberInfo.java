package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "团购成员信息")
public class GroupMemberInfo {

    @Schema(description = "头像")
    @JsonProperty("Avatar")
    private String avatar;

    @Schema(description = "昵称")
    @JsonProperty("NickName")
    private String nickName;

    @Schema(description = "用户Id")
    @JsonProperty("UserId")
    private Long userId;

}
