# Spring Boot DevTools 热部署使用说明

## 概述

本项目已配置 Spring Boot DevTools 热部署功能，支持代码修改后自动重启和实时重载，提高开发效率。

## 配置信息

### 已配置的模块

以下四个启动模块已配置 DevTools 热部署功能：

1. **mc-custom-host-api** - 对外API应用
2. **mc-custom-host-service** - 内网API应用
3. **mc-custom-host-task** - 定时任务应用
4. **mc-custom-host-mp** - 后台管理API应用

### 配置文件说明

#### 1. 父 POM 配置 (`source/pom.xml`)
```xml
<!-- DevTools 依赖管理 -->
<dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-devtools</artifactId>
    <version>${springboot.version}</version>
    <optional>true</optional>
</dependency>
```

#### 2. 子模块 POM 配置
每个启动模块都添加了以下配置：

```xml
<!-- DevTools 依赖 -->
<dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-devtools</artifactId>
    <optional>true</optional>
    <scope>runtime</scope>
</dependency>

<!-- Maven 插件配置 -->
<plugin>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-maven-plugin</artifactId>
    <version>${springboot.version}</version>
    <configuration>
        <fork>true</fork>
        <excludeDevtools>false</excludeDevtools>
    </configuration>
</plugin>
```

#### 3. application.properties 配置
```properties
# DevTools hot deployment configuration
spring.devtools.restart.enabled=true
spring.devtools.livereload.enabled=true
spring.devtools.restart.exclude=static/**,public/**,templates/**,META-INF/maven/**,META-INF/resources/**
```

## 启动应用

### 前置条件

1. 确保 Maven 已安装并配置正确
2. **必须使用 Java 11 启动应用**（当前项目在 Java 17+ 版本下存在 Netty 原生库兼容性问题）
3. 首次运行需要构建项目

### 设置 Java 11 环境

如果系统安装了多个 JDK 版本，启动时需指定使用 Java 11。假设 Java 11 安装在 `/Library/Java/JavaVirtualMachines/jdk-11.jdk/Contents/Home`，请使用以下方式之一设置：

**方式1：临时设置 JAVA_HOME**
```bash
export JAVA_HOME=/Library/Java/JavaVirtualMachines/jdk-11.jdk/Contents/Home
export PATH=$JAVA_HOME/bin:$PATH
```

**方式2：使用 JAVA_HOME 前缀**
```bash
JAVA_HOME=/Library/Java/JavaVirtualMachines/jdk-11.jdk/Contents/Home mvn spring-boot:run -Dspring-boot.run.profiles=dev
```

**注意**：请根据实际 Java 11 安装路径调整上述路径。

### 构建项目

如果首次运行或依赖有更新，建议先构建整个项目：

```bash
# 先设置 Java 11 环境
export JAVA_HOME=/Library/Java/JavaVirtualMachines/jdk-11.jdk/Contents/Home
export PATH=$JAVA_HOME/bin:$PATH

# 构建项目
cd /Users/liuyong84/Desktop/project/mc-customJava/source
mvn clean install -DskipTests
```

### 启动各个应用

**注意**：所有启动命令都需要使用 Java 11 环境。以下命令假设 Java 11 安装在 `/Library/Java/JavaVirtualMachines/jdk-11.jdk/Contents/Home`，请根据实际路径调整。

#### 1. 启动 mc-custom-host-api（对外API应用）

```bash
cd /Users/liuyong84/Desktop/project/mc-customJava/source/mc-custom-host-api
JAVA_HOME=/Library/Java/JavaVirtualMachines/jdk-11.jdk/Contents/Home mvn spring-boot:run -Dspring-boot.run.profiles=dev
```

- 访问地址：http://localhost:8080
- Swagger 文档：http://localhost:8080/swagger-ui.html

#### 2. 启动 mc-custom-host-service（内网API应用）

