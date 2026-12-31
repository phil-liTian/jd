# 本地服务与接口测试记录

日期：2026-09-22。用户授权本地启动及接口测试。本次未修改业务代码，未连接或写入共享测试/生产库。

## 环境与启动

先执行 `mvn -f source/pom.xml -pl mc-custom-host-mp,mc-custom-host-api -am package -DskipTests -q`，打包成功。

默认 dev 启动失败：MongoDB、Redis、MySQL、RabbitMQ、商户和 MP 鉴权服务所用的测试域名均无法解析；MP 实际启动日志出现 `UnknownHostException: master-t.redis`。没有修改 hosts、仓库配置或鉴权逻辑。

之后以 JVM 临时参数指向独立本地中间件，启动仓库真实应用入口：

- MP：127.0.0.1:8081，正常完成 Spring 启动，不使用懒加载。
- C端：127.0.0.1:8080，使用懒加载避免初始化无关依赖。
- MongoDB：127.0.0.1:28029，独立数据目录 `/tmp/zhonghuan-api-integration/mongo`，数据库 SP_CustomV2。
- Redis：127.0.0.1:16390，独立临时进程，关闭持久化；临时测试密码仅用于此本地实例。
- 两个服务均绑定127.0.0.1、关闭DevTools重启及RabbitMQ监听器自动启动。Java17追加项目既有的java.time/java.lang/java.util开放参数。

初次尝试无密码Redis时，项目客户端会对空密码执行AUTH而失败；改为独立带测试密码实例后正常。全部调整是测试启动参数，不进入业务配置。外部商户和鉴权接口没有替换为模拟服务。

## 真实 HTTP 检查

当前12项HTTP检查已通过，接口返回HTTP200：

| 场景 | 结果 |
|---|---|
| MP GetPageList、GetDetail、CheckShop、Save、Delete不携带登录态 | 五个接口均返回 `m=1002`、`请先登录MP后台` |
| C端无登录态、有配置 | 成功返回两道菜，顺序和名称与Mongo数组一致 |
| C端返回字段 | 仅name/imageUrl；图片调用现有转换逻辑，返回完整https地址 |
| C端相同shopId、更换MallID | 成功空数组 |
| C端不存在的shopId | 成功空数组 |
| C端MallID=0 | 外层m=1，内层bizCode=0，提示商场和商户不能为空 |
| C端shopId=0 | 同上，业务失败未被当作成功 |
| C端配置IsDel=true | 成功空数组 |
| 主动停止独立MongoDB后查询C端 | HTTP200，m=0、系统错误、d=null；未返回成功空数组 |

C端数据由临时Mongo测试夹具直接插入，不是通过MP保存接口创建。测试ID=990001，MallID=10008。图片路径是测试夹具，验证的是URL转换及响应字段，不代表实际图片可访问。

实际成功响应示例：

```json
{"m":1,"e":"","d":{"bizCode":1,"msg":"","data":[{"name":"清蒸鱼","imageUrl":"https://i1-t.mallcoo.cn/sp_malllocalfish.png"},{"name":"牛肉面","imageUrl":"https://i1-t.mallcoo.cn/sp_malllocalnoodle.jpg"}]}}
```

HTTP请求和响应记录：`/tmp/zhonghuan-api-integration/http-results.json`；可重复测试脚本 `http_checks.py`（需要先seed夹具）。本地服务日志为同目录mp.log、api.log，MongoFixture.java为数据准备/索引检查/清理程序。

## 真实Mongo索引验证

在独立本地集合建立部分唯一索引 `uk_mall_shop_active`，键 `{MallID:1,ShopID:1}`，过滤 `{IsDel:false}`。

- 重复有效记录实际被Mongo拒绝，错误码11000。
- 连续执行三次软删除→重新插入均成功，最后有效记录数为1。
- 测试夹具五条已物理清理，集合剩余0条。保留独立本地空集合与索引。

这验证本机Mongo实例上的索引行为；共享测试库/生产库仍未建索引。

## 真实Redis验证

使用与项目相同的Redisson3.15.3、无leaseTime的 `tryLock(0, TimeUnit.SECONDS)`，连接独立本地Redis，两客户端测试6项通过：

1. 第一个客户端成功获取商场+商户保存锁。
2. 第二个客户端立即获取失败。
3. 另一个商户可以独立获取锁。
4. 持锁35秒后仍由原线程持有且TTL大于0，默认watchdog已续期。
5. 续期后第二客户端仍不能获得同一锁。
6. 主动释放后第二客户端可获得锁。

