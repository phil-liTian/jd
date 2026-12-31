# 数据库配置

## 1. MongoDB 单数据源配置

### 基础配置

```properties
# application.properties
spring.data.mongodb.uri=mongodb://localhost:27017/${MongoDatabase}
# 或分别配置
# spring.data.mongodb.host=localhost
# spring.data.mongodb.port=27017
# spring.data.mongodb.database=${MongoDatabase}
# spring.data.mongodb.username=user
# spring.data.mongodb.password=password
# spring.data.mongodb.authentication-database=admin
```

### Java 配置类

```java
@Configuration
public class MongoDatabaseConfig {

    @Bean(name = "{BasePackage}MongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb")
    public MongoProperties mongoProperties() {
        return new MongoProperties();
    }

    @Bean(name = "{BasePackage}MongoSequence")
    public MongoSequence mongoSequence() {
        return new MongoSequence();
    }

    @Bean(name = "{BasePackage}MongoTemplate")
    @Primary
    public MongoTemplate mongoTemplate(
            @Qualifier("{BasePackage}MongoProperties") MongoProperties mongoProperties) {
        return new MongoTemplate(
            new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri())
        );
    }
}
```

## 2. MongoDB 多数据源配置

### 配置文件

```properties
# application.properties
spring.data.mongodb.http.uri=mongodb://localhost:27017/mallcoo_http
spring.data.mongodb.tools.uri=mongodb://localhost:27017/mallcoo_tools
```

### Java 配置类

```java
@Configuration
public class MultiMongoDatabaseConfig {

    /**
     * HTTP 数据源配置
     */
    @Bean(name = "mallcooHttpMongoProperties")
    @Primary
    @ConfigurationProperties("spring.data.mongodb.http")
    public MongoProperties httpMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        mongoProperties.setDatabase("mallcoo_http");
        return mongoProperties;
    }

    @Bean(name = "mallcooHttpMongoSequence")
    public MongoSequence httpMongoSequence() {
        MongoSequence sequence = new MongoSequence();
        sequence.setCollectionName("http_sequence");
        return sequence;
    }

    @Bean(name = "mallcooHttpMongoTemplate")
    @Primary
    public MongoTemplate httpMongoTemplate(
            @Qualifier("mallcooHttpMongoProperties") MongoProperties mongoProperties) {
        return new MongoTemplate(
            new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri())
        );
    }

    /**
     * Tools 数据源配置
     */
    @Bean(name = "mallcooToolsMongoProperties")
    @ConfigurationProperties("spring.data.mongodb.tools")
    public MongoProperties toolsMongoProperties() {
        MongoProperties mongoProperties = new MongoProperties();
        mongoProperties.setDatabase("mallcoo_tools");
        return mongoProperties;
    }

    @Bean(name = "mallcooToolsMongoSequence")
    public MongoSequence toolsMongoSequence() {
        MongoSequence sequence = new MongoSequence();
        sequence.setCollectionName("tools_sequence");
        return sequence;
    }

    @Bean(name = "mallcooToolsMongoTemplate")
    public MongoTemplate toolsMongoTemplate(
            @Qualifier("mallcooToolsMongoProperties") MongoProperties mongoProperties) {
        return new MongoTemplate(
            new SimpleMongoClientDatabaseFactory(mongoProperties.determineUri())
        );
    }
}
```

### 使用指定数据源

```java
public class BaseRepository<TEntity, Tkey> extends MongoRepository<TEntity, Tkey> {
    @Autowired
    public void initRepo(@Qualifier("{BasePackage}MongoTemplate") MongoTemplate mongoTemplate, @Qualifier("{BasePackage}MongoSequece") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }
}



@Repository
public class OrderRepository extends BaseRepository<Order, String> {

}
```

## 3. MySQL 配置

### 基础配置

```properties
# application.properties
spring.datasource.url=jdbc:mysql://localhost:3306/${DatabaseName}?useUnicode=true&characterEncoding=utf8&serverTimezone=Asia/Shanghai
spring.datasource.username=root
spring.datasource.password=password
spring.datasource.driver-class-name=com.mysql.cj.jdbc.Driver

spring.jpa.hibernate.ddl-auto=none
spring.jpa.show-sql=true
spring.jpa.properties.hibernate.dialect=org.hibernate.dialect.MySQL8Dialect
spring.jpa.properties.hibernate.format_sql=true
```

