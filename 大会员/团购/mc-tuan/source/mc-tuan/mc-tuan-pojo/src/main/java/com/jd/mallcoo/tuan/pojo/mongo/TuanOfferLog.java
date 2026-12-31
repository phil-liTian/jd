package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import com.jd.mallcoo.tuan.pojo.mongo.model.Remark;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

@Document(collection = "TuanOfferLog")
public class TuanOfferLog extends IncBaseEntity {
    /**
     * 原名称
     */
    @Field("OriginalName")
    private String originalName;

    /**
     * 现名称
     */
    @Field("CurrentName")
    private String currentName;

    /**
     * 原分类Id
     */
    @Field("OriginalCategoryId")
    private long originalCategoryId;

    /**
     * 现分类Id
     */
    @Field("CurrentCategoryId")
    private long currentCategoryId;

    /**
     * 原市场价
     */
    @Field("OriginalMarketPrice")
    private BigDecimal originalMarketPrice;

    /**
     * 现市场价
     */
    @Field("CurrentMarketPrice")
    private BigDecimal currentMarketPrice;

    /**
     * 原有效开始时间
     */
    @Field("OriginalBeginTime")
    private LocalDateTime originalBeginTime;

    /**
     * 现有效开始时间
     */
    @Field("CurrentBeginTime")
    private LocalDateTime currentBeginTime;

    /**
     * 原有效结束时间
     */
    @Field("OriginalEndTime")
    private LocalDateTime originalEndTime;

    /**
     * 现有效结束时间
     */
    @Field("CurrentEndTime")
    private LocalDateTime currentEndTime;

    /**
     * 原大图
     */
    @Field("OriginalBigImage")
    private String originalBigImage;

    /**
     * 现大图
     */
    @Field("CurrentBigImage")
    private String currentBigImage;

    /**
     * 原小图
     */
    @Field("OriginalSmallImage")
    private String originalSmallImage;

    /**
     * 现小图
     */
    @Field("CurrentSmallImage")
    private String currentSmallImage;

    /**
     * 原展示开始时间
     */
    @Field("OriginalShowBeginTime")
    private LocalDateTime originalShowBeginTime;

    /**
     * 现展示开始时间
     */
    @Field("CurrentShowBeginTime")
    private LocalDateTime currentShowBeginTime;

    /**
     * 原展示结束时间
     */
    @Field("OriainalShowEndTime")
    private LocalDateTime oriainalShowEndTime;

    /**
     * 现展示结束时间
     */
    @Field("CurrentShowEndTime")
    private LocalDateTime currentShowEndTime;

    /**
     * 原预设购买人数
     */
    @Field("OriginalPreSaled")
    private int originalPreSaled;

    /**
     * 现预设购买人数
     */
    @Field("CurrentPreSaled")
    private int currentPreSaled;

    /**
     * 原排序权重
     */
    @Field("OriginalWeight")
    private int originalWeight;

    /**
     * 现排序权重
     */
    @Field("CurrentWeight")
    private int currentWeight;

    /**
     * 原特殊状态
     */
    @Field("OriginalRemarks")
    private List<Remark> originalRemarks;

    /**
     * 现特殊状态
     */
    @Field("CurrentRemarks")
    private List<Remark> currentRemarks;

    /**
     * 原库存
     */
    @Field("OriginalStock")
    private int originalStock;

    /**
     * 现库存
     */
    @Field("CurrentStock")
    private int currentStock;

    /**
     * 原团购价
     */
    @Field("OriginalPrice")
    private BigDecimal originalPrice;

    /**
     * 现团购价
     */
    @Field("CurrentPrice")
    private BigDecimal currentPrice;

    /**
     * 原状态
     */
    @Field("OriginalStatus")
    private Integer originalStatus;

    /**
     * 现状态
     */
    @Field("CurrentStatus")
    private Integer currentStatus;

    /**
     * 原上下架状态[1|上架，0|下架]
     */
    @Field("OriginalShelfStatus")
    private Integer originalShelfStatus;

    /**
     * 现上下架状态[1|上架，0|下架]
     */
    @Field("CurrentShelfStatus")
    private Integer currentShelfStatus;

    /**
     * 原详情
     */
    @Field("OriginalDetail")
    private String originalDetail;

    /**
     * 现详情
     */
    @Field("CurrentDetail")
    private String currentDetail;

    /**
     * 原购买须知
     */
    @Field("OriginalReadme")
    private String originalReadme;

    /**
     * 现购买须知
     */
    @Field("CurrentReadme")
    private String currentReadme;

    /**
     * 原限购数量
     */
    @Field("OriginalBuyLimit")
    private int originalBuyLimit;

