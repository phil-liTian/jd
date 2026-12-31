package com.jd.mallcoo.custom.contract.request.tgl.vic;


import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;


public class CreateVicReservationRecordRequest extends BaseMallIDRequest {
    /**
     * 用户ID
     */
    private Long userId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 预约人数
     */
    private Integer personCount;

    /**
     * 桌台ID
     */
    private String tableId;

    /**
     * 桌台名称
     */
    private String tableName;

    /**
     * 券码
     */
    private String vCode;

    @ApiModelProperty(value = "操作人ID", example = "1212")
    private Long operatorId;

    @ApiModelProperty(value = "操作人名称", example = "zhangsan")
    private String operatorName;


    /**
     * 点餐商户ID
     */
    private long operatorShopID;

    /**
     * 点餐商户名称
     */
    private String operatorShopName;

    public long getOperatorShopID() {
        return operatorShopID;
    }

    public void setOperatorShopID(long operatorShopID) {
        this.operatorShopID = operatorShopID;
    }

    public String getOperatorShopName() {
        return operatorShopName;
    }

    public void setOperatorShopName(String operatorShopName) {
        this.operatorShopName = operatorShopName;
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

    public Integer getPersonCount() {
        return personCount;
    }

    public void setPersonCount(Integer personCount) {
        this.personCount = personCount;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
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
}
