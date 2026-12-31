package com.jd.mallcoo.custom.mp.contract.request.taikoo.vic;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * 太古汇VIC预约配置查询请求
 * <p>
 * 用于查询指定商场的VIC预约配置信息，包括免费预约次数、积分配置、
 * 预约时间设置、桌台配置等相关信息
 * </p>
 * 
 * @author penghaiqing3
 * @date 2025/10/10
 * @version 1.0
 */
public class VicReservationConfigQueryRequest extends BaseMallIDRequest {
    
    // 继承自BaseMallIDRequest的mallID字段已包含商场ID信息
    // 无需额外字段，直接使用父类的getMallID()方法获取商场ID
    
}