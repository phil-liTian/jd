# 实施与验证记录

日期：2026-09-22。用户已授权开发。后端 mc-custom、前端 mp.custom 均在 `feature_zhonghua_qbs`，均从各自本地 master 创建，未 fetch、commit、push 或部署。

## 已实现

- 后端五个 MP 接口及统一权限 ShopRecommendedDishes：分页搜索、详情、商户查重、保存、整组软删除。
- 保存新增省略 id、落库生成 id；编辑携带已有 id，固定商户，不 upsert。商户名称来自公共商户接口的保存时快照。
- 保存按 MallID+shopId 使用 Redis 锁，锁内重新读取、查重与写入；锁忙拒绝，中断恢复线程标志，释放失败记录日志。未增加 version。
- 一份商户配置存储1—10道有序推荐菜。前后端名称及必填检查；MP 上传前检查PNG/JPEG、172×198、小于5MB，失败保留旧图片。
- MP 列表/新增编辑页及路由、API；复用现有商户单选组件和分页组件；选择后查重、异步过期结果忽略、失败不放行保存。
- C端免登录查询接口按商场与商户返回有序名称及完整图片地址；无配置返回空数组，数据库异常不转为成功。
- 部分唯一索引操作说明：`md/rd/zhonghuan-shop-recommended-dishes-index.md`。尚未执行索引创建。

## 本地验证证据

### 后端

以下命令成功：

```sh
mvn -f source/pom.xml -pl mc-custom-host-mp,mc-custom-host-api -am compile -DskipTests -q
mvn -f source/pom.xml -pl mc-custom-mpcore -am test -Dtest=ShopRecommendedDishesTest -Dsurefire.failIfNoSpecifiedTests=false
mvn -f source/pom.xml -pl mc-custom-core -am test -Dtest=ShopRecommendedDishesQueryTest -Dsurefire.failIfNoSpecifiedTests=false
```

MP测试13项、C端测试4项，均0失败。使用服务/Repository/RLock替身，不连接目标中间件。覆盖新增拒重、编辑不换商户、编辑失效拒绝、锁忙/Redis失败/中断/释放、名称图片与数量边界、序列化契约及C端空数组/异常传播等。真实并发锁和数据库唯一索引不在这17项测试的验证范围。

序列化测试确认 BizResult 包含 `bizCode` 与 `data`，Pager 包含 `pageIndex/pageSize/totalCount/data`，嵌套菜品为 `name/imagePath`。前端参考既有中环接口处理网关外层 `m/e/d`，取 `d.data`，同时检查两层成功状态。尚未取得实际网关响应。

### 前端

```sh
node tests/zhonghuan-shop-recommended-dishes.test.js
```

Node14.21.3 执行12项测试通过，涵盖新增省略id、编辑携带id、选择查重及异步竞态、保存失败保留、上传中阻止保存/移动、图文顺序、10行上限、5MB/GIF拒绝、末页回退、删除取消、两层API失败。测试直接调用页面方法并替换外部接口，不是浏览器端到端测试。

目标4个业务文件使用本机另一个项目已安装的 ESLint8.57.1，独立配置 `eslint:recommended` 和 `plugin:vue/essential` 检查，0错误。未修改项目既有 `.eslintrc.js`；其中含不能作为ESLint规则使用的Prettier设置。两页另用本机Vue2.7.16模板编译器做语法检查，0错误；该检查不代替本项目Vue2.6正式构建。

完整构建未完成：项目锁文件为v3，Node14附带npm不支持；改用本机Node22/npm安装时，锁定私有源 `repo.mallcoo.cn` 返回ECONNREFUSED。保留原package.json和锁文件。`npm run build:test` 实际报 `vue-cli-service: command not found`。待私有源恢复后按团队工具链安装依赖并重跑构建。

## 接口契约样例（非真实环境响应）

MP新增 `POST /ZHongHuan/ShopRecommendedDishes/Save`：

```json
{"MallID":10008,"shopId":101,"dishes":[{"name":"清蒸鱼","imagePath":"sp_mall/example/dish.png"}]}
```

编辑增加已有 `id`；详情/删除使用大写 `Id`。示例shopId及图片路径需替换成实际测试数据。分页数据位于 `响应.d.data`，列表位于 `响应.d.data.data`。

C端 `POST /ZhongHuan/ShopRecommendedDishes/GetList`：

```json
{"MallID":10008,"shopId":101}
```

业务数据为 `[{"name":"清蒸鱼","imageUrl":"完整图片地址"}]`，无配置为 `[]`。外层遵循网关与BizResult包装，不返回后台配置ID或审计字段。

## 待环境验收

- 完整MP构建已通过；仍需浏览器操作、上传服务、真实图片访问验证。
- 目标Mongo部分唯一索引创建和核实，重复新增、重复删除重建、跨MallID与条件更新实测。
- 真实Redis并发、不同商户互不阻塞、耗时请求续期及故障表现。
- MP登录/权限、伪造其他MallID授权检查、C端网关免登录；原中环停车功能回归。
- 生产MallID、菜单和站点权限需发布前补齐；不影响本地按商场上下文实施。
- 本地缺少joyspec CLI，strict校验未执行。

代码可审查；上述环境项通过前不标记联调/发布验收完成。部署和外部数据变更需要届时授权。

## 本地启动与接口验证补充

用户后续授权本地启动测试，真实结果见 [local-api-test.md](local-api-test.md)。已启动真实MP/C应用，本地Mongo唯一索引与Redisson续期已验证；网络及权限已恢复，MP增查改删、最终重复校验、Save新增/编辑并发及C端读取已通过真实HTTP验证，本轮37项断言通过，测试配置已清理。鉴权和商户服务为实际测试环境，数据库及Redis为独立本地实例。以上历史状态以该补充记录为准。


## 前端构建重试（2026-09-22）

私有依赖源恢复。Node22/npm首次安装遇到既有webpack4与less-loader10的peer依赖冲突，使用 `npm ci --legacy-peer-deps --ignore-scripts --no-audit --no-fund --fetch-retries=0` 成功安装，未修改package.json或锁文件。随后使用Node14.21.3执行 `npm run build:test`，退出码0，完整构建成功；存在Sass弃用等构建警告。构建日志 `/tmp/zhonghuan-api-integration/frontend-build.log`。该结果替代此前“构建受阻”记录，不代表浏览器、上传或部署验收通过。
