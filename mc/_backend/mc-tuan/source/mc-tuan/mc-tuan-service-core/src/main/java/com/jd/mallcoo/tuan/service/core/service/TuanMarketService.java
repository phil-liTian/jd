package com.jd.mallcoo.tuan.service.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.service.contract.request.GetIsHasMarketRequest;
import com.jd.mallcoo.tuan.service.contract.request.GetMarketListByIdListRequest;
import com.jd.mallcoo.tuan.service.contract.request.GetMarketRequest;
import com.jd.mallcoo.tuan.service.contract.request.GetRecommendRequest;
import com.jd.mallcoo.tuan.service.contract.response.*;
import com.jd.mallcoo.tuan.service.core.repository.mongo.CategoryRepository;
import com.jd.mallcoo.tuan.service.core.repository.mongo.TuanDetailRepository;
import com.jd.mallcoo.tuan.service.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.enums.TuanType;
import com.jd.mallcoo.tuan.common.localcache.TuanLocalCache;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.pojo.mongo.Category;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mongo.model.MallCardTypeObj;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.ThreadLocalRandom;
import java.util.stream.Collectors;

@Service
public class TuanMarketService {

    @Value("${url.config.TuanDetail.LinkUrl}")
    private String tuanDetailLinkUrl;

    @Autowired
    private TuanRepository tuanRepository;
    @Autowired
    private CategoryRepository categoryRepository;

