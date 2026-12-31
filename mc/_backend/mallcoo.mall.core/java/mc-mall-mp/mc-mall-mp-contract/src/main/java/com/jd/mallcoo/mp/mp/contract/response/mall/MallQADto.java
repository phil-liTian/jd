package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 反馈DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "反馈")
public class MallQADto {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uid;

    @JsonProperty("UserNickName")
    @Schema(description = "用户昵称")
    private String userNickName;

    @JsonProperty("UserPhoto")
    @Schema(description = "用户头像")
    private String userPhoto;

    @JsonProperty("UserMobile")
    @Schema(description = "用户手机号")
    private String userMobile;

    @JsonProperty("UserName")
    @Schema(description = "用户名")
    private String userName;

    @JsonProperty("UserCardNo")
    @Schema(description = "会员卡号")
    private String userCardNo;

    @JsonProperty("Content")
    @Schema(description = "内容")
    private String content;

    @JsonProperty("PhotoList")
    @Schema(description = "图片列表")
    private List<PhotoDto> photoList;

    @JsonProperty("ReContent")
    @Schema(description = "回复内容")
    private String reContent;

    @JsonProperty("RePhotoList")
    @Schema(description = "回复图片列表")
    private List<PhotoDto> rePhotoList;

    @JsonProperty("Reply")
    @Schema(description = "是否回复")
    private Boolean reply;

    @JsonProperty("Read")
    @Schema(description = "是否已读")
    private Boolean read;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("StatusDesc")
    @Schema(description = "状态描述")
    private String statusDesc;

    @JsonProperty("SourceType")
    @Schema(description = "来源类型")
    private Integer sourceType;

    @JsonProperty("SourceTypeDesc")
    @Schema(description = "来源类型描述")
    private String sourceTypeDesc;

    @JsonProperty("LableID")
    @Schema(description = "标签ID列表")
    private List<Long> lableID;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;
}
