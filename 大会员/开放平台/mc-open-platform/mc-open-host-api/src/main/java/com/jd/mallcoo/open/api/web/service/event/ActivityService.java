package com.jd.mallcoo.open.api.web.service.event;

import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.event.ActivityCategoryModel;
import com.jd.mallcoo.open.api.web.model.event.ActivityDetailModel;
import com.jd.mallcoo.open.api.web.model.event.ActivityModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 活动服务
 * 该服务处理活动相关的业务逻辑，包括活动分类、活动列表和活动详情
 * 实际业务逻辑委托给PromotionService处理
 */
@Slf4j
@Service
public class ActivityService {

    @Autowired
    private PromotionService promotionService;

    /**
     * 获取活动分类列表 (一天100次)
     *
     * @param mallID 商场ID
     * @param parentID 父级分类ID 默认0
     * @return 活动分类列表
     */
    public APIResponse<List<ActivityCategoryModel>> getActivityCategoryList(Long mallID, Long parentID) {
        if (mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            // 委托给PromotionService处理
            return promotionService.getActivityCategoryList(mallID, parentID);
        } catch (Exception ex) {
            log.error("ActivityService.getActivityCategoryList error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    /**
     * 获取活动列表 (一天3000次)
     *
     * @param mallID 商场ID
     * @param categoryID 分类ID
     * @param subCategoryID 子分类ID
     * @param sortField 排序字段
     * @param pageIndex 页码
     * @param pageSize 每页数量
     * @param state 状态
     * @return 活动列表
     */
    public APIResponse<List<ActivityModel>> getActivityList(
            Long mallID,
            Long categoryID,
            Long subCategoryID,
            Integer sortField,
            Integer pageIndex,
            Integer pageSize,
            Integer state) {

        if (mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            // 委托给PromotionService处理
            return promotionService.getActivityList(
                    mallID,
                    categoryID,
                    subCategoryID,
                    sortField,
                    pageIndex,
                    pageSize,
                    state
            );
        } catch (Exception ex) {
            log.error("ActivityService.getActivityList error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    /**
     * 获取活动详情 (一天30000次)
     *
     * @param id 活动ID
     * @param mallID 商场ID
     * @return 活动详情
     */
    public APIResponse<ActivityDetailModel> getActivity(Long id, Long mallID) {
        if (id == null || id <= 0 || mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            // 委托给PromotionService处理
            return promotionService.getActivity(id, mallID);
        } catch (Exception ex) {
            log.error("ActivityService.getActivity error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }
}
