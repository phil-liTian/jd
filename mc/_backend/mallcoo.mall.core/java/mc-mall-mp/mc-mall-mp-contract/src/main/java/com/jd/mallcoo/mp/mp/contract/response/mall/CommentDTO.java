package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonInclude;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 评论DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "评论")
@JsonInclude(JsonInclude.Include.NON_NULL)
public class CommentDTO {

    // ========== 基础信息 ==========
    @Schema(description = "评论ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "商场名称")
    @JsonProperty("MallName")
    private String mallName;

    @Schema(description = "商家ID")
    @JsonProperty("ShopID")
    private Long shopID;

    @Schema(description = "商家名称")
    @JsonProperty("ShopName")
    private String shopName;

    // ========== 用户信息 ==========
    @Schema(description = "用户ID")
    @JsonProperty("UID")
    private Long uid;

    @Schema(description = "姓名")
    @JsonProperty("UserName")
    private String userName;

    @Schema(description = "用户手机")
    @JsonProperty("UserMobile")
    private String userMobile;

    @Schema(description = "用户会员卡号")
    @JsonProperty("UserCardNo")
    private String userCardNo;

    @Schema(description = "用户昵称")
    @JsonProperty("UserNickName")
    private String userNickName;

    @Schema(description = "用户头像")
    @JsonProperty("UserPhoto")
    private String userPhoto;

    @Schema(description = "头像")
    @JsonProperty("UserAvatar")
    private String userAvatar;

    // ========== 评论内容 ==========
    @Schema(description = "评论类别")
    @JsonProperty("CommentType")
    private Integer commentType;

    @Schema(description = "关联ID")
    @JsonProperty("RID")
    private Long rid;

    @Schema(description = "关联类型")
    @JsonProperty("RType")
    private Integer rType;

    @Schema(description = "关联名称")
    @JsonProperty("RName")
    private String rName;

    @Schema(description = "评分")
    @JsonProperty("Score")
    private Float score;

    @Schema(description = "内容")
    @JsonProperty("Content")
    private String content;

    @Schema(description = "相关照片")
    @JsonProperty("Photo")
    private String photo;

    @Schema(description = "图片列表")
    @JsonProperty("PhotoList")
    private String photoList;

    @Schema(description = "标签")
    @JsonProperty("Tag")
    private String tag;

    @Schema(description = "IP地址")
    @JsonProperty("IP")
    private String ip;

    @Schema(description = "统计时间")
    @JsonProperty("MillisecondsTime")
    private Long millisecondsTime;

    @Schema(description = "评论时间")
    @JsonProperty("CommentTime")
    private LocalDateTime commentTime;

    @Schema(description = "评论来源:1安卓 2IOS 3Web")
    @JsonProperty("Source")
    private Integer source;

    @Schema(description = "人均消费")
    @JsonProperty("PerPay")
    private Double perPay;

    @Schema(description = "地区名称")
    @JsonProperty("City")
    private String city;

    // ========== 回复信息 ==========
    @Schema(description = "是否回复")
    @JsonProperty("IsReply")
    private Boolean isreply;

    @Schema(description = "回复内容")
    @JsonProperty("ReplyContent")
    private String replyContent;

    @Schema(description = "回复时间")
    @JsonProperty("ReplyTime")
    private LocalDateTime replyTime;

    @Schema(description = "回复用户ID")
    @JsonProperty("ReplyUserID")
    private Long replyUserID;

    @Schema(description = "回复用户")
    @JsonProperty("ReplyUser")
    private String replyUser;

    // ========== 状态信息 ==========
    @Schema(description = "状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "状态描述")
    @JsonProperty("StatusDesc")
    private String statusDesc;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "最后一次修改时间")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @Schema(description = "修改人ID")
    @JsonProperty("UpdatorID")
    private Long updatorID;

    @Schema(description = "修改人")
    @JsonProperty("Updator")
    private String updator;
}