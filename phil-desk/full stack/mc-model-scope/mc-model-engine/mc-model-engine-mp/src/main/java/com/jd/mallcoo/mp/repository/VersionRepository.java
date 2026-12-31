package com.jd.mallcoo.mp.repository;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.mp.contract.VersionSaveRequest;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import com.jd.mallcoo.common.Pager;
import java.util.List;

/**
 * @author mallcoo
 */
@Repository
public class VersionRepository extends BaseRepository<ModelEngineVersion, Long> {

    /**
     * 分页查询版本列表（Pager 包装，按 _id 降序）
     */
    public Pager<ModelEngineVersion> getPageList(Integer status, String modelName, Long capabilityId, int pageIndex, int pageSize) {
        Query query = buildPageQuery(status, modelName, capabilityId);
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        long totalCount = super.count(buildPageQuery(status, modelName, capabilityId));
        Pager<ModelEngineVersion> pager = new Pager<>(pageIndex, pageSize);
        if (totalCount > 0) {
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
            pager.setData(super.getList(query));
            pager.setTotalCount(totalCount);
        }
        return pager;
    }

    private Query buildPageQuery(Integer status, String modelName, Long capabilityId) {
        Query query = generateNormalQuery();
        if (status != null) {
            query.addCriteria(Criteria.where("status").is(status));
        }
        if (StrUtil.isNotBlank(modelName)) {
            query.addCriteria(Criteria.where("model_name").regex(modelName));
        }
        if (capabilityId != null) {
            query.addCriteria(Criteria.where("capability_ids").is(capabilityId));
        }
        return query;
    }

    /**
     * 按 id 集合批量查询版本
     */
    public List<ModelEngineVersion> getByIds(List<Long> ids) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").in(ids));
        return super.getList(query);
    }

    /**
     * capability_ids 数组 contains 查询（原生数组格式后可用 .is）
     */
    public List<ModelEngineVersion> getByCapabilityId(Long capabilityId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("capability_ids").is(capabilityId));
        return super.getList(query);
    }

    /**
     * 状态流转
     */
    public void updateStatus(Long id, Integer status) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("status", status);
        super.updateOne(query, update);
    }

    /**
     * 按主键查询
     */
    public ModelEngineVersion getById(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        return super.get(query);
    }

    /**
     * 更新版本（Service 不构建 Update）
     */
    public void updateVersion(VersionSaveRequest request) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(request.getId()));
        Update update = AuthRepUtil.buildUpdate();
        update.set("capability_ids", request.getCapabilityIds());
        update.set("field_codes", request.getFieldCodes());
        update.set("version", request.getVersion());
        update.set("external_version", request.getExternalVersion());
        update.set("model_name", request.getModelName());
        update.set("model_key", request.getModelKey());
        update.set("api_url", request.getApiUrl());
        update.set("api_key", request.getApiKey());
        update.set("invoke_config", request.getInvokeConfig());
        update.set("api_client_type", request.getApiClientType());
        update.set("user_message", request.getUserMessage());
        update.set("system_message", request.getSystemMessage());
        update.set("value_extract_type", request.getValueExtractType());
        update.set("description", request.getDescription());
        super.updateOne(query, update);
    }

    /**
     * 逻辑删除
     */
    public void deleteLogic(Long id) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(id));
        Update update = AuthRepUtil.buildUpdate();
        update.set("biz_status", BizStatusEnum.DELETED.getCode());
        super.updateOne(query, update);
    }
}
