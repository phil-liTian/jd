package com.jd.mallcoo.mp.pojo.entity.pqrtcode;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 投放点
 */
@Document(collection = "DeliveryPoint")
public class DeliveryPoint implements IAutoIncr<Long> {

    /**
     * 投放点ID
     */
    public static final String DPID = "DPID";

    /**
     * 投放点ID
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场ID(仅为查询无实际意义)
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 投放点类型(仅为查询无实际意义)
     */
    @Field("DPType")
    private Integer dpType;

    /**
     * 小票二维码ID
     */
    @Field("STQCID")
    private Long smallTicketQrCodeID;

    /**
     * 第三方ID(商户ID、商场ID、其他ID)
     */
    @Field("ThirdPartyID")
    private String thirdPartyID;

    /**
     * 第三方名称(商户名称、商场名称、其他名称)
     */
    @Field("ThirdPartyName")
    private String thirdPartyName;

    /**
     * 投放库存总数
     */
    @Field("StoreCount")
    private Integer storeCount;

    /**
     * 已下载数量
     */
    @Field("DownloadCount")
    private Integer downloadCount;

    /**
     * 状态
     */
    @Field("State")
    private Integer state;

    /**
     * 构造函数
     */
    public DeliveryPoint() {
        this.state = 1; // State.Normal
    }

    // Getters and Setters
    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Integer getDpType() {
        return dpType;
    }

    public void setDpType(Integer dpType) {
        this.dpType = dpType;
    }

    public Long getSmallTicketQrCodeID() {
        return smallTicketQrCodeID;
    }

    public void setSmallTicketQrCodeID(Long smallTicketQrCodeID) {
        this.smallTicketQrCodeID = smallTicketQrCodeID;
    }

    public String getThirdPartyID() {
        return thirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        this.thirdPartyID = thirdPartyID;
    }

    public String getThirdPartyName() {
        return thirdPartyName;
    }

    public void setThirdPartyName(String thirdPartyName) {
        this.thirdPartyName = thirdPartyName;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public Integer getDownloadCount() {
        return downloadCount;
    }

    public void setDownloadCount(Integer downloadCount) {
        this.downloadCount = downloadCount;
    }

    public Integer getState() {
        return state;
    }

    public void setState(Integer state) {
        this.state = state;
    }
}
