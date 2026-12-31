package com.jd.mallcoo.mp.pojo.entity.pqr;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 带参二维码-投放点变更记录
 */
@Data
@Document(collection = "PQRLocationLog")
public class PQRLocationLog implements IEntity<String> {

    /**
     * ID
     */
    @Id
    private String id;

    /**
     * 二维码使用场景ID（商场入口处；大厅；中庭等）
     */
    @Field("SceneID")
    private String sceneID;

    /**
     * 场景名称
     */
    @Field("Scene")
    private String scene;

    /**
     * 投放点ID
     */
    @Field("LocationID")
    private Long locationID;

    /**
     * 新投放点名称
     */
    @Field("Location")
    private String location;

    /**
     * 老投放点名称
     */
    @Field("LocationOld")
    private String locationOld;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 商场
     */
    @Field("MallName")
    private String mallName;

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