package com.jd.mallcoo.mp.pojo.entity.pqr;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 带参二维码-码
 */
@Data
@Document(collection = "PQRCode")
public class PQRCode implements IEntity<String> {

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
     * 系统自动生成（唯一，以PQR为前缀13位），用于获取微信Ticket PQR+GUID
     */
    @Field("PQRID")
    private String pqrid;

    /**
     * 投放点、商家名称（商场入口处；大厅；中庭等）
     */
    @Field("Location")
    private String location;

    /**
     * 投放点ID
     */
    @Field("LocationID")
    private Long locationID;

    /**
     * 二维码 Ticket[暂时弃用]
     */
    @Field("Ticket")
    private String ticket;

    /**
     * 二维码地址（扫码后请求微信的地址）
     */
    @Field("Url")
    private String url;

    /**
     * 二维码状态（0 已经生成二维码 1已经添加规则 2已经发布规则）
     */
    @Field("CodeStatus")
    private Integer codeStatus;

    /**
     * 错误原因
     */
    @Field("CodeMessage")
    private String codeMessage;

    /**
     * 二维码尺寸
     */
    @Field("Width")
    private Integer width;

    /**
     * 二维码尺寸
     */
    @Field("Height")
    private Integer height;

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
     * 投放商家
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 二维码的批次号
     */
    @Field("BatchNumber")
    private Long batchNumber;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 版本 1|老版 2|新版
     */
    @Field("Version")
    private Integer version;
}