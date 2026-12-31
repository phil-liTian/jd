package com.jd.mallcoo.custom.core.client.invoice.dto;

import java.time.LocalDateTime;
import java.util.List;

public class CreateInvoiceOrderRequest {
    public CreateInvoiceOrderRequest(){
        
    }
    public CreateInvoiceOrderRequest(long mallID, long uID, int businessType, int orderNum, int invoiceAmount,
            List<BusinessOrderModel> orderList, List<InvoiceProjectModel> projectList, String returnUrl,String businessOrderNo,int expireMinutes,LocalDateTime orderTime) {
        MallID = mallID;
        UID = uID;
        BusinessType = businessType;
        OrderNum = orderNum;
        InvoiceAmount = invoiceAmount;
        OrderList = orderList;
        ProjectList = projectList;
        ReturnUrl = returnUrl;
        BusinessOrderNo=businessOrderNo;
        ExpireMinutes=expireMinutes;
        OrderTime=orderTime;
    }

    /**
     * 商场ID
     * 
     */
    public long MallID;

    /**
     * 用户ID
     * 
     */
    public long UID;

    /**
     * 开票业务
     * 1：停车场
     * 2：积分商城
     * 3：商户购券
     * 4：颐堤港月租车
     */
    public int BusinessType;

    /**
     * 开票业务单号
     * 
     */
    public String BusinessOrderNo;

    /**
     * 合并开票的订单数
     * 
     */
    public int OrderNum;

    /**
     * 合计发票金额(分)
     * 
     */
    public int InvoiceAmount;

    /**
     * 业务编号
     * 
     */
    public String Busnumber;

    /**
     * 合并单据信息
     * 
     */
    public List<BusinessOrderModel> OrderList;

    /**
     * 开票项目
     * 
     */
    public List<InvoiceProjectModel> ProjectList;

    /**
     * 返回地址
     * 
     */
    public String ReturnUrl;

    /**
     * 超时时间(分钟)
     * 
     */
    public int ExpireMinutes;

    /**
     * 订单时间（最早：合并开票时间选择最早的的一笔订单时间，没有填写的情况下默认当前时间）
     * 
     */
    public LocalDateTime OrderTime;

    /**
     * 订单结束时间
     *
     */
    public LocalDateTime OrderEndTime;

    /**
     * RefID
     * 
     */
    public String RefID;

    /**
     * 备用字段
     * 
     */
    public String Other;

    /**
     * 使用发票中心开票商品配置
     */
    public boolean UseIncoiceCenterGoodsConfig = false;
}
