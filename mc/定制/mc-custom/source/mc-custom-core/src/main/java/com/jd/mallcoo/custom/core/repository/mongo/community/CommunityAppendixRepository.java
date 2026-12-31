package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityAppendix;
import org.springframework.data.mongodb.core.BulkOperations;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Repository
public class CommunityAppendixRepository extends BaseIDRepository<CommunityAppendix> {

    /**
     * 批量添加资源文件
     * @return
     */
    public long addAppendixes(List<CommunityAppendix> appendixList)
    {
        return  mongoTemplate.bulkOps(BulkOperations.BulkMode.UNORDERED,CommunityAppendix.class).insert(appendixList).execute().getInsertedCount();
    }

    /**
     * 删除
     * @param ids
     * @param status
     * @return
     */
    public CommunityAppendix deleteAppendix(List<Long> ids,int status){
        var where= Criteria.where(DBConsts.ID).in(ids);
        Update update = new Update();
        update.set(DBConsts.IS_DEL, true);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, CommunityAppendix.class);
    }
    /**
     * 获取附件
     * @param mallId
     * @return
     */
    public List<CommunityAppendix> getAppendixes(long mallId,long articleId)
    {
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ArticleId").is(articleId);
        var list= mongoTemplate.find(new Query(where), CommunityAppendix.class);
        if(list==null){
            list=new ArrayList<>();
        }
        return list;
    }
    /**
     * 更新图片状态
     * @param taskId
     * @param dataId
     * @return
     */
    public CommunityAppendix updateAppendixes(String taskId,String dataId,List<CommunityAppendix.ScanItem> scanResult)
    {
        var where= Criteria.where("DataId").is(dataId)
                .and("TaskId").is(taskId);
        Update update = new Update();
        update.set("ScanResult", scanResult);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, CommunityAppendix.class);
    }

    public void  batchUpdateStatus(long mallId,long articleId,List<String> contents){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ArticleId").is(articleId).and("Content").in(contents);
        Update update = new Update();
        update.set("Status", -3);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.updateMulti(new Query(where),update, CommunityAppendix.class);
    }
}
