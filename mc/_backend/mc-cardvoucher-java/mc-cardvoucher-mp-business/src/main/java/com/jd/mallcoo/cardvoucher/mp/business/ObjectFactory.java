package com.jd.mallcoo.cardvoucher.mp.business;

import org.springframework.context.ApplicationContext;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;

/**
 * 对象工厂
 */
@Component
public class ObjectFactory {

    private final ApplicationContext applicationContext;

    public ObjectFactory(ApplicationContext applicationContext) {
        this.applicationContext = applicationContext;
    }

    /**
     * 指定一个接口，获取所有实现该接口的类的实例
     *
     * @param <T> 接口类型
     * @param clazz 接口Class
     * @return 实现类实例列表
     */
    public <T> List<T> getInsByInterface(Class<T> clazz) {
        List<T> instanceList = new ArrayList<>();
        
        // 从Spring上下文中获取所有该接口的实现类
        Map<String, T> beansOfType = applicationContext.getBeansOfType(clazz);
        
        // 遍历所有实现类
        for (T instance : beansOfType.values()) {
            // 过滤掉抽象类（在Spring中通常不需要，但为了与C#逻辑保持一致）
            if (!java.lang.reflect.Modifier.isAbstract(instance.getClass().getModifiers())) {
                instanceList.add(instance);
            }
        }
        
        return instanceList;
    }
}
