# Day12：MyBatis 持久层

对应第 12 天，建议 4 小时。启动 `bash run.sh day12`，重点看 day12 包与 resources/mapper/UserMapper.xml。数据库自动建表，H2 使用 MySQL 兼容模式；真实 MySQL 的事务和 SQL 方言仍需单独验证。

## Mapper 与 XML

@Mapper 的接口通过代理执行对应 namespace 和语句 id 的 XML。findById、insert、update、logicalDelete 展示查询、生成主键回填和更新行数。insert 使用 useGeneratedKeys/keyProperty，让数据库产生的 id 回写 UserRow。

动态 SQL 用 `<if>` 增加关键字条件，`<sql>/<include>` 复用过滤逻辑。findPage 与 count 使用同一 activeFilter，防止查询列表和总数的过滤条件不一致。所有查询都按 id 排序，分页结果才稳定。

## 两种分页

`GET /api/users?page=2&size=1` 使用手写 LIMIT/OFFSET，Service 计算偏移并查询总数。

`GET /api/users/plugin-page?page=2&size=1` 使用 PageHelper：PaginationConfiguration 注册 PageInterceptor，UserService.listWithPlugin 紧挨目标查询执行 startPage。插件改写 SQL 并执行 count，PageInfo 获取总数。finally 调用 clearPage 防止 ThreadLocal 泄漏。

插件不是把全部数据加载后在 Java 截取。不要在 startPage 和目标 SQL 中间调用其他查询，否则它可能作用在错误的 SQL 上。深分页性能与联合索引留到第三周讨论。

## 参数绑定与注入

`#{keyword}` 生成预编译参数，值作为数据传入。`${keyword}` 是直接文本替换，用户输入可能变成 SQL 语法。当前 XML 完全使用 #{}；API 测试用 `' OR 1=1 --` 验证其被当成查询文本。

LIKE 的 `%` 和 `_` 仍有通配符语义，参数绑定防 SQL 注入不等于取消通配符。动态排序字段不能直接绑定成 SQL 标识符，需要在代码中选择允许的固定列名。

## 关联映射

用户与角色通过 user_role 关联。findDetail 用 LEFT JOIN 查询，一个用户有多个角色；resultMap 的 collection 把多行角色折叠成一个 UserDetail.roles。主键映射 `<id>` 防止行合并错误，notNullColumn 让没有角色的用户得到空集合。

collection 表达“一对多”；association 表达嵌套的单个对象。`GET /api/users/1/assignments` 展示每条 user_role 记录归属一个用户和一个角色，用两个 association 映射成 UserRoleAssignment.user/role。不要只看数据库关系就假定 Java 自动知道如何组装，需要显式 resultMap 或查询策略。

## 逻辑删除

DELETE 接口把 deleted 改为 true，数据库行仍在。findById、分页、count、关联和更新都检查 deleted=false。当前邮箱唯一约束覆盖已删除行，因此删除后同邮箱不能立即重新注册；这是本例的约定，真实系统应按业务设计。

## 练习与验收

给 UserMapper 增加状态过滤并保持 count 一致；给角色加入用户列表或 association 映射；调试插入主键回填；删除用户后检查数据库标记与查询结果。解释 #{} 与 ${} 的区别、分页插件的作用，以及 collection/association 的用途。

参考 MyBatis 官方 Dynamic SQL、Mapper XML Files 和 MyBatis-Spring-Boot Starter。
