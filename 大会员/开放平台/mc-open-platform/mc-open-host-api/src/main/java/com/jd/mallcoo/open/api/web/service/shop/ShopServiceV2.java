package com.jd.mallcoo.open.api.web.service.shop;

import com.jd.mallcoo.open.api.web.client.mall.MallClient;
import com.jd.mallcoo.open.api.web.enums.*;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.mall.*;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.shop.v2.*;
import com.jd.mallcoo.open.api.web.model.shop.v2.param.*;
import com.jd.mallcoo.open.api.web.util.ImageUtil;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 商家服务V2
 * 单日调用量最高: 1万次
 */
@Slf4j
@Service
public class ShopServiceV2 {

    @Autowired
    private MallClient mallClient;

    @Autowired
    private ImageUtil imageUtil;

    /**
     * 获取商户ID
     * 根据多种方式获取商户ID: shopID, crmShopID, devShopID
     *
     * @param mallID 商场ID
     * @param shopID 该商户在猫酷系统中的唯一编号
     * @param crmShopID 该商户在商场CRM系统中的唯一编号
     * @param devShopID 该商户在本开发者中的唯一编号
     * @param devID 开发者ID
     * @return 商户ID,找不到返回0
     */
    public Long getShopID(Long mallID, Long shopID, String crmShopID, String devShopID, Long devID) {
        try {
            log.info("V2-获取商户ID - MallID: {}, ShopID: {}, CrmShopID: {}, DevShopID: {}, DevID: {}",
                    mallID, shopID, crmShopID, devShopID, devID);

            // 优先使用shopID
            if (shopID != null && shopID > 0) {
                GetShopInfoRequest request = new GetShopInfoRequest();
                request.setMallID(mallID);
                request.setShopID(shopID);

                ShopInfoResponse data = mallClient.getShopInfo(request);

                if (data != null && data.getStatus() != null
                        && data.getStatus() == ShopStatus.NORMAL.getCode()) {
                    return data.getShopID();
                }
            }

            // 使用crmShopID
            if (!StringUtils.isEmpty(crmShopID)) {
                GetShopInfoRequest request = new GetShopInfoRequest();
                request.setMallID(mallID);
                request.setShopID(0L);
                request.setShopCode(crmShopID);

                ShopInfoResponse data = mallClient.getShopInfo(request);

                if (data != null && data.getStatus() != null
                        && data.getStatus() == ShopStatus.NORMAL.getCode()) {
                    return data.getShopID();
                }
            }

            // 使用devShopID (需要ThirdPartyShopCodeRepository)
            if (!StringUtils.isEmpty(devShopID) && devID != null && devID > 0) {
                // TODO: 调用ThirdPartyShopCodeRepository获取映射关系
                log.warn("ShopServiceV2.getShopID - 需要通过DevShopID查询(需要ThirdPartyShopCodeRepository)");
            }

            return 0L;

        } catch (Exception ex) {
            log.error("V2-获取商户ID异常 - MallID: {}, ShopID: {}, CrmShopID: {}", mallID, shopID, crmShopID, ex);
            return 0L;
        }
    }

