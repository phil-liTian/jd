package com.jd.mallcoo.mp.mp.core.business.mall;

import com.jd.mallcoo.mp.common.client.clientuser.ClientUserClient;
import com.jd.mallcoo.mp.common.client.clientuser.dto.request.InitMallCardSettingRequest;
import com.jd.mallcoo.mp.common.client.clientuser.dto.request.InitMemberCardConfigRequest;
import com.jd.mallcoo.mp.common.client.coupon.CouponClient;
import com.jd.mallcoo.mp.common.client.coupon.dto.request.OperatingCouponConfigRequest;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.maintenance.MaintenanceStatus;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionUsedForType;
import com.jd.mallcoo.mp.mp.core.business.maintenance.MaintenanceBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallApplyRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallGroupRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallSubGroupRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PageNewEditionMallRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ProjectConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.UserBusinessPoolRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.MallConfig;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.group.MallGroup;
import com.jd.mallcoo.mp.pojo.entity.maintenance.Maintenance;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.ArrayList;

@Slf4j
@Component
public class MallInitHelper {

    @Autowired
    private MallRepository mallRepo;

    @Autowired
    private MallApplyRepo mallApplyRepo;

    @Autowired
    private ProjectConfigRepo projectConfigRepo;

    @Autowired
    private MallGroupRepo mallGroupRepo;

    @Autowired
    private MallSubGroupRepo mallSubGroupRepo;

    @Autowired
    private UserBusinessPoolRepo userBusinessPoolRepo;

    @Autowired
    private PageNewEditionMallRepo pageNewEditionMallRepo;

    @Autowired
    private MaintenanceBusiness maintenanceBusiness;

    @Autowired
    private MallGroupHelper mallGroupHelper;

    @Autowired
    private MallConfigHelper mallConfigHelper;

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private ClientUserClient clientUserClient;

    @Autowired
    private MallConfigRepo mallConfigRepo;

    public static final String BONUS_GUIDE_CONST = "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t<span style=\"font-family:'Arial Negreta', 'Arial Normal', Arial;font-weight: 700;\">拍照积分指南</span>\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t<br />\n" +
            "\t\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t请将收银小票保持平整，点击本商场微信公众号或商场手机APP的【拍照积分】按钮，将小票拍摄完整清晰并上传，即可完成拍照积分。\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t<br />\n" +
            "\t\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t您在拍照的时候，至少要拍完整如下红框内的内容，否则将无法积分\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t<br />\n" +
            "\t\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t<img src=\"//i1.mallcoo.cn//mc/64794fd5-e44f-4a51-8520-56ffb591c091_500x1_3_0_0.png\" alt=\"\" />\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t<br />\n" +
            "\t\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t不能正常积分？\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t<br />\n" +
            "\t\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t1.使用拍照积分功能时，请将收银小票保持平整，拍摄时保证小票拍摄完整，消费金额等消费信息清晰可见。\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t<br />\n" +
            "\t\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t2.点击本页的【拍照积分】按钮，页面无反应？\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\t<br />\n" +
            "\t\n" +
            "</p>\n" +
            "<p style=\"margin: 0px; text-rendering: optimizeLegibility; font-feature-settings: 'kern' 1; font-kerning: normal; color: rgb(51, 51, 51); font-family: &quot;Arial Normal&quot;, Arial; font-size: 13px; line-height: normal; widows: 1;\">\n" +
            "\tTips：用微信客户端首页的扫一扫扫描二维码进入自助积分，或者将微信更新至6.2版本以上。\n" +
            "</p>";

    public MallRegApplyBusiness.MallInitResult mallInit(boolean isTest, long mid, long mallApplyId, Object pageJsonSettings, long updatorId, String updator) {
        log.info("商场初始化: mallId={}, isTest={}", mid, isTest);
        
        try {
            Mall mall = mallRepo.findById(mid);

            if (isTest) {
                if (mall != null) {
                    handleTestInit(mall);
                }
            } else {
                handleProdInit(mall, mallApplyId, updatorId, updator);
            }

            if (mall != null) {
                initMallConfig(mall, updatorId, updator);
            }

            if (!isTest && mall != null) {
                createMaintenanceRecord(mall, updatorId, updator);
            }

            return MallRegApplyBusiness.MallInitResult.success();

        } catch (Exception e) {
            log.error("商场初始化异常", e);
            return MallRegApplyBusiness.MallInitResult.fail("初始化异常:" + e.getMessage());
        }
    }

    public MallRegApplyBusiness.MallInitResult mallInit2(long mid, Object pageJsonSettings, boolean isTest, int crmType, long updatorId, String updator) {
        log.info("商场初始化(PMS): mallId={}, crmType={}", mid, crmType);

        Mall mall = mallRepo.findById(mid);
        if (mall == null) {
            return MallRegApplyBusiness.MallInitResult.fail("初始化异常:商场不存在");
        }

        try {
            // 1. 初始化会员积分池/子集团
            handleGroupRelation(mall, updatorId, updator);

            // 2. 初始化卡券配置
            initCouponConfig(mid);

            // 3. 初始化MallConfig
            insertMallConfig(mid);

            // 4. 初始化活动优惠分类 + 退货退积分 + 意见反馈快捷回复 + 拍照积分快捷回复 + 会员标签
            initMallConfig(mall, updatorId, updator);

            // 5. 初始化页面配置数据（首页 + 个人中心 + ModifyUpGrade）
            // TODO: 页面初始化链路待实现，需基于V1版PageTemplateDataHelper.initMallPage移植到newV2版

            // 6. 初始化会员卡配置 + 商场卡设置，双成功判定
            ResultVO<Boolean> respMC = clientUserClient.initMemberCardConfig(new InitMemberCardConfigRequest().setMallID(mid));
            ResultVO<Boolean> respCard = clientUserClient.initMallCardSetting(new InitMallCardSettingRequest().setMallID(mid).setCrmType(crmType));

            if (respMC.code != null && respMC.code == 1
                    && respCard.code != null && respCard.code == 1) {
                // 7. 双成功后才创建维保记录
                if (!isTest) {
                    createMaintenanceRecord(mall, updatorId, updator);
                }
                return MallRegApplyBusiness.MallInitResult.success();
            } else {
                String msgMC = respMC.msg != null ? respMC.msg : "";
                String msgCard = respCard.msg != null ? respCard.msg : "";
                return MallRegApplyBusiness.MallInitResult.fail("初始化失败" + msgMC + ";" + msgCard);
            }

        } catch (Exception e) {
            log.error("商场初始化异常", e);
            return MallRegApplyBusiness.MallInitResult.fail("初始化异常:" + e.getMessage());
        }
    }

