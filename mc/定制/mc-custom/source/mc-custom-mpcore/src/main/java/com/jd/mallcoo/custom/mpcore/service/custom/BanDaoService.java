package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.auto.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.bandao.*;
import com.jd.mallcoo.custom.mp.contract.response.bandao.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.custom.bandao.BanDaoCouponConfigRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.bandao.BanDaoCouponConfig;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 半岛酒店相关服务
 * @author mallcoo
 */
@Service
public class BanDaoService extends ServiceBase {

    @Autowired
    private BanDaoCouponConfigRepository banDaoCouponConfigRepository;

    /**
     * 查询分类类型
     */
    public List<CategoryTypeResponse> getCategoryTypes(BaseMallIDRequest request) {
        List<CategoryTypeResponse> categoryTypes = new ArrayList<>();
        
        // 专属礼赏分类
        CategoryTypeResponse exclusiveCategory = new CategoryTypeResponse();
        exclusiveCategory.setCategoryId("exclusive");
        exclusiveCategory.setCategoryName("专属礼赏");
        exclusiveCategory.setCategoryCode("EXCLUSIVE_PRIVILEGE");
        
        List<CategoryTypeResponse.CategoryItemResponse> exclusiveItems = new ArrayList<>();
        CategoryTypeResponse.CategoryItemResponse item1 = new CategoryTypeResponse.CategoryItemResponse();
        item1.setItemId("exclusive_001");
        item1.setItemName("精品廊奖赏");
        item1.setItemCode("PREMIUM_AWARD_VOUCHER");
        exclusiveItems.add(item1);
        
        CategoryTypeResponse.CategoryItemResponse item2 = new CategoryTypeResponse.CategoryItemResponse();
        item2.setItemId("exclusive_002");
        item2.setItemName("专属礼遇");
        item2.setItemCode("EXCLUSIVE_PRIVILEGE_ITEM");
        exclusiveItems.add(item2);
        
        exclusiveCategory.setItems(exclusiveItems);
        categoryTypes.add(exclusiveCategory);
        
        // 会员礼遇分类
        CategoryTypeResponse memberCategory = new CategoryTypeResponse();
        memberCategory.setCategoryId("member");
        memberCategory.setCategoryName("会员礼遇");
        memberCategory.setCategoryCode("MEMBER_PRIVILEGE");
        
        List<CategoryTypeResponse.CategoryItemResponse> memberItems = new ArrayList<>();
        CategoryTypeResponse.CategoryItemResponse memberItem1 = new CategoryTypeResponse.CategoryItemResponse();
        memberItem1.setItemId("member_001");
        memberItem1.setItemName("生日餐礼");
        memberItem1.setItemCode("BIRTHDAY_MEAL_GIFT");
        memberItems.add(memberItem1);
        
        CategoryTypeResponse.CategoryItemResponse memberItem2 = new CategoryTypeResponse.CategoryItemResponse();
        memberItem2.setItemId("member_002");
        memberItem2.setItemName("迎新餐礼");
        memberItem2.setItemCode("WELCOME_MEAL_GIFT");
        memberItems.add(memberItem2);
        
        CategoryTypeResponse.CategoryItemResponse memberItem3 = new CategoryTypeResponse.CategoryItemResponse();
        memberItem3.setItemId("member_003");
        memberItem3.setItemName("会员餐礼");
        memberItem3.setItemCode("MEMBER_MEAL_GIFT");
        memberItems.add(memberItem3);
        
        CategoryTypeResponse.CategoryItemResponse memberItem4 = new CategoryTypeResponse.CategoryItemResponse();
        memberItem4.setItemId("member_004");
        memberItem4.setItemName("季节限定");
        memberItem4.setItemCode("SEASONAL_LIMITED");
        memberItems.add(memberItem4);
        
        memberCategory.setItems(memberItems);
        categoryTypes.add(memberCategory);
        
        return categoryTypes;
    }

    /**
     * 查询区域内容
     */
    public List<RegionContentResponse> getRegionContents(BaseMallIDRequest request) {
        List<RegionContentResponse> regionContents = new ArrayList<>();
        
        // 上海半岛酒店
        RegionContentResponse shanghai = new RegionContentResponse();
        shanghai.setRegionId("region_001");
        shanghai.setRegionName("上海半岛酒店");
        shanghai.setRegionCode("SHANGHAI_PENINSULA");
        regionContents.add(shanghai);
        
        // 香港半岛酒店
        RegionContentResponse hongkong = new RegionContentResponse();
        hongkong.setRegionId("region_002");
        hongkong.setRegionName("香港半岛酒店");
        hongkong.setRegionCode("HONGKONG_PENINSULA");
        regionContents.add(hongkong);
        
        // 北京王府半岛酒店
        RegionContentResponse beijing = new RegionContentResponse();
        beijing.setRegionId("region_003");
        beijing.setRegionName("北京王府半岛酒店");
        beijing.setRegionCode("BEIJING_WANGFU_PENINSULA");
        regionContents.add(beijing);
        
        // 北京王府、上海、香港三家半岛酒店（联合区域）
        RegionContentResponse combined = new RegionContentResponse();
        combined.setRegionId("region_004");
        combined.setRegionName("北京王府、上海、香港三家半岛酒店");
        combined.setRegionCode("THREE_PENINSULA_HOTELS");
        regionContents.add(combined);
        
        // 全球半岛酒店
        RegionContentResponse global = new RegionContentResponse();
        global.setRegionId("region_005");
        global.setRegionName("全球半岛酒店");
        global.setRegionCode("GLOBAL_PENINSULA");
        regionContents.add(global);
        
        // 香港浅水湾影音厅
        RegionContentResponse repulseBay = new RegionContentResponse();
        repulseBay.setRegionId("region_006");
        repulseBay.setRegionName("香港浅水湾影音厅");
        repulseBay.setRegionCode("HONGKONG_REPULSE_BAY_CINEMA");
        regionContents.add(repulseBay);
        
        // 上海新天地旗舰店
        RegionContentResponse xintiandi = new RegionContentResponse();
        xintiandi.setRegionId("region_007");
        xintiandi.setRegionName("上海新天地旗舰店");
        xintiandi.setRegionCode("SHANGHAI_XINTIANDI_FLAGSHIP");
        regionContents.add(xintiandi);
        
        return regionContents;
    }

