package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.receipt.ConciergeListRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.ConciergePagerRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.SaveConciergeRequest;
import com.jd.mallcoo.custom.mp.contract.request.receipt.UpdateConciergeStatusRequest;
import com.jd.mallcoo.custom.mp.contract.response.receipt.ConciergeModel;
import com.jd.mallcoo.custom.mp.contract.response.receipt.ConciergeResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.custom.receipt.ReceiptConciergeRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.ReceiptConcierge;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.List;

/**
 * 礼宾台服务类
 * 
 * @author JoyCode
 * @date 2025-10-15
 */
@Service
public class ReceiptConciergeService extends ServiceBase {

    @Autowired
    private ReceiptConciergeRepository receiptConciergeRepository;

    /**
     * 保存礼宾台（新增/编辑）
     */
    public Boolean saveConcierge(SaveConciergeRequest request) {
        try {
            // 检查同一商场下礼宾台名称是否重复
            Criteria nameCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and("ConciergeName").is(request.getConciergeName())
                    .and("Status").is(1);

            if (request.getId() != null && request.getId() > 0) {
                nameCriteria = nameCriteria.and(DBConsts.ID).ne(request.getId());
            }

            ReceiptConcierge existingConcierge = receiptConciergeRepository.queryOne(nameCriteria);
            if (existingConcierge != null) {
                throw new BizException(0, "操作失败，礼宾台名称重复！");
            }

            //实体构建
            ReceiptConcierge entity = ModelConverterUtil.toVo(request, ReceiptConcierge.class);
            entity = entity.CreateEntity(true);
            entity.setMallid(request.getMallID());

            if (request.getId() != null && request.getId() > 0) {
                // 编辑
                ReceiptConcierge existEntity = receiptConciergeRepository.queryById(request.getId());
                if (existEntity == null) {
                    throw new BizException(0, "操作失败，无效礼宾台信息！");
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
            ReceiptConcierge savedEntity = receiptConciergeRepository.saveEntity(entity);
            if (savedEntity == null) {
                throw new BizException(0, "操作失败，请稍后重试！");
            }

            return true;
        } catch (Exception e) {
            logger.warn("保存礼宾台异常", e);
            throw new BizException(0, e.getMessage());
        }
    }

    /**
     * 更新礼宾台状态
     */
    public Boolean updateConciergeStatus(UpdateConciergeStatusRequest request) {
        try {
            ReceiptConcierge concierge = receiptConciergeRepository.queryById(request.getId());
            if (concierge == null) {
                throw new BizException(0, "礼宾台不存在");
            }

            // 检查同一商场下礼宾台名称是否重复
            Criteria nameCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and("ConciergeName").is(concierge.getConciergeName())
                    .and("Status").is(1);

            if (request.getId() != null && request.getId() > 0) {
                nameCriteria = nameCriteria.and(DBConsts.ID).ne(request.getId());
            }

            ReceiptConcierge existingConcierge = receiptConciergeRepository.queryOne(nameCriteria);
            if (existingConcierge != null) {
                throw new BizException(0, "操作失败，礼宾台名称重复！");
            }

            ReceiptConcierge dbConcierge = concierge.CreateEntity();
            dbConcierge.setStatus(request.getStatus());
            defaualVal(dbConcierge);
            
            ReceiptConcierge savedEntity = receiptConciergeRepository.saveEntity(dbConcierge);
            if (savedEntity == null) {
                throw new BizException(0, "状态更新失败，请稍后重试！");
            }
            
            return true;
        } catch (Exception e) {
            logger.warn("更新礼宾台状态异常", e);
            throw new BizException(0, e.getMessage());
        }
    }

    /**
     * 查询礼宾台列表
     */
    public Pager<ConciergeResponse> getConciergePager(ConciergePagerRequest request) {
        try {
            // 构建查询条件
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()); // 只查询未删除的数据

            // 根据礼宾台名称模糊查询
            if (StringUtils.isNotEmpty(request.getConciergeName())) {
                criteria.and("ConciergeName").regex(request.getConciergeName(), "i");
            }

            // 根据状态查询
            if (request.getStatus() != null) {
                criteria.and("Status").is(request.getStatus());
            }

            // 分页查询
            Pager<ConciergeResponse> pageInfo = receiptConciergeRepository.getPage(
                    request.getPageIndex(),
                    request.getPageSize(),
                    criteria,
                    ConciergeResponse.class,
                    DBConsts.CREATE_TIME,
                    null
            );

            return pageInfo;
        } catch (Exception e) {
            logger.warn("查询礼宾台列表异常", e);
            return new Pager<>(request.getPageIndex(), request.getPageSize(), 0, null);
        }
    }


    public List<ConciergeModel> getConciergeList(ConciergeListRequest request) {
        try {
            // 构建查询条件
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()); // 只查询未删除的数据

            // 根据礼宾台名称模糊查询
            if (StringUtils.isNotEmpty(request.getConciergeName())) {
                criteria.and("ConciergeName").regex(request.getConciergeName(), "i");
            }

            // 根据状态查询
            if (request.getStatus() != null) {
                criteria.and("Status").is(request.getStatus());
            }

            if(!CollectionUtils.isEmpty(request.getConciergeIds())){
                criteria.and(DBConsts.ID).in(request.getConciergeIds());
            }

            // 分页查询
            Pager<ConciergeModel> pageInfo = receiptConciergeRepository.getPage(
                    0,
                    0,
                    criteria,
                    ConciergeModel.class,
                    DBConsts.CREATE_TIME,
                    null
            );

            return pageInfo.getData();

        } catch (Exception e) {
            logger.warn("查询礼宾台列表异常", e);
            return null;
        }
    }

}