    /**
     * 获取商户信息(包括已删除和冻结的商户)
     *
     * @param mallID 商场ID
     * @param shopID 该商户在猫酷系统中的唯一编号
     * @param crmShopID 该商户在商场CRM系统中的唯一编号
     * @param devShopID 该商户在本开发者中的唯一编号
     * @param devID 开发者ID
     * @return 商户信息响应
     */
    public ShopInfoResponse getShop(Long mallID, Long shopID, String crmShopID,
                                    String devShopID, Long devID) {
        try {
            log.info("V2-获取商户信息 - MallID: {}, ShopID: {}, CrmShopID: {}, DevShopID: {}, DevID: {}",
                    mallID, shopID, crmShopID, devShopID, devID);

            ShopInfoResponse shop = null;

            // 优先使用shopID
            if (shopID != null && shopID > 0) {
                GetShopInfoRequest request = new GetShopInfoRequest();
                request.setMallID(mallID);
                request.setShopID(shopID);
                request.setIsIgnoredStatus(true);
                shop = mallClient.getShopInfo(request);
            }

            // 使用crmShopID
            if (shop == null && !StringUtils.isEmpty(crmShopID)) {
                GetShopInfoRequest request = new GetShopInfoRequest();
                request.setMallID(mallID);
                request.setShopID(0L);
                request.setShopCode(crmShopID);
                request.setIsIgnoredStatus(true);
                shop = mallClient.getShopInfo(request);
            }

            // 使用devShopID (需要ThirdPartyShopCodeRepository)
            if (shop == null && !StringUtils.isEmpty(devShopID) && devID != null && devID > 0) {
                // TODO: 调用ThirdPartyShopCodeRepository获取映射关系后再查询
                log.warn("ShopServiceV2.getShop - 需要通过DevShopID查询(需要ThirdPartyShopCodeRepository)");
            }

            return shop;

        } catch (Exception ex) {
            log.error("V2-获取商户信息异常 - MallID: {}, ShopID: {}, CrmShopID: {}", mallID, shopID, crmShopID, ex);
            return null;
        }
    }

