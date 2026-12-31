package com.jd.mallcoo.custom.pojo.mongo.custom.shangjia;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.annotation.Transient;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;
import java.util.Objects;

@Document(collection = "SJPhotoPointConfig")
public class SJPhotoPointConfig extends BaseMallIdEntity {
    @Field(value = "ShopId")
    private Long shopId;
    @Field(value = "ShopName")
    private String shopName;
    @Field(value = "SmallTicket")
    private Boolean smallTicket;
    @Field(value = "SmallTicketLimt")
    private Integer smallTicketLimt;
    @Field(value = "Voucher")
    private Boolean voucher;
    @Field(value = "VoucherLimt")
    private Integer voucherLimt;
    @Field(value = "Other")
    private Boolean other;
    @Field(value = "OtherLimt")
    private Integer otherLimt;

    @Field(value = "Logs")
    private List<OperateLog>logs;
    @Transient
    private String changeLog;

    public String getChangeLog() {
        if(getId()==0){
            return  "创建配置";
        }
        if(StrUtil.isBlank(changeLog)){
            return null;
        }
        return changeLog;
    }

    public Integer getSmallTicketLimt() {
        return smallTicketLimt;
    }

    public void setSmallTicketLimt(Integer smallTicketLimt) {
        if(!Objects.equals(this.smallTicketLimt, smallTicketLimt)) {
            setChangeLog("小票上传数量修改为：" + smallTicketLimt);
        }
        this.smallTicketLimt = smallTicketLimt;
    }

    public Integer getVoucherLimt() {
        return voucherLimt;
    }

    public void setVoucherLimt(Integer voucherLimt) {
        if(!Objects.equals(this.voucherLimt, voucherLimt)) {
            setChangeLog("凭证上传数量修改为：" + voucherLimt);
        }
        this.voucherLimt = voucherLimt;
    }

    public Integer getOtherLimt() {
        return otherLimt;
    }

    public void setOtherLimt(Integer otherLimt) {
        if(!Objects.equals(this.otherLimt, otherLimt)) {
            setChangeLog("发票其他凭证上传数量修改为：" + otherLimt);
        }
        this.otherLimt = otherLimt;
    }

    public void setChangeLog(String changeLog) {
        if(changeLog!=null){
            this.changeLog += changeLog+";";
        }
    }
    public void clearChangeLog() {
        changeLog="";
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        if(!shopName.equals(this.shopName)){
            setChangeLog("商户修改为：" + shopName);
        }
        this.shopName = shopName;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Boolean getSmallTicket() {
        return smallTicket;
    }

    public void setSmallTicket(Boolean smallTicket) {
        if(!smallTicket.equals(this.smallTicket)){
            setChangeLog("小票修改为：" + (smallTicket ?"必传":"非必传"));
        }
        this.smallTicket = smallTicket;
    }

    public Boolean getVoucher() {
        return voucher;
    }

    public void setVoucher(Boolean voucher) {
        if(!voucher.equals(this.voucher)){
            setChangeLog("凭证修改为：" + (voucher ?"必传":"非必传"));
        }
        this.voucher = voucher;
    }

    public Boolean getOther() {
        return other;
    }

    public void setOther(Boolean other) {
        if(!other.equals(this.other)){
            setChangeLog("发票/其他凭证修改为：" + (other ?"必传":"非必传"));
        }
        this.other = other;
    }
}
