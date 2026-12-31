package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.request.xtd3.Xtd3GetMyRightsRequest;
import com.jd.mallcoo.custom.contract.response.xtd3.Xtd3CardLevelBgConfigResponse;
import com.jd.mallcoo.custom.contract.response.xtd3.Xtd3MyRightsResponse;
import com.jd.mallcoo.custom.core.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.core.client.user.dto.MemberCardConfigModel;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3CardLevelBg;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3Rights;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3RightsCardLevel;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd3.Xtd3RightsCategory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 新天地V3 会员权益 C 端服务
 */
@Service
public class XTD3Service extends ServiceBase {

    private static final DateTimeFormatter DTF = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 我的权益：单接口一次返回全部
     */
    public Xtd3MyRightsResponse getMyRights(Xtd3GetMyRightsRequest request) {
        Long mallID = request.getMallID();
        if (mallID == null || mallID <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }

        // 1. 卡级字典
        List<MemberCardConfigModel> cardConfigs = getCardLevelConfigList(mallID);
        if (cardConfigs == null || cardConfigs.isEmpty()) {
            throw new BizException(0, "商场未配置卡级");
        }

        // 2. 当前卡级：优先用请求传入；否则取登录用户卡级；兜底取默认卡级。
        String currentCode = request.getCardLevelID();
        if (currentCode == null || currentCode.isEmpty()) {
            if (request.getUserId() != null && request.getUserId() > 0) {
                var mallCard = getMallcard(request, false);
                if (mallCard != null) {
                    int userCardLevel = mallCard.getCardLevel();
                    currentCode = cardConfigs.stream()
                            .filter(c -> c.getCardLevel() != null && c.getCardLevel() == userCardLevel)
                            .map(c -> String.valueOf(c.getId()))
                            .findFirst()
                            .orElse(null);
                }
            }
            if (currentCode == null || currentCode.isEmpty()) {
                currentCode = cardConfigs.stream()
                        .filter(MemberCardConfigModel::isDefault)
                        .map(c -> String.valueOf(c.getId()))
                        .findFirst()
                        .orElse(String.valueOf(cardConfigs.get(0).getId()));
            }
        }

        // 3. 当前卡级背景图
        Xtd3MyRightsResponse response = new Xtd3MyRightsResponse();
        Xtd3CardLevelBg bg = mongoTemplate.findOne(
                new Query(Criteria.where("MallID").is(mallID)
                        .and("CardLevelID").is(currentCode)
                        .and("IsDel").ne(true)),
                Xtd3CardLevelBg.class);
        response.setSelectedCardLevelBg(bg != null ? bg.getBackgroundImage() : null);

        // 5. 当前卡级下的权益-图片关联（仅用于取图片和判断是否匹配）
        List<Xtd3RightsCardLevel> clList = mongoTemplate.find(
                new Query(Criteria.where("CardLevelID").is(currentCode).and("IsDel").ne(true)),
                Xtd3RightsCardLevel.class);
        Map<Long, String> rightsImageMap = new HashMap<>();
        // 当前卡级匹配的权益 ID 集合
        Set<Long> matchedRightsIds = new HashSet<>();
        for (Xtd3RightsCardLevel cl : clList) {
            rightsImageMap.put(cl.getRightsID(), cl.getImage());
            matchedRightsIds.add(cl.getRightsID());
        }

        // 6. 全量权益（启用、未删、按 weight 降序）
        Criteria rightsCriteria = Criteria.where("MallID").is(mallID)
                .and("Status").is(1)
                .and("IsDel").ne(true);
        // 按是否精选筛选：true 只返回精选权益
        if (Boolean.TRUE.equals(request.getIsFeatured())) {
            rightsCriteria.and("IsFeatured").is(true);
        }
        List<Xtd3Rights> rightsList = mongoTemplate.find(
                new Query(rightsCriteria)
                        .with(Sort.by(Sort.Direction.DESC, "Weight")
                                .and(Sort.by(Sort.Direction.ASC, "_id"))),
                Xtd3Rights.class);

        // 过滤时间段：DisplayType=2 时，当前时间必须在 [StartTime, EndTime] 内
        LocalDateTime now = LocalDateTime.now();
        rightsList = rightsList.stream().filter(r -> {
            if (r.getDisplayType() == null || r.getDisplayType() != 2) {
                return true;
            }
            if (r.getStartTime() != null && now.isBefore(r.getStartTime())) {
                return false;
            }
            if (r.getEndTime() != null && now.isAfter(r.getEndTime())) {
                return false;
            }
            return true;
        }).collect(Collectors.toList());

        // 按分类分组
        Map<Long, List<Xtd3Rights>> rightsByCategory = rightsList.stream()
                .filter(r -> r.getCategoryID() != null)
                .collect(Collectors.groupingBy(Xtd3Rights::getCategoryID));

        // 7. 分类列表（启用、未删、按 sort 升序）
        List<Xtd3RightsCategory> categories = mongoTemplate.find(
                new Query(Criteria.where("MallID").is(mallID)
                        .and("Status").is(1)
                        .and("IsDel").ne(true))
                        .with(Sort.by(Sort.Direction.ASC, "Sort")),
                Xtd3RightsCategory.class);

        // 当前卡级编码在 lambda 中引用，需 final
        final String finalCurrentCode = currentCode;
        response.setCategories(categories.stream().map(cat -> {
            Xtd3MyRightsResponse.Category cItem = new Xtd3MyRightsResponse.Category();
            cItem.setId(cat.getId());
            cItem.setName(cat.getName());
            cItem.setIcon(pickCategoryIcon(cat, finalCurrentCode));
            cItem.setSort(cat.getSort());
            List<Xtd3Rights> catRights = rightsByCategory.getOrDefault(cat.getId(), new ArrayList<>());
            cItem.setRights(catRights.stream().map(r -> {
                Xtd3MyRightsResponse.Rights rItem = new Xtd3MyRightsResponse.Rights();
                rItem.setId(r.getId());
                rItem.setName(r.getName());
                rItem.setType(r.getType());
                rItem.setMatchCardLevel(matchedRightsIds.contains(r.getId()));
                rItem.setImage(rightsImageMap.get(r.getId()));
                // Type=2 月月领券：按当前卡级取各优惠图片
                if (r.getType() != null && r.getType() == 2 && r.getMemberPromotions() != null) {
                    rItem.setPromotions(r.getMemberPromotions().stream().map(p -> {
                        Xtd3MyRightsResponse.Promotion promotion = new Xtd3MyRightsResponse.Promotion();
                        promotion.setPromotionID(p.getPromotionID());
                        promotion.setPromotionName(p.getPromotionName());
                        promotion.setImage(pickCardLevelImage(p.getImages(), finalCurrentCode));
                        return promotion;
                    })
                    .filter(promotion -> promotion.getImage() != null && !promotion.getImage().isEmpty())
                    .collect(Collectors.toList()));
                }
                // Type=3 积分换礼：按当前卡级取各礼品图片
                if (r.getType() != null && r.getType() == 3 && r.getGiftItems() != null) {
                    rItem.setGifts(r.getGiftItems().stream().map(g -> {
                        Xtd3MyRightsResponse.Gift gift = new Xtd3MyRightsResponse.Gift();
                        gift.setGiftID(g.getGiftID());
                        gift.setGiftName(g.getGiftName());
                        gift.setImage(pickCardLevelImage(g.getImages(), finalCurrentCode));
                        return gift;
                    })
                    .filter(gift -> gift.getImage() != null && !gift.getImage().isEmpty())
                    .collect(Collectors.toList()));
                }
                // Type=2/3 背景图；Type=3 广告图+跳转
                if (r.getType() != null && (r.getType() == 2 || r.getType() == 3)) {
                    rItem.setBackground(pickBackgroundImage(r.getBackgrounds(), finalCurrentCode));
                }
                if (r.getType() != null && r.getType() == 3) {
                    rItem.setAdImage(r.getAdImage());
                    rItem.setAdImageRedirectUrl(r.getAdImageRedirectUrl());
                }
                rItem.setRedirectUrl(r.getRedirectUrl());
                rItem.setWeight(r.getWeight());
                rItem.setDisplayType(r.getDisplayType());
                rItem.setStartTime(r.getStartTime() != null ? r.getStartTime().format(DTF) : null);
                rItem.setEndTime(r.getEndTime() != null ? r.getEndTime().format(DTF) : null);
                return rItem;
            }).collect(Collectors.toList()));
            return cItem;
        }).collect(Collectors.toList()));
        return response;
    }

