package com.jd.mallcoo.open.api.web.client.content.response;

import lombok.Data;

import java.util.Date;
import java.util.List;

/**
 * 销售数据
 */
@Data
public class SalesData {
    private Long id;
    private Date incomeDate;
    private Double incomeAmount;
    private Integer incomeCount;
    private Long cashTypeID;
    private String cashType;
    private Long shopID;
    private String shopName;
    private List<String> photos;
    private Integer status;
    private Integer approveStatus;
    private Long creatorID;
    private String creator;
    private Date createTime;
    private Date approveTime;
    private Long approverID;
    private String approver;
    private String reason;
    private String remark;
    private Long updatorID;
    private String updator;
    private Date updateTime;
}