package com.jd.mallcoo.mp.pojo.entity.weixin;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 微信 菜单设置
 */
@Data
@Document(collection = "WeixinKeywordsInfo")
public class WeixinKeywordsInfo {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 微信消息类型（响应类型）
     * <p>枚举类型: WeixinMessageType</p>
     */
    @Field("WeixinMessageType")
    private Integer weixinMessageType;

    /**
     * 按钮类型：url:跳转URL|text：返回文本|article：返回图文列表|custom：自定义
     */
    @Field("CmsType")
    private String cmsType;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商户
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 相应条件（关键字,多个关键字用","分隔)
     */
    @Field("Keywords")
    private String keywords;

    /**
     * 关键字
     */
    @Field("KeyWordsSplit")
    private List<String> keyWordsSplit;

    /**
     * 回复的存文本
     */
    @Field("Text")
    private String text;

    /**
     * 关联内容的ID
     */
    @Field("RefID")
    private Long refID;

    /**
     * 摘要(单图文使用)
     */
    @Field("SiglePhotoText")
    private String siglePhotoText;

    /**
     * 状态，（1：上线(显示)，0：下线(不显示)）
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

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

    public WeixinKeywordsInfo() {
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.status = 1; // Status.Normal
        this.weixinMessageType = 0; // WeixinMessageType.Text
        this.keyWordsSplit = new ArrayList<>();
    }
}
