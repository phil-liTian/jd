package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3community.Xtd3CommunityBuildingImportRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3community.Xtd3CommunityConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3community.Xtd3CommunitySortRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3community.Xtd3CommunityStatusRequest;
import com.jd.mallcoo.custom.mp.contract.response.xtd3community.Xtd3CommunityBuildingListResponse;
import com.jd.mallcoo.custom.mp.contract.response.xtd3community.Xtd3CommunityConfigListResponse;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3community.Xtd3CommunityBuilding;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3community.Xtd3CommunityConfig;
import net.sourceforge.pinyin4j.PinyinHelper;
import net.sourceforge.pinyin4j.format.HanyuPinyinOutputFormat;
import net.sourceforge.pinyin4j.format.HanyuPinyinToneType;
import net.sourceforge.pinyin4j.format.exception.BadHanyuPinyinOutputFormatCombination;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

/**
 * 新天地V3 社区认证页配置 MP 端服务
 *
 * 配置卡片 CRUD + 排序 + 启停 + 楼宇 CRUD + Excel 导入（前端解析后传 names，后端算拼音首字母）
 */
@Service
public class Xtd3CommunityConfigMpService extends ServiceBase {

    private static final DateTimeFormatter DTF = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    private static final HanyuPinyinOutputFormat PINYIN_FORMAT = new HanyuPinyinOutputFormat();

    static {
        PINYIN_FORMAT.setToneType(HanyuPinyinToneType.WITHOUT_TONE);
    }

    @Autowired
    private MongoTemplate mongoTemplate;

    // ========== 配置卡片 ==========

    /**
     * 查询配置卡片列表（全量，含禁用），按 SortOrder 升序
     */
    public Xtd3CommunityConfigListResponse getConfigList(IdRequest request) {
        Query query = new Query(Criteria.where("MallID").is(request.getMallID())
                .and("IsDel").ne(true));
        query.with(Sort.by(Sort.Direction.ASC, "SortOrder"));
        List<Xtd3CommunityConfig> list = mongoTemplate.find(query, Xtd3CommunityConfig.class);

        List<Xtd3CommunityConfigListResponse.ConfigItem> items = new ArrayList<>();
        for (Xtd3CommunityConfig config : list) {
            items.add(convertConfig(config));
        }

        Xtd3CommunityConfigListResponse resp = new Xtd3CommunityConfigListResponse();
        resp.setList(items);
        return resp;
    }

    /**
     * 新建/编辑配置卡片
     */
    public Boolean saveConfig(Xtd3CommunityConfigRequest request) {
        if (request.getType() == null || request.getType().trim().isEmpty()) {
            throw new BizException(0, "卡片类型不能为空");
        }
        if (!"poster".equals(request.getType()) && !"nearbyOffice".equals(request.getType())) {
            throw new BizException(0, "卡片类型无效");
        }
        if (request.getImage() == null || request.getImage().trim().isEmpty()) {
            throw new BizException(0, "卡片图片不能为空");
        }

        if (request.getId() != null && request.getId() > 0) {
            // 编辑
            Xtd3CommunityConfig config = mongoTemplate.findById(request.getId(), Xtd3CommunityConfig.class);
            if (config == null) {
                throw new BizException(0, "配置不存在");
            }
            Update update = new Update();
            update.set("Type", request.getType().trim());
            update.set("Image", request.getImage());
            update.set("SysfunctionID", request.getSysfunctionID());
            update.set("CmsType", request.getCmsType());
            update.set("Url", request.getUrl());
            update.set("UpdateTime", LocalDateTime.now());
            mongoTemplate.updateFirst(new Query(Criteria.where("_id").is(request.getId())),
                    update, Xtd3CommunityConfig.class);
        } else {
            // 新建
            Xtd3CommunityConfig config = new Xtd3CommunityConfig();
            config.setMallid(request.getMallID());
            config.setType(request.getType().trim());
            config.setImage(request.getImage());
            config.setSysfunctionID(request.getSysfunctionID());
            config.setCmsType(request.getCmsType());
            config.setUrl(request.getUrl());
            config.setSortOrder(getNextSortOrder(request.getMallID()));
            config.setCreateTime(LocalDateTime.now());
            config.setUpdateTime(LocalDateTime.now());
            mongoTemplate.insert(config);
        }
        return true;
    }

    /**
     * 删除配置卡片（软删除）
     */
    public Boolean deleteConfig(IdRequest request) {
        mongoTemplate.updateFirst(
                new Query(Criteria.where("_id").is(request.getId())),
                new Update().set("IsDel", true).set("UpdateTime", LocalDateTime.now()),
                Xtd3CommunityConfig.class);
        return true;
    }

    /**
     * 切换配置卡片启停
     */
    public Boolean changeConfigStatus(Xtd3CommunityStatusRequest request) {
        Xtd3CommunityConfig config = mongoTemplate.findById(request.getId(), Xtd3CommunityConfig.class);
        if (config == null) {
            throw new BizException(0, "配置不存在");
        }
        int newStatus = config.getBizStatus() == 1 ? 2 : 1;
        mongoTemplate.updateFirst(
                new Query(Criteria.where("_id").is(request.getId())),
                new Update().set("BizStatus", newStatus).set("UpdateTime", LocalDateTime.now()),
                Xtd3CommunityConfig.class);
        return true;
    }

