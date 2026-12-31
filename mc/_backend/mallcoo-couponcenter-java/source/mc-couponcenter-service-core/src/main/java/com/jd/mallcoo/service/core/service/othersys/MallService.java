package com.jd.mallcoo.service.core.service.othersys;

import java.util.*;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.function.Function;
import java.util.stream.Collectors;

import com.jd.mallcoo.common.apidto.ResponseModel;
import com.jd.mallcoo.common.apidto.mall.entity.GetShopListByIDs;
import com.jd.mallcoo.common.apidto.mall.request.*;
import com.jd.mallcoo.common.apidto.mall.response.GetShopConfigModel;
import com.jd.mallcoo.common.apidto.mall.response.MallConfigModel;
import com.jd.mallcoo.common.apidto.mall.response.MallInfoModel;
import com.jd.mallcoo.common.apidto.mall.response.ShopInfoModel;
import com.jd.mallcoo.common.utils.Tuple;
import com.jd.mallcoo.common.utils.TupleThree;
import com.jd.mallcoo.service.contract.dto.v1.querycvr.entity.MallCommercialType;
import com.jd.mallcoo.service.contract.dto.v1.querycvr.model.ShopVerificationModel;
import com.jd.mallcoo.service.core.client.MallClient;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 商场/商户 相关service
 */
@Service
public class MallService {

    @Autowired
    private MallClient mallClient;

    /**
     * 获取商户验证控件相关数据
     * @param mallID 商场ID
     * @param shopIDs 商户ID集合
     * @return
     */
    public TupleThree<List<ShopVerificationModel>, List<MallCommercialType>, Boolean> getShopVerification(long mallID, List<Long> shopIDs) {
        if (mallID < 1 || shopIDs == null || !shopIDs.iterator().hasNext()) {
            return null;
        }

        // 获取商场配置
        GetMallConfigRequest getMallConfigRequest = new GetMallConfigRequest();
        getMallConfigRequest.setMallID(mallID);
        var getMallConfigResponse = mallClient.getMallConfig(getMallConfigRequest);
        if (getMallConfigResponse.getData() == null) {
            getMallConfigResponse.setData(new MallConfigModel());
            getMallConfigResponse.getData().setHasPasswordForVerify(false);
        }

        // 获取商户基本信息
        GetShopListByIDsRequest getShopListRequest = new GetShopListByIDsRequest();
        getShopListRequest.setMallID(mallID);
        getShopListRequest.setShopIds(shopIDs);
        var getShopListResponse = mallClient.getShopListByIDs(getShopListRequest);
        // 判断业态数据是否为独有业态和商户数据是否存在
        if (getShopListResponse.getData() == null || getShopListResponse.getData().getShopList() == null || getShopListResponse.getData().getShopList().isEmpty()) {
            return new TupleThree<>(null, null, getMallConfigResponse.getData().getHasPasswordForVerify());
        }
        var shopList = getShopListResponse.getData().getShopList();

        // 获取商户配置信息
        GetShopConfigRequest getShopConfigListRequest = new GetShopConfigRequest();
        getShopConfigListRequest.setMallID(mallID);
        getShopConfigListRequest.setShopIDList(shopList.stream().map(GetShopListByIDs::getShopID).collect(Collectors.toList()));
        var getShopConfigListResponse = mallClient.getShopConfigList(getShopConfigListRequest);
        List<GetShopConfigModel> shopConfigList = getShopConfigListResponse.getData();
        if (shopConfigList == null) {
            shopConfigList = new ArrayList<>();
        }
        // 根据ShopID去重
        shopConfigList = shopConfigList.stream()
                .collect(Collectors.collectingAndThen(
                        Collectors.toMap(GetShopConfigModel::getShopID, Function.identity(), (v1, v2) -> v1),
                        map -> new ArrayList<>(map.values())
                ));
        Map<Long, GetShopConfigModel> shopConfigDict = shopConfigList.stream()
                .collect(Collectors.toMap(GetShopConfigModel::getShopID, Function.identity()));

        // 独有业态
        List<MallCommercialType> MCList = new ArrayList<>();
        List<ShopVerificationModel> SList = new ArrayList<>();
        // 通过一级业态ID分组
        Map<Integer, List<GetShopListByIDs>> query = shopList.stream()
                .collect(Collectors.groupingBy(GetShopListByIDs::getCommercialTypeID));

        // 循环取得分组后的业态数据
        for (Map.Entry<Integer, List<GetShopListByIDs>> entry : query.entrySet()) {
            GetShopListByIDs firstShop = entry.getValue().get(0);
            MCList.add(new MallCommercialType(firstShop.getCommercialTypeID(), 0, firstShop.getCommercialTypeName()));
        }

        // 循环生成传输实体
        for (GetShopListByIDs item : shopList) {
            boolean hasPasswordForVerify = false;

            if (shopConfigDict.containsKey(item.getShopID())) {
                hasPasswordForVerify = !shopConfigDict.get(item.getShopID()).getPasswordForVerify().isEmpty();
            }

            SList.add(new ShopVerificationModel(item.getShopID(), item.getName(), item.getLogo(),
                    new MallCommercialType(item.getCommercialTypeID(), 0, item.getCommercialTypeName()),
                    hasPasswordForVerify, null));
        }

        return new TupleThree<>(SList, MCList, getMallConfigResponse.getData().getHasPasswordForVerify());
    }