    /**
     * 新增商家
     * 单日调用量最高: 1万次
     *
     * @param basicInfo 基础信息
     * @param param 新增商家参数
     * @return 新增商家响应
     */
    public APIResponse<ShopFieldReturnModel> addShopField(BasicInfo basicInfo, AddShopFieldParam param) {
        try {
            log.info("V2-新增商家开始 - MallID: {}, AppID: {}, ShopName: {}",
                    basicInfo.getMallID(), basicInfo.getAppID(), param.getName());

            // 处理楼层列表
            List<ShopFloorInfo> shopFloorList = new ArrayList<>();
            if (param.getShopFloorList() != null && !param.getShopFloorList().isEmpty()) {
                shopFloorList = param.getShopFloorList().stream().map(x -> {
                    ShopFloorInfo floor = new ShopFloorInfo();
                    floor.setFloorID(x.getFloorID() != null ? x.getFloorID().longValue() : null);
                    floor.setFloorName(x.getFloorName());
                    floor.setDoorNo(x.getDoorNo());
                    return floor;
                }).collect(Collectors.toList());
            }

            // 处理电话列表
            List<TelphoneInfo> telphoneList = new ArrayList<>();
            if (param.getTelphoneList() != null && !param.getTelphoneList().isEmpty()) {
                telphoneList = param.getTelphoneList().stream().map(x -> {
                    TelphoneInfo tel = new TelphoneInfo();
                    tel.setPhone(x.getPhone());
                    tel.setPhoneRemark(x.getPhoneRemark());
                    return tel;
                }).collect(Collectors.toList());
            }

            // 处理图片上传
            String logo = param.getLogo();
            String photo = param.getPhoto();

            try {
                if (!StringUtils.isEmpty(param.getLogo())) {
                    ImageUtil.Upload2Result imgResult = imageUtil.upload2(param.getLogo());
                    if (!StringUtils.isEmpty(imgResult.getErr()) && imgResult.getFilePath() == null) {
                        return ResponseBuilder.create(ClientCode.FAIL, "图片上传失败:" + imgResult.getErr());
                    }
                    if (imgResult.getFilePath() != null) {
                        logo = "sp_mall/" + imgResult.getFilePath();
                    }
                }
                if (!StringUtils.isEmpty(param.getPhoto())) {
                    ImageUtil.Upload2Result imgResult = imageUtil.upload2(param.getPhoto());
                    if (!StringUtils.isEmpty(imgResult.getErr()) && imgResult.getFilePath() == null) {
                        return ResponseBuilder.create(ClientCode.FAIL, "图片上传失败:" + imgResult.getErr());
                    }
                    if (imgResult.getFilePath() != null) {
                        photo = "sp_mall/" + imgResult.getFilePath();
                    }
                }
            } catch (Exception e) {
                return ResponseBuilder.create(ClientCode.FAIL, "图片上传失败:" + e.getMessage());
            }

            // 构建请求
            AddShopFieldRequest request = new AddShopFieldRequest();
            request.setMallID(basicInfo.getMallID());
            request.setName(urlDecode(param.getName()));
            request.setShopCode(urlDecode(param.getCrmShopID()));
            request.setSecondaryName(urlDecode(param.getSecondaryName()));
            request.setPinYin(param.getPinYin());
            request.setCommercialTypeID(param.getCommercialTypeID());
            request.setSubCommercialTypeID(param.getSubCommercialTypeID());
            request.setShopType(param.getShopType() != null ? param.getShopType().getValue() : null);
            request.setShopMode(param.getShopMode() != null ? param.getShopMode().getValue() : null);
            request.setArea(param.getArea());
            request.setDesc(urlDecode(param.getDesc()));
            request.setAddress(urlDecode(param.getAddress()));
            request.setLogo(logo);
            request.setPhoto(photo);
            request.setStatus(param.getStatus() != null ? param.getStatus() : null);
            request.setShopFloorList(shopFloorList);
            request.setTelphoneList(telphoneList);
            request.setBusinessHours(param.getBusinessHours());
            request.setBlockID(param.getBlockID());
            request.setOpStatus(param.getOpStatus() != null ? param.getOpStatus().getValue() : null);
            request.setMainID(param.getMainShopID());
            request.setUpdatorID(0L);
            request.setUpdator("开放平台(" + basicInfo.getAppID() + ")");

            // 调用Mall服务
            AddShopFieldResponse data = mallClient.addShopField(request);

            if (data == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "服务调用失败");
            }

            ShopFieldReturnModel ret = new ShopFieldReturnModel();
            ret.setMcShopID(data.getShopID());
            ret.setCrmShopID(data.getShopCode());

            // TODO: 新增开发者商户外部关系
            // await tpscRep.AddDevShop(basicInfo.getMallID(), basicInfo.getDevID(), ret.getMcShopID(), param.getDevShopID());

            return ResponseBuilder.success(ret);

        } catch (Exception ex) {
            log.error("V2-新增商家异常 - MallID: " + basicInfo.getMallID(), ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 更新商户属性字段
     *
     * @param mallID 商场ID
     * @param appID 应用ID
     * @param shopID 商户ID
     * @param param 更新商户字段参数
     * @return 更新商户响应
     */
    public APIResponse<ShopFieldReturnModel> updateShopField(Long mallID, String appID, Long shopID,
                                                              UpdateShopFieldParam param) {
        try {
            log.info("V2-更新商户属性字段开始 - MallID: {}, AppID: {}, ShopID: {}", mallID, appID, shopID);

            // 处理楼层列表
            List<ShopFloorInfo> shopFloorList = new ArrayList<>();
            if (param.getShopFloorList() != null && !param.getShopFloorList().isEmpty()) {
                shopFloorList = param.getShopFloorList().stream().map(x -> {
                    ShopFloorInfo floor = new ShopFloorInfo();
                    floor.setFloorID(x.getFloorID() != null ? x.getFloorID().longValue() : null);
                    floor.setFloorName(x.getFloorName());
                    floor.setDoorNo(x.getDoorNo());
                    return floor;
                }).collect(Collectors.toList());
            }

            // 处理电话列表
            List<TelphoneInfo> telphoneList = new ArrayList<>();
            if (param.getTelphoneList() != null && !param.getTelphoneList().isEmpty()) {
                telphoneList = param.getTelphoneList().stream().map(x -> {
                    TelphoneInfo tel = new TelphoneInfo();
                    tel.setPhone(x.getPhone());
                    tel.setPhoneRemark(x.getPhoneRemark());
                    return tel;
                }).collect(Collectors.toList());
            }

            // 处理图片上传
            String logo = param.getLogo();
            String photo = param.getPhoto();

            try {
                if (!StringUtils.isEmpty(param.getLogo())) {
                    ImageUtil.Upload2Result imgResult = imageUtil.upload2(param.getLogo());
                    if (!StringUtils.isEmpty(imgResult.getErr()) && imgResult.getFilePath() == null) {
                        return ResponseBuilder.create(ClientCode.FAIL, "图片上传失败:" + imgResult.getErr());
                    }
                    if (imgResult.getFilePath() != null) {
                        logo = "sp_mall/" + imgResult.getFilePath();
                    }
                }
                if (!StringUtils.isEmpty(param.getPhoto())) {
                    ImageUtil.Upload2Result imgResult = imageUtil.upload2(param.getPhoto());
                    if (!StringUtils.isEmpty(imgResult.getErr()) && imgResult.getFilePath() == null) {
                        return ResponseBuilder.create(ClientCode.FAIL, "图片上传失败:" + imgResult.getErr());
                    }
                    if (imgResult.getFilePath() != null) {
                        photo = "sp_mall/" + imgResult.getFilePath();
                    }
                }
            } catch (Exception e) {
                return ResponseBuilder.create(ClientCode.FAIL, "图片上传失败:" + e.getMessage());
            }

            // 构建请求
            UpdateShopFieldRequest request = new UpdateShopFieldRequest();
            request.setMallID(mallID);
            request.setShopID(shopID);
            request.setName(urlDecode(param.getName()));
            request.setSecondaryName(urlDecode(param.getSecondaryName()));
            request.setPinYin(param.getPinYin());
            request.setCommercialTypeID(param.getCommercialTypeID());
            request.setSubCommercialTypeID(param.getSubCommercialTypeID());
            request.setShopType(param.getShopType() != null ? param.getShopType().getValue() : null);
            request.setShopMode(param.getShopMode() != null ? param.getShopMode().getValue() : null);
            request.setStatus(param.getStatus() != null ? param.getStatus().getValue() : null);
            request.setArea(param.getArea());
            request.setDesc(urlDecode(param.getDesc()));
            request.setAddress(urlDecode(param.getAddress()));
            request.setLogo(logo);
            request.setPhoto(photo);
            request.setShopFloorList(shopFloorList);
            request.setTelphoneList(telphoneList);
            request.setBusinessHours(param.getBusinessHours());
            request.setBlockID(param.getBlockID());
            request.setMainID(param.getMainShopID());
            request.setShopCode(urlDecode(param.getShopCode()));
            request.setUpdatorID(0L);
            request.setUpdator("开放平台(" + appID + ")");

            // 调用Mall服务
            UpdateShopFieldResponse data = mallClient.updateShopFieldV2(request);

            if (data == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "服务调用失败");
            }

            ShopFieldReturnModel ret = new ShopFieldReturnModel();
            ret.setMcShopID(data.getShopID());
            ret.setCrmShopID(data.getShopCode());

            return ResponseBuilder.success(ret);

        } catch (Exception ex) {
            log.error("V2-更新商户属性字段异常 - MallID: {}, ShopID: {}", mallID, shopID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 获取商家详情
     *
     * @param mallID 商场ID
     * @param mcShopID 猫酷商户ID
     * @param crmShopID CRM商户ID
     * @param devShopID 开发者商户ID
     * @param devID 开发者ID
     * @return 商家详情
     */
    public APIResponse<ShopDetailModel> getDetailAsync(Long mallID, Long mcShopID, String crmShopID,
                                                         String devShopID, Long devID) {
        try {
            log.info("V2-获取商家详情开始 - MallID: {}, McShopID: {}, CrmShopID: {}, DevShopID: {}, DevID: {}",
                    mallID, mcShopID, crmShopID, devShopID, devID);

            // 获取商户信息
            ShopInfoResponse data = getShop(mallID, mcShopID, crmShopID, devShopID, devID);

            if (data == null) {
                return ResponseBuilder.create(ClientCode.SHOP_IS_NULL);
            }

            // 检查商户状态
            if (data.getStatus() != null && data.getStatus() == ShopStatus.FREEZED.getCode()) {
                return ResponseBuilder.create(ClientCode.SHOP_IS_FREEZED);
            }

            if (data.getStatus() != null && data.getStatus() == ShopStatus.DELETED.getCode()) {
                return ResponseBuilder.create(ClientCode.SHOP_IS_NULL);
            }

            // 处理楼层信息
            ShopFloor shopFloor = new ShopFloor();
            List<ShopFloor> shopFloorList = new ArrayList<>();
            if (data.getShopFloorList() != null && !data.getShopFloorList().isEmpty()) {
                shopFloorList = data.getShopFloorList().stream().map(sf -> {
                    ShopFloor floor = new ShopFloor();
                    floor.setFloorID(sf.getFloorID());
                    floor.setFloorName(sf.getFloorName());
                    floor.setDoorNo(sf.getDoorNo());
                    return floor;
                }).collect(Collectors.toList());
                shopFloor = shopFloorList.get(0);
            }

            // 取固话首条
            String phone = "";
            if (data.getTelphoneList() != null && !data.getTelphoneList().isEmpty()) {
                phone = data.getTelphoneList().get(0).getPhone();
            }

            // 构建返回结果
            ShopDetailModel result = new ShopDetailModel();
            result.setId(data.getShopID());
            result.setCrmShopID(data.getShopCode());
            result.setName(data.getShopName());
            result.setSecondaryName(data.getSecondaryName());
            result.setPhoto(ImageUtil.getPhotoByUrl(data.getPhoto()));
            result.setLogo(ImageUtil.getPhotoByUrl(data.getLogo()));
            result.setTagList(data.getTagList());
            result.setShopType(data.getShopType() != null ? ShopType.fromValue(data.getShopType()) : null);
            result.setCommercialTypeID(longToInteger(data.getCommercialTypeID()));
            result.setCommercialTypeName(data.getCommercialTypeName());
            result.setSubCommercialTypeID(longToInteger(data.getSubCommercialTypeID()));
            result.setSubCommercialTypeName(data.getSubCommercialTypeName());
            result.setFloorID(shopFloor.getFloorID());
            result.setFloorName(shopFloor.getFloorName());
            result.setBlockID(longToInteger(data.getBlockID()));
            result.setBlockName(data.getBlockName());
            result.setDoorNo(shopFloor.getDoorNo());
            result.setShopFloorList(shopFloorList);
            result.setPerCost(data.getPerCost());
            result.setPhone(phone);
            result.setDesc(data.getDesc());
            result.setPromotionEndTime(data.getPromotionEndTime());
            result.setPromotionInfo(data.getPromotionInfo());
            result.setOpStatus(data.getOpStatus() != null ? ShopOperatingStatus.fromValue(data.getOpStatus()) : null);
            result.setBusinessHours(data.getBusinessHours());
            result.setArea(data.getArea());
            result.setMainShopID(data.getMainID() != null ? String.valueOf(data.getMainID()) : null);
            result.setCorner(data.getCorner());
            result.setAddress(data.getAddress());

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("V2-获取商家详情异常 - MallID: {}, McShopID: {}, CrmShopID: {}",
                    mallID, mcShopID, crmShopID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * Long转Integer辅助方法
     */
    private Integer longToInteger(Long value) {
        if (value == null) {
            return null;
        }
        return value.intValue();
    }

    /**
     * URL解码辅助方法
     */
    private String urlDecode(String value) {
        if (StringUtils.isEmpty(value)) {
            return value;
        }
        try {
            return URLDecoder.decode(value, "UTF-8");
        } catch (UnsupportedEncodingException e) {
            log.warn("URL解码失败: {}", value);
            return value;
        }
    }
}
