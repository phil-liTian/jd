package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.mp.repository.base.BaseRepository;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.common.enums.EvaluationSetStatusEnum;
import com.jd.mallcoo.common.enums.EvaluationSetSourceFileStatusEnum;
import com.jd.mallcoo.mp.contract.request.EvaluationSetListRequest;
import com.jd.mallcoo.mp.utils.AuthRepUtil;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationSet;
import com.mongodb.ReadPreference;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 评测集 MongoDB 数据访问。
 */
@Repository
public class EvaluationSetRepository extends BaseRepository<EvaluationSet, Long> {

    /**
     * 按 ID 查询未删除评测集，读取主节点以保证写后读一致性。
     */
    public EvaluationSet getActiveById(Long setId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(setId));
        return super.get(query, ReadPreference.primaryPreferred());
    }

    /** 只有异步导入完成的评测集才能被评估任务引用。 */
    public EvaluationSet getReadyById(Long setId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(setId));
        query.addCriteria(Criteria.where("import_status").is(EvaluationSetStatusEnum.READY.getCode()));
        return super.get(query, ReadPreference.primaryPreferred());
    }

    /** 判断未删除评测集是否已占用指定名称。 */
    public boolean existsByName(String name) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("name").is(name));
        return super.count(query) > 0L;
    }

    public void completeImport(Long setId, long sampleCount) {
        completeImport(setId, sampleCount, null);
    }

    public void completeImport(Long setId, long sampleCount, String ossUrl) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(setId));
        query.addCriteria(Criteria.where("import_status").is(EvaluationSetStatusEnum.IMPORTING.getCode()));
        var update = new Update();
        update.set("import_status", EvaluationSetStatusEnum.READY.getCode());
        update.set("sample_count", sampleCount);
        if (ossUrl != null) {
            update.set("oss_url", ossUrl);
        }
        update.unset("import_error");
        super.updateOne(query, update);
    }

    public void failImport(Long setId, String error) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(setId));
        query.addCriteria(Criteria.where("import_status").is(EvaluationSetStatusEnum.IMPORTING.getCode()));
        var update = new Update();
        update.set("import_status", EvaluationSetStatusEnum.FAILED.getCode());
        update.set("import_error", error);
        super.updateOne(query, update);
    }

    /** 原子抢占线上评测集的源文件生成任务；历史数据缺少状态字段时按未生成处理。 */
    public boolean beginSourceFileGeneration(Long setId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(setId));
        query.addCriteria(Criteria.where("import_status")
                .is(EvaluationSetStatusEnum.READY.getCode()));
        query.addCriteria(Criteria.where("source_file_status").in(Arrays.asList(
                null,
                EvaluationSetSourceFileStatusEnum.NOT_GENERATED.getCode(),
                EvaluationSetSourceFileStatusEnum.FAILED.getCode())));
        var update = new Update();
        update.set("source_file_status", EvaluationSetSourceFileStatusEnum.GENERATING.getCode());
        update.unset("source_file_error");
        return super.updateOne(query, update).getModifiedCount() == 1L;
    }

    /** 源文件上传成功后登记 OSS 地址。 */
    public boolean completeSourceFileGeneration(Long setId, String ossUrl) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(setId));
        query.addCriteria(Criteria.where("source_file_status")
                .is(EvaluationSetSourceFileStatusEnum.GENERATING.getCode()));
        var update = new Update();
        update.set("oss_url", ossUrl);
        update.set("source_file_status", EvaluationSetSourceFileStatusEnum.READY.getCode());
        update.unset("source_file_error");
        return super.updateOne(query, update).getModifiedCount() == 1L;
    }

    /** 静默记录源文件生成失败原因，供后台人工排查。 */
    public void failSourceFileGeneration(Long setId, String error) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(setId));
        query.addCriteria(Criteria.where("source_file_status")
                .is(EvaluationSetSourceFileStatusEnum.GENERATING.getCode()));
        var update = new Update();
        update.set("source_file_status", EvaluationSetSourceFileStatusEnum.FAILED.getCode());
        update.set("source_file_error", error);
        super.updateOne(query, update);
    }

    /** 失败导入重试时将状态重新置为导入中。 */
    public boolean beginImportRetry(Long setId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(setId));
        query.addCriteria(Criteria.where("import_status").is(EvaluationSetStatusEnum.FAILED.getCode()));
        var update = new Update();
        update.set("import_status", EvaluationSetStatusEnum.IMPORTING.getCode());
        update.unset("import_error");
        return super.updateOne(query, update).getModifiedCount() == 1L;
    }

    /**
     * 逻辑删除评测集；导入中的记录不允许删除，避免后台导入继续写入已删除数据。
     */
    public boolean softDelete(Long setId) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(setId));
        query.addCriteria(Criteria.where("import_status")
                .ne(EvaluationSetStatusEnum.IMPORTING.getCode()));
        var update = AuthRepUtil.buildUpdate();
        update.set("biz_status", BizStatusEnum.DELETED.getCode());
        return super.updateOne(query, update).getModifiedCount() == 1L;
    }

    /**
     * 分页查询评测集。
     */
    public Pager<EvaluationSet> getList(EvaluationSetListRequest request) {
        var result = new Pager<>(request.getPageIndex(), request.getPageSize(), 0L,
                new ArrayList<EvaluationSet>());
        var query = generateNormalQuery();
        if (StrUtil.isNotBlank(request.getName())) {
            query.addCriteria(Criteria.where("name").regex(Pattern.quote(request.getName())));
        }
        if (request.getSourceType() != null) {
            query.addCriteria(Criteria.where("source_type").is(request.getSourceType().getCode()));
        }
        var totalCount = super.count(query);
        if (totalCount == 0L) {
            return result;
        }
        query.with(Sort.by(Sort.Order.desc("create_time"), Sort.Order.desc("_id")))
                .skip((long) (request.getPageIndex() - 1) * request.getPageSize())
                .limit(request.getPageSize());
        result.setData(super.getList(query));
        result.setTotalCount(totalCount);
        return result;
    }

    /** 查询全部未删除评测集，供任务创建和名称选择使用。 */
    public List<EvaluationSet> getAll() {
        var query = generateNormalQuery();
        query.with(Sort.by(Sort.Order.desc("create_time"), Sort.Order.desc("_id")));
        return super.getList(query);
    }
}
