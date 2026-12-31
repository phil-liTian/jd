package com.jd.mallcoo.sms.center.host.service;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-01-23
 */
public class SmsBalanceNoticeModel {
    /// <summary>
    /// 主键
    /// </summary>
    public long ID ;
    /// <summary>
    /// 提醒人姓名
    /// </summary>
    public String NoticeUserName ;
    /// <summary>
    /// 提醒人邮箱
    /// </summary>
    public String NoticeUserEmail ;
    /// <summary>
    /// 
    /// </summary>
    public List<NoticeMallModel> NoticeMalls ;
    /// <summary>
    /// 创建人
    /// </summary>
    public String Creator ;
    /// <summary>
    /// 创建时间
    /// </summary>
    public String CreateTime ;
    /// <summary>
    /// 修改人
    /// </summary>
    public String Updator ;
    /// <summary>
    ///修改时间 
    /// </summary>
    public String UpdateTime ;

    public Integer Status ;

    public static class NoticeMallModel{

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID ;
        /// <summary>
        /// 商场名称
        /// </summary>
        public String MallName ;
    }

    public static class NoticeMallModelV2{

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId ;
        /// <summary>
        /// 商场名称
        /// </summary>
        public String MallName ;
    }
}
