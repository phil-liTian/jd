package com.jd.mallcoo.custom.pojo.mongo.custom.unlicensed;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.index.CompoundIndex;
import org.springframework.data.mongodb.core.index.CompoundIndexes;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 虚拟车牌实体
 * 
 * @author mallcoo
 */
@Document(collection = "HL_Unlicensed_VirtualPlate")
//@CompoundIndexes({
//    @CompoundIndex(name = "userId_status_idx", def = "{'UserID': 1, 'Status': 1}"),
//    @CompoundIndex(name = "createTime_idx", def = "{'CreateTime': -1}")
//})
public class VirtualPlate extends BaseIDEntity {

    /**
     * 虚拟车牌号（唯一）
     */
    @Field("PlateNumber")
    private String plateNumber;

    /**
     * 关联用户ID
     */
    @Field("OpenID")
    private String openId;

    /**
     * 备注
     */
    @Field("Remark")
    private String remark;

    public String getPlateNumber() {
        return plateNumber;
    }

    public void setPlateNumber(String plateNumber) {
        this.plateNumber = plateNumber;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}