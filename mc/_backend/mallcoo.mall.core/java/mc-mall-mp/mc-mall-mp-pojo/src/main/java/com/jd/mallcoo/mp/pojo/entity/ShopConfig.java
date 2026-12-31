package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.enums.Status;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;


import com.jd.mallcoo.mp.pojo.entity.common.WeixinRelay;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商户配置实体类
 */
@Data
@Document(collection = "ShopConfig")
public class ShopConfig implements IAutoIncr<Long> {

    /**
     * 编号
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
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 核销口令(不可重复,字母加数字，最多12个)
     */
    @Field("PasswordForVerify")
    private String passwordForVerify;

    /**
     * 是否开启评论
     */
    @Field("IsComment")
    private Boolean isComment = true;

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
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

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
     * 商户状态
     */
    @Field("Status")
    private Integer status;

    @Field("WeixinRelay")
    private WeixinRelay weixinRelay;

    public ShopConfig() {
        this.status = Status.Normal.getCode();
        this.isComment = true;
        this.updateTime = LocalDateTime.now();
        this.createTime = LocalDateTime.now();
    }
}
