package com.jd.mallcoo.sms.center.host.mp;

import com.jd.mallcoo.sms.center.common.enums.CommonEnum;
import com.jd.mallcoo.sms.center.common.enums.SmsState;
import org.junit.Assert;
import org.junit.Test;

import java.text.MessageFormat;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

import static org.junit.Assert.assertTrue;

/**
 * Unit test for simple App.
 */
public class AppTest {
    /**
     * Rigorous Test :-)
     */
    @Test
    public void shouldAnswerWithTrue() {
        assertTrue(true);
    }

    @Test
    public void SmsState(){
        Integer integer=null;
        var reuslt=CommonEnum.getEnum(integer, SmsState.class);
        Assert.assertNotNull(reuslt);
    }

    @Test
    public void testMatcher(){
        String regex = "\\{\\{([^}])*\\}\\}";
        String regex1= "\\{\\{(.*?)\\}\\}";
        Pattern pattern = Pattern.compile(regex1);
        String str="{{userNickName}}{{userNickName}}{{Gender}}:{{curCard}}";
        Matcher matcher = pattern.matcher(str);
        while (matcher.find()) {
            str= str.replaceFirst("\\{\\{userNickName\\}\\}",Matcher.quoteReplacement("$v1"));
            var value = matcher.group().replace("{{","").replace("}}","");;
            System.out.println(MessageFormat.format("{0}:{1}", value,matcher.group()));
        }
        System.out.println(str);
    }

    @Test
    public void tsetReplace(){
        String str="{{userNickName}}{{userNickName}}{{Gender}}:{{curCard}}";
        str.replaceFirst("\\{\\{userNickName\\}\\}","$v1");
    }
}
