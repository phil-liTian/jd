package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * <p>
 * 消费SKU 
 * </p>
 *
 * @author zzc
 * @since 2020-09-24
 * 查询索引：group_id + project_id + biz_status + trade_id
 */
@TableName("consume_sku")
public class ConsumeSku implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 项目ID
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 商品名称
     */
    @TableField("goods_name")
    private String goodsName;

    /**
     * sku编号
     */
    @TableField("sku_number")
    private String skuNumber;

    /**
     * 商品类别
     */
    @TableField("goods_type")
    private String goodsType;

    /**
     * 商品单价
     */
    @TableField("goods_unit_cost")
    private BigDecimal goodsUnitCost;

    /**
     * 数量
     */
    @TableField("goods_number")
    private BigDecimal goodsNumber;

//    /**
//     * 单位
//     */
//    @TableField("goods_unit")
//    private String goodsUnit;

    /**
     * 总价（原价）
     */
    @TableField("goods_total_price")
    private BigDecimal goodsTotalPrice;

    /**
     * 优惠金额
     */
    @TableField("discounts_amount")
    private BigDecimal discountsAmount;

    /**
     * 应付金额
     */
    @TableField("deal_with_amount")
    private BigDecimal dealWithAmount;

    /**
     * 内部交易编号
     */
    @TableField("trade_id")
    private String tradeId;

    /**
     * 备注
     */
    @TableField("biz_remark")
    private String bizRemark;

    /**
     * 创建人ID
     */
    @TableField("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @TableField("creater")
    private String creater;

    /**
     * 创建时间
     */
    @TableField("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @TableField("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @TableField("updater")
    private String updater;

    /**
     * 更新时间
     */
    @TableField(value = "update_time", updateStrategy = FieldStrategy.NEVER)
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @TableField("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @TableField("is_delete")
    private Integer isDelete;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }
    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
    public String getGoodsName() {
        return goodsName;
    }

    public void setGoodsName(String goodsName) {
        this.goodsName = goodsName;
    }
    public String getSkuNumber() {
        return skuNumber;
    }

    public void setSkuNumber(String skuNumber) {
        this.skuNumber = skuNumber;
    }
    public String getGoodsType() {
        return goodsType;
    }

    public void setGoodsType(String goodsType) {
        this.goodsType = goodsType;
    }
    public BigDecimal getGoodsUnitCost() {
        return goodsUnitCost;
    }

    public void setGoodsUnitCost(BigDecimal goodsUnitCost) {
        this.goodsUnitCost = goodsUnitCost;
    }
    public BigDecimal getGoodsNumber() {
        return goodsNumber;
    }

    public void setGoodsNumber(BigDecimal goodsNumber) {
        this.goodsNumber = goodsNumber;
    }
//    public String getGoodsUnit() {
//        return goodsUnit;
//    }

//    public void setGoodsUnit(String goodsUnit) {
//        this.goodsUnit = goodsUnit;
//    }
    public BigDecimal getGoodsTotalPrice() {
        return goodsTotalPrice;
    }

    public void setGoodsTotalPrice(BigDecimal goodsTotalPrice) {
        this.goodsTotalPrice = goodsTotalPrice;
    }
    public BigDecimal getDiscountsAmount() {
        return discountsAmount;
    }

    public void setDiscountsAmount(BigDecimal discountsAmount) {
        this.discountsAmount = discountsAmount;
    }
    public BigDecimal getDealWithAmount() {
        return dealWithAmount;
    }

    public void setDealWithAmount(BigDecimal dealWithAmount) {
        this.dealWithAmount = dealWithAmount;
    }
    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }
    public String getBizRemark() {
        return bizRemark;
    }

    public void setBizRemark(String bizRemark) {
        this.bizRemark = bizRemark;
    }
    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }
    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }
    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }
    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }
    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
    public Integer getIsDelete() {
        return isDelete;
    }

    public void setIsDelete(Integer isDelete) {
        this.isDelete = isDelete;
    }

    @Override
    public String toString() {
        return "ConsumeSku{" +
            "id=" + id +
            ", groupId=" + groupId +
            ", projectId=" + projectId +
            ", goodsName=" + goodsName +
            ", skuNumber=" + skuNumber +
            ", goodsType=" + goodsType +
            ", goodsUnitCost=" + goodsUnitCost +
            ", goodsNumber=" + goodsNumber +
            //", goodsUnit=" + goodsUnit +
            ", goodsTotalPrice=" + goodsTotalPrice +
            ", discountsAmount=" + discountsAmount +
            ", dealWithAmount=" + dealWithAmount +
            ", tradeId=" + tradeId +
            ", bizRemark=" + bizRemark +
            ", createrId=" + createrId +
            ", creater=" + creater +
            ", createTime=" + createTime +
            ", updaterId=" + updaterId +
            ", updater=" + updater +
            ", updateTime=" + updateTime +
            ", bizStatus=" + bizStatus +
            ", isDelete=" + isDelete +
        "}";
    }
}
