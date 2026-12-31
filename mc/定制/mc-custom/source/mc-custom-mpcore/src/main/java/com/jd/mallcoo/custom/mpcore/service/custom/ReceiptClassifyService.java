package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.enums.ifs.UsageScopeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.receipt.ClassifyListRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.ClassifyPagerRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.SaveClassifyRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.UpdateClassifyStatusRequest;
import com.jd.mallcoo.custom.mp.contract.response.receipt.ClassifyModel;
import com.jd.mallcoo.custom.mp.contract.response.receipt.ClassifyResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.custom.receipt.ReceiptClassifyRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.receipt.ReceiptActivityRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.ReceiptActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.ReceiptClassify;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.Collections;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 * 活动分类服务类
 * 
 * @author JoyCode
 * @date 2025-11-25
 */
@Service
public class ReceiptClassifyService extends ServiceBase {

    @Autowired
    private ReceiptClassifyRepository receiptClassifyRepository;
    
    @Autowired
    private ReceiptActivityRepository receiptActivityRepository;

    /**
     * 保存活动分类（新增/编辑）
     */
    public Boolean saveClassify(SaveClassifyRequest request) {
        try {
            // 检查同一商场下分类名称是否重复
            Criteria nameCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and("ClassifyName").is(request.getClassifyName())
                    .and("Status").is(1);

            if (request.getId() != null && request.getId() > 0) {
                nameCriteria = nameCriteria.and(DBConsts.ID).ne(request.getId());
            }

            ReceiptClassify existingClassify = receiptClassifyRepository.queryOne(nameCriteria);
            if (existingClassify != null) {
                throw new BizException(0, "操作失败，分类名称重复！");
            }

            //实体构建
            ReceiptClassify entity = ModelConverterUtil.toVo(request, ReceiptClassify.class);
            entity = entity.CreateEntity(true);
            entity.setMallid(request.getMallID());

            if (request.getId() != null && request.getId() > 0) {
                // 编辑
                ReceiptClassify existEntity = receiptClassifyRepository.queryById(request.getId());
                if (existEntity == null) {
                    throw new BizException(0, "操作失败，无效活动分类信息！");
                }
                entity.setId(request.getId());
            } else {
                // 新增
                if (entity.getStatus() == null) {
                    entity.setStatus(1);
                }
            }
            defaualVal(entity);
            //修改或新增
            ReceiptClassify savedEntity = receiptClassifyRepository.saveEntity(entity);
            if (savedEntity == null) {
                throw new BizException(0, "操作失败，请稍后重试！");
            }

            return true;
        } catch (Exception e) {
            logger.warn("保存活动分类异常", e);
            throw new BizException(0, e.getMessage());
        }
    }

    /**
     * 更新活动分类状态
     */
    public Boolean updateClassifyStatus(UpdateClassifyStatusRequest request) {
        try {
            ReceiptClassify classify = receiptClassifyRepository.queryById(request.getId());
            if (classify == null) {
                throw new BizException(0, "活动分类不存在");
            }

            // 检查同一商场下分类名称是否重复
            Criteria nameCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and("ClassifyName").is(classify.getClassifyName())
                    .and("Status").is(1);

            if (request.getId() != null && request.getId() > 0) {
                nameCriteria = nameCriteria.and(DBConsts.ID).ne(request.getId());
            }

            ReceiptClassify existingClassify = receiptClassifyRepository.queryOne(nameCriteria);
            if (existingClassify != null) {
                throw new BizException(0, "操作失败，分类名称重复！");
            }

            ReceiptClassify dbClassify = classify.CreateEntity();
            dbClassify.setStatus(request.getStatus());
            defaualVal(dbClassify);
            
            ReceiptClassify savedEntity = receiptClassifyRepository.saveEntity(dbClassify);
            if (savedEntity == null) {
                throw new BizException(0, "状态更新失败，请稍后重试！");
            }
            
            return true;
        } catch (Exception e) {
            logger.warn("更新活动分类状态异常", e);
            throw new BizException(0, e.getMessage());
        }
    }

    /**
     * 查询活动分类列表
     */
    public Pager<ClassifyResponse> getClassifyPager(ClassifyPagerRequest request) {
        try {
            // 构建查询条件
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()); // 只查询未删除的数据

            // 根据分类名称模糊查询
            if (StringUtils.isNotEmpty(request.getClassifyName())) {
                criteria.and("ClassifyName").regex(request.getClassifyName(), "i");
            }

            // 根据状态查询
            if (request.getStatus() != null) {
                criteria.and("Status").is(request.getStatus());
            }

            // 分页查询
            Pager<ClassifyResponse> pageInfo = receiptClassifyRepository.getPage(
                    request.getPageIndex(),
                    request.getPageSize(),
                    criteria,
                    ClassifyResponse.class,
                    DBConsts.CREATE_TIME,
                    null
            );

            return pageInfo;
        } catch (Exception e) {
            logger.warn("查询活动分类列表异常", e);
            return new Pager<>(request.getPageIndex(), request.getPageSize(), 0, null);
        }
    }


    public List<ClassifyModel> getClassifyList(ClassifyListRequest request) {
        try {
            // 构建查询条件
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()); // 只查询未删除的数据

            // 根据状态查询
            if (request.getStatus() != null) {
                criteria.and("Status").is(request.getStatus());
            }

            // 如果指定了礼宾台ID，需要先查询包含该礼宾台的活动，获取分类ID列表
            if (request.getConciergeId() != null) {
                // 构建活动查询条件：查询包含指定礼宾台ID的活动
                Criteria activityCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
                
                if (request.getConciergeId() == 0) {
                    // 礼宾台ID为0表示查询全部礼宾台的活动
                    activityCriteria.and("usageScope").is(UsageScopeEnum.ALL_CONCIERGE.getCode());
                } else {
                    // 查询包含指定礼宾台ID的活动（全部礼宾台 或 包含该礼宾台ID）
                    Criteria allConciergeCriteria = Criteria.where("usageScope").is(UsageScopeEnum.ALL_CONCIERGE.getCode());
                    Criteria specificConciergeCriteria = Criteria.where("conciergeIds").all(request.getConciergeId());
                    activityCriteria.orOperator(allConciergeCriteria, specificConciergeCriteria);
                }

                // 查询活动，获取分类ID列表
                List<ReceiptActivity> activities = receiptActivityRepository.query(activityCriteria);
                if (CollectionUtils.isEmpty(activities)) {
                    // 如果没有找到相关活动，返回空列表
                    return Collections.emptyList();
                }

                // 提取分类ID列表（过滤空值并去重）
                List<Long> classifyIds = activities.stream()
                        .map(ReceiptActivity::getClassifyId)
                        .filter(Objects::nonNull)
                        .distinct()
                        .collect(Collectors.toList());

                if (CollectionUtils.isEmpty(classifyIds)) {
                    // 如果没有分类ID，返回空列表
                    return Collections.emptyList();
                }

                // 添加分类ID筛选条件
                criteria.and(DBConsts.ID).in(classifyIds);
            }

            // 分页查询
            Pager<ClassifyModel> pageInfo = receiptClassifyRepository.getPage(
                    0,
                    0,
                    criteria,
                    ClassifyModel.class,
                    DBConsts.CREATE_TIME,
                    null
            );

            return pageInfo.getData();

        } catch (Exception e) {
            logger.warn("查询活动分类列表异常", e);
            return null;
        }
    }

}