    /**
     * 现限购数量
     */
    @Field("CurrentBuyLimit")
    private int currentBuyLimit;

    /**
     * 商场id
     */
    @Field("MallId")
    private long mallId;

    /**
     * 团购id
     */
    @Field("TuanID")
    private long tuanId;

    /**
     * 备注信息
     */
    @Field("Message")
    private String message;

    /**
     * 版本号
     */
    @Field("Version")
    private int version;

    /**
     * 设置团购原始数据
     */
    public TuanOfferLog(TuanOffer tuan, TuanDetail tuanDetail) {
        super();
        this.mallId = tuan.getMallId();
        this.tuanId = tuan.getId();

        this.originalName = tuan.getName();
        this.originalCategoryId = tuan.getCategoryId();
        this.originalMarketPrice = tuan.getMarketPrice();
        this.originalBeginTime = tuan.getBeginTime();
        this.originalEndTime = tuan.getEndTime();
        this.originalBigImage = tuan.getBigImage();
        this.originalSmallImage = tuan.getSmallImage();
        this.originalShowBeginTime = tuan.getShowBeginTime();
        this.oriainalShowEndTime = tuan.getShowEndTime();
        this.originalPreSaled = tuan.getPreSaled();
        this.originalWeight = tuan.getWeight();
        this.originalRemarks = tuan.getRemarks();
        this.originalStock = tuan.getStock();
        this.originalPrice = tuan.getPrice();
        this.originalStatus = tuan.getStatus();
        this.originalShelfStatus = tuan.getShelfStatus();
        this.originalDetail = tuanDetail.getDetail();
        this.originalReadme = tuanDetail.getReadme();
        this.originalBuyLimit = tuan.getBuyLimit();
    }

    public String getOriginalName() {
        return originalName;
    }

    public void setOriginalName(String originalName) {
        this.originalName = originalName;
    }

    public String getCurrentName() {
        return currentName;
    }

    public void setCurrentName(String currentName) {
        this.currentName = currentName;
    }

    public long getOriginalCategoryId() {
        return originalCategoryId;
    }

    public void setOriginalCategoryId(long originalCategoryId) {
        this.originalCategoryId = originalCategoryId;
    }

    public long getCurrentCategoryId() {
        return currentCategoryId;
    }

    public void setCurrentCategoryId(long currentCategoryId) {
        this.currentCategoryId = currentCategoryId;
    }

    public BigDecimal getOriginalMarketPrice() {
        return originalMarketPrice;
    }

    public void setOriginalMarketPrice(BigDecimal originalMarketPrice) {
        this.originalMarketPrice = originalMarketPrice;
    }

    public BigDecimal getCurrentMarketPrice() {
        return currentMarketPrice;
    }

    public void setCurrentMarketPrice(BigDecimal currentMarketPrice) {
        this.currentMarketPrice = currentMarketPrice;
    }

    public LocalDateTime getOriginalBeginTime() {
        return originalBeginTime;
    }

    public void setOriginalBeginTime(LocalDateTime originalBeginTime) {
        this.originalBeginTime = originalBeginTime;
    }

    public LocalDateTime getCurrentBeginTime() {
        return currentBeginTime;
    }

    public void setCurrentBeginTime(LocalDateTime currentBeginTime) {
        this.currentBeginTime = currentBeginTime;
    }

    public LocalDateTime getOriginalEndTime() {
        return originalEndTime;
    }

    public void setOriginalEndTime(LocalDateTime originalEndTime) {
        this.originalEndTime = originalEndTime;
    }

    public LocalDateTime getCurrentEndTime() {
        return currentEndTime;
    }

    public void setCurrentEndTime(LocalDateTime currentEndTime) {
        this.currentEndTime = currentEndTime;
    }

    public String getOriginalBigImage() {
        return originalBigImage;
    }

    public void setOriginalBigImage(String originalBigImage) {
        this.originalBigImage = originalBigImage;
    }

    public String getCurrentBigImage() {
        return currentBigImage;
    }

    public void setCurrentBigImage(String currentBigImage) {
        this.currentBigImage = currentBigImage;
    }

    public String getOriginalSmallImage() {
        return originalSmallImage;
    }

    public void setOriginalSmallImage(String originalSmallImage) {
        this.originalSmallImage = originalSmallImage;
    }

    public String getCurrentSmallImage() {
        return currentSmallImage;
    }

    public void setCurrentSmallImage(String currentSmallImage) {
        this.currentSmallImage = currentSmallImage;
    }

    public LocalDateTime getOriginalShowBeginTime() {
        return originalShowBeginTime;
    }

    public void setOriginalShowBeginTime(LocalDateTime originalShowBeginTime) {
        this.originalShowBeginTime = originalShowBeginTime;
    }