### 实体类示例

```java
@Entity
@Table(name = "users")
@Data
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @Column(name = "user_name", nullable = false, length = 100)
    private String userName;

    @Column(name = "email", nullable = false, unique = true)
    private String email;

    @Column(name = "created_at")
    private LocalDateTime createdAt;
}
```

### Repository 示例

```java
@Repository
public interface UserRepository extends JpaRepository<User, Long> {

    Optional<User> findByEmail(String email);

    @Query("SELECT u FROM User u WHERE u.userName LIKE %?1%")
    List<User> searchByUserName(String keyword);
}
```

## 4. Redis 配置

### 基础配置

```properties
# application.properties
spring.redis.host=localhost
spring.redis.port=6379
spring.redis.password=${REDIS_PASSWORD}
spring.redis.database=0
spring.redis.timeout=3000ms
spring.redis.lettuce.pool.max-active=8
spring.redis.lettuce.pool.max-wait=-1ms
spring.redis.lettuce.pool.max-idle=8
spring.redis.lettuce.pool.min-idle=0
```

### Java 配置类

```java
@Configuration
@EnableCaching
public class RedisConfiguration {

    /**
     * Redis 连接工厂
     */
    @Bean
    @Primary
    public RedisConnectionFactory redisConnectionFactory(
            @Value("${spring.redis.host}") String host,
            @Value("${spring.redis.port}") int port,
            @Value("${spring.redis.password}") String password,
            @Value("${spring.redis.database}") int database) {

        RedisStandaloneConfiguration config = new RedisStandaloneConfiguration();
        config.setHostName(host);
        config.setPort(port);
        config.setPassword(RedisPassword.of(password));
        config.setDatabase(database);

        return new LettuceConnectionFactory(config);
    }

    /**
     * RedisTemplate 配置
     */
    @Bean
    public RedisTemplate<String, Object> redisTemplate(
            RedisConnectionFactory connectionFactory) {
        RedisTemplate<String, Object> template = new RedisTemplate<>();
        template.setConnectionFactory(connectionFactory);

        // 配置序列化器
        Jackson2JsonRedisSerializer<Object> jackson2JsonRedisSerializer =
            new Jackson2JsonRedisSerializer<>(Object.class);
        ObjectMapper om = new ObjectMapper();
        om.setVisibility(PropertyAccessor.ALL, JsonAutoDetect.Visibility.ANY);
        om.activateDefaultTyping(
            LaissezFaireSubTypeValidator.instance,
            ObjectMapper.DefaultTyping.NON_FINAL
        );
        jackson2JsonRedisSerializer.setObjectMapper(om);

        StringRedisSerializer stringRedisSerializer = new StringRedisSerializer();

        // Key 使用 String 序列化
        template.setKeySerializer(stringRedisSerializer);
        template.setHashKeySerializer(stringRedisSerializer);

        // Value 使用 Jackson 序列化
        template.setValueSerializer(jackson2JsonRedisSerializer);
        template.setHashValueSerializer(jackson2JsonRedisSerializer);

        template.afterPropertiesSet();
        return template;
    }

    /**
     * 缓存管理器
     */
    @Bean
    public CacheManager cacheManager(RedisConnectionFactory connectionFactory) {
        RedisCacheConfiguration config = RedisCacheConfiguration.defaultCacheConfig()
            .entryTtl(Duration.ofMinutes(30))
            .disableCachingNullValues()
            .serializeKeysWith(
                RedisSerializationContext.SerializationPair.fromSerializer(
                    new StringRedisSerializer()
                )
            )
            .serializeValuesWith(
                RedisSerializationContext.SerializationPair.fromSerializer(
                    new GenericJackson2JsonRedisSerializer()
                )
            );

        return RedisCacheManager.builder(connectionFactory)
            .cacheDefaults(config)
            .build();
    }
}
```

### 缓存使用

