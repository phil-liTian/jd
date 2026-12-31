package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.response.xtd3community.Xtd3CommunityBuildingListResponse;
import com.jd.mallcoo.custom.contract.response.xtd3community.Xtd3CommunityConfigListResponse;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3community.Xtd3CommunityBuilding;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3community.Xtd3CommunityConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 新天地V3 社区认证页配置 C 端服务
 *
 * C 端查询启用的配置卡片列表（首页展示） + 周边办公楼宇列表（按拼音分组）
 */
@Service
public class Xtd3CommunityConfigService extends ServiceBase {

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * C端查询配置卡片列表
     * 仅返回 BizStatus=1 且未删除的记录，按 SortOrder 升序
     */
    public Xtd3CommunityConfigListResponse getConfigList(BaseMallIDRequest request) {
        Long mallID = request.getMallID();
        if (mallID == null || mallID <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }

        Query query = new Query(Criteria.where("MallID").is(mallID)
                .and("BizStatus").is(1)
                .and("IsDel").ne(true));
        query.with(Sort.by(Sort.Direction.ASC, "SortOrder"));
        List<Xtd3CommunityConfig> list = mongoTemplate.find(query, Xtd3CommunityConfig.class);

        List<Xtd3CommunityConfigListResponse.ConfigItem> items = new ArrayList<>();
        for (Xtd3CommunityConfig config : list) {
            Xtd3CommunityConfigListResponse.ConfigItem item = new Xtd3CommunityConfigListResponse.ConfigItem();
            item.setId(config.getId());
            item.setType(config.getType());
            item.setImage(config.getImage());
            item.setSysfunctionID(config.getSysfunctionID());
            item.setCmsType(config.getCmsType());
            item.setUrl(config.getUrl());
            items.add(item);
        }

        Xtd3CommunityConfigListResponse resp = new Xtd3CommunityConfigListResponse();
        resp.setList(items);
        return resp;
    }

    /**
     * C端查询周边办公楼宇列表（按拼音首字母分组）
     */
    public Xtd3CommunityBuildingListResponse getBuildingList(BaseMallIDRequest request) {
        Long mallID = request.getMallID();
        if (mallID == null || mallID <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }

        Query query = new Query(Criteria.where("MallID").is(mallID)
                .and("IsDel").ne(true));
        query.with(Sort.by(
                new Sort.Order(Sort.Direction.ASC, "Letter"),
                new Sort.Order(Sort.Direction.ASC, "SortOrder")));
        List<Xtd3CommunityBuilding> list = mongoTemplate.find(query, Xtd3CommunityBuilding.class);

        // 按字母分组
        Map<String, List<Xtd3CommunityBuilding>> groupMap = list.stream()
                .collect(Collectors.groupingBy(b -> b.getLetter() != null ? b.getLetter() : "#"));

        List<Xtd3CommunityBuildingListResponse.BuildingGroup> groups = new ArrayList<>();
        for (String letter : groupMap.keySet().stream().sorted().collect(Collectors.toList())) {
            Xtd3CommunityBuildingListResponse.BuildingGroup group = new Xtd3CommunityBuildingListResponse.BuildingGroup();
            group.setLetter(letter);
            List<Xtd3CommunityBuildingListResponse.BuildingItem> items = new ArrayList<>();
            for (Xtd3CommunityBuilding b : groupMap.get(letter)) {
                Xtd3CommunityBuildingListResponse.BuildingItem item = new Xtd3CommunityBuildingListResponse.BuildingItem();
                item.setId(b.getId());
                item.setName(b.getName());
                item.setLetter(b.getLetter());
                items.add(item);
            }
            group.setItems(items);
            groups.add(group);
        }

        Xtd3CommunityBuildingListResponse resp = new Xtd3CommunityBuildingListResponse();
        resp.setGroups(groups);
        return resp;
    }
}
