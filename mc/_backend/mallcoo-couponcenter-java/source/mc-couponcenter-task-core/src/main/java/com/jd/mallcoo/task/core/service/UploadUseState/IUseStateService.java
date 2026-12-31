package com.jd.mallcoo.task.core.service.UploadUseState;


import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.service.inner.contract.v1.taskz.model.UploadCardVoucherUseStatuModel;

/**
 * 券状态处理接口
 */
public interface IUseStateService {
    /**
     * 获取实例对应要处理的券状态
     * @return 券状态
     */
    UseCouponState getUseState();

    /**
     * 券状态处理
     * @param uploadCouponModel 消息基础对象
     * @param postDataJson 消息完整内容Json字符串
     */
    void handle(UploadCardVoucherUseStatuModel uploadCouponModel, String postDataJson);
}