package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.json.LenientLongListDeserializer;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;

import java.time.LocalDateTime;
import java.util.List;

public class MQOpenOrBindingMallCardModel implements ICustomValidate {

    /**
     * 性别
     * 0：未知，1：男，2：女
     */
    public Integer Gender;
    public String IDNum;
    public String Birthday;
    public String Address;
    public String Business;
    public String XingYUNCardNO;
    public long CreatorID;
    public String Creator;
    public String Updator;
    public String CreateTime;
    public String UpdateTime;
    public int Status;
    /**
     * 用户开卡来源
     * Android|1
     * IOS|2
     * 网站|3
     * 商家设备|4
     * 微信|5
     * Portal|6
     * 支付宝|7
     * 车场成万定制|8
     * 平安付|9
     * 点评|10
     * 微信小程序|11
     * 微信会员卡|12
     * 美味|13
     * 及刻快应用|14
     * 淘宝|15
     * 招商银行|16
     * 管理后台|17
     * Pos|18
     * 智慧大屏|19
     * 智慧大屏至移动端|20
     * 支付宝小程序|21
     * 云闪付|22
     * 抖店|23
     * 抖音小程序|24
     * 美团|25
     * 大众点评|26
     * 支付宝NFC|27
     * 抖音来客|28
     * 京东|29
     */
    public Integer DataSource;
    public Boolean IsActive;
    public long InvitedUID;
    public long UpdatorID;
    public String SyncTime;
    public Boolean IsBindUser;
    public int AuthStatus;
    public long ID;
    public long ProjectType;
    public long MallID;
    public long UID;
    public long CardTypeID;
    public String CardTitle;
    public int CardLevel;
    public String CardNo;
    public double CacheBonus;
    public double Bonus;
    public double TotalBonus;
    public double TotalConsume;
    //
    // 摘要:
    //     开卡时间 如果为null则返回SyncTime，如果都为null，则返回当前时间
    public String ApplyTime;
    public String Mobile;
    public String RefID;
    public Boolean IsFromThird;
    //
    // 摘要:
    //     是否绑卡
    public Boolean IsBindCard;
    //
    // 摘要:
    //     业务来源ID{开放平台：1}
    public int BusinessSourceID;
    //
    // 摘要:
    //     业务来源自定义数据
    public String BusinessSourceData;

    public Boolean IsFirstCard;
    public int SourceMallID;
    public String SourceMallName;
    //
    // 摘要:
    //     可用商场集合【扩展字段，非 MQ 原生字段】
    //     由 MQ 订阅平台在推送消息体中额外配置（如 [10228]），用于定制功能判定当前消息所属商场是否在可用范围内；
    //     未配置（null/空）表示不做商场限制。
    //     兼容平台只能填字符串的情形："[10228]"、"10228"、"10228,10229" 均可正确解析，见 LenientLongListDeserializer。
    @JsonDeserialize(using = LenientLongListDeserializer.class)
    public List<Long> MallList;


    public Integer getGender() {
        return Gender;
    }

    public void setGender(Integer gender) {
        Gender = gender;
    }

    public String getIDNum() {
        return IDNum;
    }

    public void setIDNum(String IDNum) {
        this.IDNum = IDNum;
    }

    public String getBirthday() {
        return Birthday;
    }

    public void setBirthday(String birthday) {
        Birthday = birthday;
    }

    public String getAddress() {
        return Address;
    }

    public void setAddress(String address) {
        Address = address;
    }

    public String getBusiness() {
        return Business;
    }

    public void setBusiness(String business) {
        Business = business;
    }

    public String getXingYUNCardNO() {
        return XingYUNCardNO;
    }

    public void setXingYUNCardNO(String xingYUNCardNO) {
        XingYUNCardNO = xingYUNCardNO;
    }

    public long getCreatorID() {
        return CreatorID;
    }

    public void setCreatorID(long creatorID) {
        CreatorID = creatorID;
    }

    public String getCreator() {
        return Creator;
    }

    public void setCreator(String creator) {
        Creator = creator;
    }

    public String getUpdator() {
        return Updator;
    }

    public void setUpdator(String updator) {
        Updator = updator;
    }

    public String getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(String createTime) {
        CreateTime = createTime;
    }
    public LocalDateTime getTime_CreateTime(){
        return DateTimeUtil.getLocalDateTimeFromStr(CreateTime.replace("T"," ").replace("+08:00","").replaceAll("\\.\\d+",""),null);
    }

    public String getUpdateTime() {
        return UpdateTime;
    }

