package com.jd.mallcoo.open.api.web.model.sales;

import lombok.Data;

import java.util.Date;

/**
 * 销售数据模型
 */
@Data
public class SalesDataModel {
    /** 主键ID */
    private Long id;
    /** 营收日期 */
    private Date incomeDate;
    /** 营收金额 */
    private Double incomeAmount;
    /** 营收笔数 */
    private Integer incomeCount;
    /** 收款方式ID */
    private Long cashTypeID;
    /** 收款方式 */
    private String cashType;
    /** 商户ID */
    private Long shopID;
    /** 商户名称 */
    private String shopName;
    /** 照片 */
    private String photos;
    /** 状态 */
    private Integer status;
    /** 审批状态 */
    private Integer approveStatus;
    /** 创建人ID */
    private Long creatorID;
    /** 创建人 */
    private String creator;
    /** 创建时间 */
    private Date createTime;
    /** 审批时间 */
    private Date approveTime;
    /** 审批人ID */
    private Long approverID;
    /** 审批人 */
    private String approver;
    /** 原因 */
    private String reason;
    /** 备注 */
    private String remark;
    /** 更新人ID */
    private Long updatorID;
    /** 更新人 */
    private String updator;
    /** 更新时间 */
    private Date updateTime;
}
