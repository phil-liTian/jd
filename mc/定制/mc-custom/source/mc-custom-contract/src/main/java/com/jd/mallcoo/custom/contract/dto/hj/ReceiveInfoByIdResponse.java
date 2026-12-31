package com.jd.mallcoo.custom.contract.dto.hj;

import java.math.BigDecimal;
import java.util.List;

public class ReceiveInfoByIdResponse {

    /**
     * 数据id
     */
    private long id;

    private Integer type;
    /**
     * 名称
     */
    private String name;

    /**
     * 展示图片
     */
    private String photo;

    /**
     * 支付金额 卡级配置
     */
    private List<MemberCardReceiveModel> memberCardConfigList;
    /**
     * 领取限制 / 每人每天
     */
    private Long receiveLimit;

    /**
     * 领取地址
     */
    private String address;
    /**
     * 服务详情
     */
    private String itemRemark;

    /**
     * 协议
     */
    private String agreement;


    /**
     * 剩余库存
     */
    private Long inventory;

    private String upgradeUrl;

    private String url;

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public List<MemberCardReceiveModel> getMemberCardConfigList() {
        return memberCardConfigList;
    }

    public void setMemberCardConfigList(List<MemberCardReceiveModel> memberCardConfigList) {
        this.memberCardConfigList = memberCardConfigList;
    }

    public Long getReceiveLimit() {
        return receiveLimit;
    }

    public void setReceiveLimit(Long receiveLimit) {
        this.receiveLimit = receiveLimit;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getItemRemark() {
        return itemRemark;
    }

    public void setItemRemark(String itemRemark) {
        this.itemRemark = itemRemark;
    }

    public String getAgreement() {
        return agreement;
    }

    public void setAgreement(String agreement) {
        this.agreement = agreement;
    }

    public Long getInventory() {
        return inventory;
    }

    public void setInventory(Long inventory) {
        this.inventory = inventory;
    }

    public String getUpgradeUrl() {
        return upgradeUrl;
    }

    public void setUpgradeUrl(String upgradeUrl) {
        this.upgradeUrl = upgradeUrl;
    }

    public  static  class MemberCardReceiveModel{
        /**
         * 会员卡 主键
         */
        private Long cardTypeID;

        /**
         * 会员卡名称
         */
        private String title;

        /**
         * 会员卡等级 [0~10 数字越大等级越高]
         */
        private Integer cardLevel;

        /**
         * 第三方卡关联代码
         */
        private String code;
        /**
         * 卡样图片
         */
        private String photo;

        /**
         * 元
         */
        private BigDecimal amount;

        /**
         * 积分
         */
        private Double bonus;

        public Long getCardTypeID() {
            return cardTypeID;
        }

        public void setCardTypeID(Long cardTypeID) {
            this.cardTypeID = cardTypeID;
        }

        public String getTitle() {
            return title;
        }

        public void setTitle(String title) {
            this.title = title;
        }

        public Integer getCardLevel() {
            return cardLevel;
        }

        public void setCardLevel(Integer cardLevel) {
            this.cardLevel = cardLevel;
        }

        public String getCode() {
            return code;
        }

        public void setCode(String code) {
            this.code = code;
        }

        public String getPhoto() {
            return photo;
        }

        public void setPhoto(String photo) {
            this.photo = photo;
        }

        public BigDecimal getAmount() {
            return amount;
        }

        public void setAmount(BigDecimal amount) {
            this.amount = amount;
        }

        public Double getBonus() {
            return bonus;
        }

        public void setBonus(Double bonus) {
            this.bonus = bonus;
        }
    }
}
