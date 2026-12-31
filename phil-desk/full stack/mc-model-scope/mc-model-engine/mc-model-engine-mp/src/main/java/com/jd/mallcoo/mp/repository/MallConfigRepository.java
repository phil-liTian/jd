package com.jd.mallcoo.mp.repository;

import cn.hutool.core.convert.Convert;
import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.common.enums.BizStatusEnum;
import com.jd.mallcoo.mp.contract.GetMallListRequest;
import com.jd.mallcoo.pojo.mongo.biz.MallConfig;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.regex.Pattern;

/**
 * @author wangchongfei
 * @date 2024-01-22
 */
@Repository
public class MallConfigRepository extends BaseRepository<MallConfig, Long> {


    public MallConfig getByMallId(long mallId) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("mall_id").is(mallId));
        query.addCriteria(Criteria.where("biz_status").is(BizStatusEnum.NORMAL.getCode()));
        return super.get(query);
    }

    public List<MallConfig> getByMallIds(List<Long> mallIds) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("mall_id").in(mallIds));
        return super.getList(query);
    }

    /**
     * 获取项目列表（用于搜索框），按项目ID或名称模糊搜索
     */
    public List<MallConfig> getMallSimpleList(GetMallListRequest request) {
        Query query = generateNormalQuery();
        if (StrUtil.isNotBlank(request.getSearchKey())) {
            Criteria idCriteria = Criteria.where("mall_id").is(Convert.toLong(request.getSearchKey(), 0L));
            Criteria nameCriteria = Criteria.where("mall_name").regex(Pattern.quote(request.getSearchKey()), "i");
            query.addCriteria(new Criteria().orOperator(idCriteria, nameCriteria));
        }
        return super.getList(query);
    }

}