```bash
cd /Users/liuyong84/Desktop/project/mc-customJava/source/mc-custom-host-service
JAVA_HOME=/Library/Java/JavaVirtualMachines/jdk-11.jdk/Contents/Home mvn spring-boot:run -Dspring-boot.run.profiles=dev
```

- 默认端口：根据配置文件设置
- 环境变量需要根据实际情况配置

#### 3. 启动 mc-custom-host-task（定时任务应用）

```bash
cd /Users/liuyong84/Desktop/project/mc-customJava/source/mc-custom-host-task
JAVA_HOME=/Library/Java/JavaVirtualMachines/jdk-11.jdk/Contents/Home mvn spring-boot:run -Dspring-boot.run.profiles=dev
```

- 默认端口：根据配置文件设置
- 环境变量需要根据实际情况配置

#### 4. 启动 mc-custom-host-mp（后台管理API应用）

```bash
cd /Users/liuyong84/Desktop/project/mc-customJava/source/mc-custom-host-mp 
JAVA_HOME=/Library/Java/JavaVirtualMachines/jdk-11.jdk/Contents/Home mvn spring-boot:run -Dspring-boot.run.profiles=dev
```

- 默认端口：根据配置文件设置
- Swagger 文档：http://localhost:[port]/swagger-ui.html

## 热部署使用说明

### 1. Java 类文件修改

当修改 Java 源代码文件时：

1. 在 IDE 中修改 Java 文件
2. 保存文件（Ctrl+S / Cmd+S）
3. DevTools 会自动检测到变更
4. 应用会自动重启（通常需要几秒钟）
5. 重启完成后，修改立即生效

**日志输出示例：**
```
2026-03-10 13:54:21:389 [INFO] - LiveReload server is running on port 35729
2026-03-10 14:00:00:000 [INFO] - Restarting Application
2026-03-10 14:00:03:000 [INFO] - Restart completed
```

### 2. 配置文件修改

当修改配置文件时：

1. 修改 application.properties 或其他配置文件
2. 保存文件
3. 配置会自动重新加载
4. 无需重启应用

### 3. 资源文件修改

静态资源文件（已排除热部署）：

- `static/**`
- `public/**`
- `templates/**`
- `META-INF/maven/**`
- `META-INF/resources/**`

这些文件的修改不会触发重启，但可以通过 LiveReload 自动刷新浏览器。

### 4. 依赖模块修改

当修改被依赖的模块时：

- 由于配置了 `fork=true`
- 依赖模块的修改也会触发重启
- 无需手动重启应用

## 热部署特性

### 自动重启

- **触发条件**：Java 类文件、配置文件变更
- **重启时间**：通常 3-5 秒
- **工作原理**：使用两个类加载器，一个加载不变的类，一个加载可变的类

### 实时重载（LiveReload）

- **LiveReload 服务**：运行在 35729 端口
- **支持文件**：静态资源（HTML、CSS、JS）
- **浏览器插件**：需要安装 LiveReload 浏览器扩展
- **自动刷新**：资源文件修改后自动刷新浏览器

### 排除资源

已配置排除以下资源的热部署监听：

- `static/**` - 静态资源
- `public/**` - 公共资源
- `templates/**` - 模板文件
- `META-INF/maven/**` - Maven 元数据
- `META-INF/resources/**` - 资源元数据

## 常见问题

### 1. 热部署不生效

**可能原因：**
- Maven 插件配置不正确
- fork 没有设置为 true
- DevTools 依赖没有正确添加

**解决方案：**
```xml
<configuration>
    <fork>true</fork>
    <excludeDevtools>false</excludeDevtools>
</configuration>
```

### 2. 修改代码后没有自动重启

**检查事项：**
- 确认使用 `mvn spring-boot:run` 启动
- 确认 `spring.devtools.restart.enabled=true`
- 检查控制台是否有 DevTools 启动日志

### 3. 重启速度慢

