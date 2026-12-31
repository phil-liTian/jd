package com.jd.mallcoo.custom.core.client.user.dto;

/**
 * @author liuxiaoqing45
 * @date 2022-03-14
 */
public class ModifyVipBonusRevokeModel {
    /**
     * 可用积分
      */   
    public double Bonus ;
    /**
     * 变更积分
      */   
    public double GetBonus ;
    /**
     *   会员ID
      */  
    public long MallCardID ;
    /**
     *  会员卡号
      */   
    public String CardNo ;
    /**
     *  外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
     */
    public String MallCardRefID ;
    /**
     * 手机号
      */   
    public String Mobile ;
    /**
     *   回滚积分类型
      */ 
    public Integer RollBackBonusAction ;
    /**
     *  会员卡当前卡等级ID(积分前会员等级)
      */  
    public long CardTypeID ;
}
