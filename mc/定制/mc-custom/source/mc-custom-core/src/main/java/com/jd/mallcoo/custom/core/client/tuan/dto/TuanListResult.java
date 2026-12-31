package com.jd.mallcoo.custom.core.client.tuan.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
public class TuanListResult {

    /**
     * 团购列表
     */
    public List<TuanResultModel> Tuans ;
    /**
     * 记录条数
     */
    public long Count;

    public static  class  TuanResultModel{
        /**
         * 记录创建时间
         */
        //public LocalDateTime CreateTime;
        /**
         * 记录创建人ID
          */
        public long CreateID;
        /**
         * 创建人
          */
        public String Creator;
        ///**
        // * 最后一次修改时间
        //  */
        //public LocalDateTime UpdateTime;
        /**
         *  修改人ID
         */
        public Long UpdateID;
        /**
         * 修改人
         */
        public String Updator;

        /**
         *  已购买人数
         */
        public Integer Saled ;
        //
        // 摘要:
        //     限购
        public Integer BuyLimit ;
        //
        // 摘要:
        //     起购数量
        public Integer BuyMinLimit ;
        //
        // 摘要:
        //     需要会员卡才可购买
        public Boolean NeedMallCard ;
        //
        // 摘要:
        //     团购详情
        public String TuanDetail;
        //
        // 摘要:
        //     团购须知
        public String TuanReadme ;
        // 摘要:
        //     团购购买等级
        public Long[] MallCardIDs ;
        //
        // 摘要:
        //     团购URL
        public String TuanUrl;
        //
        // 摘要:
        //     最小抵现积分
        public Long MinDeductScore ;
        //
        // 摘要:
        //     是否支持积分抵扣
        public Boolean IsAllowScoreDeduct ;
        //
        // 摘要:
        //     最多使用积分
        public Long MaxDeductScore ;
        //
        // 摘要:
        //     是否支持退款
        public Boolean Refundable ;
        // 摘要:
        //     团购价需支付金额
        public Double TuanPayAmount ;
        //
        // 摘要:
        //     拼团价需支付金额
        public Double GroupPayAmount ;
        //
        // 摘要:
        //     团购价需支付积分
        public long TuanPayScore ;
        //
        // 摘要:
        //     拼团价需支付积分
        public long GroupPayScore ;
        //
        // 摘要:
        //     拼主价需支付金额
        public Double GroupMasterPayAmount ;
        //
        // 摘要:
        //     是否支持动态抵扣积分
        public Boolean IsAllowDynamicDeduct ;
        //
        // 摘要:
        //     是否在列表展示
        public Boolean Showable ;
        //
        // 摘要:
        //     上下架状态[1|上架，0|下架]
        public Integer ShelfStatus;
        //
        // 摘要:
        //     大图
        public String BigImage ;
        //
        // 摘要:
        //     团购ID
        public Long ID ;
        //
        // 摘要:
        //     MallID
        public Long MallId ;
        //
        // 摘要:
        //     名称
        public String Name ;
        //
        // 摘要:
        //     类型
        public Integer Type ;
        //
        // 摘要:
        //     分类Id
        public Long CategoryId ;
        //
        // 摘要:
        //     市场价
        public Double MarketPrice ;
        //
        // 摘要:
        //     团购价
        public Double Price ;
        //
        // 摘要:
        //     拼团价
        public Double GroupPrice ;
        //
        // 摘要:
        //     拼主价
        public Double GroupMasterPrice ;
        //
        // 摘要:
        //     库存
        public Integer Stock ;
        //
        // 摘要:
        //     有效开始时间
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        public LocalDateTime BeginTime ;
        //
        // 摘要:
        //     有效结束时间
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        public LocalDateTime EndTime ;
        //
        // 摘要:
        //     展示开始时间
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        public LocalDateTime ShowBeginTime ;
        //
        // 摘要:
        //     展示结束时间
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
        public LocalDateTime ShowEndTime ;
        //
        // 摘要:
        //     排序权重
        public Integer Weight ;
        //
        // 摘要:
        //     状态
        public Integer Status ;
        //
        // 摘要:
        //     拼主价需支付积分
        public Long GroupMasterPayScore ;
        //
        // 摘要:
        //     小图
        public String SmallImage ;
        //
        // 摘要:
        //     是否兼容全积分支付，用于兼容老版本积分支付
        public Boolean IsCompatFullScore ;
    }
}
