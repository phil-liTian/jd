# 中环商户推荐菜索引与发布检查

本文件为操作说明，未连接或修改任何数据库。目标库沿用项目 Mongo 配置，执行人需先确认环境及库名。测试 MallID=10008；生产商场尚未确定，代码没有固定商场。

## 发布前索引

先检查有效记录是否重复（新集合通常无记录）。如有重复，停止建索引并确认保留内容，不自动删除：

```javascript
db.ZhHShopRecommendedDishes.aggregate([
  {$match: {IsDel: false}},
  {$group: {_id: {MallID: "$MallID", ShopID: "$ShopID"}, count: {$sum: 1}}},
  {$match: {count: {$gt: 1}}}
]);
```

确认无重复后建立部分唯一索引：

```javascript
db.ZhHShopRecommendedDishes.createIndex(
  {MallID: 1, ShopID: 1},
  {name: "uk_mall_shop_active", unique: true, partialFilterExpression: {IsDel: false}}
);
db.ZhHShopRecommendedDishes.getIndexes();
```

核对返回索引名称、键、unique 和 partialFilterExpression。不要改成包含 IsDel 的普通唯一索引，否则多次删除重建可能冲突。索引未核实前，不认为数据库唯一性已经验证。

## 测试环境验收

通过业务接口使用实际测试商户完成：新增→再次新增拒绝→编辑成功→删除→重新新增→再次删除→重新新增；确认始终只有一条 IsDel=false 的记录。

两个重叠保存请求只允许持锁者进入处理，另一个应收到“此商户推荐菜正在保存，请稍后重试”；再次新增应收到“此商户已有推荐菜配置”。真实 Redis 还需验证耗时保存续期、故障拒绝和不同商户互不阻塞。

## 发布与回退

发布前核实权限 ShopRecommendedDishes、站点授权、商户服务和图片上传服务；菜单地址 `/a/custom/zhonghuan/shopRecommendedDishes/list`。索引核实后发布 MP/C API，再发布 MP 页面和配置菜单。本次没有执行发布。

应用回退时撤下菜单并恢复前后端原版本，保留集合、图片与索引。确需撤销索引时，在停止新功能写入并确认影响后执行以下命令；不随代码回退自动执行：

```javascript
db.ZhHShopRecommendedDishes.dropIndex("uk_mall_shop_active");
```