```java
@Service
public class OrderService {

    @Autowired
    private OrderRepository orderRepository;

    @Cacheable(value = "orders", key = "#orderId")
    public Order getOrder(String orderId) {
        return orderRepository.findById(orderId).orElse(null);
    }

    @CacheEvict(value = "orders", key = "#orderId")
    public void deleteOrder(String orderId) {
        orderRepository.deleteById(orderId);
    }

    @CachePut(value = "orders", key = "#order.orderId")
    public Order updateOrder(Order order) {
        return orderRepository.save(order);
    }
}
```

## 5. RabbitMQ 配置

### 基础配置

```properties
# application.properties
spring.rabbitmq.host=localhost
spring.rabbitmq.port=5672
spring.rabbitmq.username=guest
spring.rabbitmq.password=guest
spring.rabbitmq.virtual-host=/
spring.rabbitmq.listener.simple.acknowledge-mode=manual
spring.rabbitmq.listener.simple.prefetch=1
```

### Java 配置类

```java
@Configuration
@Slf4j
@RequiredArgsConstructor
public class RabbitMqConfiguration {

    /**
     * 连接工厂配置
     */
    @Bean(name = "connectionFactory")
    @Primary
    public ConnectionFactory connectionFactory(
            @Value("${spring.rabbitmq.host}") String host,
            @Value("${spring.rabbitmq.port}") int port,
            @Value("${spring.rabbitmq.username}") String username,
            @Value("${spring.rabbitmq.password}") String password,
            @Value("${spring.rabbitmq.virtual-host}") String virtualHost) {

        CachingConnectionFactory connectionFactory = new CachingConnectionFactory();
        connectionFactory.setHost(host);
        connectionFactory.setPort(port);
        connectionFactory.setUsername(username);
        connectionFactory.setPassword(password);
        connectionFactory.setVirtualHost(virtualHost);

        // 连接池配置
        connectionFactory.setChannelCacheSize(25);
        connectionFactory.setConnectionCacheSize(5);

        return connectionFactory;
    }

    /**
     * RabbitAdmin 配置 - 必须设置 auto-startup
     */
    @Bean
    public RabbitAdmin rabbitAdmin(
            @Qualifier("connectionFactory") ConnectionFactory connectionFactory) {
        RabbitAdmin rabbitAdmin = new RabbitAdmin(connectionFactory);
        rabbitAdmin.setAutoStartup(true); // 非常重要
        return rabbitAdmin;
    }

    /**
     * RabbitTemplate 配置
     */
    @Primary
    @Bean(name = "rabbitTemplate")
    @ConditionalOnBean(name = "connectionFactory")
    public RabbitTemplate rabbitTemplate(
            @Qualifier("connectionFactory") ConnectionFactory connectionFactory) {
        RabbitTemplate rabbitTemplate = new RabbitTemplate(connectionFactory);

        // 配置消息转换器
        rabbitTemplate.setMessageConverter(new Jackson2JsonMessageConverter());

        // 配置重试机制
        rabbitTemplate.setRetryTemplate(createRetryTemplate());

        return rabbitTemplate;
    }

    /**
     * 创建重试模板
     */
    private RetryTemplate createRetryTemplate() {
        RetryTemplate retryTemplate = new RetryTemplate();

        SimpleRetryPolicy retryPolicy = new SimpleRetryPolicy(3);

        FixedBackOffPolicy backOffPolicy = new FixedBackOffPolicy();
        backOffPolicy.setBackOffPeriod(1000L);

        retryTemplate.setRetryPolicy(retryPolicy);
        retryTemplate.setBackOffPolicy(backOffPolicy);

        return retryTemplate;
    }
}
```

### 消息生产者

```java
@Service
public class MessageProducer {

    @Autowired
    private RabbitTemplate rabbitTemplate;

    public void sendOrderMessage(String exchange, String routingKey, Order order) {
        rabbitTemplate.convertAndSend(exchange, routingKey, order);
        log.info("Message sent: {}", order);
    }
}
```

### 消息消费者

