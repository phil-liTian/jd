package com.jd.mallcoo.crm.rest;

import com.jd.mallcoo.crm.message.api.ConsumeBonusApiEvent;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.junit.Assert;
import org.junit.Test;

import java.time.LocalDate;

/**
 * @author yuanchengman
 * @date 2021-10-11
 */
public class NormalTest {
    @Test
    public void consumeBonusTest() {
        ConsumeBonusApiEvent event = new ConsumeBonusApiEvent();
        event.setRefId("981234");
        event.setMobile("1310000");
        System.out.println(JsonUtil.serialize(event));
    }

    @Test
    public void localDateTest() {
        Assert.assertEquals(2012, LocalDate.now().minusYears(10).getYear());
        Assert.assertEquals(1922, LocalDate.now().minusYears(100).getYear());
        Assert.assertEquals(1722, LocalDate.now().minusYears(300).getYear());
        Assert.assertEquals(1522, LocalDate.now().minusYears(500).getYear());
        Assert.assertEquals(-1, LocalDate.now().minusYears(2023).getYear());
    }
}