测试锁已释放，两个测试客户端已关闭。源码RedisLockCheck.java与输出redis-check.log位于临时目录。这是实际Redis锁API集成测试，未冒充MP Save接口的并发HTTP测试。

## 历史阻碍：登录态和环境连通性（已解除）

MP保存/编辑/删除成功链路、保存接口并发、授权用户无权限和跨商场授权边界尚未进行HTTP验证：当前没有可用MP登录态，默认商户/鉴权服务域名无法解析。需要提供平时本地联调用的环境配置及登录态，或另行确认仅将外部鉴权/商户接口改为本地测试模拟服务。不得把模拟结果算作平台真实鉴权或商户联调通过。

数据库故障测试结束后已重启独立MongoDB；MP/C服务保留运行，便于继续联调。闲置的无密码Redis16389已停止。

## 用户提供登录态后的重试

用户已提供mp_session，已用于本机MP请求；不在报告中记录Cookie。重试GetPageList返回HTTP200、m=1001、用户已失效，请重新登录。对应日志为AuthApiClientProxy.getUser调用失败（getCMSUserErr）；本机仍不能解析mpauth.service-t.mallcoo.cn和mall.service-t.mallcoo.cn，因此不能据该响应判定Cookie已经过期。

另外核对了本机已有hosts别名mpauth-service、mall-service，它们均指向172.18.1.4，80端口连接超时。未修改hosts或使用模拟鉴权。后续需要恢复测试环境网络，或提供可达的user.api.url和mallv1.service.url；无需重复提供现有Cookie。

## 历史重试：网络恢复后权限不足（2026-09-22，已解除）

用户要求再次检查后，默认鉴权和商户域名以及本机服务别名的80端口均已连通。继续使用原Cookie、MallID=10008调用本机GetPageList与CheckShop，均返回HTTP200、`{"m":1009,"e":"没有权限！"}`。对应请求已通过登录拦截，停在ShopRecommendedDishes权限检查。当前站点配置site.id=76，未绕过或修改鉴权。

目前阻碍已从网络转为权限校验未通过；需要核对该登录账号在测试环境站点76的ShopRecommendedDishes授权，再继续MP成功保存与并发HTTP测试。此轮未产生业务测试数据。

## 权限开通后真实保存联调（2026-09-22）

沿用用户提供的Cookie，MP权限校验已通过。实际调用测试环境商户服务获取10008商场商户，使用1000022（霸王茶姬）、1010808（超级牛蛙）。所有配置写入独立本地MongoDB；鉴权和商户查询没有模拟。

`/tmp/zhonghuan-api-integration/crud_checks.py` 最新一轮37项断言通过，请求响应见同目录 `crud-results.json`，检查输出见 `crud-check.log`：

- 新增不传id，由后端生成；名称取商户服务快照，忽略请求伪造名称；菜名去首尾空格。
- 选择查重由false变为true；重复新增业务拒绝；详情与保存一致。
- 编辑更新菜品顺序及图片配对；C端返回保存后的顺序，仅包含name/imageUrl。
- 编辑更换商户、编辑不存在/已删除配置均拒绝，不会转为新增。
- id为0/负数、shopId为0、0/11道菜、16字/空白菜名、空图片/GIF均拒绝；失败后原配置完整保留。
- 10道菜、15个中英文字符可保存；商户ID/商户名/菜名均可搜索，匹配后返回完整菜品；正则特殊字符按字面查询。
- 整组删除后详情拒绝、可重新选择、C端返回空数组；重建产生新id。
- 8个同步请求新增同一商户，仅1个成功，其余返回正在保存或已有配置，最终仅1条有效记录。
- 两个不同商户同时保存均成功。
- 8个同步请求编辑同一配置，实际触发锁忙拒绝；最终菜品等于某次成功请求的完整数组，没有混合写入。该检查不主张之后顺序提交的请求也必须拒绝。
- 分页无重叠，清理后有效配置数为0。

两轮测试生成的本地配置ID1至8均已通过删除接口软删除，再按这些明确ID物理清理，集合剩余0条，Redis推荐菜保存锁剩余0个。保留本地应用及中间件以便后续调试。

图片使用夹具路径，尚未验证真实上传、图片可访问、浏览器交互、网关及跨商场平台授权边界。此前Redis双客户端35秒测试验证watchdog续期，本轮另验证实际Save HTTP并发；未人为延长真实Save请求至35秒。共享测试/生产Mongo索引尚未执行。
