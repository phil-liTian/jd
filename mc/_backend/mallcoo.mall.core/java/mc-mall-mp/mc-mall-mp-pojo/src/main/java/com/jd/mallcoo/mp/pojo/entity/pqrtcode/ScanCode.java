package com.jd.mallcoo.mp.pojo.entity.pqrtcode;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 扫码信息表
 */
@Data
@Document(collection = "ScanCode")
public class ScanCode implements IEntity<String> {

    /**
     * 扫码ID
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 发券ID
     */
    @Field("SCIID")
    private String sendCouponInfoID;

    /**
     * 小票二维码详情ID
     */
    @Field("STQCIID")
    private String smallTicketQrCodeInfoID;

    /**
     * 扫描用户ID
     */
    @Field("UID")
    private Long uid;

    /**
     * 微信OpenID
     */
    @Field("WXOpenID")
    private String wxOpenID;

    /**
     * 扫码时间
     */
    @Field("ScanCodeTime")
    private LocalDateTime scanCodeTime;
}