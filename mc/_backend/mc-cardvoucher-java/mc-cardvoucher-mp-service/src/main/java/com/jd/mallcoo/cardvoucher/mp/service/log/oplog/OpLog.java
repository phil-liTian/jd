package com.jd.mallcoo.cardvoucher.mp.service.log.oplog;

import com.jd.mallcoo.cardvoucher.enums.Log.LogType;

import java.lang.annotation.Documented;
import java.lang.annotation.ElementType;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;

@Target(ElementType.METHOD)
@Retention(RetentionPolicy.RUNTIME)
@Documented
public @interface OpLog {
    String table();

    LogType type();
}
