package com.jd.mallcoo.tuan.service.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.service.contract.dto.TuanResultModel;
import com.jd.mallcoo.tuan.service.contract.request.*;
import com.jd.mallcoo.tuan.service.contract.response.TuanListResultModel;
import com.jd.mallcoo.tuan.service.core.client.MallApiClient;
import com.jd.mallcoo.tuan.service.core.client.request.GetShopGrouponIDListRequest;
import com.jd.mallcoo.tuan.service.core.repository.mongo.TuanDetailRepository;
import com.jd.mallcoo.tuan.service.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.utils.ResponseUtil;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.pojo.mongo.TuanDetail;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import com.jd.mallcoo.tuan.pojo.mongo.model.MallCardTypeObj;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.env.Environment;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class TuanQueryService {

    @Autowired
    private TuanRepository tuanRepository;
    @Autowired
    private TuanDetailRepository tuanDetailRepository;
    @Autowired
    private MallApiClient mallApiClient;
    @Autowired
    private Environment environment;

    private static final int QueryMaximumLimit = 100;

    /**
     * 获取团购列表
     */
    public ResultVO<TuanListResultModel> getTuanList(GetTuanList param) {
        TuanListResultModel resultData = new TuanListResultModel();
        List<Long> mallIdList = new ArrayList<>();
        mallIdList.add(param.getMallID());

        Pager<TuanOffer> pager = tuanRepository.getTuan(mallIdList, param.getCategoryID(), param.getTuanName(), param.isPaging(), param.getPageIndex(), param.getPageSize(), param.getTuanType(), param.getShowLimit(), param.getTuanSort(), param.getShowHide());

        if (pager != null && pager.getData() != null && !pager.getData().isEmpty()) {
            resultData.setCount(pager.getTotalCount());
            List<Long> tuanIds = pager.getData().stream().map(IncBaseEntity::getId).collect(Collectors.toList());
            List<TuanDetail> details = tuanDetailRepository.getTuanDetailByIds(tuanIds);
            resultData.setTuans(convertToTuanResultModelList(pager.getData(), details));
        }
        return ResultVOUtil.success(resultData);
    }

    /**
     * 通过商场列表查询团购列表
     */
    public ResultVO<TuanListResultModel> getTuanListByMallIds(GetTuanListByMallIdsRequest param) {
        TuanListResultModel resultData = new TuanListResultModel();

        Pager<TuanOffer> pager = tuanRepository.getTuan(param.getMallIDList(), null, param.getTuanName(), param.isPaging(), param.getPageIndex(), param.getPageSize(), param.getTuanType(), param.getShowLimit(), param.getTuanSort(), param.getShowHide());
        if (pager != null && pager.getData() != null && !pager.getData().isEmpty()) {
            resultData.setCount(pager.getTotalCount());
            List<Long> tuanIds = pager.getData().stream().map(IncBaseEntity::getId).collect(Collectors.toList());
            List<TuanDetail> details = tuanDetailRepository.getTuanDetailByIds(tuanIds);
            resultData.setTuans(convertToTuanResultModelList(pager.getData(), details));
        }
        return ResultVOUtil.success(resultData);
    }

    /**
     * 获取商户团购列表
     */
    public ResultVO<TuanListResultModel> getShopTuanList(GetShopTuanListRequest param) {
        TuanListResultModel resultData = new TuanListResultModel();
        // 判断参数是否正确
        if (param.getMallID() < 1 || param.getShopID() < 1) {
            return ResultVOUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR);
        }

        // 先获取当前商户有哪些团购
        GetShopGrouponIDListRequest request = new GetShopGrouponIDListRequest(param.getMallID(), param.getShopID());
        ResultVO<List<Long>> resultVO = mallApiClient.getShopGrouponIDList(request);
        List<Long> dataOrNull = ResponseUtil.getDataOrNull(resultVO);
        List<Long> grouponIDs = Collections.emptyList();
        if (!CollectionUtils.isEmpty(dataOrNull)) {
            grouponIDs = dataOrNull.stream().distinct().toList();
        }
        List<TuanOffer> tuanlist = tuanRepository.getTuanListByTuanIDs(param.getMallID(), grouponIDs);
        List<TuanDetail> details = tuanDetailRepository.getTuanDetailByIds(grouponIDs);
        resultData.setCount(tuanlist.size());
        resultData.setTuans(convertToTuanResultModelList(tuanlist, details));
        return ResultVOUtil.success(resultData);
    }


    public ResultVO<TuanResultModel> getTuan(TuanDetailRequest param) {
        var tuan = tuanRepository.get(param.getTuanId());
        if (tuan == null) {
            return ResultVOUtil.fail("未找到Id为" + param.getTuanId() + "的团购");
        }

        var detail = tuanDetailRepository.get(tuan.getId());
        TuanResultModel tDto = new TuanResultModel();
        tDto.setID(tuan.getId());
        tDto.setBeginTime(tuan.getBeginTime());
        tDto.setBigImage(tuan.getBigImage());
        tDto.setCategoryId(tuan.getCategoryId());
        tDto.setCreateID(tuan.getCreateId());
        tDto.setCreateTime(tuan.getCreateTime());
        tDto.setCreator(tuan.getCreator());
        tDto.setEndTime(tuan.getEndTime());
        tDto.setMallId(tuan.getMallId());
        tDto.setName(tuan.getName());
        tDto.setShelfStatus(tuan.getShelfStatus());
        tDto.setShowBeginTime(tuan.getShowBeginTime());
        tDto.setShowEndTime(tuan.getShowEndTime());
        tDto.setSmallImage(tuan.getSmallImage());
        tDto.setStatus(tuan.getStatus());
        tDto.setStock(tuan.getStock());
        tDto.setUpdateID(tuan.getUpdateId());
        tDto.setPrice(tuan.getPrice());
        tDto.setType(tuan.getType());
        tDto.setUpdateTime(tuan.getUpdateTime());
        tDto.setTuanUrl(getTuanUrl(tuan.getMallId(), tuan.getId()));
        tDto.setUpdator(tuan.getUpdator());
        tDto.setWeight(tuan.getWeight());
        tDto.setMarketPrice(tuan.getMarketPrice());
        tDto.setShowable(!tuan.getIsNotShow());
        tDto.setSaled(tuan.getPreSaled() + tuan.getSaled());
        tDto.setRefundable(tuan.getCanRefund());
        tDto.setBuyLimit(tuan.getBuyLimit());
        tDto.setBuyMinLimit(tuan.getBuyMinLimit());
        tDto.setNeedMallCard(tuan.getNeedMallCard());
        tDto.setMallCardIDs(tuan.getMallCardTypes().stream().mapToLong(MallCardTypeObj::getId).toArray());;
        tDto.setTuanDetail(detail != null ? detail.getDetail() : null);
        tDto.setTuanReadme(detail != null ? detail.getReadme() : null);

        // 补充字段
        // 拼团相关价格
        tDto.setGroupPrice(tuan.getGroupPrice());
        tDto.setGroupMasterPrice(tuan.getGroupMasterPrice());
        // 旧版积分抵扣
        tDto.setMaxDeductScore(tuan.getMaxDeductScore());
        tDto.setMinDeductScore(tuan.getMinDeductScore());
        // 是否允许抵扣积分
        tDto.setAllowScoreDeduct(tuan.getIsAllowScoreDeduct());
        tDto.setAllowDynamicDeduct(tuan.getIsAllowDynamicDeduct() == true);
        tDto.setCompatFullScore(tuan.getIsAllowDynamicDeduct() != null);
        // 动态抵扣积分相关
        tDto.setGroupMasterPayAmount(tuan.getGroupMasterPayAmount());
        tDto.setGroupMasterPayScore(tuan.getGroupMasterPayScore());
        tDto.setGroupPayAmount(tuan.getGroupPayAmount());
        tDto.setGroupPayScore(tuan.getGroupPayScore());
        tDto.setTuanPayAmount(tuan.getTuanPayAmount());
        tDto.setTuanPayScore(tuan.getTuanPayScore());

        return ResultVOUtil.success(tDto);
    }

    /**
     * 根据TuanIds获取团购列表
     */
    public ResultVO<TuanListResultModel> getTuanListByIds(GetTuanListByIdsRequest param) {
        TuanListResultModel resultData = new TuanListResultModel();

        // 判断参数是否正确
        if (param == null || param.getTuanIDList() == null || param.getTuanIDList().isEmpty()) {
            return ResultVOUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR);
        }

        // 最多传入100个
        if (param.getTuanIDList().size() > QueryMaximumLimit) {
            return ResultVOUtil.fail(CodeEnum.QueryNOReachedMaximum);
        }

        List<TuanOffer> tuanlist = tuanRepository.doGetTuanListByTuanIDs(param.getTuanIDList(),
                param.getShowLimit(),
                param.getStatus(),
                param.getShelfStatusType(),
                param.getIsNotShow());
        List<TuanDetail> details = tuanDetailRepository.getTuanDetailByIds(param.getTuanIDList());

        resultData.setCount(tuanlist.size());
        resultData.setTuans(convertToTuanResultModelList(tuanlist, details));
        return ResultVOUtil.success(resultData);
    }






















    /**
     * 转换模型数据
     */
    private List<TuanResultModel> convertToTuanResultModelList(List<TuanOffer> tuanOfferList, List<TuanDetail> details) {
        List<TuanResultModel> result = new ArrayList<>();
        tuanOfferList.forEach(x -> {
            TuanDetail detail = details.stream().filter(c -> c.getId() == x.getId()).findFirst().orElse(null);
            TuanResultModel tDto = new TuanResultModel();
            tDto.setID(x.getId());
            tDto.setName(x.getName());
            tDto.setBeginTime(x.getBeginTime());
            tDto.setCategoryId(x.getCategoryId());
            tDto.setCreateID(x.getCreateId());
            tDto.setCreateTime(x.getCreateTime());
            tDto.setCreator(x.getCreator());
            tDto.setEndTime(x.getEndTime());
            tDto.setMallId(x.getMallId());
            tDto.setPrice(x.getPrice());
            tDto.setShelfStatus(x.getShelfStatus());
            tDto.setShowBeginTime(x.getShowBeginTime());
            tDto.setShowEndTime(x.getShowEndTime());
            tDto.setStatus(x.getStatus());
            tDto.setStock(x.getStock());
            tDto.setType(x.getType());
            tDto.setUpdateID(x.getUpdateId());
            tDto.setUpdateTime(x.getUpdateTime());
            tDto.setUpdator(x.getUpdator());
            tDto.setWeight(x.getWeight());
            tDto.setSmallImage(x.getSmallImage());
            tDto.setBigImage(x.getBigImage());
            tDto.setSaled(x.getPreSaled() + x.getSaled());
            tDto.setRefundable(x.getCanRefund());
            tDto.setShowable(!x.getIsNotShow());
            tDto.setBuyLimit(x.getBuyLimit());
            tDto.setBuyMinLimit(x.getBuyMinLimit());
            tDto.setNeedMallCard(x.getNeedMallCard());
            tDto.setMallCardIDs(x.getMallCardTypes() != null ?
                    x.getMallCardTypes().stream().mapToLong(MallCardTypeObj::getId).toArray() : null);
            tDto.setTuanDetail(detail != null ? detail.getDetail() : null);
            tDto.setTuanReadme(detail != null ? detail.getReadme() : null);
            tDto.setMarketPrice(x.getMarketPrice());

            // 补充字段
            // 拼团相关价格
            tDto.setGroupPrice(x.getGroupPrice());
            tDto.setGroupMasterPrice(x.getGroupMasterPrice());
            // 旧版积分抵扣
            tDto.setMaxDeductScore(x.getMaxDeductScore());
            tDto.setMinDeductScore(x.getMinDeductScore());
            // 是否允许抵扣积分
            tDto.setAllowScoreDeduct(x.getIsAllowScoreDeduct());
            tDto.setAllowDynamicDeduct(x.getIsAllowDynamicDeduct() != null && x.getIsAllowDynamicDeduct());
            tDto.setCompatFullScore(x.getIsAllowDynamicDeduct() != null);
            // 动态抵扣积分相关
            tDto.setGroupMasterPayAmount(x.getGroupMasterPayAmount());
            tDto.setGroupMasterPayScore(x.getGroupMasterPayScore());
            tDto.setGroupPayAmount(x.getGroupPayAmount());
            tDto.setGroupPayScore(x.getGroupPayScore());
            tDto.setTuanPayAmount(x.getTuanPayAmount());
            tDto.setTuanPayScore(x.getTuanPayScore());

            result.add(tDto);
        });
        return result;
    }


    private String getTuanUrl(long mallId, long tid) {
        String domain = "m-t";
        List<String> envs = Arrays.stream(environment.getActiveProfiles()).toList();
        if (envs.contains("dev")) domain = "m-p";
        else if (envs.contains("product")) domain = "m";
        return "https://" + domain + ".mallcoo.cn/a/tuan/" + mallId + "/tuan/detail?tid=" + tid;
    }
}
