package com.jd.mallcoo.mp.pojo.entity.pqrcode;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * PQR位置实体（兼容类，实际使用PqrLocation）
 */
@Data
@Document(collection = "PQRLocation")
public class PQRLocation implements IAutoIncr<Long> {

    @Id
    @AutoIncKey
    private Long id;

    @Field("SceneID")
    private String sceneId;

    @Field("LocationName")
    private String locationName;

    @Field("MallID")
    private Long mallId;

    @Field("ShopID")
    private Long shopId;

    @Field("Status")
    private Integer status;

    @Field("CreateTime")
    private LocalDateTime createTime;

    @Field("UpdateTime")
    private LocalDateTime updateTime;

    @Field("MallName")
    private String mallName;

    @Field("Version")
    private Integer version;

    @Field("Location")
    private String location;

    @Field("Scene")
    private String scene;

    @Field("BusinessType")
    private Integer businessType;

    @Field("TransferUrl")
    private String transferUrl;

    @Field("CreatorID")
    private Long creatorID;

    @Field("Creator")
    private String creator;

    @Field("UpdatorID")
    private Long updatorID;

    @Field("Updator")
    private String updator;

}
