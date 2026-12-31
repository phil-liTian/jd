package com.jd.mallcoo.auto;


import com.jd.mallcoo.auto.repository.BaseRepository;
import org.reflections.Reflections;
import org.springframework.beans.BeansException;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.beans.factory.config.BeanFactoryPostProcessor;
import org.springframework.beans.factory.config.ConfigurableListableBeanFactory;
import org.springframework.beans.factory.config.ConstructorArgumentValues;
import org.springframework.beans.factory.support.BeanDefinitionRegistry;
import org.springframework.beans.factory.support.GenericBeanDefinition;
import org.springframework.context.annotation.Configuration;
import com.jd.mallcoo.auto.annotation.AutoRepository;
import org.springframework.core.env.Environment;

import java.util.Objects;

@Configuration
public class RepositoryBeanFactoryPostProcessor implements BeanFactoryPostProcessor {
    @Override
    public void postProcessBeanFactory(ConfigurableListableBeanFactory beanFactory) throws BeansException {
        Environment environment = beanFactory.getBean(Environment.class);
        String scanPath = environment.getProperty("auto.scanpath");
        String primaryKey = environment.getProperty("auto.primarykey");
        if (primaryKey == null || Objects.equals(primaryKey, "")) {
            primaryKey = "_id";
        }
        if (scanPath != null && !Objects.equals(scanPath, "")) {
            BeanDefinitionRegistry registry = (BeanDefinitionRegistry) beanFactory;
            Reflections reflections = new Reflections(scanPath);
            var annotatedClasses = reflections.getTypesAnnotatedWith(AutoRepository.class);
            for (Class<?> annotatedClass : annotatedClasses) {
                GenericBeanDefinition beanDefinition = new GenericBeanDefinition();
                beanDefinition.setBeanClass(BaseRepository.class);
                String finalPrimaryKey = primaryKey;
                beanDefinition.setConstructorArgumentValues(new ConstructorArgumentValues() {{
                    addGenericArgumentValue(annotatedClass);
                    addGenericArgumentValue(finalPrimaryKey);
                }});
                registry.registerBeanDefinition(String.format("%sRepository", annotatedClass.getSimpleName()), beanDefinition);
            }
        }
    }
}