    /**
     * 拖拽排序配置卡片
     */
    public Boolean sortConfig(Xtd3CommunitySortRequest request) {
        if (request.getIds() == null || request.getIds().isEmpty()) {
            return true;
        }
        for (int i = 0; i < request.getIds().size(); i++) {
            mongoTemplate.updateFirst(
                    new Query(Criteria.where("_id").is(request.getIds().get(i))),
                    new Update().set("SortOrder", (long) i).set("UpdateTime", LocalDateTime.now()),
                    Xtd3CommunityConfig.class);
        }
        return true;
    }

    // ========== 楼宇 ==========

    /**
     * 查询楼宇列表（全量），按 Letter + SortOrder 升序
     */
    public Xtd3CommunityBuildingListResponse getBuildingList(IdRequest request) {
        Query query = new Query(Criteria.where("MallID").is(request.getMallID())
                .and("IsDel").ne(true));
        query.with(Sort.by(
                new Sort.Order(Sort.Direction.ASC, "Letter"),
                new Sort.Order(Sort.Direction.ASC, "SortOrder")));
        List<Xtd3CommunityBuilding> list = mongoTemplate.find(query, Xtd3CommunityBuilding.class);

        List<Xtd3CommunityBuildingListResponse.BuildingItem> items = new ArrayList<>();
        for (Xtd3CommunityBuilding b : list) {
            Xtd3CommunityBuildingListResponse.BuildingItem item = new Xtd3CommunityBuildingListResponse.BuildingItem();
            item.setId(b.getId());
            item.setName(b.getName());
            item.setLetter(b.getLetter());
            item.setSortOrder(b.getSortOrder());
            item.setCreateTime(b.getCreateTime() != null ? b.getCreateTime().format(DTF) : null);
            items.add(item);
        }

        Xtd3CommunityBuildingListResponse resp = new Xtd3CommunityBuildingListResponse();
        resp.setList(items);
        return resp;
    }

    /**
     * 导入楼宇（覆盖式写入）
     * 前端解析 Excel 后传入 names 列表，后端计算拼音首字母并覆盖写入。
     * 覆盖逻辑：先删除该商场所有楼宇，再批量插入。
     */
    public Boolean importBuildings(Xtd3CommunityBuildingImportRequest request) {
        if (request.getNames() == null || request.getNames().isEmpty()) {
            throw new BizException(0, "楼宇名称列表不能为空");
        }

        Long mallID = request.getMallID();

        // 覆盖式：先删除该商场所有楼宇
        mongoTemplate.remove(
                new Query(Criteria.where("MallID").is(mallID)),
                Xtd3CommunityBuilding.class);

        // 批量插入
        LocalDateTime now = LocalDateTime.now();
        long sortOrder = 0;
        for (String name : request.getNames()) {
            if (name == null || name.trim().isEmpty()) {
                continue;
            }
            Xtd3CommunityBuilding building = new Xtd3CommunityBuilding();
            building.setMallid(mallID);
            building.setName(name.trim());
            building.setLetter(getFirstLetter(name.trim()));
            building.setSortOrder(sortOrder++);
            building.setCreateTime(now);
            building.setUpdateTime(now);
            mongoTemplate.insert(building);
        }
        return true;
    }

    /**
     * 删除楼宇（软删除）
     */
    public Boolean deleteBuilding(IdRequest request) {
        mongoTemplate.updateFirst(
                new Query(Criteria.where("_id").is(request.getId())),
                new Update().set("IsDel", true).set("UpdateTime", LocalDateTime.now()),
                Xtd3CommunityBuilding.class);
        return true;
    }

    // ========== 私有方法 ==========

    private long getNextSortOrder(Long mallID) {
        long count = mongoTemplate.count(
                new Query(Criteria.where("MallID").is(mallID)
                        .and("IsDel").ne(true)),
                Xtd3CommunityConfig.class);
        return count;
    }

    private Xtd3CommunityConfigListResponse.ConfigItem convertConfig(Xtd3CommunityConfig config) {
        Xtd3CommunityConfigListResponse.ConfigItem item = new Xtd3CommunityConfigListResponse.ConfigItem();
        item.setId(config.getId());
        item.setType(config.getType());
        item.setImage(config.getImage());
        item.setSysfunctionID(config.getSysfunctionID());
        item.setCmsType(config.getCmsType());
        item.setUrl(config.getUrl());
        item.setSortOrder(config.getSortOrder());
        item.setBizStatus(config.getBizStatus());
        item.setCreateTime(config.getCreateTime() != null ? config.getCreateTime().format(DTF) : null);
        item.setUpdateTime(config.getUpdateTime() != null ? config.getUpdateTime().format(DTF) : null);
        return item;
    }

    /**
     * 获取字符串的拼音首字母（大写）
     * 非汉字字符取原字母大写，无法识别的返回 #
     */
    private String getFirstLetter(String str) {
        if (str == null || str.isEmpty()) {
            return "#";
        }
        char c = str.charAt(0);
        try {
            String[] pinyin = PinyinHelper.toHanyuPinyinStringArray(c, PINYIN_FORMAT);
            if (pinyin != null && pinyin.length > 0) {
                return String.valueOf(Character.toUpperCase(pinyin[0].charAt(0)));
            }
        } catch (BadHanyuPinyinOutputFormatCombination e) {
            // ignore
        }
        // 非汉字：字母直接大写，其他归入 #
        if (Character.isLetter(c)) {
            return String.valueOf(Character.toUpperCase(c));
        }
        return "#";
    }
}