    public void setUpdateTime(String updateTime) {
        UpdateTime = updateTime;
    }

    public int getStatus() {
        return Status;
    }

    public void setStatus(int status) {
        Status = status;
    }

    public Integer getDataSource() {
        return DataSource;
    }

    public void setDataSource(Integer dataSource) {
        DataSource = dataSource;
    }

    public Boolean getActive() {
        return IsActive;
    }

    public void setActive(Boolean active) {
        IsActive = active;
    }

    public long getInvitedUID() {
        return InvitedUID;
    }

    public void setInvitedUID(long invitedUID) {
        InvitedUID = invitedUID;
    }

    public long getUpdatorID() {
        return UpdatorID;
    }

    public void setUpdatorID(long updatorID) {
        UpdatorID = updatorID;
    }

    public String getSyncTime() {
        return SyncTime;
    }

    public void setSyncTime(String syncTime) {
        SyncTime = syncTime;
    }

    public Boolean getBindUser() {
        return IsBindUser;
    }

    public void setBindUser(Boolean bindUser) {
        IsBindUser = bindUser;
    }

    public int getAuthStatus() {
        return AuthStatus;
    }

    public void setAuthStatus(int authStatus) {
        AuthStatus = authStatus;
    }

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public long getProjectType() {
        return ProjectType;
    }

    public void setProjectType(long projectType) {
        ProjectType = projectType;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getUID() {
        return UID;
    }

    public void setUID(long UID) {
        this.UID = UID;
    }

    public long getCardTypeID() {
        return CardTypeID;
    }

    public void setCardTypeID(long cardTypeID) {
        CardTypeID = cardTypeID;
    }

    public String getCardTitle() {
        return CardTitle;
    }

    public void setCardTitle(String cardTitle) {
        CardTitle = cardTitle;
    }

    public int getCardLevel() {
        return CardLevel;
    }

    public void setCardLevel(int cardLevel) {
        CardLevel = cardLevel;
    }

    public String getCardNo() {
        return CardNo;
    }

    public void setCardNo(String cardNo) {
        CardNo = cardNo;
    }

    public double getCacheBonus() {
        return CacheBonus;
    }

    public void setCacheBonus(double cacheBonus) {
        CacheBonus = cacheBonus;
    }

    public double getBonus() {
        return Bonus;
    }

    public void setBonus(double bonus) {
        Bonus = bonus;
    }

    public double getTotalBonus() {
        return TotalBonus;
    }

    public void setTotalBonus(double totalBonus) {
        TotalBonus = totalBonus;
    }

    public double getTotalConsume() {
        return TotalConsume;
    }

    public void setTotalConsume(double totalConsume) {
        TotalConsume = totalConsume;
    }

    public String getApplyTime() {
        return ApplyTime;
    }

    public void setApplyTime(String applyTime) {
        ApplyTime = applyTime;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public String getRefID() {
        return RefID;
    }

    public void setRefID(String refID) {
        RefID = refID;
    }

    public Boolean getFromThird() {
        return IsFromThird;
    }

    public void setFromThird(Boolean fromThird) {
        IsFromThird = fromThird;
    }

    public Boolean getBindCard() {
        return IsBindCard;
    }

    public void setBindCard(Boolean bindCard) {
        IsBindCard = bindCard;
    }

    public int getBusinessSourceID() {
        return BusinessSourceID;
    }

    public void setBusinessSourceID(int businessSourceID) {
        BusinessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return BusinessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        BusinessSourceData = businessSourceData;
    }

    public Boolean getFirstCard() {
        return IsFirstCard;
    }

    public void setFirstCard(Boolean firstCard) {
        IsFirstCard = firstCard;
    }

    public int getSourceMallID() {
        return SourceMallID;
    }

    public void setSourceMallID(int sourceMallID) {
        SourceMallID = sourceMallID;
    }

    public String getSourceMallName() {
        return SourceMallName;
    }

    public void setSourceMallName(String sourceMallName) {
        SourceMallName = sourceMallName;
    }

    public List<Long> getMallList() {
        return MallList;
    }

    @JsonDeserialize(using = LenientLongListDeserializer.class)
    public void setMallList(List<Long> mallList) {
        MallList = mallList;
    }

    @Override
    public String validate() {
        return null;
    }

    public static class ShopExcitationExtData {
        private Long taskId;
        private Long userId;

        public Long getTaskId() {
            return taskId;
        }

        public void setTaskId(Long taskId) {
            this.taskId = taskId;
        }

        public Long getUserId() {
            return userId;
        }

        public void setUserId(Long userId) {
            this.userId = userId;
        }
    }
}
