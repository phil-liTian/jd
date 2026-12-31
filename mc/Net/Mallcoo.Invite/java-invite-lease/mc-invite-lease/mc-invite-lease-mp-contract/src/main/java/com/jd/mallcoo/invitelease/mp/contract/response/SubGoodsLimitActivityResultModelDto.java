package com.jd.mallcoo.invitelease.mp.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 团购限时活动子模型
 * 添加 txtType 计算属性
 * 对应 C# SubGoodsLimitActivityResultModel
 * @author mallcoo
 */
@Schema(description = "团购限时活动子模型")
public class SubGoodsLimitActivityResultModelDto {
    /**
     * 活动ID
     */
    @Schema(description = "活动ID")
    private Long ID;

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long MallId;

    /**
     * 活动名称
     */
    @Schema(description = "活动名称")
    private String Name;

    /**
     * 活动类型
     */
    @Schema(description = "活动类型")
    private Integer Type;

    /**
     * 标签名称
     */
    @Schema(description = "标签名称")
    private String TagName;

    /**
     * 商品数量
     */
    @Schema(description = "商品数量")
    private Integer GoodsNumber;

    /**
     * 创建时间
     */
    @Schema(description = "创建时间")
    private String CreateTime;

    /**
     * 活动类型描述
     * 对应 C# txtType { get { return Type.Description(); } }
     */
    @Schema(description = "活动类型描述")
    private String txtType;

    // Getters and Setters
    public Long getID() {
        return ID;
    }

    public void setID(Long ID) {
        this.ID = ID;
    }

    public Long getMallId() {
        return MallId;
    }

    public void setMallId(Long MallId) {
        this.MallId = MallId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public Integer getType() {
        return Type;
    }

    public void setType(Integer Type) {
        this.Type = Type;
        updateTxtType();
    }

    public String getTagName() {
        return TagName;
    }

    public void setTagName(String TagName) {
        this.TagName = TagName;
    }

    public Integer getGoodsNumber() {
        return GoodsNumber;
    }

    public void setGoodsNumber(Integer GoodsNumber) {
        this.GoodsNumber = GoodsNumber;
    }

    public String getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(String CreateTime) {
        this.CreateTime = CreateTime;
    }

    public String getTxtType() {
        return txtType;
    }

    public void setTxtType(String txtType) {
        this.txtType = txtType;
    }

    /**
     * 根据类型值更新类型描述
     * 对应 C# txtType { get { return Type.Description(); } }
     * 需要根据实际的枚举定义进行转换
     */
    private void updateTxtType() {
        if (Type == null) {
            this.txtType = "未知";
            return;
        }
        switch (Type) {
            case 1:
                this.txtType = "全局限量购买";
                break;
            case 2:
                this.txtType = "循环开团";
                break;
            default:
                this.txtType = "";
                break;
        }
    }
}