package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.entity.basic.CouponConfig;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CouponConfigService;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.spmall.pojo.MallConfig;
import jakarta.servlet.http.HttpServletRequest;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.ModelAttribute;

/**
 * 基础控制器
 * 提供公共属性和方法
 *
 * @author mallcoo
 */
public abstract class BaseController {

//    /**
//     * 商家ID
//     */
//    protected Long shopID;
//
//    /**
//     * 商户名称
//     */
//    protected String shopName;
//
//    /**
//     * 集团ID
//     */
//    protected Long mGroupID;
//
//    /**
//     * 商场ID
//     */
//    protected Long mallID;
//
//    /**
//     * 商场名称
//     */
//    protected String mallName;
//
//    /**
//     * 当前登录用户
//     */
//    protected CMSUserDTO currentUser;
//
//    /**
//     * 卡券系统配置信息
//     */
//    protected CouponConfig couponConfig;
//
//    /**
//     * 商场配置信息
//     */
//    protected MallConfig mallConfig;
//
//    /**
//     * 类型
//     */
//    protected Integer its;
//
//    @Autowired
//    protected HttpServletRequest request;
//
//    @Autowired
//    protected CouponConfigService ccService;
//
//    @Autowired
//    protected CMSService cmsService;
//
//    /**
//     * 获取商家ID
//     */
//    public Long getShopID() {
//        return shopID;
//    }
//
//    /**
//     * 获取商户名称
//     */
//    public String getShopName() {
//        return shopName;
//    }
//
//    /**
//     * 获取集团ID
//     */
//    public Long getMGroupID() {
//        return mGroupID;
//    }
//
//    /**
//     * 获取商场ID
//     */
//    public Long getMallID() {
//        return mallID;
//    }
//
//    /**
//     * 获取商场名称
//     */
//    public String getMallName() {
//        return mallName;
//    }
//
//    /**
//     * 获取当前登录用户
//     */
//    public CMSUserDTO getCurrentUser() {
//        return currentUser;
//    }
//
//    /**
//     * 获取卡券系统配置
//     */
//    public CouponConfig getCouponConfig() {
//        return couponConfig;
//    }
//
//    /**
//     * 获取商场配置
//     */
//    public MallConfig getMallConfig() {
//        return mallConfig;
//    }
//
//    /**
//     * 在每个请求执行前初始化上下文
//     */
//    @ModelAttribute
//    public void initContext() {
//        // 从请求参数中获取各种ID
//        String mgroupIDStr = request.getParameter("mgroupID");
//        if (mgroupIDStr != null && !mgroupIDStr.trim().isEmpty()) {
//            try {
//                this.mGroupID = Long.parseLong(mgroupIDStr.trim());
//            } catch (NumberFormatException e) {
//                this.mGroupID = 0L;
//            }
//        } else {
//            this.mGroupID = 0L;
//        }
//
//        String mallIDStr = request.getParameter("mallID");
//        if (mallIDStr != null && !mallIDStr.trim().isEmpty()) {
//            try {
//                this.mallID = Long.parseLong(mallIDStr.trim());
//            } catch (NumberFormatException e) {
//                this.mallID = 0L;
//            }
//        } else {
//            this.mallID = 0L;
//        }
//
//        String shopIDStr = request.getParameter("shopID");
//        if (shopIDStr != null && !shopIDStr.trim().isEmpty()) {
//            try {
//                this.shopID = Long.parseLong(shopIDStr.trim());
//            } catch (NumberFormatException e) {
//                this.shopID = 0L;
//            }
//        } else {
//            this.shopID = 0L;
//        }
//
//        // 获取类型参数
//        String itsStr = request.getParameter("__its");
//        if (itsStr == null) {
//            itsStr = request.getParameter("lotteryType");
//        }
//        if (itsStr != null) {
//            try {
//                this.its = Integer.parseInt(itsStr);
//            } catch (NumberFormatException e) {
//                this.its = 0;
//            }
//        } else {
//            this.its = 0;
//        }
//
//        // 加载商场配置
//        if (this.mallID > 0) {
//            this.mallConfig = cmsService.getMallConfig(this.mallID);
//            if (this.mallConfig == null) {
//                this.mallConfig = new MallConfig();
//                this.mallConfig.setIsHasPasswordForVerify(false);
//            }
//        }
//    }
}
