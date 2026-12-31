package cn.mallcoo.ai.storage;

import org.springframework.boot.autoconfigure.AutoConfiguration;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.data.mongodb.repository.config.EnableMongoRepositories;

@AutoConfiguration
@ComponentScan("cn.mallcoo.ai.storage")
@EnableMongoRepositories(basePackages = "cn.mallcoo.ai.storage.repository")
public class StorageAutoConfiguration {
}
