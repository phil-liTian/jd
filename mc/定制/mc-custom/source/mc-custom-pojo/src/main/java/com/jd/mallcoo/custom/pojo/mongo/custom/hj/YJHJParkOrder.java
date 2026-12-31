package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @Author penghaiqing3
 * @Date 2025/1/14 16:59
 * @Desc TODO
 */
@Document(collection = "YJHJParkOrder")
public class YJHJParkOrder  {
    /**
     * 主键
     */
    @Id
    @AutoIncKey(db = DBConsts.SP_CUSTOMV2, sequenceTable = "_Sequence")
    private long id;

    @Field("MallID")
    public Long mallid;

    @Field("BillCode")
    public String BillCode;

    @Field("InvoiceStatus")
    public Integer InvoiceStatus;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public String getBillCode() {
        return BillCode;
    }

    public void setBillCode(String billCode) {
        BillCode = billCode;
    }

    public Integer getInvoiceStatus() {
        return InvoiceStatus;
    }

    public void setInvoiceStatus(Integer invoiceStatus) {
        InvoiceStatus = invoiceStatus;
    }
}
