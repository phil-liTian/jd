package com.jd.mallcoo.mp.pojo.entity.other;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 评论
 */
@Data
@Document(collection = "Comment")
public class Comment implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 评论人猫酷号
     */
    @Field("UID")
    private Long uid;

    /**
     * 姓名
     */
    @Field("UserName")
    private String userName;

    /**
     * 用户手机
     */
    @Field("UserMobile")
    private String userMobile;

    /**
     * 用户会员卡号
     */
    @Field("UserCardNo")
    private String userCardNo;

    /**
     * 头像
     */
    @Field("UserAvatar")
    private String userAvatar;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 评论类别
     */
    @Field("CommentType")
    private Integer commentType;

    /**
     * 关联ID
     */
    @Field("RID")
    private Long rid;

    /**
     * (关联类型：如：ShopType商户类型)
     */
    @Field("RType")
    private Integer rType;

    /**
     * 关联名称
     */
    @Field("RName")
    private String rName;

    /**
     * 酷评,10分制
     */
    @Field("Score")
    private Float score;

    /**
     * 评论内容
     */
    @Field("Content")
    private String content;

    /**
     * 相关照片（可上传多张图片，以","分隔）
     */
    @Field("Photo")
    private String photo;

    /**
     * ip地址
     */
    @Field("IP")
    private String ip;

    /**
     * 统计时间
     */
    @Field("MillisecondsTime")
    private Long millisecondsTime;

    /**
     * 评论时间
     */
    @Field("CommentTime")
    private LocalDateTime commentTime;

    /**
     * 评论来源,1：安卓，2：IOS，3：Web
     */
    @Field("Source")
    private Integer source;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 是否已回复
     */
    @Field("IsReply")
    private Boolean isReply;

    /**
     * 回复内容
     */
    @Field("ReplyContent")
    private String replyContent;

    /**
     * 人均消费
     */
    @Field("PerPay")
    private Double perPay;

    /**
     * 回复人ID
     */
    @Field("ReplyUserID")
    private Long replyUserID;

    /**
     * 回复人名称
     */
    @Field("ReplyUser")
    private String replyUser;

    /**
     * 回复时间
     */
    @Field("ReplyTime")
    private LocalDateTime replyTime;

    /**
     * 地区名称
     */
    @Field("City")
    private String city;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;
}