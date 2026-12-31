package com.jd.mallcoo.task.core.service.UploadUseState;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.service.inner.contract.v1.taskz.model.UploadCardVoucherUseStatuModel;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 券状态变更通知订阅
 */
@Service
public class UploadCouponUseStateService {

    private static final Logger logger = LoggerFactory.getLogger(UploadCouponUseStateService.class);

    @Autowired
    private List<IUseStateService> iUseStateDisposes;

    /**
     * 订阅消息队列中券状态变更Queue
     */
    public void subscribe_UploadCardVoucherUseState() {
        //springboot启动时就监听队列，不需要调用接口来触发
    }

    /**
     * 更新对应券状态实体数据
     * @param postData 消息数据
     * @return 处理结果
     */
    public boolean uploadCardVoucherUseState(String postData) {
        if (postData == null || postData.trim().isEmpty()) {
            logger.error("postData IsNullOrEmpty");
            return true;
        }

        UploadCardVoucherUseStatuModel data = null;

        // 序列化消息内容，并做基础数据检查
        try {
            data = JsonUtil.string2Obj(postData, UploadCardVoucherUseStatuModel.class);
        } catch (Exception ex) {
            logger.error("JsonConvert（\"{}\"） Error：{}", postData, ex.toString());
            return true;
        }

        if (data == null) {
            logger.error("Data is null");
            return true;
        }

        //按照变更状态来处理券数据
        UseCouponState useCouponState = CommonEnum.getEnum(data.getUseState(), UseCouponState.class);
        UploadCardVoucherUseStatuModel finalData = data;
        iUseStateDisposes.stream().filter(t -> t.getUseState() == useCouponState).findFirst()
                .ifPresent(t -> t.handle(finalData, postData));

        return true;
    }
}