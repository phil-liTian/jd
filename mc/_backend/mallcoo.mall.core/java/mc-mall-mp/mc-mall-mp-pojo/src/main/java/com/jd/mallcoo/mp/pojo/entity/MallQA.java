package com.jd.mallcoo.mp.pojo.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import com.jd.mallcoo.mp.common.enums.Status;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商场反馈互动
 */
@Data
@Document(collection = "MallQA")
public class MallQA implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 获取ID
     *
     * @return ID
     */
    @Override
    public Long getId() {
        return id;
    }

    /**
     * 设置ID
     *
     * @param id ID
     */
    @Override
    public void setId(Long id) {
        this.id = id;
    }


    /**
     * 商场id
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 用户UID
     */
    @Field("UID")
    private Long uid;

    /**
     * 用户头像
     */
    @Field("UserPhoto")
    private String userPhoto;

    /**
     * 用户昵称
     */
    @Field("UserNickName")
    private String userNickName;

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
     * 反馈内容
     */
    @Field("Content")
    private String content;

    /**
     * 时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 图片列表
     */
    @Field("PhotoList")
    private List<Photo> photoList;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 是否读取
     */
    @Field("IsRead")
    private Boolean isRead = false;

    /**
     * 是否已回复
     */
    @Field("IsReply")
    private Boolean isReply;

    /**
     * 回复内容
     */
    @Field("ReContent")
    private String reContent;

    /**
     * 回复图片列表
     */
    @Field("RePhotoList")
    private List<Photo> rePhotoList;

    /**
     * 回复人名称
     */
    @Field("ReUserName")
    private String reUserName;

    /**
     * 回复人ID
     */
    @Field("ReUserID")
    private Long reUserID;

    /**
     * 回复时间
     */
    @Field("ReTime")
    private LocalDateTime reTime;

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

    /**
     * 标签ID
     */
    @Field("LableID")
    private List<Long> lableID;

    /**
     * 反馈来源 1.用户端，2.客服台
     */
    @Field("SourceType")
    private Integer sourceType = 1;

    /**
     * 称呼/姓名
     */
    @Field("UserName")
    private String userName;

    public MallQA() {
        this.sourceType = 1;
        this.isRead = false;
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.status = Status.Normal.getCode();
    }
}
