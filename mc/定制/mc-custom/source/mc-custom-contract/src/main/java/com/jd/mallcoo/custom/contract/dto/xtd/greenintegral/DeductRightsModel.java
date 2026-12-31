package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

/**
 * @author liuxiaoqing45
 * @date 2022-10-17
 */
public class DeductRightsModel {
    /**
     * 抵扣字段
     */
    public String OrderRecord ;
    /**
     * 核销结果
     */
    public Boolean IsSuc ;
    /**
     * 核销信息，比如出错信息
     */
    public String Msg ;
    /**
     * 核销编号 非必填 规则提供核销编号，用以回滚
     */
    public String RightsID ;
    /**
     * 扩展字段
     */
    public String ExtendFields ;
    /**
     *  核销结果(状态码,比IsSuc有效) 0:失败 1:成功 2:超时
     */
    public int DeductStates ;
}
