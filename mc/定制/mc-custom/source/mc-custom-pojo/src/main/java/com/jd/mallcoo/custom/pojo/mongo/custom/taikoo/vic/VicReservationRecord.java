package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.CardTypeEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * 预约记录表
 */
@Document(collection = "VicReservationRecord")
public class VicReservationRecord extends BaseMallIdEntity {

    /**
     * 预约单号
     */
    private String reservationNo;

    /**
     * 用户ID
     */
    private Long userId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 卡号
     */
    private String cardNo;

    /**
     * 性别
     */
    private Integer gender;

    /**
     * 姓名
     */
    private String userName;

    /**
     * 会员卡级
     */
    private CardTypeEntity memberCardLevel;

    /**
     * 头像
     */
    private String avatar;

    /**
     * 预约方式（1:线上预约, 2:客服台预约）
     */
    private Integer reservationType;

    /**
     * 预约类型（1:提前预约, 2:临时入场）
     */
    private Integer reservationCategory;

    /**
     * 预约人数
     */
    private Integer personCount;

    /**
     * 预约日期
     */
    private LocalDate reservationDate;

    /**
     * 预约场次
     */
    private LocalTime reservationSession;

    /**
     * 预约日期+预约时间 (冗余字段)
     */
    private LocalDateTime reservationDateTime;

    /**
     * 桌台ID
     */
    private String tableId;

    /**
     * 桌台名称
     */
    private String tableName;

    /**
     * 是否预约下午茶
     */
    private Boolean hasAfternoonTea;

    /**
     * 下午茶套餐
     */
    private VicReservationConfig.VicAfternoonTeaPackage afternoonTeaPackage;

    /**
     * 点餐订单列表
     */
    private List<VicOrderDish> orderDishes;

    /**
     * 订单扣除积分
     */
    private Integer orderBonus = 0;

    /**
     * 订单备注
     */
    private String orderRemark;

    /**
     * 订单扣除积分是否成功
     */
    private Boolean orderBonusStatus= false;

    /**
     * 是否出餐（0:否, 1:是）
     */
    private Integer isServed;

    /**
     * 下午茶扣减权益可返回时间(取消预约后在该时间之前可返还)
     */
    private LocalDateTime teaReturnTime;

    /**
     * 预约是否免费
     */
    private Boolean reservationFree = false;

    /**
     * 下午茶是否免费
     */
    private Boolean teaFree = false;

    /**
     * 下午茶抵扣积分
     */
    private Integer teaDecBonus = 0;

    /**
     * 预约抵扣积分
     */
    private Integer reservationDecBonus = 0;

    /**
     * 实际抵扣积分
     * 下午茶抵扣积分与预约抵扣积分取非零的数值，如果均为0则为0
     * 如果下午茶抵扣积分与预约抵扣积分均大于0，则取下午茶抵扣积分
     */
    private Integer realDecBonus = 0;

    /**
     * 备注
     */
    private String remark;

    /**
     * 预约时间
     */
    private LocalDateTime reservationTime;

    /**
     * 入场时间
     */
    private LocalDateTime entryTime;

    /**
     * 离场时间
     */
    private LocalDateTime leaveTime;

    /**
     * 预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期, 6:预约失败）
     */
    private Integer status;

    /**
     * 预约单过期时间(自动过期或自动释放桌台时间)
     */
    private LocalDateTime expireTime;

    /**
     * 取消时间
     */
    private LocalDateTime cancelTime;


    /**
     * 通知第三方是否成功
     */
    private Boolean syncStatus= true;

    /**
     * 预约单类型（0:预约单, 1:临时单）
     */
    private int reservationOrderType = 0;

    /**
     * 下午茶套餐数量
     */
    private int packageNum = 0;

    public int getPackageNum() {
        return packageNum;
    }

    public void setPackageNum(int packageNum) {
        this.packageNum = packageNum;
    }

    public int getReservationOrderType() {
        return reservationOrderType;
    }