    /**
     * 取分类 icon：优先取当前卡级的按卡级图片，回退统一 icon
     */
    private String pickCategoryIcon(Xtd3RightsCategory cat, String cardLevelID) {
        if (cat.getIcons() != null && !cat.getIcons().isEmpty() && cardLevelID != null) {
            for (Xtd3RightsCategory.CardLevelImage img : cat.getIcons()) {
                if (cardLevelID.equals(img.getCardLevelID())
                        && img.getImage() != null && !img.getImage().isEmpty()) {
                    return img.getImage();
                }
            }
        }
        return cat.getIcon();
    }

    /**
     * 取卡级-图片列表中指定卡级的图片
     */
    private String pickCardLevelImage(List<Xtd3Rights.CardLevelImage> images, String cardLevelID) {
        if (images == null || images.isEmpty()) {
            return null;
        }
        for (Xtd3Rights.CardLevelImage img : images) {
            if (cardLevelID != null && cardLevelID.equals(img.getCardLevelID())
                    && img.getImage() != null && !img.getImage().isEmpty()) {
                return img.getImage();
            }
        }
        return null;
    }

    /**
     * 取积分换礼/月月领券在指定卡级下的背景图
     */
    private String pickBackgroundImage(List<Xtd3Rights.CardLevelBackground> backgrounds, String cardLevelID) {
        if (backgrounds == null || backgrounds.isEmpty()) {
            return null;
        }
        for (Xtd3Rights.CardLevelBackground bg : backgrounds) {
            if (cardLevelID != null && cardLevelID.equals(bg.getCardLevelID())
                    && bg.getImage() != null && !bg.getImage().isEmpty()) {
                return bg.getImage();
            }
        }
        return null;
    }

