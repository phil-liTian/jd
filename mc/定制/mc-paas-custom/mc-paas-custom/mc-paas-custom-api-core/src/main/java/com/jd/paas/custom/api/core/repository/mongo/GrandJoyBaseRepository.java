package com.jd.paas.custom.api.core.repository.mongo;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.boot.autoconfigure.mongo.MongoProperties;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.util.CollectionUtils;

import java.lang.reflect.ParameterizedType;
import java.util.List;

/**
 * @author mallcoo
 * @date 2022-05-12
 */
public class GrandJoyBaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {
    @Autowired
    public void initRepo(@Qualifier("paasCustomMongoProperties") MongoProperties mongoProperties, @Qualifier("paasCustomMongoSequece") MongoSequence sequence) {
        super.initRepository(mongoProperties, sequence);
    }

    /**
     * 分页查询数据
     *
     * @param <ResponseT>
     * @param pageIndex
     * @param pageSize
     * @param criteria
     * @param clazz
     * @return
     */
    public <ResponseT> Pager<ResponseT> getPage(int pageIndex, int pageSize, Criteria criteria,
                                                Class<ResponseT> clazz, String... sorts) {
        if (pageIndex < 1) {
            pageIndex = 1;
        }
        if (pageSize < 1) {
            pageSize = 10;
        }
        Query query = new Query(criteria);
        long totalCount = this.getMongoTemplate().count(query, getClassT());
        if (pageIndex > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }
        if(sorts!=null){
            for(String sort:sorts){
    	        query.with(Sort.by(Sort.Direction.DESC, sort));
    	    }
        }
        else
            query.with(Sort.by(Sort.Direction.DESC, DBConst.ID));
        var list = this.getMongoTemplate().find(query, getClassT());
        var dto = ModelConverterUtil.toVos(list, clazz);
        return new Pager<>(pageIndex, pageSize, totalCount, dto);
    }

    public TEntity queryOne(Criteria criteria){
        return get(new Query(criteria));
    }

    private Class<TEntity> classT;

    protected Class<TEntity> getClassT() {
        if (classT == null) {
            classT = (Class<TEntity>) ((ParameterizedType) getClass().getGenericSuperclass())
                    .getActualTypeArguments()[0];
        }
        return classT;
    }

    public List<TEntity> query(Query query) {
        return this.getList(query);
    }

}
