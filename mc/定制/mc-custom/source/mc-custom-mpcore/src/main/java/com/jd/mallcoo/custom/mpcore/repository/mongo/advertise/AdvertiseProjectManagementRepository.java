package com.jd.mallcoo.custom.mpcore.repository.mongo.advertise;

import com.jd.mallcoo.custom.contract.request.advertise.AdvertisePMQueryRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.advertise.AdvertiseProjectManagement;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Description 广告投放项目管理
 * @Author qianbingshun.1
 * @Date 2026/1/5 15:33
 **/
@Repository
public class AdvertiseProjectManagementRepository extends BaseRepository<AdvertiseProjectManagement> {

    /**
     * 根据ID查找广告投放项目
     *
     * @param id 项目ID
     * @return 广告投放项目
     */
    public AdvertiseProjectManagement findById(Long id) {
        return queryById(id);
    }

    /**
     * 保存广告投放项目
     *
     * @param entity 广告投放项目实体
     * @return 保存后的实体
     */
    public AdvertiseProjectManagement saveEntity(AdvertiseProjectManagement entity) {
        return super.saveEntity(entity);
    }

    /**
     * 分页查询广告投放项目列表
     *
     * @param request 查询请求
     * @return 分页结果
     */
    public Pager<AdvertiseProjectManagement> queryAdvertisePM(AdvertisePMQueryRequest request) {
        // 构建查询条件
        Criteria criteria = new Criteria();
        
        // 根据项目ID查询
        if (request.getMallID() > 0) {
            criteria.and("MallID").is(request.getMallID());
        }
        
        // 根据小程序APPID查询
        if (StringUtils.isNotBlank(request.getMiniProgramAppId())) {
            criteria.and("MiniProgramAppId").is(request.getMiniProgramAppId());
        }
        
        // 根据小程序名称查询
        if (StringUtils.isNotBlank(request.getMiniProgramAppName())) {
            criteria.and("MiniProgramName").is(request.getMiniProgramAppName());
        }
        
        // 根据启用状态查询
        if (request.getEnableStatus() != null) {
            criteria.and("EnableStatus").is(request.getEnableStatus());
        }
        
        // 执行分页查询
        return getPage(
                request.getPageIndex(),
                request.getPageSize(),
                criteria,
                AdvertiseProjectManagement.class,
                "CreateTime"
        );
    }

    /**
     * 根据mallId和miniProgramAppId查询已启用的广告投放项目（排除指定ID）
     *
     * @param mallId           商场ID
     * @param miniProgramAppId 小程序APPID
     * @param excludeId        需要排除的ID（用于更新时排除自身）
     * @return 启用的广告投放项目列表
     */
    public List<AdvertiseProjectManagement> findEnabledByMallIdAndMiniProgramAppId(Long mallId, String miniProgramAppId, Long excludeId) {
        Criteria criteria = new Criteria();
        criteria.and("MallID").is(mallId);
        criteria.and("MiniProgramAppId").is(miniProgramAppId);
        criteria.and("EnableStatus").is(1); // 启用状态

        // 如果需要排除指定ID（更新操作时）
        if (excludeId != null && excludeId > 0) {
            criteria.and("id").ne(excludeId);
        }

        return query(criteria);
    }

    /**
     * 根据项目+广告渠道+C端类型+小程序appid查询广告投放项目（排除指定ID）
     *
     * @param mallId           商场ID
     * @param channel          广告渠道
     * @param cType            C端类型
     * @param miniProgramAppId 小程序APPID
     * @param excludeId        需要排除的ID（用于更新时排除自身）
     * @return 广告投放项目列表
     */
    public List<AdvertiseProjectManagement> findByMallIdAndChannelAndCTypeAndMiniProgramAppId(
            Long mallId, String channel, String cType, String miniProgramAppId, Long excludeId) {
        Criteria criteria = new Criteria();
        criteria.and("MallID").is(mallId);
        criteria.and("Channel").is(channel);
        criteria.and("CType").is(cType);
        criteria.and("MiniProgramAppId").is(miniProgramAppId);

        // 如果需要排除指定ID（更新操作时）
        if (excludeId != null && excludeId > 0) {
            criteria.and("id").ne(excludeId);
        }

        return query(criteria);
    }
}