    /**
     * 获取促销的活动列表
     *
     * @param request 请求参数
     * @return 促销活动响应
     */
    public ResultVO<Pager<MarketModel>> getMarketList(GetMarketRequest request) {
        if (request == null || request.getMarketType() != 3 || request.getMallID() < 1) {
            return ResultVOUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR);
        }
        List<MarketModel> marketList = new ArrayList<>();
        Pager<TuanOffer> tuanItem = tuanRepository.getMarketList(request.getMallID(), request.getShopIdList(), 0, request.getPageIndex(), request.getPageSize());
        if (tuanItem.getTotalCount() > 0) {
            List<TuanOffer> tuanList = tuanItem.getData();
            if (tuanList != null && !tuanList.isEmpty()) {
                for (TuanOffer item : tuanList) {
                    marketList.add(changeTuan(item));
                }
            }
        }
        return ResultVOUtil.success(new Pager<>(request.getPageIndex(), request.getPageSize(), tuanItem.getTotalCount(), marketList));
    }

    /**
     * 判断是否存在促销团购
     *
     * @param request 请求参数
     * @return 是否存在促销团购响应
     */
    public ResultVO<MarketItem> getIsHasMarket(GetIsHasMarketRequest request) {
        if (request == null || request.getMallID() < 1) {
            return ResultVOUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR);
        }
        MarketItem model = new MarketItem();
        boolean isExists = tuanRepository.getIsHasMarket(request.getMallID(), request.getShopIdList());
        model.setIsHasMarket(isExists);
        return ResultVOUtil.success(model);
    }

    /**
     * 获取列表
     *
     * @param request 请求参数
     * @return 消费卡列表响应
     */
    public ResultVO<List<GetConsumeCardListModel>> getConsumeCardListResponse(GetMarketRequest request) {
        if (request == null || request.getMarketType() != 3 || request.getMallID() < 1) {
            return ResultVOUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR);
        }

        List<Category> categoryList = categoryRepository.getCategoryList(request.getMallID());
        List<GetConsumeCardListModel> list = new ArrayList<>();
        String shopKey = !request.getShopIdList().isEmpty() ? request.getShopIdList().stream().map(String::valueOf).collect(Collectors.joining(",")) : "0";

        List<TuanOffer> tuanList = TuanLocalCache.<List<TuanOffer>>getInstance().getCache(
                String.format("%d_%s_0_%d_%d_getstatisticslist", request.getMallID(), shopKey, request.getPageIndex(), request.getPageSize()),
                () -> getStatisticsList(request),
                600, true
        );

        if (tuanList != null && !tuanList.isEmpty()) {
            for (TuanOffer item : tuanList) {
                list.add(getConsumeModel(item, categoryList));
            }
        }

        return ResultVOUtil.success(list);
    }

    /**
     * 名称+类型
     *
     * @param request 请求参数
     * @return 推荐页面列表响应
     */
    public ResultVO<Pager<GetRecommendListItem>> getRecommendList(GetRecommendRequest request) {
        if (request == null || request.getMarketType() < 3 || request.getMarketType() > 5 || request.getMallID() < 1) {
            return ResultVOUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR);
        }

        String requestKey = String.format("%d_%d_%s_%d_%d_getrecommendlist", request.getMallID(), request.getMarketType(), request.getName(), request.getPageIndex(), request.getPageSize());
        Pager<TuanOffer> getRecommendListTuple = TuanLocalCache.<Pager<TuanOffer>>getInstance().getCache(
                requestKey,
                () -> tuanRepository.getRecommendList(request.getMallID(), request.getName(), request.getMarketType(), request.getPageIndex(), request.getPageSize()),
                300, true
        );

        List<GetRecommendListItem> list = new ArrayList<>();
        for (TuanOffer item : getRecommendListTuple.getData()) {
            GetRecommendListItem recommendItem = new GetRecommendListItem();
            recommendItem.setID(item.getId());
            recommendItem.setName(item.getName());
            recommendItem.setMarketType(request.getMarketType());
            recommendItem.setEffectTime(item.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "~" + item.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            list.add(recommendItem);
        }

        return ResultVOUtil.success(new Pager<>(getRecommendListTuple.getPageIndex(), getRecommendListTuple.getPageSize(), getRecommendListTuple.getTotalCount(), list));
    }

    /**
     * Id集合查询
     */
    public ResultVO<List<GetMarketListByIdListItem>> getMarketListByIdList(GetMarketListByIdListRequest request) {
        String requestKey = request.getMallID() + "_" + request.getMarketType() + "_" + request.getStatus() + "_" + request.getIdList().stream()
                .map(String::valueOf).collect(Collectors.joining(",")) + "_getmarketlistbyidlist";
        List<TuanOffer> tuanList = TuanLocalCache.<List<TuanOffer>>getInstance().getCache(requestKey,
                () -> tuanRepository.getListIdList(request.getMallID(), request.getMarketType(), request.getIdList(), request.getStatus()),
                300, true);
        List<Category> categoryList = categoryRepository.getCategoryList(request.getMallID());
        List<GetMarketListByIdListItem> list = new ArrayList<>();
        if (tuanList != null && !tuanList.isEmpty()) {
            for (TuanOffer item : tuanList) {
                //TuanDetail detail = detailList.stream().filter(x -> x.getID().equals(item.getID())).findFirst().orElse(null);
                list.add(getTuanListByIdModel(item, categoryList));
            }
        }
        return ResultVOUtil.success(list);
    }


    /**
     * 综合处理
     *
     * @param request 请求参数
     * @return 团购列表
     */
    private List<TuanOffer> getStatisticsList(GetMarketRequest request) {
        List<TuanOffer> list = new ArrayList<>();
        String shopKey = !request.getShopIdList().isEmpty() ? request.getShopIdList().stream().map(String::valueOf).collect(Collectors.joining(",")) : "0";
        List<TuanOffer> gtWeightList = TuanLocalCache.<List<TuanOffer>>getInstance().getCache(
                String.format("%d_%s_gettuanlistbygtweight", request.getMallID(), shopKey),
                () -> getTuanListByGtWeight(request),
                300, true
        );

        if (gtWeightList != null && !gtWeightList.isEmpty()) {
            list.addAll(gtWeightList);
        }

        if (list.size() >= request.getPageSize()) {
            return list;
        }

        int searchCount = (request.getPageSize() - list.size()) * 3;
        List<TuanOffer> eqWeightList = TuanLocalCache.<List<TuanOffer>>getInstance().getCache(
                String.format("%d_%s_%d_gettuanlistbyeqweight", request.getMallID(), shopKey, searchCount),
                () -> getTuanListByEqWeight(request, searchCount),
                300, true
        );

        if (eqWeightList != null && !eqWeightList.isEmpty()) {
            int needCount = request.getPageSize() - list.size();
            List<TuanOffer> tuanList = getRadomTuanList(eqWeightList, needCount);
            list.addAll(tuanList);
        }

        return list;
    }

    /**
     * 查询排序大于0的
     *
     * @param request 请求参数
     * @return 团购列表
     */
    private List<TuanOffer> getTuanListByGtWeight(GetMarketRequest request) {
        return tuanRepository.getConsumeCardList(request.getMallID(), request.getShopIdList(), 0, request.getPageIndex(), request.getPageSize(), 1);
    }

    /**
     * 查询排序等于0的
     *
     * @param request     请求参数
     * @param maxPageSize 最大页大小
     * @return 团购列表
     */
    private List<TuanOffer> getTuanListByEqWeight(GetMarketRequest request, int maxPageSize) {
        return tuanRepository.getConsumeCardList(request.getMallID(), request.getShopIdList(), 0, request.getPageIndex(), maxPageSize, 2);
    }

    /**
     * 随机
     *
     * @param list  团购列表
     * @param count 数量
     * @return 随机团购列表
     */
    private List<TuanOffer> getRadomTuanList(List<TuanOffer> list, int count) {
        if (count >= list.size()) {
            return list;
        }
        List<TuanOffer> tuanList = new ArrayList<>();
        while (tuanList.size() < count) {
            int index = ThreadLocalRandom.current().nextInt(list.size());
            tuanList.add(list.get(index));
            list.remove(index);
        }
        return tuanList;
    }

    private MarketModel changeTuan(TuanOffer tuan) {
        MarketModel marketModel = new MarketModel();
        marketModel.setActType(3);
        marketModel.setActID(tuan.getId());
        marketModel.setTuanType(tuan.getType());
        marketModel.setName(tuan.getName());
        marketModel.setPayType(2);
        marketModel.setScribePrice(Double.parseDouble(tuan.getMarketPrice().toString()));
        marketModel.setAmount(getTuanAmount(tuan));
        marketModel.setBonus(getTuanBonus(tuan));
        marketModel.setStartTime(tuan.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        marketModel.setEndTime(tuan.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        marketModel.setPhoto(tuan.getBigImage());
        marketModel.setUrl(getTuanDetailUrl(tuan));
        return marketModel;
    }

    /**
     * 获取价格
     *
     * @param tuan 团购对象
     * @return 价格
     */
    private double getTuanAmount(TuanOffer tuan) {
        double amount = 0;
        if (tuan.getType() == TuanType.Group.getCode()) {
            amount = Double.parseDouble(tuan.getGroupPrice().toString());
        } else if (tuan.getType() == TuanType.Flash.getCode()) {
            amount = Double.parseDouble(tuan.getPrice().toString());
        } else {
            amount = Double.parseDouble(tuan.getPrice().toString());
        }
        return amount;
    }

    /**
     * 获取积分
     *
     * @param tuan 团购对象
     * @return 积分
     */
    private double getTuanBonus(TuanOffer tuan) {
        double bonus = 0;
        if (tuan.getType() == TuanType.Group.getCode()) {
            bonus = tuan.getIsAllowScoreDeduct() ? tuan.getGroupPayScore() : 0;
        } else if (tuan.getType() == TuanType.Flash.getCode()) {
            bonus = tuan.getIsAllowScoreDeduct() ? Double.parseDouble(tuan.getTuanPayAmount().toString()) : 0;
        } else {
            bonus = tuan.getIsAllowScoreDeduct() ? tuan.getMinDeductScore() : 0;
        }
        return bonus;
    }

    private String getTuanDetailUrl(TuanOffer tuan) {
        return String.format(tuanDetailLinkUrl, tuan.getMallId(), tuan.getId());
    }

    private GetConsumeCardListModel getConsumeModel(TuanOffer tuan, List<Category> categories) {
        String article = "本团购";
        if (tuan.getNeedMallCard()) {
            if (tuan.getMallCardTypes() != null && !tuan.getMallCardTypes().isEmpty()) {
                article += "仅限:" + tuan.getMallCardTypes().stream().map(MallCardTypeObj::getName).collect(Collectors.joining(",")) + "会员领取";
            }
        }
        if (tuan.getBuyLimit() > 0) {
            article += (isCanAdd(article) ? "" : "," + String.format("每位用户最多可购买%d份", tuan.getBuyLimit()));
        }
        if (tuan.getBuyLimitParams() != null) {
            if (tuan.getBuyLimitParams().getDayBuyLimit() > 0) {
                article += (isCanAdd(article) ? "" : "," + String.format("每日可购买%d份", tuan.getBuyLimitParams().getDayBuyLimit()));
            } else if (tuan.getBuyLimitParams().getWeekBuyLimit() > 0) {
                article += (isCanAdd(article) ? "" : "," + String.format("每周可购买%d份", tuan.getBuyLimitParams().getWeekBuyLimit()));
            } else if (tuan.getBuyLimitParams().getMonthBuyLimit() > 0) {
                article += (isCanAdd(article) ? "" : "," + String.format("每月可购买%d份", tuan.getBuyLimitParams().getMonthBuyLimit()));
            }

            if (tuan.getBuyLimitParams().getSingleBuyLimit() > 0) {
                article += (isCanAdd(article) ? "" : "," + String.format("单笔订单限购%d份", tuan.getBuyLimitParams().getSingleBuyLimit()));
            }
        }

        String categoryName = "";
        if (categories != null && !categories.isEmpty()) {
            Category categoryEn = categories.stream().filter(x -> x.getId() == tuan.getCategoryId()).findFirst().orElse(null);
            if (categoryEn != null) {
                categoryName = categoryEn.getName();
            }
        }

        GetConsumeCardListModel model = new GetConsumeCardListModel();
        model.setActType(3);
        model.setActID(tuan.getId());
        model.setActStatus(tuan.getBeginTime().isAfter(LocalDateTime.now()) ? 1 : 2);
        model.setTuanType(tuan.getType());
        model.setName(tuan.getName());
        model.setPayType(2);
        model.setScribePrice(Double.parseDouble(tuan.getMarketPrice().toString()));
        model.setAmount(getTuanAmount(tuan));
        model.setBonus(getTuanBonus(tuan));
        model.setStartTime(tuan.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        model.setEndTime(tuan.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        model.setUrl(getTuanDetailUrl(tuan));
        model.setArticle(article);
        model.setPact("");
        model.setPhoto(tuan.getBigImage());
        model.setPhotoForList(tuan.getSmallImage());
        model.setScopeType(tuan.getScopeType());
        model.setShopIDList(tuan.getShopIdList());
        model.setPromotionGroup(categoryName);
        model.setSort(tuan.getWeight());
        return model;
    }

    private GetMarketListByIdListItem getTuanListByIdModel(TuanOffer tuan, List<Category> categories) {
        String article = "本团购";
        if (tuan.getNeedMallCard()) {
            if (tuan.getMallCardTypes() != null && !tuan.getMallCardTypes().isEmpty()) {
                article += "仅限:" + tuan.getMallCardTypes().stream().map(MallCardTypeObj::getName).collect(Collectors.joining(",")) + "会员领取";
            }
        }
        if (tuan.getBuyLimit() > 0) {
            article += (isCanAdd(article) ? "" : ",") + "每位用户最多可购买" + tuan.getBuyLimit() + "份";
        }
        if (tuan.getBuyLimitParams() != null) {
            if (tuan.getBuyLimitParams().getDayBuyLimit() > 0) {
                article += (isCanAdd(article) ? "" : ",") + "每日可购买" + tuan.getBuyLimitParams().getDayBuyLimit() + "份";
            } else if (tuan.getBuyLimitParams().getWeekBuyLimit() > 0) {
                article += (isCanAdd(article) ? "" : ",") + "每周可购买" + tuan.getBuyLimitParams().getWeekBuyLimit() + "份";
            } else if (tuan.getBuyLimitParams().getMonthBuyLimit() > 0) {
                article += (isCanAdd(article) ? "" : ",") + "每月可购买" + tuan.getBuyLimitParams().getMonthBuyLimit() + "份";
            }

            if (tuan.getBuyLimitParams().getSingleBuyLimit() > 0) {
                article += (isCanAdd(article) ? "" : ",") + "单笔订单限购" + tuan.getBuyLimitParams().getSingleBuyLimit() + "份";
            }
        }

        String categoryName = "";
        if (categories != null && !categories.isEmpty()) {
            Category categoryEn = categories.stream().filter(x -> x.getId() == tuan.getCategoryId()).findFirst().orElse(null);
            if (categoryEn != null) {
                categoryName = categoryEn.getName();
            }
        }

        GetMarketListByIdListItem item = new GetMarketListByIdListItem();
        item.setActType(3);
        item.setActID(tuan.getId());
        item.setActStatus(tuan.getBeginTime().isAfter(LocalDateTime.now()) ? 1 : 2);
        item.setTuanType(tuan.getType());
        item.setName(tuan.getName());
        item.setPayType(2);
        item.setScribePrice(Double.parseDouble(tuan.getMarketPrice().toString()));
        item.setAmount(getTuanAmount(tuan));
        item.setBonus(getTuanBonus(tuan));
        item.setStartTime(tuan.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        item.setEndTime(tuan.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        item.setUrl(getTuanDetailUrl(tuan));
        item.setArticle(article);
        item.setPact("");
        item.setPhoto(tuan.getBigImage());
        item.setPhotoForList(tuan.getSmallImage());
        item.setScopeType(tuan.getScopeType());
        item.setShopIDList(tuan.getShopIdList());
        item.setPromotionGroup(categoryName);
        item.setSort(tuan.getWeight());
        item.setStatus(tuan.getStatus());

        return item;
    }

    private boolean isCanAdd(String article) {
        return "本团购".equals(article);
    }
}
