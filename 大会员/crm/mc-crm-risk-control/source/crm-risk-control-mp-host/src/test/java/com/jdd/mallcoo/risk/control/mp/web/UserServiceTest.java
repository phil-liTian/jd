package com.jdd.mallcoo.risk.control.mp.web;

import cn.hutool.core.lang.Assert;
import com.alibaba.fastjson.JSON;
import com.jdd.mallcoo.crm.risk.control.mp.domain.CategoryShopSimple;
import com.jdd.mallcoo.crm.risk.control.mp.service.UserService;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ShopDataService;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.UserSimple2DTO;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringRunner;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-02-02
 */
@SpringBootTest(classes = ServiceInitializer.class)
@RunWith(SpringRunner.class)
public class UserServiceTest {
    @Autowired
    private UserService userService;

    @Autowired
    private ShopDataService shopDataService;

    @Test
    public void test1(){
        UserSimple2DTO userSimple = userService.getUserSimple(40L, null, "18507488321");
        System.out.println(JSON.toJSONString(userSimple));
    }

    @Test
    public void test2(){
        List<CategoryShopSimple> categoryShopSimples = shopDataService.listCategoryShop(4L);
        Assert.notEmpty(categoryShopSimples);
    }

}
