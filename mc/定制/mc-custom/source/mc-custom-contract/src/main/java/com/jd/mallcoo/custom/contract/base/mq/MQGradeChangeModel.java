package com.jd.mallcoo.custom.contract.base.mq;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import com.jdd.mallcoo.user.login.BaseRequest;

public class MQGradeChangeModel extends BaseRequest implements ICustomValidate {
        /// <summary>
        /// 事件ID
        /// </summary>
        public long EventID;
        /// <summary> 
        /// 商场ID 
        /// </summary> 
        public long MallID;
        /// <summary> 
        /// 用户ID 
        /// </summary> 
        public long UserID;
        /// <summary>
        /// 会员卡号
        /// </summary>
        public String CardNo;
        /// <summary>
        /// 升降级类型 0升级，1降级
        /// </summary>
        public int GradeType;

        /// <summary>
        /// 会员卡等级名称(调整后)
        /// </summary>
        public String TitleAfter;
        /// <summary>
        /// 会员卡等级ID（调整后）
        /// </summary>
        public long CardTypeAfterID;

        /// <summary>
        /// 会员卡等级名称（调整前）
        /// </summary>
        public String TitleBefore;
        /// <summary>
        /// 会员卡等级ID（调整前）
        /// </summary>
        public long CardTypeBeforeID;
        /// <summary>
        /// 升降级时间
        /// </summary>
        public String CreateTime;

        /// <summary>
        /// 变动备注
        /// </summary>
        public String Desc;
        /// <summary> 
        /// 升降级规则ID 
        /// </summary> 
        public Long GradeChangeRuleID;

        /// <summary> 
        /// 升降级变更类型
        //     自动升降级 | 1
        //     手工调整 | 2
        /// </summary>
        public Integer GradeChangeType;
        /// <summary>
        /// 等级变更记录ID
        /// </summary>
        public String GradeChangeID;

        @Override
        public String validate() {
                return null;
        }
}