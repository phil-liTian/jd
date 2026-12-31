package com.jd.mallcoo.custom.core.client.coupon.dto;

import org.apache.kafka.common.protocol.types.Field;
import org.springframework.data.mongodb.core.aggregation.ArrayOperators;

import java.util.List;

public class GetRulesModel {

    //
    // 摘要:
    //     实体集合
    public List<GetRules_Out> GetRulesList;

    //
    // 摘要:
    //     符合当前查询条件的总条数
    public long Count;


     public static class GetRules_Out{
         //
         // 摘要:
         //     卡券模板ID【券中心】
         public long ID;

         //
         // 摘要:
         //     券平台的券模板ID，由券模块提供
         public long PlatformID;

         //
         // 摘要:
         //     券平台名称，如“猫酷券”
         public String PlatformName;

         //
         // 摘要:
         //     卡券模板编号(券中心)
         public String RuleNo;

         //
         // 摘要:
         //     卡券模板编号(各券平台自己的编号)
         public String PlatformRuleNo;

         //
         // 摘要:
         //     商场ID
         public long MallID;

         //
         // 摘要:
         //     券名称(标题)
         public String Name;

         //
         // 摘要:
         //     副标题
         public String Subtitle;

         //
         // 摘要:
         //     卡券类型
         public Integer Type;

         //
         // 摘要:
         //     类型名称
         public String TypeName;

         //
         // 摘要:
         //     单张成本[元]
         public double SingleCosts;

         //
         // 摘要:
         //     单张补贴【元】
         public double Subsidy;

         //
         // 摘要:
         //     减免金额【代金券专用】
         public Double ReduceMoney;

         //
         // 摘要:
         //     抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
         public Double Deductible;

         //
         // 摘要:
         //     折扣额度【折扣券专用】
         public Double DiscountAmount;

         //
         // 摘要:
         //     核销方（1:不用核销 2：商场 3：商家）
         public Integer Verification;

         //
         // 摘要:
         //     如果核销放是商家，此处存储商家ID集合
         public List<Long> ShopIDList;

         //
         // 摘要:
         //     如果核销放是商家，此处存储商家名称集合
         public String ShopNameList;

         //
         // 摘要:
         //     有效期（拼接后的描述）
         public String YXQ;

         //
         // 摘要:
         //     库存总数(大于等于0)
         public int StoreCount;

         //
         // 摘要:
         //     剩余库存
         public int StoreOverCount;

         //
         // 摘要:
         //     是否第三方券
         public boolean IsThirdVCode;

         //
         // 摘要:
         //     是否开启口令核销
         public boolean IsPwdForVerify;

         //
         // 摘要:
         //     商场或商家名称
         public String MallOrShopName;

         //
         // 摘要:
         //     适用商场集合
         public List<JoinMall> JoinMallList;

         //
         // 摘要:
         //     参与商家集合（核销商户）
         public List<JoinShop> JoinShopList;

         //
         // 摘要:
         //     抵用金额(元)
         public double InsteadMoney;

         //
         // 摘要:
         //     抵消时常(分钟)
         public long InsteadTime;

         //
         // 摘要:
         //     最后修改人名称
         public String UpdateName;

         //
         // 摘要:
         //     最后修改时间
         public String UpdateTime;

         //
         // 摘要:
         //     券模板有效期类别
         public Integer IndateType;

         //
         // 摘要:
         //     券模板有效期开始时间【仅当 IndateType = 2 时有值】
         public String FixedDateBegin;

         //
         // 摘要:
         //     券模板有效期结束时间【仅当 IndateType = 2 时有值】
         public String FixedDateEnd;

         //
         // 摘要:
         //     集团ID【集团券有值】
         public long GroupID;

         //
         // 摘要:
         //     集团券模板ID【仅集团券模板分配到商场去的此列有值】
         public long GroupRuleID;

         //
         // 摘要:
         //     集团券模板编号【仅集团券模板分配到商场去的此列有值】
         public String GroupRuleNo;

         //
         // 摘要:
         //     券所属层级
         public Integer LevelType;

         //
         // 摘要:
         //     券层级创建类别
         public Integer CreateLevelType;

         //
         // 摘要:
         //     商户ID（商户券有值）
         public long ShopID;

         public String CreateTime;

     }


    /**
     * 适用商场
     */
    public static class JoinMall {
        /**
         * 商场ID
         */
        public Long ID;
        /**
         * 商场名称
         */
        public String Name;
        /**
         * 商场Logo
         */
        public String Logo;

    }

    /**
     * 核销商家
     */
    public static class JoinShop {

        /**
         * 商场ID（商家对应的商场ID）
         */
        public Long MallID;
        /**
         * 商家ID
         */
        public Long ID;
        /**
         * 商家名称
         */
        public String Name;
        /**
         * 商家Logo
         */
        public String Logo;
        /**
         * 补差比例（例：75%在此处值为 75.0）
         */
        public Double CompenScale;
    }
}
