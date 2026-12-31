package com.jd.paas.custom.pojo.mongo.longPicture;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-03-27
 */
@Document(value = "LongPicture")
@Data
public class LongPicture {

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private long id;

    /**
     * 项目ID
     */
    @Field("MallID")
    private long mallId;

    /**
     * 商户名称
     */
    @Field("ShopName")
    private String shopName;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private long shopId;

    /**
     * 商户logo
     */
    @Field("ShopLogo")
    private String shopLogo;

    /**
     * 商户楼层铺位号
     */
    @Field("ShopDoorNo")
    private String shopDoorNo;

    /**
     * 展示标题
     */
    @Field("Title")
    private String title;

    /**
     * 外部链接
     */
    @Field("OuterLinkUrl")
    private String outerLinkUrl;

    /**
     * 是否删除
     */
    @Field("IsDel")
    private boolean hasDel;

    /**
     * 展示时间
     */
    @Field("ShowTimeStart")
    private LocalDateTime showTimeStart;

    /**
     * 展示时间
     */
    @Field("ShowTimeEnd")
    private LocalDateTime showTimeEnd;

    /**
     * 展示图片
     */
    @Field("Photo")
    private String photo;

    /**
     * 创建人ID
     */
    @Field("CreatorID")
    private long creatorId;
    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;
    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private long updaterId;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updater;
    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;


    /**
     * 构造函数
     */
    private LongPicture() {
        this.createTime = LocalDateTime.now();
    }
}
