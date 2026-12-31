package com.jd.mallcoo.synccore.model.mp.spmall;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.synccore.model.base.BaseMongoDataNoticeRequest;
import com.jd.mallcoo.synccore.model.base.Mp_TelPhone;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商场表变更通知入参
 *
 * @author wangchongfei
 * @date 2021/7/20 16:07
 */
@Document(collection = "Mall")
public class MallRequest extends BaseMongoDataNoticeRequest {

    /**
     * 商户ID
     */
    private long id;

    /**
     * 集团ID
     */
    private Long GroupID;

    /**
     * 商场类型（1.正式，2.测试）
     */
    private Integer MallType;

    /**
     * 会员池ID
     */
    private Long MemberPoolID;

    /**
     * 积分池ID
     */
    private Long BonusPoolID;

    /**
     *项目名称
     */
    private String Name;

    /**
     *项目英文名称
     */
    private String ENName;

    /**
     *省ID
     */
    private Long ProvinceID;

    /**
     *省
     */
    private String Province;

    /**
     *市ID
     */
    private Long CityID;

    /**
     *市
     */
    private String City;

    /**
     *区ID
     */
    private Long DistrictID;

    /**
     *区
     */
    private String District;


    /**
     *地址
     */
    private String Address;

    /**
     *联系电话
     */
    private String Telphone;

    /**
     *logo
     */
    private String Logo;

    /**
     *简介
     */
    private String Desc;

    /**
     * 状态
     */
    private Integer Status;

    /**
     * 修改人
     */
    private String Updator;

    /**
     * 修改人ID
     */
    private Long UpdatorID;

    /**
     * 修改时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss.SSS")
    private LocalDateTime UpdateTime;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Long getGroupID() {
        return GroupID;
    }

    public void setGroupID(Long groupID) {
        GroupID = groupID;
    }

    public Integer getMallType() {
        return MallType;
    }

    public void setMallType(Integer mallType) {
        MallType = mallType;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public Long getMemberPoolID() {
        return MemberPoolID;
    }

    public void setMemberPoolID(Long memberPoolID) {
        MemberPoolID = memberPoolID;
    }

    public Long getBonusPoolID() {
        return BonusPoolID;
    }

    public void setBonusPoolID(Long bonusPoolID) {
        BonusPoolID = bonusPoolID;
    }

    public String getENName() {
        return ENName;
    }

    public void setENName(String ENName) {
        this.ENName = ENName;
    }

    public Long getProvinceID() {
        return ProvinceID;
    }

    public void setProvinceID(Long provinceID) {
        ProvinceID = provinceID;
    }

    public String getProvince() {
        return Province;
    }

    public void setProvince(String province) {
        Province = province;
    }

    public Long getCityID() {
        return CityID;
    }

    public void setCityID(Long cityID) {
        CityID = cityID;
    }

    public String getCity() {
        return City;
    }

    public void setCity(String city) {
        City = city;
    }

    public Long getDistrictID() {
        return DistrictID;
    }

    public void setDistrictID(Long districtID) {
        DistrictID = districtID;
    }

    public String getDistrict() {
        return District;
    }

    public void setDistrict(String district) {
        District = district;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        Address = address;
    }

    public String getTelphone() {
        return Telphone;
    }

    public void setTelphone(String telphone) {
        Telphone = telphone;
    }

    public String getLogo() {
        return Logo;
    }

    public void setLogo(String logo) {
        Logo = logo;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public Integer getStatus() {
        return Status;
    }

    public void setStatus(Integer status) {
        Status = status;
    }

    public String getUpdator() {
        return Updator;
    }

    public void setUpdator(String updator) {
        Updator = updator;
    }

    public Long getUpdatorID() {
        return UpdatorID;
    }

    public void setUpdatorID(Long updatorID) {
        UpdatorID = updatorID;
    }

    public LocalDateTime getUpdateTime() {
        return UpdateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        UpdateTime = updateTime;
    }
}
