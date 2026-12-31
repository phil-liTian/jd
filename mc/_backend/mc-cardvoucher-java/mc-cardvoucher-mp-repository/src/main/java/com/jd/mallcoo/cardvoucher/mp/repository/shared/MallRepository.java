package com.jd.mallcoo.cardvoucher.mp.repository.shared;

import com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil;
import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
import com.jd.mallcoo.mall.enums.Status;
import com.jd.mallcoo.spmall.pojo.group.Mall;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

import static org.springframework.data.mongodb.core.query.Criteria.where;

/**
 * 商场信息仓储
 * 对应 C#: MallRepositoryAsync (Mc.CardVoucher.MP.Repository.Shared)
 */
@Repository
public class MallRepository extends MallBaseRepository<Mall, Long> {

    /**
     * 通过商场ID查询商场基本信息
     *
     * @param mallId 商场ID
     * @return 商场基本信息
     */
    public Mall getMallBaseInfo(long mallId) {
        Query query = Query.query(where("_id").is(mallId));
        query.fields()
                .include("_id")
                .include("Name")
                .include("Logo")
                .include("SubGroupID")
                .include("GroupID");
        return get(query);
    }

    /**
     * 获取集团下所有商场 或 指定的商场
     *
     * @param groupId 集团ID
     * @param mallId  商场ID
     * @return 商场列表
     */
    public List<Mall> getMallBaseInfoList(long groupId, long mallId) {
        Query query = new Query();
        Criteria criteria = where("Status").is(Status.Normal.getCode());

        if (BaseNumberUtil.gtZero(mallId)) {
            criteria = criteria.and("_id").is(mallId);
        } else {
            criteria = criteria.and("GroupID").is(groupId);
        }

        query.addCriteria(criteria);
        query.fields()
                .include("_id")
                .include("Name")
                .include("Logo")
                .include("SubGroupID")
                .include("GroupID");

        return getList(query);
    }

    /**
     * 获取指定集团下的指定商场列表分页
     *
     * @param groupId    集团ID
     * @param mallIdList 商场ID集合
     * @param pageSize   每页条数
     * @param pageIndex  当前页码
     * @return 商场列表
     */
    public List<Mall> getPageByGroupId(long groupId, List<Long> mallIdList, int pageSize, int pageIndex) {
        Query query = getPageByGroupIdSearchWhere(groupId, mallIdList);
        query.fields()
                .include("_id")
                .include("Name");

        int skipCount = (pageIndex - 1) * pageSize;
        query.skip(skipCount).limit(pageSize);

        return getList(query);
    }

    /**
     * 获取指定集团下的指定商场列表数量
     *
     * @param groupId    集团ID
     * @param mallIdList 商场ID集合
     * @return 数量
     */
    public long getPageCountByGroupId(long groupId, List<Long> mallIdList) {
        Query query = getPageByGroupIdSearchWhere(groupId, mallIdList);
        return count(query);
    }

    /**
     * 获取指定集团下的指定商场列表分页 查询条件
     *
     * @param groupId    集团ID
     * @param mallIdList 商场ID集合
     * @return 查询条件
     */
    private Query getPageByGroupIdSearchWhere(long groupId, List<Long> mallIdList) {
        Query query = Query.query(where("GroupID").is(groupId)
                .and("_id").in(mallIdList)
                .and("Status").is(Status.Normal.getCode()));
        return query;
    }


}
