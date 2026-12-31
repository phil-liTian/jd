package com.jd.mallcoo.custom.mp.contract.dto.message;

/**
 * @author : penghaiqing3
 * @date : 2024/7/12 13:48
 * @desc : 文件描述
 */
public class UserConsumeInfoDto {
    /**
     * 积分
     **/
    private Double bonus;

    /**
     * 消费金额
     **/
    private Double amount;

    /**
     * 用户手机
     **/
    private String mobile;


    /**
     * 会员卡No
     **/
    private String cardNo;


    /**
     * 用户姓名
     **/
    private String userName;


    /**
     * 用户ID
     **/
    private Long userID;


    /**
     * 商户编号（ShopID、ShopCode）
     **/
    private String shopCode;


    /**
     * 商家名称
     **/
    private String shopName;


    /**
     * 商家ID
     **/
    private Long shopID;

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }
}
