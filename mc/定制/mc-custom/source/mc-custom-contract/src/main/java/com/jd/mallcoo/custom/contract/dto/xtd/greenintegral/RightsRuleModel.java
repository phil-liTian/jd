package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-10-14
 */
public class RightsRuleModel {

    /**
     * 是否使用智能选择 true=是，false=不是,搭配IntellegentType\IntellegentParams值
     */
    public boolean IsIntellegent;
    /**
     *  0元限制传入的参数,配合ZeroType使用
     */
    public String ZeroParams;
    /**
     * 0元限制策略
     */
    public int ZeroType;
    /**
     *    是否使用0元限制，true=生效，false=不生效 配合ZeroType、ZeroParams使用 逻辑要点 ：
     *    1. 将所有优惠项倒序排列
     *    2. 移除超过上限的优惠项
     *    3. 筛选出所有超过实付金额的优惠项，排除最后一档，后移除这些优惠项
     */
    public boolean IsZeroLimit;
    /**
     * 优惠规则类型，默认0， 0表示优惠，1表示计费，2表示资格
     */
    public int DiscountType;
    /**
     *  需要多个优惠 为0不限制 （影院：场次券可能需要2张才能抵扣）
     */
    public int NeedMany;
    /**
     * 是否选中 ----更改为智选项，与原字段合用 edit by wulefu 2020-01-07
     */
    public boolean Checked;
    /**
     * 1=选择第一个优惠项 2=倒序单选列表优选 3=列表多选贪婪算法优选
     */
    public int IntellegentType;
    /**
     * 优惠细项列表
     */
    public List<RightsModel> RightsList;
    /**
     * 优惠展示类型 必填 勾选、列表单选、列表多选 0=勾选，1=列表单选，2=列表多选
     */
    public int ShowType;
    /**
     *  优惠规则使用状态 必填 当前用户可用or不可用，不可用时该优惠规则不可选 true为可用
     */
    public boolean Status;
    /**
     *   优惠规则展示状态 必填 当前用户该优惠规则展示or不展示，不展示时不显示该优惠规则 ,true为展示
     */
    public boolean IsShow;
    /**
     * 优惠规则列表提示 非必填 有列表弹窗时有效，在缴费订单列表中显示
     */
    public String ListTips;
    /**
     *  优惠规则弹窗提示 非必填 有列表弹窗时有效，展示提示语
     */
    public String PanelTips;
    /**
     * 优惠规则名称 必填 优惠规则的总体名称（如停车券、积分抵扣）
     */
    public String RuleName;
    /**
     * 优惠规则类型，（商场优惠：0，商户优惠：1）
     */
    public int RuleShowType;
    /**
     * 多选数量上限 非必填、列表多选时有效 最多多选的数量上限 0=为不限制
     */
    public int SelectedMaxCount;
    /**
     * 搭配IntellegentType使用，传递相应的参数给算法
     */
    public String IntellegentParams;

    public static  class  RightsModel{
        /**
         * 优惠规则类型，（商场优惠：0，商户优惠：1）
         */
        public int RuleShowType ;
        //
        // 摘要:
        //     订单记录字段
        public String OrderRecord ;
        //
        // 摘要:
        //     优惠项编号 非必填 该规则下具体优惠项唯一id，核销时使用
        public String RightsID ;
        //
        // 摘要:
        //     优惠项名称 必填 优惠项名称如（300积分抵扣xx元）； 缴费、快照页、详情页 优惠名称（如：商场补贴）；
        public String RightsName ;
        //
        // 摘要:
        //     优惠类型 必填 金额、时长 0=金额，1=时长 (影院：2=兑换券)
        public int RightsType ;
        //
        // 摘要:
        //     优惠时长 必填 金额时长至少二选一 金额单位分
        public int Amount ;
        //
        // 摘要:
        //     补差金额
        public int AllowanceAmount ;
        //
        // 摘要:
        //     优惠金额 必填 金额时长至少二选一 时长单位分钟
        public int Minutes ;
        //
        // 摘要:
        //     选项 智选
        public boolean IsIntellegent ;
    }
}
