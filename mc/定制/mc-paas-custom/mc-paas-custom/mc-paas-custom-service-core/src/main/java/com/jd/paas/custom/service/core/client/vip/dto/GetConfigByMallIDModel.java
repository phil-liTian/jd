package com.jd.paas.custom.service.core.client.vip.dto;

public class GetConfigByMallIDModel {
    //
    // 摘要:
    //     项目是否可使用付费会员应用（true：可使用，false：不能使用）
    public boolean IsGranted;

    //
    // 摘要:
    //     项目配置的付费会员名称
    public String Name;

    //
    // 摘要:
    //     购买协议显示名称
    public String AgreementName;

    //
    // 摘要:
    //     付费会员简称
    public String ShortName;

    //
    // 摘要:
    //     付费会员标签图片URL
    public String LableUrl;

    //
    // 摘要:
    //     付费会员卡级信息List
//    public List<CardLevel> CardLevelList;
}
