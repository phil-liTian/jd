package com.jd.mallcoo.mp.pojo.entity.pqrttask;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 生成PDF文件
 */
@Document(collection = "GeneratePDF")
public class GeneratePDF implements IAutoIncr<Long> {

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 后台用户ID
     */
    @Field("UID")
    private Long uid;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 下载类型
     */
    @Field("Type")
    private Integer type;

    /**
     * 小票二维码ID
     */
    @Field("STQCID")
    private Long smallTicketQrCodeID;

    /**
     * 投放点ID
     */
    @Field("DPID")
    private Long deliveryPointID;

    /**
     * 查询数量(开始)
     */
    @Field("StartIndex")
    private Integer startIndex;

    /**
     * 查询数量(结束)
     */
    @Field("EndIndex")
    private Integer endIndex;

    /**
     * 是否已经生成好PDF
     */
    @Field("IsDownLoad")
    private Boolean isDownLoad;

    /**
     * 下载地址
     */
    @Field("DownLoadUrl")
    private String downLoadUrl;

    /**
     * 失败描述
     */
    @Field("DownLoadDesc")
    private String downLoadDesc;

    /**
     * 下载时间
     */
    @Field("DownLoadTime")
    private LocalDateTime downLoadTime;

    /**
     * 创建日期
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 导出状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 构造函数
     */
    public GeneratePDF() {
        this.status = 0; // ExportExcelStatus.Queue
        this.isDownLoad = false;
        this.createTime = LocalDateTime.now();
    }

    // Getters and Setters
    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getUid() {
        return uid;
    }

    public void setUid(Long uid) {
        this.uid = uid;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Long getSmallTicketQrCodeID() {
        return smallTicketQrCodeID;
    }

    public void setSmallTicketQrCodeID(Long smallTicketQrCodeID) {
        this.smallTicketQrCodeID = smallTicketQrCodeID;
    }

    public Long getDeliveryPointID() {
        return deliveryPointID;
    }

    public void setDeliveryPointID(Long deliveryPointID) {
        this.deliveryPointID = deliveryPointID;
    }

    public Integer getStartIndex() {
        return startIndex;
    }

    public void setStartIndex(Integer startIndex) {
        this.startIndex = startIndex;
    }

    public Integer getEndIndex() {
        return endIndex;
    }

    public void setEndIndex(Integer endIndex) {
        this.endIndex = endIndex;
    }

    public Boolean getIsDownLoad() {
        return isDownLoad;
    }

    public void setIsDownLoad(Boolean isDownLoad) {
        this.isDownLoad = isDownLoad;
    }

    public String getDownLoadUrl() {
        return downLoadUrl;
    }

    public void setDownLoadUrl(String downLoadUrl) {
        this.downLoadUrl = downLoadUrl;
    }

    public String getDownLoadDesc() {
        return downLoadDesc;
    }

    public void setDownLoadDesc(String downLoadDesc) {
        this.downLoadDesc = downLoadDesc;
    }

    public LocalDateTime getDownLoadTime() {
        return downLoadTime;
    }

    public void setDownLoadTime(LocalDateTime downLoadTime) {
        this.downLoadTime = downLoadTime;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