    /**
     * 券配置列表查询
     */
    public Pager<CouponConfigResponse> getCouponConfigList(CouponConfigListRequest request) {
        return banDaoCouponConfigRepository.getCouponConfigList(request);
    }

    /**
     * 保存或更新券配置（合并方法）
     */
    public Boolean saveOrUpdateCouponConfig(SaveCouponConfigRequest request) {
        // 基础参数验证
        validateCouponConfigRequest(request);
        
        boolean isUpdate = request.getId() > 0;
        BanDaoCouponConfig dbConfig;
        if (isUpdate) {
            // 更新模式：检查记录是否存在
            BanDaoCouponConfig config = banDaoCouponConfigRepository.queryById(request.getId());
            if (config == null) {
                throw new BizException(0, "券配置不存在");
            }
            
            // 检查券编号是否被其他记录使用
            if (StringUtils.hasText(request.getRuleNo()) && !request.getRuleNo().equals(config.getRuleNo())) {
                BanDaoCouponConfig duplicateCheck = banDaoCouponConfigRepository.queryByRuleNo(request.getMallID(), request.getId(),request.getRuleNo());
                if (duplicateCheck != null) {
                    throw new BizException(0, "券编号已被其他记录使用");
                }
            }
            
            dbConfig = config.CreateEntity();
            // 更新字段
            BeanUtils.copyProperties(request, dbConfig);
            
        } else {
            // 新增模式：检查券编号是否已存在
            if (StringUtils.hasText(request.getRuleNo())) {
                BanDaoCouponConfig existing = banDaoCouponConfigRepository.queryByRuleNo(request.getMallID(), request.getRuleNo());
                if (existing != null) {
                    throw new BizException(0, "券编号已存在");
                }
            }
            
            // 创建新实体对象
            dbConfig = BanDaoCouponConfig.CreateEntity(BanDaoCouponConfig.class);
            BeanUtils.copyProperties(request, dbConfig);
            dbConfig.setMallid(request.getMallID());
        }
        defaualVal(dbConfig);
        // 保存到数据库
        banDaoCouponConfigRepository.saveEntity(dbConfig);
        
        return true;
    }
    
    /**
     * 券配置请求参数验证
     */
    private void validateCouponConfigRequest(SaveCouponConfigRequest request) {
        if (!StringUtils.hasText(request.getRuleNo())) {
            throw new BizException(0, "券编码不能为空");
        }
        if (!StringUtils.hasText(request.getCouponName())) {
            throw new BizException(0, "券名称不能为空");
        }
        if (!StringUtils.hasText(request.getCategoryId())) {
            throw new BizException(0, "分类ID不能为空");
        }
        if (!StringUtils.hasText(request.getItemId())) {
            throw new BizException(0, "子分类ID不能为空");
        }
        if (!StringUtils.hasText(request.getRegionId())) {
            throw new BizException(0, "区域ID不能为空");
        }
        if (!StringUtils.hasText(request.getIconUrl())) {
            throw new BizException(0, "券ICON不能为空");
        }
    }
    
    /**
     * 获取券配置详情
     */
    public CouponConfigResponse getCouponConfigDetail(IdRequest request) {
        // 参数验证
        if (request.getId() <= 0) {
            throw new BizException(0, "ID不能为空或无效");
        }
        
        // 从数据库查询数据
        BanDaoCouponConfig config = banDaoCouponConfigRepository.queryById(request.getId());
        if (config == null) {
            throw new BizException(0, "券配置不存在");
        }
        
        // 转换为响应对象
        CouponConfigResponse response = ModelConverterUtil.toVo(config, CouponConfigResponse.class);
        
        return response;
    }


    /**
     * 删除券配置
     */
    public Boolean deleteCouponConfig(IdRequest request) {
        // 参数验证
        if (request.getId() <= 0) {
            throw new BizException(0, "ID不能为空或无效");
        }
        
        // 检查记录是否存在
        BanDaoCouponConfig existing = banDaoCouponConfigRepository.queryById(request.getId());
        if (existing == null) {
            throw new BizException(0, "券配置不存在");
        }
        BanDaoCouponConfig dbExisting = existing.CreateEntity();
        // 软删除：设置删除标记
        dbExisting.setIsDel(true);
        defaualVal(dbExisting);
        
        // 保存到数据库
        banDaoCouponConfigRepository.saveEntity(dbExisting);
        
        return true;
    }

    /**
     * 批量删除券配置
     */
    public Boolean batchDeleteCouponConfig(BatchDeleteCouponConfigRequest request) {
        // 参数验证
        if (request.getIds() == null || request.getIds().isEmpty()) {
            throw new BizException(0, "ID列表不能为空");
        }
        
        // 逐个删除
        for (Long id : request.getIds()) {
            IdRequest deleteRequest = new IdRequest();
            deleteRequest.setId(id);
            deleteCouponConfig(deleteRequest);
        }
        
        return true;
    }
}