    /**
     * 根据商户ID 获取商户及其商场名称
     * @param mallID 商场ID
     * @return
     */
    public ResponseModel<MallInfoModel> getMallInfo(long mallID) {
        GetMallInfoRequest getMallRequest = new GetMallInfoRequest();
        getMallRequest.setMallID(mallID);
        return mallClient.getMallInfo(getMallRequest);
    }

    /**
     * 根据商场ID，获取其对应的商场名称
     * @param mallID 商场ID
     * @return
     */
    public String getMallName(long mallID) {
        var getMallResponse = getMallInfo(mallID);
        return getMallResponse.getData() == null ? "" : getMallResponse.getData().getMallName();
    }

    /**
     * 根据商户ID，获取其对应的商户基本信息
     * @param mallID 商场ID
     * @param shopID 商户ID
     * @return
     */
    public ResponseModel<ShopInfoModel> getShopInfo(long mallID, long shopID) {
        GetShopInfoRequest getShopInfoRequest = new GetShopInfoRequest();
        getShopInfoRequest.setMallID(mallID);
        getShopInfoRequest.setShopID(shopID);
        return mallClient.getShopInfo(getShopInfoRequest);
    }

    /**
     * 根据商户ID，获取其对应的商户名称
     * @param mallID 商场ID
     * @param shopID 商户ID
     * @return
     */
    public String getShopName(long mallID, long shopID) {
        var getShopInfoResponse = getShopInfo(mallID, shopID);
        return getShopInfoResponse.getData() == null ? "" : getShopInfoResponse.getData().getShopName();
    }

    /**
     * 根据商场ID，获取商场配置信息
     * @param mallID 商场ID
     * @return
     */
    public MallConfigModel getMallConfig(long mallID) {
        GetMallConfigRequest getMallConfigRequest = new GetMallConfigRequest();
        getMallConfigRequest.setMallID(mallID);
        var getMallConfigResponse = mallClient.getMallConfig(getMallConfigRequest);
        return getMallConfigResponse.getData();
    }

    /**
     * 获取商场是否开启口令核销
     * @param mallID 商场ID
     * @return
     */
    public boolean hasPasswordForVerifyByMall(long mallID) {
        boolean hasPasswordForVerify = false;
        MallConfigModel mallConfig = getMallConfig(mallID);
        if (mallConfig != null) {
            hasPasswordForVerify = mallConfig.getHasPasswordForVerify();
        }

        return hasPasswordForVerify;
    }

    /**
     * 获取系统组件对应Url
     * @param mallID 商场ID
     * @param sysResID 系统组件配置ID
     * @return
     */
    public String getSysResUrl(long mallID, long sysResID) {
        GetSysfunctionUrlRequest sysRequest = new GetSysfunctionUrlRequest();
        sysRequest.setMallID(mallID);
        sysRequest.setSysfunctionResID(sysResID);
        var sysResponse = mallClient.getSysfunctionUrl(sysRequest);
        if (sysResponse.getData() == null || StringUtils.isEmpty(sysResponse.getData().getUrl())) {
            return "";
        }

        return sysResponse.getData().getUrl();
    }
}
