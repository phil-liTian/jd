package com.jd.mallcoo.mp.pojo.entity.weixin;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 微信开放平台配置
 */
@Data
@Document(collection = "WeixinOpenConfig")
public class WeixinOpenConfig {

    /**
     * 产品版本（1：标准版；2项目版）
     */
    @Field("Product_Ver")
    private Integer productVer;

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 公众号第三方平台的AppID
     */
    @Field("AppID")
    private String appID;

    /**
     * 公众号第三方平台的AppSecret
     */
    @Field("AppSecret")
    private String appSecret;

    /**
     * 公众号第三方平台接收消息的校验token
     */
    @Field("Token")
    private String token;

    /**
     * 公众号第三方平台接收消息的加密symmetric_key
     */
    @Field("EncodingAESKey")
    private String encodingAESKey;

    /**
     * 微信每隔10分钟推送的ticket
     */
    @Field("ComponentVerifyTicket")
    private String componentVerifyTicket;

    /**
     * 微信ComponentAccessToken
     */
    @Field("ComponentAccessToken")
    private String componentAccessToken;

    /**
     * 微信回调信息（1：推送Ticket，2：取消授权，3：其他）
     */
    @Field("CallBackMsg")
    private String callBackMsg;

    /**
     * 创建时间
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

    /**
     * 状态
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    public WeixinOpenConfig() {
        this.status = 1; // Status.Normal
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.componentVerifyTicket = "";
        this.componentAccessToken = "";
        this.productVer = 1;
    }
}
