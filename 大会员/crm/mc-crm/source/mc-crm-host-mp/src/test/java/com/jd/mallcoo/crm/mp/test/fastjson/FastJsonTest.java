package com.jd.mallcoo.crm.mp.test.fastjson;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.parser.ParserConfig;
import com.alibaba.fastjson.serializer.SerializerFeature;
import com.jd.mallcoo.crm.mp.web.ServiceInitializer;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.junit.Test;
import org.junit.runner.RunWith;
import org.springframework.boot.test.context.SpringBootTest;
import org.springframework.test.context.junit4.SpringJUnit4ClassRunner;

import java.math.BigDecimal;

/**
 * @author yuanchengman
 * @date 2022-10-08
 */
@RunWith(SpringJUnit4ClassRunner.class)
@SpringBootTest(classes = ServiceInitializer.class, webEnvironment = SpringBootTest.WebEnvironment.MOCK)
public class FastJsonTest {

    @Test
    public void test1() {
        //ParserConfig.getGlobalInstance().setAutoTypeSupport(false);
        //ParserConfig.getGlobalInstance().setSafeMode(true);
        Store store = new Store();
        store.setName("Hollis");
        Apple apple = new Apple();
        apple.setPrice(new BigDecimal("0.5"));
        store.setFruit(apple);
        String jsonString = JSON.toJSONString(store, SerializerFeature.WriteClassName);
        System.out.println("toJSONString : " + jsonString);

        Store newStore = JSON.parseObject(jsonString, Store.class);
        System.out.println("parseObject : " + newStore);
        Apple newApple = (Apple) newStore.getFruit();
        System.out.println("getFruit : " + newApple);
    }

    @Test
    public void test2() {
        ParserConfig.getGlobalInstance().setAutoTypeSupport(false);
        Store store = new Store();
        store.setName("Hollis");
        Apple apple = new Apple();
        apple.setPrice(new BigDecimal(0.5));
        store.setFruit(apple);

        ResultVO<Store> t = new ResultVO<>(store);
        String jsonString = JSON.toJSONString(t, SerializerFeature.WriteClassName);
        System.out.println("toJSONString : " + jsonString);
        ResultVO result = JSON.parseObject(jsonString, ResultVO.class);
        System.out.println("parseObject : " + result);

    }
}