    public LocalDateTime getCurrentShowBeginTime() {
        return currentShowBeginTime;
    }

    public void setCurrentShowBeginTime(LocalDateTime currentShowBeginTime) {
        this.currentShowBeginTime = currentShowBeginTime;
    }

    public LocalDateTime getOriainalShowEndTime() {
        return oriainalShowEndTime;
    }

    public void setOriainalShowEndTime(LocalDateTime oriainalShowEndTime) {
        this.oriainalShowEndTime = oriainalShowEndTime;
    }

    public LocalDateTime getCurrentShowEndTime() {
        return currentShowEndTime;
    }

    public void setCurrentShowEndTime(LocalDateTime currentShowEndTime) {
        this.currentShowEndTime = currentShowEndTime;
    }

    public int getOriginalPreSaled() {
        return originalPreSaled;
    }

    public void setOriginalPreSaled(int originalPreSaled) {
        this.originalPreSaled = originalPreSaled;
    }

    public int getCurrentPreSaled() {
        return currentPreSaled;
    }

    public void setCurrentPreSaled(int currentPreSaled) {
        this.currentPreSaled = currentPreSaled;
    }

    public int getOriginalWeight() {
        return originalWeight;
    }

    public void setOriginalWeight(int originalWeight) {
        this.originalWeight = originalWeight;
    }

    public int getCurrentWeight() {
        return currentWeight;
    }

    public void setCurrentWeight(int currentWeight) {
        this.currentWeight = currentWeight;
    }

    public List<Remark> getOriginalRemarks() {
        return originalRemarks;
    }

    public void setOriginalRemarks(List<Remark> originalRemarks) {
        this.originalRemarks = originalRemarks;
    }

    public List<Remark> getCurrentRemarks() {
        return currentRemarks;
    }

    public void setCurrentRemarks(List<Remark> currentRemarks) {
        this.currentRemarks = currentRemarks;
    }

    public int getOriginalStock() {
        return originalStock;
    }

    public void setOriginalStock(int originalStock) {
        this.originalStock = originalStock;
    }

    public int getCurrentStock() {
        return currentStock;
    }

    public void setCurrentStock(int currentStock) {
        this.currentStock = currentStock;
    }

    public BigDecimal getOriginalPrice() {
        return originalPrice;
    }

    public void setOriginalPrice(BigDecimal originalPrice) {
        this.originalPrice = originalPrice;
    }

    public BigDecimal getCurrentPrice() {
        return currentPrice;
    }

    public void setCurrentPrice(BigDecimal currentPrice) {
        this.currentPrice = currentPrice;
    }

    public Integer getOriginalStatus() {
        return originalStatus;
    }

    public void setOriginalStatus(Integer originalStatus) {
        this.originalStatus = originalStatus;
    }

    public Integer getCurrentStatus() {
        return currentStatus;
    }

    public void setCurrentStatus(Integer currentStatus) {
        this.currentStatus = currentStatus;
    }

    public Integer getOriginalShelfStatus() {
        return originalShelfStatus;
    }

    public void setOriginalShelfStatus(Integer originalShelfStatus) {
        this.originalShelfStatus = originalShelfStatus;
    }

    public Integer getCurrentShelfStatus() {
        return currentShelfStatus;
    }

    public void setCurrentShelfStatus(Integer currentShelfStatus) {
        this.currentShelfStatus = currentShelfStatus;
    }

    public String getOriginalDetail() {
        return originalDetail;
    }

    public void setOriginalDetail(String originalDetail) {
        this.originalDetail = originalDetail;
    }

    public String getCurrentDetail() {
        return currentDetail;
    }

    public void setCurrentDetail(String currentDetail) {
        this.currentDetail = currentDetail;
    }

    public String getOriginalReadme() {
        return originalReadme;
    }

    public void setOriginalReadme(String originalReadme) {
        this.originalReadme = originalReadme;
    }

    public String getCurrentReadme() {
        return currentReadme;
    }

    public void setCurrentReadme(String currentReadme) {
        this.currentReadme = currentReadme;
    }

    public int getOriginalBuyLimit() {
        return originalBuyLimit;
    }

    public void setOriginalBuyLimit(int originalBuyLimit) {
        this.originalBuyLimit = originalBuyLimit;
    }

    public int getCurrentBuyLimit() {
        return currentBuyLimit;
    }

    public void setCurrentBuyLimit(int currentBuyLimit) {
        this.currentBuyLimit = currentBuyLimit;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getTuanId() {
        return tuanId;
    }

    public void setTuanId(long tuanId) {
        this.tuanId = tuanId;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public int getVersion() {
        return version;
    }

    public void setVersion(int version) {
        this.version = version;
    }
}