    private void handleGroupRelation(Mall mall, long updatorId, String updator) {
        if (mall.getGroupID() == null || mall.getGroupID() <= 0) {
            return;
        }
        MallGroup group = mallGroupRepo.findById(mall.getGroupID());
        if (group != null) {
            mallGroupHelper.handleMallGroupRelation(mall, group, updatorId, updator);
        }
    }

    private void initCouponConfig(long mid) {
        OperatingCouponConfigRequest req = new OperatingCouponConfigRequest()
                .setMallID(mid)
                .setIsVerifyPhone(false)
                .setIsWXAPN(false)
                .setIsWXCoupon(false)
                .setTypeList(new ArrayList<>());
        couponClient.operatingCouponConfig(req);
    }

    private void insertMallConfig(long mid) {
        MallConfig mc = new MallConfig();
        mc.setMallID(mid);
        mc.setProductModuleList(new ArrayList<>());
        mc.setHasPasswordForVerify(false);
        mc.setPasswordForVerify("");
        mc.setIsSupWebNavi(false);
        mc.setIsHaveMapRoute(false);
        mc.setBonusGuide(BONUS_GUIDE_CONST);
        mc.setIsUserInfo(false);
        mc.setIsScanBonus(true);
        mc.setIsPhotoBonus(true);
        mc.setGuideCopy("");
        mallConfigRepo.insert(mc);
    }

    private void handleTestInit(Mall mall) {
        var proj = new com.jd.mallcoo.mp.pojo.entity.app.ProjectConfig();
        proj.setName(mall.getName());
        proj.setIdList(new java.util.ArrayList<>());
        proj.getIdList().add(mall.getId());
        proj.setCreatorId(mall.getCreatorID());
        proj.setCreator(mall.getCreator());
        proj.setUpdatorId(mall.getCreatorID());
        proj.setUpdator(mall.getCreator());
        projectConfigRepo.save(proj);

        var mallGroup = mallGroupHelper.getMallGroup(proj);
        if (mallGroup != null) {
            mall.setGroupID(mallGroup.getId());
        }
    }

    private void handleProdInit(Mall mall, long mallApplyId, long updatorId, String updator) {
        var mallApply = mallApplyRepo.findById(mallApplyId);
        if (mall != null && mallApply != null) {
            mall.setMainID(mallApply.getMainID());
            mall.setPrivateCRMMallID(mallApply.getPrivateCRMMallID() != null ? mallApply.getPrivateCRMMallID() : 0L);

            if (mallApply.getProjectType() != null && mallApply.getProjectType() == 1) {
                mallGroupHelper.handleSingleProject(mall, mallApply, updatorId, updator);
            } else if (mallApply.getProjectType() != null && mallApply.getProjectType() == 2) {
                mallGroupHelper.handleGroupProject(mall, mallApply, updatorId, updator);
            }

            mallRepo.save(mall);
        }
    }

    private void initMallConfig(Mall mall, long updatorId, String updator) {
        mallConfigHelper.initPromotionCategoryRoot(mall, PromotionUsedForType.Promotion, updatorId, updator);
        mallConfigHelper.initPromotionCategoryRoot(mall, PromotionUsedForType.Activity, updatorId, updator);

        mallConfigHelper.initReturnBonusRule(mall, updatorId, updator);
        mallConfigHelper.initMallQAFastReply(mall, updatorId, updator);
        mallConfigHelper.initPosTicketBonusFastReply(mall.getId());
        mallConfigHelper.initMemberTag(mall.getId());
    }

    public void createMaintenanceRecord(Mall mall, long updatorId, String updator) {
        Maintenance existing = maintenanceBusiness.getByMallId(mall.getId());
        if (existing == null) {
            Maintenance maintenance = new Maintenance();
            maintenance.setMallId(mall.getId());
            maintenance.setMallName(mall.getName());
            maintenance.setAddress(mall.getAddress());
            maintenance.setCity(mall.getCity());
            maintenance.setCreator(updator);
            maintenance.setCreatorId(updatorId);
            maintenance.setCreateTime(LocalDateTime.now());
            maintenance.setExecuteTime(0L);
            maintenance.setIsEmergencyDelay(false);
            maintenance.setIsForcedDisuse(false);
            maintenance.setAreaId(mall.getSignAreaID() != null ? mall.getSignAreaID() : 0L);
            maintenance.setStatus(MaintenanceStatus.None.getCode());
            maintenance.setMallStatus(Status.Normal.getCode());
            maintenance.setMallType(mall.getMallType());
            maintenanceBusiness.maintenanceAdd(maintenance);
        }
    }
}