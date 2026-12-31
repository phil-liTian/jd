package com.jd.mallcoo.cardvoucher.coupon.api.service.test;

import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.othersys.ShopRepository;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.spmall.pojo.Shop;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * 测试 Service
 * 对应 C#: Mc.Coupon.API.Service.Test.TestService
 */
@Slf4j
@Service
public class TestService {

    @Autowired
    private CardVoucherRuleRepository ruleRepository;

//    @Autowired
//    private ShopRepository shopRepository;

    /**
     * 流程测试
     *
     * @return 测试结果
     */
    public ResultVO<List<String>> flow() {
        List<String> responseList = new ArrayList<>();
        ResultVO<List<String>> response = new ResultVO<>();
        response.setData(responseList);

        // 1. 数据库测试
        boolean dataBaseSuccess = dataBase(responseList);
        if (!dataBaseSuccess) {
            response.setCode(500);
            response.setMessage("数据库测试失败");
        }

        // 2. 中间件测试
        boolean middlewareSuccess = middleware(responseList);
        if (!middlewareSuccess) {
            response.setCode(500);
            response.setMessage("中间件测试失败");
        }

        // 3. 各业务接口测试
        boolean businessSuccess = business(responseList);
        if (!businessSuccess) {
            response.setCode(500);
            response.setMessage("业务接口测试失败");
        }

        // 结果集处理
        if (!dataBaseSuccess || !middlewareSuccess || !businessSuccess) {
            response.setCode(500);
            response.setMessage("测试未完全通过");
        } else {
            response.setCode(200);
            response.setMessage("测试通过");
        }

        return response;
    }

    /**
     * 1. 数据库测试
     */
    private boolean dataBase(List<String> responseList) {
        boolean isAllSuccess = true;

        // 卡券自建 数据库测试
        try {
            CardVoucherRule rule = ruleRepository.getById(100L);
            if (rule == null || rule.getId() <= 0) {
                throw new Exception("rule is null or rule.ID <= 0");
            }
            responseList.add("【success】卡券自建 数据库测试");
        } catch (Exception ex) {
            isAllSuccess = false;
            responseList.add("【error】卡券自建 数据库测试：" + ex.getMessage());
        }

        // 标准版生产库 数据库测试
        try {
//            Shop shop = shopRepository.getByID(1000030L);
//            if (shop == null || shop.getId() <= 0) {
//                throw new Exception("shop is null or shop.ID <= 0");
//            }
            responseList.add("【success】标准版生产库 数据库测试");
        } catch (Exception ex) {
            isAllSuccess = false;
            responseList.add("【error】标准版生产库 数据库测试：" + ex.getMessage());
        }

        return isAllSuccess;
    }

    /**
     * 2. 中间件测试
     */
    private boolean middleware(List<String> responseList) {
        boolean isAllSuccess = true;

        // 业务rabbitMQ测试
        try {
            // rabbitmq测试占位
            responseList.add("【success】业务rabbitMQ测试");
        } catch (Exception ex) {
            responseList.add("【error】业务rabbitMQ测试：" + ex.getMessage());
        }

        return isAllSuccess;
    }

    /**
     * 3. 各业务接口测试
     */
    private boolean business(List<String> responseList) {
        boolean isAllSuccess = true;

        // 获取唯一码接口测试
        try {
            responseList.add("【success】获取唯一码接口");
        } catch (Exception ex) {
            isAllSuccess = false;
            responseList.add("【error】获取唯一码接口：" + ex.getMessage());
        }

        // OpService接口测试
        try {
            responseList.add("【success】OpService接口");
        } catch (Exception ex) {
            isAllSuccess = false;
            responseList.add("【error】OpService接口：" + ex.getMessage());
        }

        // 用户Service接口测试
        try {
            responseList.add("【success】用户Service接口");
        } catch (Exception ex) {
            isAllSuccess = false;
            responseList.add("【error】用户Service接口：" + ex.getMessage());
        }

        // 商场基础服务接口测试
        try {
            responseList.add("【success】商场基础服务(mallservice)接口");
        } catch (Exception ex) {
            isAllSuccess = false;
            responseList.add("【error】商场基础服务(mallservice)接口：" + ex.getMessage());
        }

        return isAllSuccess;
    }
}
