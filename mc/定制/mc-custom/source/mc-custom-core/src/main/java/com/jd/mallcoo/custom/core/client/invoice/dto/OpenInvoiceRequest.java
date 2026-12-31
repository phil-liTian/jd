package com.jd.mallcoo.custom.core.client.invoice.dto;

import org.apache.kafka.common.protocol.types.Field.Str;

public class OpenInvoiceRequest {
        

        public OpenInvoiceRequest(long mallID, long uID, String invoiceOrderNo, int invoiceType,
                        TaxInfoModel purchaser) {
                MallID = mallID;
                UID = uID;
                InvoiceOrderNo = invoiceOrderNo;
                InvoiceType = invoiceType;
                Purchaser = purchaser;
        }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID ;

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID ;

        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public String InvoiceOrderNo ;
        /// <summary>
        /// 发票类型
        /// </summary>
        public int InvoiceType ;

        /// <summary>
        /// 购方纳税人信息
        /// </summary>
        public TaxInfoModel Purchaser ;

}
