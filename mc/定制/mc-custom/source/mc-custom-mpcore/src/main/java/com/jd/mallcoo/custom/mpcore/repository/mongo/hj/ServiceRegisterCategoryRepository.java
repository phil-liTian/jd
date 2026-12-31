package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.ServiceRegisterCategory;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-20
 */
@Repository
public class ServiceRegisterCategoryRepository  extends BaseStringRepository<ServiceRegisterCategory> {

    /**
     * 保存分类
     * @param category
     * @return
     */
    public  ServiceRegisterCategory save(ServiceRegisterCategory category){
        return mongoTemplate.insert(category);
    }

    /**
     * 获取分类
     * @return
     */
    public ServiceRegisterCategory getCategory(long mallId,String id){
        Criteria criteria = Criteria.where("MallId").is(mallId).and(DBConsts.ID).is(id);
        criteria.and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(criteria), ServiceRegisterCategory.class);
    }

    /**
     * 更新分类
     * @return
     */
    public ServiceRegisterCategory updateCategory(ServiceRegisterCategory category){
        Criteria criteria = Criteria.where(DBConsts.ID).is(category.getId()).and("MallId").is(category.getMallId());
        Update update = new Update();
        update.set("UpdaterId",category.getUpdaterId());
        update.set("Updater",category.getUpdater());
        update.set("UpdateTime", category.getUpdateTime());
        update.set("Name", category.getName());
        update.set("Parameters", category.getParameters());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update, ServiceRegisterCategory.class);
    }

    /**
     * 更新状态
     * @return
     */
    public ServiceRegisterCategory updateStatus(long mallId,String id,int status,long updaterId,String  updater){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("MallId").is(mallId);
        Update update = new Update();
        update.set("UpdaterId",updaterId);
        update.set("Updater",updater);
        update.set("UpdateTime", LocalDateTime.now());
        if(status==-1){
            update.set(DBConsts.IS_DEL, true);
        }
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update, ServiceRegisterCategory.class);
    }
    /**
     * 获取分类
     * @return
     */
    public List<ServiceRegisterCategory> getServiceRegisterCategoryList(long configId){
        var where = Criteria.where("ConfigId")
                .is(configId).and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.find(new Query(where), ServiceRegisterCategory.class);
    }

}