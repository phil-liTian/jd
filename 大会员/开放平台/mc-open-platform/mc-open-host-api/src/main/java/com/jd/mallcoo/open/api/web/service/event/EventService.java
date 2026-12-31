package com.jd.mallcoo.open.api.web.service.event;

import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.event.EventDetailModel;
import com.jd.mallcoo.open.api.web.model.event.EventModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 活动优惠服务
 * 该服务主要用于获取活动优惠列表和详情(一年无访问)
 * 实际业务逻辑委托给PromotionService处理
 */
@Slf4j
@Service
public class EventService {

    @Autowired
    private PromotionService promotionService;

    /**
     * 获取活动优惠列表 (一年无访问)
     *
     * @param mallID 商场ID
     * @param sortField 排序字段 默认1
     * @param pageIndex 页码 默认1
     * @param pageSize 每页数量 默认10
     * @return 活动优惠列表
     */
    public APIResponse<List<EventModel>> getEventList(
            Long mallID,
            Integer sortField,
            Integer pageIndex,
            Integer pageSize) {

        if (mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            // 委托给PromotionService处理
            return promotionService.getEventList(mallID, sortField, pageIndex, pageSize);
        } catch (Exception ex) {
            log.error("EventService.getEventList error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    /**
     * 获取活动优惠详情 (一年无访问)
     *
     * @param id 活动优惠ID
     * @param mallID 商场ID
     * @return 活动优惠详情
     */
    public APIResponse<EventDetailModel> getEvent(Long id, Long mallID) {
        if (id == null || id <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            // 委托给PromotionService处理
            return promotionService.getEvent(id, mallID);
        } catch (Exception ex) {
            log.error("EventService.getEvent error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }
}
