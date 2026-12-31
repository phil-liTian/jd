package com.jd.mallcoo.custom.mpcore;

import org.junit.Test;

import java.time.LocalDateTime;

import static org.junit.Assert.assertTrue;

/**
 * Unit test for simple App.
 */
public class AppTest 
{
    /**
     * Rigorous Test :-)
     */
    @Test
    public void shouldAnswerWithTrue()
    {
        assertTrue( true );
    }


    @Test
    public void testDateTime(){
        var startTime= LocalDateTime.of(2025,1,1,0,0,0);
        var endTime= LocalDateTime.of(2025,4,1,0,0,0);
        var newTime=startTime.plusMonths(3);
        System.out.println(newTime);
        if(startTime.plusMonths(3).isBefore(endTime)){
            System.out.println("大于3个月");
        }else{
            System.out.println("小于3个月");
        }
    }
}