    /**
     * 获取商场卡级字典列表
     */
    private List<MemberCardConfigModel> getCardLevelConfigList(Long mallID) {
        var res = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(mallID));
        if (res.getCode() != 1 || res.getData() == null) {
            throw new BizException(res.getCode(), "获取卡级字典失败：" + res.getMessage());
        }
        return res.getData();
    }

    /**
     * 获取各卡级全局背景配置（C 端）
     */
    public Xtd3CardLevelBgConfigResponse getCardLevelBgConfig(BaseMallIDRequest request) {
        Long mallID = request.getMallID();
        if (mallID == null || mallID <= 0) {
            throw new BizException(0, "商场ID不能为空");
        }
        // 卡级字典（名称回填，以 ID 为 key）
        List<MemberCardConfigModel> cardConfigs = getCardLevelConfigList(mallID);
        Map<String, String> cardLevelNameMap = cardConfigs.stream()
                .collect(Collectors.toMap(c -> String.valueOf(c.getId()), MemberCardConfigModel::getTitle, (a, b) -> a));

        // 全量背景配置
        List<Xtd3CardLevelBg> bgList = mongoTemplate.find(
                new Query(Criteria.where("MallID").is(mallID).and("IsDel").ne(true)),
                Xtd3CardLevelBg.class);

        Xtd3CardLevelBgConfigResponse response = new Xtd3CardLevelBgConfigResponse();
        response.setItems(bgList.stream().map(bg -> {
            Xtd3CardLevelBgConfigResponse.CardLevelBgItem item = new Xtd3CardLevelBgConfigResponse.CardLevelBgItem();
            item.setCardLevelID(bg.getCardLevelID());
            item.setCardLevelName(cardLevelNameMap.get(bg.getCardLevelID()));
            item.setBackgroundImage(bg.getBackgroundImage());
            return item;
        }).collect(Collectors.toList()));
        return response;
    }
}