```java
@Component
@Slf4j
public class OrderMessageListener {

    @RabbitListener(queues = "order.queue")
    public void handleOrder(Order order, Channel channel,
                            @Header(AmqpHeaders.DELIVERY_TAG) long deliveryTag) {
        try {
            log.info("Received order: {}", order);

            // 处理订单
            processOrder(order);

            // 手动确认
            channel.basicAck(deliveryTag, false);
        } catch (Exception e) {
            log.error("Failed to process order", e);
            try {
                // 拒绝并重新入队
                channel.basicNack(deliveryTag, false, true);
            } catch (IOException ex) {
                log.error("Failed to nack message", ex);
            }
        }
    }

    private void processOrder(Order order) {
        // 业务逻辑
    }
}
```

## 6. MongoDB 自定义序列化

### 自定义转换器

```java
@Configuration
public class MongoConfig {

    @Bean
    public MongoCustomConversions mongoCustomConversions() {
        List<Converter<?, ?>> converters = new ArrayList<>();

        // LocalDateTime 序列化
        converters.add(new LocalDateTimeToDateConverter());
        converters.add(new DateToLocalDateTimeConverter());

        // BigDecimal 序列化
        converters.add(new BigDecimalToDoubleConverter());
        converters.add(new DoubleToBigDecimalConverter());

        return new MongoCustomConversions(converters);
    }
}

// LocalDateTime 转 Date
@ReadingConverter
public class DateToLocalDateTimeConverter implements Converter<Date, LocalDateTime> {
    @Override
    public LocalDateTime convert(Date source) {
        return source.toInstant().atZone(ZoneId.systemDefault()).toLocalDateTime();
    }
}

@WritingConverter
public class LocalDateTimeToDateConverter implements Converter<LocalDateTime, Date> {
    @Override
    public Date convert(LocalDateTime source) {
        return Date.from(source.atZone(ZoneId.systemDefault()).toInstant());
    }
}
```

## 7. 事务管理

### MongoDB 事务配置

```java
@Configuration
@EnableTransactionManagement
public class MongoTransactionConfig {

    @Bean
    public PlatformTransactionManager transactionManager(
            MongoTemplate mongoTemplate) {
        return new MongoTransactionManager(mongoTemplate.getDb());
    }
}
```

### 事务使用

```java
@Service
public class OrderService {

    @Autowired
    private OrderRepository orderRepository;

    @Autowired
    private PaymentRepository paymentRepository;

    @Transactional
    public void createOrderWithPayment(Order order, Payment payment) {
        // 保存订单
        orderRepository.save(order);

        // 保存支付记录
        paymentRepository.save(payment);

        // 任意操作失败会自动回滚
    }
}
```

## 8. 连接池配置

### MongoDB 连接池

```properties
# application.properties
spring.data.mongodb.uri=mongodb://localhost:27017/db
spring.data.mongodb.auto-index-creation=false

# 自定义连接池配置
spring.data.mongodb.options.max-connection-per-host=100
spring.data.mongodb.options.threads-allowed-to-block-for-connection-multiplier=5
spring.data.mongodb.options.connect-timeout=10000
spring.data.mongodb.options.max-wait-time=120000
```

### MySQL 连接池 (HikariCP)

```properties
# application.properties
spring.datasource.hikari.maximum-pool-size=10
spring.datasource.hikari.minimum-idle=5
spring.datasource.hikari.connection-timeout=30000
spring.datasource.hikari.idle-timeout=600000
spring.datasource.hikari.max-lifetime=1800000
```

### Redis 连接池

```properties
# application.properties
spring.redis.lettuce.pool.max-active=8
spring.redis.lettuce.pool.max-wait=-1ms
spring.redis.lettuce.pool.max-idle=8
spring.redis.lettuce.pool.min-idle=0
```

## 9. 健康检查

### MongoDB 健康检查

```properties
# application.properties
management.health.mongo.enabled=true
management.endpoints.web.exposure.include=health
```

### Redis 健康检查

```properties
# application.properties
management.health.redis.enabled=true
```

### 自定义健康检查

```java
@Component
public class DatabaseHealthIndicator implements HealthIndicator {

    @Autowired
    private MongoTemplate mongoTemplate;

    @Override
    public Health health() {
        try {
            mongoTemplate.executeCommand("{ ping: 1 }");
            return Health.up().withDetail("database", "MongoDB").build();
        } catch (Exception e) {
            return Health.down().withException(e).build();
        }
    }
}
```