    public void setReservationOrderType(int reservationOrderType) {
        this.reservationOrderType = reservationOrderType;
    }

    public Boolean getSyncStatus() {
        return syncStatus;
    }

    public void setSyncStatus(Boolean syncStatus) {
        this.syncStatus = syncStatus;
    }

    public String getReservationNo() {
        return reservationNo;
    }

    public void setReservationNo(String reservationNo) {
        this.reservationNo = reservationNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public CardTypeEntity getMemberCardLevel() {
        return memberCardLevel;
    }

    public void setMemberCardLevel(CardTypeEntity memberCardLevel) {
        this.memberCardLevel = memberCardLevel;
    }

    public Integer getReservationType() {
        return reservationType;
    }

    public void setReservationType(Integer reservationType) {
        this.reservationType = reservationType;
    }

    public Integer getReservationCategory() {
        return reservationCategory;
    }

    public void setReservationCategory(Integer reservationCategory) {
        this.reservationCategory = reservationCategory;
    }

    public Integer getPersonCount() {
        return personCount;
    }

    public void setPersonCount(Integer personCount) {
        this.personCount = personCount;
    }

    public LocalDate getReservationDate() {
        return reservationDate;
    }

    public void setReservationDate(LocalDate reservationDate) {
        this.reservationDate = reservationDate;
    }

    public LocalTime getReservationSession() {
        return reservationSession;
    }

    public void setReservationSession(LocalTime reservationSession) {
        this.reservationSession = reservationSession;
    }

    public String getTableId() {
        return tableId;
    }

    public void setTableId(String tableId) {
        this.tableId = tableId;
    }

    public String getTableName() {
        return tableName;
    }

    public void setTableName(String tableName) {
        this.tableName = tableName;
    }

    public VicReservationConfig.VicAfternoonTeaPackage getAfternoonTeaPackage() {
        return afternoonTeaPackage;
    }

    public void setAfternoonTeaPackage(VicReservationConfig.VicAfternoonTeaPackage afternoonTeaPackage) {
        this.afternoonTeaPackage = afternoonTeaPackage;
    }

    public List<VicOrderDish> getOrderDishes() {
        return orderDishes;
    }

    public void setOrderDishes(List<VicOrderDish> orderDishes) {
        this.orderDishes = orderDishes;
    }

    public Integer getTeaDecBonus() {
        return teaDecBonus;
    }

    public void setTeaDecBonus(Integer teaDecBonus) {
        this.teaDecBonus = teaDecBonus;
    }

    public Integer getReservationDecBonus() {
        return reservationDecBonus;
    }

    public void setReservationDecBonus(Integer reservationDecBonus) {
        this.reservationDecBonus = reservationDecBonus;
    }

    public Integer getRealDecBonus() {
        return realDecBonus;
    }

    public void setRealDecBonus(Integer realDecBonus) {
        this.realDecBonus = realDecBonus;
    }

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public LocalDateTime getReservationTime() {
        return reservationTime;
    }

    public void setReservationTime(LocalDateTime reservationTime) {
        this.reservationTime = reservationTime;
    }

    public LocalDateTime getEntryTime() {
        return entryTime;
    }

    public void setEntryTime(LocalDateTime entryTime) {
        this.entryTime = entryTime;
    }

    public LocalDateTime getLeaveTime() {
        return leaveTime;
    }

    public void setLeaveTime(LocalDateTime leaveTime) {
        this.leaveTime = leaveTime;
    }

    public Integer getIsServed() {
        return isServed;
    }

    public void setIsServed(Integer isServed) {
        this.isServed = isServed;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Integer getGender() {
        return gender;
    }

    public void setGender(Integer gender) {
        this.gender = gender;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Boolean getHasAfternoonTea() {
        return hasAfternoonTea;
    }

    public void setHasAfternoonTea(Boolean hasAfternoonTea) {
        this.hasAfternoonTea = hasAfternoonTea;
    }

    public Boolean getReservationFree() {
        return reservationFree;
    }

    public void setReservationFree(Boolean reservationFree) {
        this.reservationFree = reservationFree;
    }

    public Boolean getTeaFree() {
        return teaFree;
    }

    public void setTeaFree(Boolean teaFree) {
        this.teaFree = teaFree;
    }

    public LocalDateTime getReservationDateTime() {
        return reservationDateTime;
    }

    public void setReservationDateTime(LocalDateTime reservationDateTime) {
        this.reservationDateTime = reservationDateTime;
    }

    public LocalDateTime getTeaReturnTime() {
        return teaReturnTime;
    }

    public void setTeaReturnTime(LocalDateTime teaReturnTime) {
        this.teaReturnTime = teaReturnTime;
    }

    public LocalDateTime getCancelTime() {
        return cancelTime;
    }

    public void setCancelTime(LocalDateTime cancelTime) {
        this.cancelTime = cancelTime;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public Integer getOrderBonus() {
        return orderBonus;
    }

    public void setOrderBonus(Integer orderBonus) {
        this.orderBonus = orderBonus;
    }

    public String getOrderRemark() {
        return orderRemark;
    }

    public void setOrderRemark(String orderRemark) {
        this.orderRemark = orderRemark;
    }

    public Boolean getOrderBonusStatus() {
        return orderBonusStatus;
    }

    public void setOrderBonusStatus(Boolean orderBonusStatus) {
        this.orderBonusStatus = orderBonusStatus;
    }

    /**
     * 点餐订单表
     */
    public static class VicOrderDish {

        /**
         * 订单id
         *
         */
        private  String orderId;

        /**
         * 商品
         */
        private List<Product> productList;


        /**
         * 商品总数
         */
        private Integer sum;

        /**
         * 订单状态
         */
        private String orderStatus;

        /**
         * 是否结单
         */
        private Boolean isCheck =false;

        /**
         * 下单时间
         */
        private LocalDateTime orderTime;

        public Boolean getIsCheck() {
            return isCheck;
        }

        public void setIsCheck(Boolean isCheck) {
            this.isCheck = isCheck;
        }

        public String getOrderStatus() {
            return orderStatus;
        }

        public void setOrderStatus(String orderStatus) {
            this.orderStatus = orderStatus;
        }

        public LocalDateTime getOrderTime() {
            return orderTime;
        }

        public void setOrderTime(LocalDateTime orderTime) {
            this.orderTime = orderTime;
        }

        public String getOrderId() {
            return orderId;
        }

        public void setOrderId(String orderId) {
            this.orderId = orderId;
        }

        public List<Product> getProductList() {
            return productList;
        }

        public void setProductList(List<Product> productList) {
            this.productList = productList;
        }

        public Integer getSum() {
            return sum;
        }

        public void setSum(Integer sum) {
            this.sum = sum;
        }

        /**
         * 商品表
         */
        public static class Product {
            /**
             * 商品ID
             */
            private Long id;

            /**
             * 商品名称
             */
            private String storeName;

            /**
             * 分类id
             */
            private Long cateId;

            /**
             *价格
             */
            private BigDecimal price;

            /**
             * 规格名称
             */
            private String sku;

            /**
             * 数量
             */
            private Integer count;

            public Long getId() {
                return id;
            }

            public void setId(Long id) {
                this.id = id;
            }

            public String getStoreName() {
                return storeName;
            }

            public void setStoreName(String storeName) {
                this.storeName = storeName;
            }

            public Long getCateId() {
                return cateId;
            }

            public void setCateId(Long cateId) {
                this.cateId = cateId;
            }

            public BigDecimal getPrice() {
                return price;
            }

            public void setPrice(BigDecimal price) {
                this.price = price;
            }


            public String getSku() {
                return sku;
            }

            public void setSku(String sku) {
                this.sku = sku;
            }

            public Integer getCount() {
                return count;
            }

            public void setCount(Integer count) {
                this.count = count;
            }

        }
    }
}