**优化建议：**
- 减少依赖的 jar 包数量
- 使用更快的硬件
- 增加 JVM 内存
- 调整重启排除项

### 4. 某些文件修改后不生效

**解决方案：**
- 检查文件是否在排除路径中
- 确认文件是否在 classpath 中
- 手动触发编译：IDE 中使用 Build Project

### 5. LiveReload 不工作

**检查事项：**
- 确认 LiveReload 服务器已启动（端口 35729）
- 安装 LiveReload 浏览器扩展
- 确认浏览器扩展已启用

## 开发建议

### 1. 使用 IDE 集成

推荐使用以下 IDE：

- **IntelliJ IDEA**：自动支持热部署
- **Eclipse**：需要安装 Spring Tools 插件
- **VS Code**：需要安装 Spring Boot Extension Pack

### 2. 多模块开发

- 修改公共模块后，所有依赖该模块的应用都会自动重启
- 建议先运行主应用，再修改依赖模块测试

### 3. 性能优化

- 对于大型项目，可以考虑只重启必要的模块
- 调整 `spring.devtools.restart.poll-interval` 参数
- 调整 `spring.devtools.restart.quiet-period` 参数

### 4. 生产环境

DevTools 在生产环境中应该被排除：

```xml
<dependency>
    <groupId>org.springframework.boot</groupId>
    <artifactId>spring-boot-devtools</artifactId>
    <optional>true</optional>
    <scope>runtime</scope>
</dependency>
```

`optional=true` 确保依赖不会传递到生产环境。

## 配置参数说明

### 重启相关参数

```properties
# 启用重启功能
spring.devtools.restart.enabled=true

# 重启触发器文件位置
spring.devtools.restart.trigger-file=.restarttrigger

# 排除不触发重启的资源
spring.devtools.restart.exclude=static/**,public/**,templates/**,META-INF/maven/**,META-INF/resources/**

# 轮询间隔（毫秒）
spring.devtools.restart.poll-interval=1000

# 安静期（毫秒）
spring.devtools.restart.quiet-period=400
```

### LiveReload 相关参数

```properties
# 启用 LiveReload
spring.devtools.livereload.enabled=true

# LiveReload 端口
spring.devtools.livereload.port=35729
```

### 远程调试支持

```properties
# 启用远程调试
spring.devtools.remote.secret=mysecret
spring.devtools.remote.context-path=/.~~spring-boot!~/
```

## 总结

Spring Boot DevTools 热部署功能可以显著提高开发效率：

✅ **自动重启**：代码修改后自动重启应用
✅ **快速反馈**：几秒钟内看到修改效果
✅ **多模块支持**：依赖模块也支持热更新
✅ **实时重载**：静态资源自动刷新浏览器
✅ **易于使用**：无需复杂配置，开箱即用

## 参考资料

- [Spring Boot DevTools 官方文档](https://docs.spring.io/spring-boot/docs/current/reference/html/using.html#using-boot-devtools)
- [Maven Spring Boot Plugin 文档](https://docs.spring.io/spring-boot/docs/current/maven-plugin/reference/html/)

---

**最后更新**：2026-03-10
**版本**：1.0.0

cd /Users/liuyong84/Desktop/project/mc-customJava/source
mvn clean install -DskipTests


cd /Users/liuyong84/Desktop/project/mc-customJava/source/mc-custom-host-mp && JAVA_HOME=/Users/liuyong84/Library/Java/JavaVirtualMachines/ms-11.0.30/Contents/Home mvn spring-boot:run -Dspring-boot.run.profiles=dev

cd /Users/liuyong84/Desktop/project/mc-customJava/source/mc-custom-host-api && JAVA_HOME=/Users/liuyong84/Library/Java/JavaVirtualMachines/ms-11.0.30/Contents/Home mvn spring-boot:run -Dspring-boot.run.profiles=dev


cd /Users/liuyong84/Desktop/project/mc-customJava/source && rm -rf */target && mvn compile -DskipTests