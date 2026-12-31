package com.jd.mallcoo.mp.common.enums.basic;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 基础数据字典对应
 */
public enum BasicDataType implements CommonEnum {
    Area(1, "区域"),
    Todo(2, "待处理事项"),
    Bzlog(3, "业务日志"),
    NewsType(4, "公告类型"),
    PublishPlatform(5, "发布平台"),
    OrganizationType(6, "主体类型"),
    ValidTimeType(7, "营业期限类型"),
    IdentificationType(8, "证件类型"),
    BankAccountType(9, "进账账户类型"),
    BankType(10, "银行类型"),
    BankInfoType(11, "开户行信息"),
    UrbanArea(12, "城市片区"),
    ProjectLevel1(13, "项目所属能级1"),
    ProjectLevel2(14, "项目所属能级2"),
    LotteryType(15, "抽奖活动类型");
    
    private final int code;
    private final String desc;
    
    BasicDataType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
    
    @Override
    public int getCode() {
        return code;
    }
    
    @Override
    public String getDesc() {
        return desc;
    }
}
