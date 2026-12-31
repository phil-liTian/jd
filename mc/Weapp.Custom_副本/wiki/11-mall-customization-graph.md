# 11 · 商场定制内容知识图谱

> 基准：2026-09-29 · 基于 `custom/` 目录 `route.js` 与目录结构自动分析。
> 相关：[04-custom-layer.md](04-custom-layer.md) 定制层结构 · [05-routing.md](05-routing.md) 路由字段 · [03-mall-baseline.md](03-mall-baseline.md) 标准版基座
> 分析维度：首页定制 / 个人中心定制 / 新增页面 / Park 模块 / 自定义组件 / Extra 组件 / 分包 / 构建钩子


## 一、汇总统计

- **商场总数**：178
- **首页定制商场**：69 个
- **个人中心定制商场**：61 个
- **同时定制首页+个人中心**：43 个
- **仅首页定制**：26 个
- **仅个人中心定制**：18 个

### 定制深度分布

| 深度 | 数量 | 商场 |
|---|---|---|
| 重度 | 36 | BFC外滩国际金融中心、park1903、三里屯太古里、上滨生活广场、光环集团、兴业太古汇、前滩太古里、南京国金中心、南京建邺吾悦广场、吉宝季景天地... |
| 中度 | 29 | 万达-南京江宁、上海大悦城、云上豫园、仁恒置地广场、仁恒置地邻里圈、北京东方新天地、半岛酒店集团、卓越集团、南翔印象城、吉宝PAC... |
| 轻度 | 80 | ITC、ZX创趣场、万泰汇、万达、三亚国际免税城二期、三亚天悦城、三亚太古里、上海七宝万科广场、上海世纪汇、上港邮轮城... |
| 微调 | 33 | 三亚青春颂、中山天奕荟、丰台大悦春风里、京东小魔方、佳乐慧、华发中城商都、华山环宇城、南通印象城、吉林国贸财富、和悦社群... |

### 首页定制商场列表

| 序号 | 商场 | 集团 | 首页路径 |
|---|---|---|---|
| 1 | 北京东方新天地 | 瑞安新天地 | /views/home/index_c/index |
| 2 | 缤纷金茂 | 独立/其他 | /custom/home/index/index |
| 3 | 朝阳大悦城 | 大悦城控股 | /home/index/index |
| 4 | 朝阳大悦城(NoChooseHabit) | 大悦城控股 | /views/home/index_c/index |
| 5 | 成都光环 | 香港置地 | /views/home/index_c/index |
| 6 | 成都天府红 | 独立/其他 | /views/home/index_c/index |
| 7 | 重庆IFS | 九龙仓集团 | /views/home/index_c/index |
| 8 | 大连时代广场 | 独立/其他 | /views/home/index_c/index |
| 9 | 大仟里 | 独立/其他 | /views/home/index_c/index |
| 10 | 港汇恒隆集团 | 恒隆集团 | /home/index/index |
| 11 | 光环集团 | 香港置地 | /views/home/index_c/index |
| 12 | 哈尔滨王府井 | 王府井集团 | /views/home/index_c/index |
| 13 | 杭州复地活力广场 | 独立/其他 | /views/home/index_c/index |
| 14 | 恒隆集团v2 | 恒隆集团 | /views/home/index_c/index |
| 15 | 虹口宝华商业广场 | 独立/其他 | /views/home/index_c/index |
| 16 | 虹桥南丰城 | 独立/其他 | /validateLogin/index |
| 17 | 荟聚 | 英格卡/宜家 | /views/home/index_c/index |
| 18 | 荟聚办公楼 | 英格卡/宜家 | /views/home/index_c/index |
| 19 | 荟聚集团_bak | 英格卡/宜家 | /views/home/index_c/index |
| 20 | 吉宝季景天地 | 吉宝置业 | /views/home/index_c/index |
| 21 | 吉宝PAC | 吉宝置业 | /views/home/index_c/index |
| 22 | 金地集团 | 金地集团 | /views/home/index_c/index |
| 23 | 锦沧文华广场 | 独立/其他 | /views/home/index_c/index |
| 24 | 酒鬼酒 | 独立/其他 | /views/home/index_c/index |
| 25 | 绿地集团 | 绿地集团 | /custom/home/index/index |
| 26 | 南昌王府井 | 王府井集团 | /custom/home/index/index |
| 27 | 南京国金中心 | 九龙仓集团 | /views/home/index_c/index |
| 28 | 南京建邺吾悦广场 | 新城吾悦集团 | /views/home_c/index/index |
| 29 | 南湾华发商都 | 独立/其他 | /views/home/index_c/index |
| 30 | 南翔印象城 | 印力集团 | /views/home/index_c/index |
| 31 | 前滩太古里 | 太古地产 | /views/home/index_c/index |
| 32 | 群光广场 | 独立/其他 | /custom/home/index/index |
| 33 | 仁恒置地广场 | 仁恒置地 | /views/home/index_c/index |
| 34 | 三里屯太古里 | 太古地产 | /views/home/index_c/index |
| 35 | 三亚天悦城 | 独立/其他 | /views/home/index_c/index |
| 36 | 厦门大悦城 | 大悦城控股 | /views/home/index_c/index |
| 37 | 上海世纪汇 | 世纪汇 | /views/home/index_c/index |
| 38 | 尚嘉中心 | 独立/其他 | /views/home/index_c/index |
| 39 | 数村电商 | 独立/其他 | /shopping/home/index |
| 40 | 天环广场 | 独立/其他 | /views/home/index_c/index |
| 41 | 万达 | 万达集团 | /shopping/home/index |
| 42 | 万达-南京江宁 | 万达集团 | /views/home/index_c/index |
| 43 | 吾悦集团 | 新城吾悦集团 | /views/home/index_c/index |
| 44 | 吾悦集团-单 | 新城吾悦集团 | /custom/home/index/index |
| 45 | 吾悦集团-月租车 | 新城吾悦集团 | /views/home/index_c/index |
| 46 | 武汉花园道 | 独立/其他 | /views/home/index_c/index |
| 47 | 武汉摩尔城 | 独立/其他 | /views/home/index_c/index |
| 48 | 武商集团 | 武商集团 | /custom/home/index/index |
| 49 | 武商集团单 | 武商集团 | /views/home/index_c/index |
| 50 | 武商集团新 | 武商集团 | /views/home/index_c/index |
| 51 | 西安熙地港_bak | 独立/其他 | /views/home/index_c/index |
| 52 | 新鸿基 | 独立/其他 | /views/home/index_c/index |
| 53 | 新华联购物中心 | 独立/其他 | /views/home/index/index |
| 54 | 新天地V2 | 瑞安新天地 | /views/home/index_c/index |
| 55 | 星河集团 | 星河集团 | /views/home/index_c/index |
| 56 | 兴业太古汇 | 太古地产 | /home/index/index |
| 57 | 颐堤港 | 独立/其他 | /views/home/index_c/index |
| 58 | 银泰 | 银泰商业 | /custom/home/index/index |
| 59 | 银泰电商 | 银泰商业 | /shopping/home/index |
| 60 | 渝北吾悦 | 新城吾悦集团 | /views/home/index_c/index |
| 61 | 云上豫园 | 豫园股份 | /views/home/index_c/index |
| 62 | 长沙IFS | 九龙仓集团 | /views/home/index_c/index |
| 63 | 长沙IFS-会员OfficeClub | 九龙仓集团 | /views/home/index_c/index |
| 64 | 招商花园城 | 招商蛇口 | /home/index/index |
| 65 | 招商集团PAAS | 招商蛇口 | /views/home/index_c/index |
| 66 | 中南集团 | 独立/其他 | /home/index/index |
| 67 | 中洲湾 | 独立/其他 | /views/home/index_c/index |
| 68 | 珠海环宇城 | 中海地产 | /views/home/index_c/index |
| 69 | BFC外滩国际金融中心 | 独立/其他 | /views/home/index_c/index |

### 个人中心定制商场列表

| 序号 | 商场 | 集团 | 个人中心路径 |
|---|---|---|---|
| 1 | 北京东方新天地 | 瑞安新天地 | /center_c/center |
| 2 | 缤纷金茂 | 独立/其他 | /center_c/center |
| 3 | 漕河泾印象城 | 印力集团 | /center_c/center |
| 4 | 成都光环 | 香港置地 | /center_c/center |
| 5 | 成都天府大悦城 | 大悦城控股 | /center_c/center |
| 6 | 成都天府红 | 独立/其他 | /center_c/center |
| 7 | 重庆IFS | 九龙仓集团 | /center_c/center |
| 8 | 崇邦集团 | 独立/其他 | /center_c/center |
| 9 | 大连时代广场 | 独立/其他 | /center_c/center |
| 10 | 港汇恒隆集团 | 恒隆集团 | /center_c/center |
| 11 | 光环集团 | 香港置地 | /center_c/center |
| 12 | 哈尔滨王府井 | 王府井集团 | /center_c/center |
| 13 | 杭州复地活力广场 | 独立/其他 | /center_c/center |
| 14 | 恒隆集团v2 | 恒隆集团 | /center_c/center |
| 15 | 虹口宝华商业广场 | 独立/其他 | /center_c/center |
| 16 | 欢乐海岸PLUS | 独立/其他 | /center_c/center |
| 17 | 荟聚 | 英格卡/宜家 | /center_c/center |
| 18 | 荟聚办公楼 | 英格卡/宜家 | /center_c/center |
| 19 | 荟聚集团_bak | 英格卡/宜家 | /center_c/center |
| 20 | 吉宝季景天地 | 吉宝置业 | /center_c/center |
| 21 | 吉宝PAC | 吉宝置业 | /center_c/center |
| 22 | 金地集团 | 金地集团 | /center_c/center |
| 23 | 锦沧文华广场 | 独立/其他 | /center_c/center |
| 24 | 酒鬼酒 | 独立/其他 | /center_c/center |
| 25 | 老城根 | 独立/其他 | /center_c/center |
| 26 | 南京国金中心 | 九龙仓集团 | /center_c/center |
| 27 | 南京建邺吾悦广场 | 新城吾悦集团 | /center_c/center |
| 28 | 南翔印象城 | 印力集团 | /center_c/center |
| 29 | 前滩太古里 | 太古地产 | /center_c/center |
| 30 | 仁恒置地广场 | 仁恒置地 | /center_c/center |
| 31 | 仁恒置地邻里圈 | 仁恒置地 | /center_c/center |
| 32 | 三里屯太古里 | 太古地产 | /center_c/center |
| 33 | 三亚天悦城 | 独立/其他 | /center_c/center |
| 34 | 厦门大悦城 | 大悦城控股 | /center_c/center |
| 35 | 上滨生活广场 | 独立/其他 | /center_c/center |
| 36 | 上海大悦城 | 大悦城控股 | /center_c/center |
| 37 | 上海七宝万科广场 | 万科集团 | /center_c/center |
| 38 | 尚嘉中心 | 独立/其他 | /center_c/center |
| 39 | 天环广场 | 独立/其他 | /center_c/center |
| 40 | 天汇广场 | 独立/其他 | /center_c/center |
| 41 | 吾悦集团 | 新城吾悦集团 | /center_c/center |
| 42 | 吾悦集团-月租车 | 新城吾悦集团 | /center_c/index |
| 43 | 武商集团单 | 武商集团 | /center_c/center |
| 44 | 武商集团新 | 武商集团 | /center_c/center |
| 45 | 西安大茂城 | 大茂城 | /center_c/center |
| 46 | 西安大悦城 | 大悦城控股 | /center_c/center |
| 47 | 香格里拉 | 独立/其他 | /center_c/center |
| 48 | 新鸿基 | 独立/其他 | /center_c/center |
| 49 | 星河集团 | 星河集团 | /center_c/center |
| 50 | 徐州万科 | 万科集团 | /center_c/center |
| 51 | 颐堤港 | 独立/其他 | /center_c/center |
| 52 | 银泰 | 银泰商业 | /center_c/center |
| 53 | 悠方 | 独立/其他 | /center_c/center |
| 54 | 悠方单 | 独立/其他 | /center_c/center |
| 55 | 渝北吾悦 | 新城吾悦集团 | /center_c/center |
| 56 | 云上豫园 | 豫园股份 | /center_c/center |
| 57 | 长沙IFS | 九龙仓集团 | /center_c/center |
| 58 | 长沙IFS-会员OfficeClub | 九龙仓集团 | /center_c/index |
| 59 | 卓越集团 | 独立/其他 | /center_c/center |
| 60 | BFC外滩国际金融中心 | 独立/其他 | /center_c/center |
| 61 | park1903 | 独立/其他 | /center_c/center |

### 同时定制首页 + 个人中心

1. 北京东方新天地
2. 缤纷金茂
3. 成都光环
4. 成都天府红
5. 重庆IFS
6. 大连时代广场
7. 港汇恒隆集团
8. 光环集团
9. 哈尔滨王府井
10. 杭州复地活力广场
11. 恒隆集团v2
12. 虹口宝华商业广场
13. 荟聚
14. 荟聚办公楼
15. 荟聚集团_bak
16. 吉宝季景天地
17. 吉宝PAC
18. 金地集团
19. 锦沧文华广场
20. 酒鬼酒
21. 南京国金中心
22. 南京建邺吾悦广场
23. 南翔印象城
24. 前滩太古里
25. 仁恒置地广场
26. 三里屯太古里
27. 三亚天悦城
28. 厦门大悦城
29. 尚嘉中心
30. 天环广场
31. 吾悦集团
32. 吾悦集团-月租车
33. 武商集团单
34. 武商集团新
35. 新鸿基
36. 星河集团
37. 颐堤港
38. 银泰
39. 渝北吾悦
40. 云上豫园
41. 长沙IFS
42. 长沙IFS-会员OfficeClub
43. BFC外滩国际金融中心

### 仅首页定制（未定制个人中心）

1. 朝阳大悦城
2. 朝阳大悦城(NoChooseHabit)
3. 大仟里
4. 虹桥南丰城
5. 绿地集团
6. 南昌王府井
7. 南湾华发商都
8. 群光广场
9. 上海世纪汇
10. 数村电商
11. 万达
12. 万达-南京江宁
13. 吾悦集团-单
14. 武汉花园道
15. 武汉摩尔城
16. 武商集团
17. 西安熙地港_bak
18. 新华联购物中心
19. 新天地V2
20. 兴业太古汇
21. 银泰电商
22. 招商花园城
23. 招商集团PAAS
24. 中南集团
25. 中洲湾
26. 珠海环宇城

### 仅个人中心定制（未定制首页）

1. 漕河泾印象城
2. 成都天府大悦城
3. 崇邦集团
4. 欢乐海岸PLUS
5. 老城根
6. 仁恒置地邻里圈
7. 上滨生活广场
8. 上海大悦城
9. 上海七宝万科广场
10. 天汇广场
11. 西安大茂城
12. 西安大悦城
13. 香格里拉
14. 徐州万科
15. 悠方
16. 悠方单
17. 卓越集团
18. park1903

### 按集团/品牌归类

| 集团/品牌 | 数量 | 首页定制 | 个人中心定制 | 商场列表 |
|---|---|---|---|---|
| 独立/其他 | 107 | 24 | 23 | BFC外滩国际金融中心、ITC、ZX创趣场、park1903、万泰汇、三亚国际免税城二期、三亚天悦城、三亚青春颂、上港邮轮城、上滨生活广场、世茂广场、中南集团、中山天奕荟、中洲湾、产业科技会员、京东小魔方、仲盛世界商城、佳乐慧、北京IFC、北京坊、北京蓝色港湾、北京远洋乐堤港、半岛酒店集团、华发中城商都、华熙LIVE五棵松、卓越集团、南湾华发商都、厦门SM商业城、吉林国贸财富、君超中心、和悦广场、和悦社群、圆融集团、大仟里、大吉巷会员、大连时代广场、天汇广场、天环广场、奉发古华庭、定制模版、宝安华强广场、尚嘉中心、崇邦集团、广州东方宝泰、广州聚龙湾、广州黄埔大悦汇、微信对话平台Demo、悠方、悠方单、成都上古天地星悦广场、成都天府红、成都港汇天地、成都环贸ICD、数村电商、新世界城、新华联购物中心、新合作集团(星悦荟)、新嘉中心、新鸿基、昆明广场购物中心、昆明顺城购物中心、杭州复地活力广场、梅州兴一、欢乐海岸PLUS、步步高星城天地、武汉世界城广场、武汉国际贸易城、武汉摩尔城、武汉花园道、武汉远洋亿家、民盈国贸城、江南环球港、湖北交投、珠光集团、珠海大横琴、科兴天地、缤纷金茂、群光广场、老城根、联投PAAS、聚梦天地、苏宁广场、虹口宝华商业广场、虹桥南丰城、西安咸阳国际机场、西安熙地港_bak、西岸中環、跳转第三方加会员认证、远洋乐堤港、远洋未来广场、酒鬼酒、重庆悦荟、重庆时代广场、金光华广场、金币乐园、铁像寺水街、银川新华联购物中心、锦沧文华广场、长宁八八、长沙正荣财富中心广场、阿拉丁埋点、静安大融城、颐堤港、首开LONG街、香格里拉、香港置地、龙凤PRSCO |
| 大悦城控股 | 14 | 3 | 4 | 上海大悦城、丰台大悦春风里、厦门大悦城、大悦城通用、大悦春风里、成都天府大悦城、朝阳大悦城、朝阳大悦城(NoChooseHabit)、沈阳大悦城、海淀大悦城、西安大悦城、重庆大悦城、长沙大悦城、长风大悦城 |
| 新城吾悦集团 | 5 | 5 | 4 | 南京建邺吾悦广场、吾悦集团、吾悦集团-单、吾悦集团-月租车、渝北吾悦 |
| 太古地产 | 4 | 3 | 2 | 三亚太古里、三里屯太古里、兴业太古汇、前滩太古里 |
| 万科集团 | 4 | 0 | 2 | 上海七宝万科广场、徐州万科、昆明万科、武汉万科未来中心 |
| 九龙仓集团 | 4 | 4 | 4 | 南京国金中心、重庆IFS、长沙IFS、长沙IFS-会员OfficeClub |
| 瑞安新天地 | 3 | 2 | 1 | 北京东方新天地、新天地V2、新天地V3 |
| 王府井集团 | 3 | 2 | 1 | 南昌王府井、哈尔滨王府井、昆明王府井 |
| 印力集团 | 3 | 1 | 2 | 南翔印象城、南通印象城、漕河泾印象城 |
| 招商蛇口 | 3 | 2 | 0 | 招商花园城、招商集团、招商集团PAAS |
| 星河集团 | 3 | 1 | 1 | 星河COCO、星河集团、星河龙岗CPP |
| 武商集团 | 3 | 3 | 2 | 武商集团、武商集团单、武商集团新 |
| 英格卡/宜家 | 3 | 3 | 3 | 荟聚、荟聚办公楼、荟聚集团_bak |
| 万达集团 | 2 | 2 | 0 | 万达、万达-南京江宁 |
| 仁恒置地 | 2 | 1 | 2 | 仁恒置地广场、仁恒置地邻里圈 |
| 香港置地 | 2 | 2 | 2 | 光环集团、成都光环 |
| 中海地产 | 2 | 1 | 0 | 华山环宇城、珠海环宇城 |
| 吉宝置业 | 2 | 2 | 2 | 吉宝PAC、吉宝季景天地 |
| 恒隆集团 | 2 | 2 | 2 | 恒隆集团v2、港汇恒隆集团 |
| 银泰商业 | 2 | 2 | 1 | 银泰、银泰电商 |
| 世纪汇 | 1 | 1 | 0 | 上海世纪汇 |
| 豫园股份 | 1 | 1 | 1 | 云上豫园 |
| 绿地集团 | 1 | 1 | 0 | 绿地集团 |
| 大茂城 | 1 | 0 | 1 | 西安大茂城 |
| 金地集团 | 1 | 1 | 1 | 金地集团 |

---

## 二、各商场定制内容知识图谱

> 按 `custom/` 目录拼音排序

### 阿拉丁埋点 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 半岛酒店集团 ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 5 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customAvatar, customServiceBuoy, customUserInfo, customUserQR, float-navi, mc-head |
| 定制页面目录(views/) | coupon, home, index, user |
| 分包定制(newPackage/) | consume, detail |

**功能模块：**

- vsaRedirect
- detail
- list
- consumeList
- consumeDetail

### 宝安华强广场 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | auth-status-modal, mc-uploadImg |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- ownerAuth

### 北京东方新天地 ｜ 瑞安新天地 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 5 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-navbar, mc-shopping-limitnormal, mc-shopping-model, mc-userinfo, selectCompany |
| 定制页面目录(views/) | home, shop, shopping, user |
| 分包定制(newPackage/) | invite, pointcredit, redirect, upGrade |

**功能模块：**

- redirect
- upGrade
- rights_c
- pointcredit
- invite

### 北京坊 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customUserVipCard, customUserVipRights |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

### 北京蓝色港湾 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | park |
| 分包定制(newPackage/) | components, user |

**功能模块：**

- rights
- detail

### 北京远洋乐堤港 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- rights
- detail_c

### 北京IFC ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customUserEmployeeCard |
| 定制页面目录(views/) | activity, home, user |
| 分包定制(newPackage/) | 无 |

### 缤纷金茂 ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /custom/home/index/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 17 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | home, mall, minipage |
| Extra 组件 | customBanner, dz-point-exchange, image-cropper, mc-calendar, mc-confirm-custom, mc-customerservice, waterfallFlow |
| 定制页面目录(views/) | activity, identity_bak, park, promotion, tuan, user |
| 分包定制(newPackage/) | ToThirdParty, moreService, sns, user |

**功能模块：**

- selfintegral_c
- selfintegral_ocr
- minipage
- mall
- signin
- list_c
- index_c
- detail_c
- list
- logout
- SmartPark_c
- moreService
- ToThirdParty

### 步步高星城天地 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | PlateKeyBoard, mc-confirm, mc-head, mc-popup, mc-popup-select |
| 定制页面目录(views/) | park |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- bookParking
- parkingRecord

### 漕河泾印象城 ｜ 印力集团 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-gotoback |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | blackCard, collectInfo |

**功能模块：**

- collectInfo
- blackCard

### 产业科技会员 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | redirect |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- third

### 朝阳大悦城 ｜ 大悦城控股 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /home/index/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | chooseHabit, home |
| Extra 组件 | mc-waterfall |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index

### 朝阳大悦城(NoChooseHabit) ｜ 大悦城控股 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 3 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-waterfall |
| 定制页面目录(views/) | home, task |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index_c
- award_c
- tonew

### 成都港汇天地 ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 6 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | musicFountain, visitor |
| Extra 组件 | highlight |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- home
- history
- register
- display
- notice

### 成都光环 ｜ 香港置地 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 5 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customHomeBrand, customHomeChooseActivity, customHomeLimitedFree, customUserCardLevel, customUserCenterMenu, customUserCenterUserInfo, mc-bottom-tab, mc-image |
| 定制页面目录(views/) | chuanghu, gift, home, promotion, shop, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- center_c
- selfintegral_c
- index_c
- detail_c

### 成都环贸ICD ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-image |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | 无 |

### 成都上古天地星悦广场 ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 10 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | park |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- bindCar_c
- index_c

### 成都天府大悦城 ｜ 大悦城控股 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-image |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- newMemberGift

### 成都天府红 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | home |
| Extra 组件 | 无 |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- selectmall_c

### 重庆大悦城 ｜ 大悦城控股 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | redirect |

### 重庆时代广场 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 重庆悦荟 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | home |
| 分包定制(newPackage/) | 无 |

### 重庆IFS ｜ 九龙仓集团 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 27 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customActivity, customCertificate, customHomeArtHub, customHomeBigMenu, customHomeDiscover, customHomeEnjoyGoods, customHomeFirstSwiper, customHomeGuide, customHomeImages, customHomeJifenExchange, customHomeMenu, customHomeTasteBud, customHomeTopicActivity, customHomeXCActivity, customMyService, customUserCenterMedal, customUserCenterMenu, customUserCenterUserInfo, customUserInfo, dz-date-picker, dz-datetime-picker, indicator-dots-bar, mc-calendar, mc-confirm, mc-discount-point, mc-filter, mc-float-navi, mc-image, mc-loading, mc-look-more, mc-navigate, mc-popup, mc-popup2, mc-resulttip, mc-uploadImg |
| 定制页面目录(views/) | activity, coupon, gift, home, index_c, park, promotion, shop, user |
| 分包定制(newPackage/) | actMedals, medalHome, myMedal |

**功能模块：**

- setting_c
- medalHome
- myMedal
- actMedals
- mycoupon_c
- list
- details
- index
- list_c
- detail_c
- joininfor_c
- record_c
- index_c
- result
- selfintegralok_c
- selfintegral_c
- applyrecorddetals_c
- applyrecord_c
- userinfosubmit_c
- pointobtain_c
- pointresult_c
- favouriteList

### 崇邦集团 ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 9 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-head |
| 定制页面目录(views/) | home, park, sy_bill_plugin_c, user |
| 分包定制(newPackage/) | discountAD, inviteReward, readBooking, redirect |

**功能模块：**

- index
- poster
- rewardlist
- rewardscore
- inviterecord
- billList
- accountSetting
- redirect

### 大吉巷会员 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 大连时代广场 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | coupon, home, park, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- noPlatePay

### 大仟里 ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 3 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customGift, mc-image, mc-popup, mc-popup-select |
| 定制页面目录(views/) | gift, home, index, park, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- bookingParking
- bookingParkingReport
- bookingParkingDetail

### 大悦城通用 ｜ 大悦城控股 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 大悦春风里 ｜ 大悦城控股 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | ticket_c |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index

### 定制模版 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 丰台大悦春风里 ｜ 大悦城控股 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 奉发古华庭 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customHomeBanner, customHomeHeader |
| 定制页面目录(views/) | home |
| 分包定制(newPackage/) | 无 |

### 港汇恒隆集团 ｜ 恒隆集团 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /home/index/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 34 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | home, identity, index, user |
| Extra 组件 | customTooltip, mc-confirm, mc-homecenter, mc-modal, mc-pop, mc-popprotocol, mc-waterfall, toNewPro |
| 定制页面目录(views/) | activity, park, tuan, user |
| 分包定制(newPackage/) | ToThirdParty, carportlock, classroom, exchange, handsfree, nftOnline, nftUnderline, park, points, register, toyoubo, user |

**功能模块：**

- },
- register
- upload
- info
- upsuccess
- upfail
- membership
- exchange
- classroom
- details
- agreement
- confirm-exchange
- success-exchange
- list-exchange
- details-exchange
- cancel-exchange
- points-query
- points-record
- points-toberecord
- index_c
- 绿宝会员车位降锁权益
- 港汇恒隆 绿宝会员车位降锁权益
- 绿宝会员车位降锁记录
- getGarageCode
- garageOrderState
- contactOnline
- feedback
- toyoubo
- handsfree
- ToThirdParty
- nft
- nftUnderline

### 光环集团 ｜ 香港置地 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 14 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | bottomMenu, chooseMall, componentTitle, contentList, customHomeChooseActivity, customHomeLimitedFree, customUserCardLevel, customUserCenterMenu, customUserCenterUserInfo, floatList, homeBrandRecommend, homePickedActivity, mc-bottom-tab, mc-navbar, pet-breed-select, pet-nav, search, userCenterAttendGuide, userCenterAttendMessage, userCenterGreenInfo |
| 定制页面目录(views/) | chuanghu, content, gift, home, index, mallcoopay, mgTicket, navigation, park, promotion, redirect_c, shop, sns, thirdMap_c, user, visitor-building |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- center_c
- selfintegral_c
- index_c
- detail_c
- index
- orderList
- payment

### 广州东方宝泰 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 广州黄埔大悦汇 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-image |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 广州聚龙湾 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 3 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | home, identity, user, yuanjing |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- agreement
- index
- transfer

### 哈尔滨王府井 ｜ 王府井集团 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | right |

### 海淀大悦城 ｜ 大悦城控股 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 杭州复地活力广场 ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 3 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | ToThirParty, medal, moremall |
| Extra 组件 | 无 |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- moremall
- ToThirParty
- index

### 和悦广场 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | avatarList, bottomTapComponent, circleInfo, circleInfoBar, communityPublishButton, customUserInfo, mc-confirm, mc-image, mc-navbar, mc-popup, mc-swiper, snsArticle, tab |
| 定制页面目录(views/) | home, sns, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- rankList

### 和悦社群 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | sns |
| 分包定制(newPackage/) | 无 |

### 恒隆集团v2 ｜ 恒隆集团 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 18 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | user |
| Extra 组件 | changeMall, chooseMall, customCenterUserInfo, customHomeBottomMoreModal, customHomeHotActivity, customHomeMemberGift, customHomeMenu, customHomeNav, customHomePointsArea, customHomeTitle, customHomeUserCard, customTooltip, mainMallExplain, mc-confirm, mc-count, mc-homecenter, mc-image, mc-modal, mc-pop, mc-popup, mc-switch, mc-waterfall, privilegePageCCode, tab, toMainMallModal |
| 定制页面目录(views/) | activity, article, bonusRegistration, coupon, gift, home, index, lipstickmachine, park, proActivity, shop, tuan, user |
| 分包定制(newPackage/) | ToThirdParty, carportlock, classroom, exchange, handsfree, nftOnline, nftUnderline, park, points, toyoubo |

**功能模块：**

- history
- index
- zhifubaoImage
- userSettingManage
- authSettingManage
- authSettingManageIndex
- promotions
- jfpg
- activitys
- index_c
- detail_c
- details-exchange
- confirm-exchange
- success-exchange
- list-exchange
- cancel-exchange
- noPlatePay

### 虹口宝华商业广场 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | component-process, custom-user-card |
| 定制页面目录(views/) | home, promotion, user |
| 分包定制(newPackage/) | 无 |

### 虹桥南丰城 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /validateLogin/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | custom-home-activity-list, custom-home-user-info, mc-image, mc-navbar |
| 定制页面目录(views/) | home, redirect |
| 分包定制(newPackage/) | 无 |

### 湖北交投 ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 14 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | articleWaterfall, contentList, customHomeContentFlow, customHomeGoods, customHomeJTZone, customHomeNav, customHomePosition, customHomeRoadInfo, customHomeScenic, customHomeSearch, customHomeTravel, customHomeVideoZone, customHomeWeather, customHomeWeatherBg, tab |
| 定制页面目录(views/) | activity, home, map, promotion, shopping, user, web |
| 分包定制(newPackage/) | aichat, cIndex, chargingCoil, components, middlePage, polymers, roadInfo, routerPlan |

**功能模块：**

- lostRegister
- registrationDetail
- roadInfo
- polymers
- 路径规划
- web
- 导航中转
- foodorder
- wmshoplist
- 服务区详情
- 景区详情
- aichat承载webview
- 方收银台
- 充电优惠卷

### 华发中城商都 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-image |
| 定制页面目录(views/) | sns |
| 分包定制(newPackage/) | 无 |

### 华山环宇城 ｜ 中海地产 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 华熙LIVE五棵松 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | shop, transfer-map |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index

### 欢乐海岸PLUS ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 3 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | giftbag, park, user |
| 分包定制(newPackage/) | remaining-parking |

**功能模块：**

- index_c
- index_nologin
- remaining-parking

### 荟聚 ｜ 英格卡/宜家 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 26 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | com-broadorder-item, com-lostorder-item, com-order-item, com-queueOrder-item, com-upgrade, custom-broadcast-detail, custom-card, custom-card-line, custom-form-item, custom-giftandgoods-detail, custom-lost-detail, custom-swip-item, customHomeYjGoods, customPointsMall, float-navi, hj-bottomMenu, hj-custom-section, mc-count, mc-countdown, mc-head, mc-navbar, mc-pop, mc-poppay, mc-toast, mc-uploadImg, newCustomerGuidance, popup-bottom |
| 定制页面目录(views/) | activity, customerservice, greenEnergy, hardwareLease, home, identity_c, index, invoice, park, parkingRental, promotion, queue, shop, tuan, user |
| 分包定制(newPackage/) | components, gatherService, hjService, member, memberRights, origationService, parentChildWorld, portal, searchResult, searchResultV2, whhjPortal |

**功能模块：**

- index
- success_c
- member
- memberRights
- hjService
- index_c
- detail_c
- searchResultV2
- searchResult
- parentChildWorld
- gatherService
- 荟聚聚合功能
- myOrder
- orderDetail
- couponList
- applyQuit
- payResult
- serviceDetail
- agreement
- quitOrderDetail
- score
- doubleMemberRedirect
- gameDoubleMemberRedirect
- Park_c

### 荟聚办公楼 ｜ 英格卡/宜家 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 25 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | com-broadorder-item, com-lostorder-item, com-order-item, com-queueOrder-item, com-upgrade, custom-broadcast-detail, custom-card, custom-card-line, custom-form-item, custom-giftandgoods-detail, custom-lost-detail, custom-swip-item, float-navi, hj-bottomMenu, mc-count, mc-countdown, mc-head, mc-image, mc-navbar, mc-pop, mc-poppay, mc-toast, mc-uploadImg, newCustomerGuidance, popup-bottom, select, select2 |
| 定制页面目录(views/) | activity, customerservice, home, identity_c, invoice, park, promotion, queue, redirect, shop, tuan, user |
| 分包定制(newPackage/) | gatherService, hjService, member, memberRights, origationService, parentChildWorld, portal, searchResult, searchResultV2, whhjPortal |

**功能模块：**

- index
- success_c
- member
- memberRights
- hjService
- index_c
- detail_c
- searchResultV2
- searchResult
- parentChildWorld
- gatherService
- 荟聚聚合功能
- myOrder
- orderDetail
- couponList
- applyQuit
- payResult
- serviceDetail
- agreement
- quitOrderDetail
- score
- doubleMemberRedirect
- gameDoubleMemberRedirect

### 荟聚集团_bak ｜ 英格卡/宜家 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 22 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | com-broadorder-item, com-lostorder-item, com-order-item, com-upgrade, custom-broadcast-detail, custom-card, custom-card-line, custom-form-item, custom-giftandgoods-detail, custom-lost-detail, custom-swip-item, float-navi, hj-bottomMenu, mc-count, mc-countdown, mc-head, mc-image, mc-navbar, mc-pop, mc-poppay, mc-toast, mc-uploadImg, newCustomerGuidance, popup-bottom |
| 定制页面目录(views/) | customerservice, home, identity_c, park, promotion, shop, user |
| 分包定制(newPackage/) | gatherService, hjService, member, memberRights, origationService, parentChildWorld, portal, searchResult, searchResultV2, whhjPortal |

**功能模块：**

- index
- success_c
- member
- memberRights
- hjService
- index_c
- detail_c
- searchResultV2
- searchResult
- parentChildWorld
- gatherService
- 荟聚聚合功能
- myOrder
- orderDetail
- couponList
- applyQuit
- payResult
- serviceDetail
- agreement
- quitOrderDetail
- score
- doubleMemberRedirect

### 吉宝季景天地 ｜ 吉宝置业 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 7 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | custom-user-upgrade, mc-custom-popup, mc-image, mc-popup, rule-panel |
| 定制页面目录(views/) | home, lowCarbon, user |
| 分包定制(newPackage/) | rights |

**功能模块：**

- center_c
- index
- record
- rights
- selfintegral_c

### 吉宝PAC ｜ 吉宝置业 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customCenterUserActivity, customCenterUserCard, customCenterUserInfo, customCenterUserProgress, customHomeUserInfo, float-navi, mc-custom-popup, mc-navbar |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | greenLowCarbon |

**功能模块：**

- center_c
- greenLowCarbon

### 吉林国贸财富 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

### 佳乐慧 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | shop |
| 分包定制(newPackage/) | 无 |

### 江南环球港 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 金币乐园 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | redirect, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- validateLogin

### 金地集团 ｜ 金地集团 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-jifen-clear, mc-navbar |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | 无 |

### 金光华广场 ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 8 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | cardItem, couponItem, custom-modal, orderItem |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | cardDetail, components, confirmOrder, consumeDetail, myCoupon, myOrder, payResult, useRules, writeOff |

**功能模块：**

- myCoupon
- cardDetail
- consumeDetail
- myOrder
- payResult
- useRules
- writeOff
- confirmOrder

### 锦沧文华广场 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | component-process, custom-user-card |
| 定制页面目录(views/) | home, park, promotion, user |
| 分包定制(newPackage/) | 无 |

### 京东小魔方 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | mixsample, sample |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 静安大融城 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | newPackage |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- weBank

### 酒鬼酒 ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 47 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customDistributorApply, customDistributorPopularize, customHomeSwiper, customHomeSwiper2, customUserCenterCardSwiper, customUserCenterInviteModal, customUserCenterMenu, customUserCenterOrderMenu, customUserCenterUserInfo, indicator-dots-bar, mc-address-pickerc, mc-bottom-tab, mc-datepicker, mc-dialog, mc-headcus, mc-image, mc-nposter, mc-popup, mc-poster, mc-preview, mc-showImage, mc-wposter |
| 定制页面目录(views/) | appreciationactive, bodega, coupon, general, home, roles, shopping, user |
| 分包定制(newPackage/) | home |

**功能模块：**

- desc2
- custommade
- index
- detail
- translist
- list_c
- detail_c
- confirm_c
- transorstore
- shoppingcart
- 创始版本详情
- 物流
- 邀请记录
- 支付结果
- 分销app跳转小程序的支付页
- 分销app跳转小程序的支付结果页
- 券领取页面
- 酒瓶扫码跳转券领取首页
- 生日有礼
- 线下转账
- 申请退款
- 创始版商品列表
- 酒局首页缺省页
- 我的酒局列表缺省页
- 酒局新首页
- 我的酒局列表新
- 品鉴会酒局首页
- 品鉴会酒局列表
- invite
- mybless
- blessrank
- accept
- aiservice
- 发票详情
- 批量下单页面中间页
- 批量下单选择选择sku
- 批量下单订单确认页
- 批量下单订单列表页面
- 批量下单支付结果页
- 批量下单记录页
- 批量下单详情页
- 批量下单申请退款
- 批量下单退款详情
- 品鉴活动申请
- 品鉴活动申请记录
- mycoupon

### 聚梦天地 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | park, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- userCert
- smartPark

### 君超中心 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customHomeMenu, mc-popup |
| 定制页面目录(views/) | home, shop |
| 分包定制(newPackage/) | 无 |

### 科兴天地 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-image |
| 定制页面目录(views/) | park |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- invoiceList

### 昆明广场购物中心 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-image |
| 定制页面目录(views/) | gift |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index_c

### 昆明顺城购物中心 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | userInfoCCode |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | 无 |

### 昆明万科 ｜ 万科集团 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-image |
| 定制页面目录(views/) | sns |
| 分包定制(newPackage/) | 无 |

### 昆明王府井 ｜ 王府井集团 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | identity |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 老城根 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customContentComponent, customHomeMenu, exchangeGift, homeLogo, mc-bonus |
| 定制页面目录(views/) | home, shop, user |
| 分包定制(newPackage/) | 无 |

### 联投PAAS ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 7 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | followAccountComponent, mc-head, mc-navbar, mc-shop-waterfall, newsComponent, recommendComponent, userGoFollowComponent, userInfoComponent, weatherComponent |
| 定制页面目录(views/) | activity, coupon, gift, home, index, invitereward, lipstickmachine, promotion, shop, shopping, tuan, user |
| 分包定制(newPackage/) | enjoyBenefits, levelIntroduction, memberLevel, newProductList |

**功能模块：**

- memberLevel
- levelIntroduction
- enjoyBenefits
- newProductList
- inviterecord_c
- selfintegral_c
- identity

### 龙凤PRSCO ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-navbar, memberInfo, userCenterMemberInfo |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | 无 |

### 绿地集团 ｜ 绿地集团 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /custom/home/index/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | home |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 梅州兴一 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 民盈国贸城 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | park |
| 分包定制(newPackage/) | 无 |

### 南昌王府井 ｜ 王府井集团 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /custom/home/index/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | home |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 南京国金中心 ｜ 九龙仓集团 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 14 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-calendar, mc-custom-scrollMessage, mc-discount, mc-homehead |
| 定制页面目录(views/) | content, general, gift, home, promotion, shop, user |
| 分包定制(newPackage/) | appointmentOrder, venue, venueDetail |

**功能模块：**

- 会员权益
- centerTransfer
- transferConfirm
- checktransfer
- serviceOnline
- 扫码积分提交页面
- shopPrivilege
- changeinfo_c
- expiredgift
- venue
- venueDetail
- appointmentOrder
- index_c
- indexV1

### 南京建邺吾悦广场 ｜ 新城吾悦集团 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home_c/index/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 12 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | PlateKeyBoard, avatarList, common, component-bottom-menu, component-countdown, component-tabs, component-title, contentActive, custom-brand-recommend, custom-current-reserve-order, custom-datetime-picker, custom-exclusive-benefits, custom-jifen-exchange, custom-limit-discount, custom-mc-navbar, custom-multi-card, custom-newest-activity, custom-parking-banner, custom-reservation-record, custom-shortcut-menu, custom-swiper-banner, custom-swiper-vip-banner, custom-time-picker, custom-tuan, custom-upgrade-alert, home-slider-container, incompleteInformationPopup, indicator-dots-bar, indicator-slider-bar, mc-confirm, mc-dropdown, mc-dropdown-item, mc-head, mc-image, mc-input, mc-overlay, mc-popad, mc-popcoupongift, mc-popenable, mc-popup, mc-popup-select, mc-popup-select-options, mc-transition |
| 定制页面目录(views/) | article, coupon, gift, home_c, identity_c, promotion, redirect, shop, tuan, user |
| 分包定制(newPackage/) | complaint, interest, mallService, parkingRecord, parkingReservation, reservationDetail, reservationStatus, search, vipPrivilege |

**功能模块：**

- interest
- vipPrivilege
- mallService
- 第三方中间页跳转
- 支付页跳转
- brandRecommend
- parkingReservation
- reservationStatus
- parkingRecord
- search
- complaint
- list

### 南通印象城 ｜ 印力集团 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 南湾华发商都 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customActivity, customActivity——bak, customExpiringPoints, customSwiperPeek, customUpgradeProgress, customUserInfo, customUserUserInfo, fourMenu, fullScreenBanner, mc-image, mc-navbar |
| 定制页面目录(views/) | gift, home, index, shop, sns, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index_12614

### 南翔印象城 ｜ 印力集团 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 3 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | storedvaluecard, views |
| Extra 组件 | mc-combination, mc-ebusiness, mc-exchangegift, mc-gotoback, mc-live, mc-promotion, mc-tuan, mc-useraccount, userUpgradeInfo |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | navigateToAsset |

**功能模块：**

- myordertype_c
- index

### 前滩太古里 ｜ 太古地产 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 53 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | map |
| Extra 组件 | clearPointBar, custom-uploadimg, giftCategory, mc-calendar, mc-calendar-page, mc-confirm, mc-confirm-index, mc-count, mc-head, mc-image, mc-loading, mc-marquee, mc-phonemodal, mc-popad, mc-poppay, mc-poppay-add-global-style, mc-poppay-ice, mc-popshare, mc-popup, mc-quan, mc-resulttip, mc-share, popup, popup-ice-cream-museum, tipsBar, userMemberRightsSwiper, userTags |
| 定制页面目录(views/) | activity, article, common, coupon, general, gift, gmservice_c, home, hotelInvoicecenter, iceCreamMuseum, incentive, index_c, invoicecenter, oauth_c, park, redirect, runway, scan, user |
| 分包定制(newPackage/) | components, conversation, domationSuccess, newproduct, promotion, shop, tanzh, tuan |

**功能模块：**

- center_c
- index
- calendar_index
- list
- detail
- couponRecords
- list_c
- detail_c
- join_c
- joininfor_c
- record_c
- index_c
- confirm_c
- order_c
- result_c
- },
- create
- tuandetail
- apply
- applydetail
- payresult
- mycoupon_c
- selfintegral_c
- selfintegralguide_c
- comingsoon_c
- classify_detail_c
- regiResult
- regiFront
- tanzh
- domationSuccess
- map
- faceBind
- runHome
- agreement
- virtualImage
- thirdparty
- pluginOauth

### 群光广场 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /custom/home/index/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | home |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 仁恒置地广场 ｜ 仁恒置地 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | activity-item, custom-home-act, custom-home-category-swiper, custom-home-user-card, custom-user-card, custom-user-my-menu, goods-item, mc-image, mc-loading, mc-popup, mc-swiper, shop-item |
| 定制页面目录(views/) | home, shop, user |
| 分包定制(newPackage/) | authorLogin |

**功能模块：**

- authorLogin

### 仁恒置地邻里圈 ｜ 仁恒置地 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | activity-item, custom-home-act, custom-home-category-swiper, custom-home-user-card, custom-user-card, custom-user-my-menu, goods-item, mc-image, mc-loading, mc-popup, mc-swiper, shop-item |
| 定制页面目录(views/) | article, shop, user |
| 分包定制(newPackage/) | authorLogin |

**功能模块：**

- authorLogin
- communal

### 三里屯太古里 ｜ 太古地产 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 31 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-PickView, mc-confirm, mc-count, mc-head, mc-image, mc-loading, mc-popprotocol, popup-block, popup-bottom |
| 定制页面目录(views/) | activity, coupon, gift, home, incentive, park, promotion, redirect, user, vicReservation, yuanjing |
| 分包定制(newPackage/) | content, medal, memberPlan, promotion, purchase, quickpoint, sale, trendy |

**功能模块：**

- list
- detail
- content
- index
- confirm
- rzsuccess
- detail_c
- joininfor_c
- record_c
- selfintegral_c
- selfintegral_new
- selfintegralup
- myMedals
- historyMedals
- medalDetail
- quickpoint
- trendy
- memberPlan
- promotion
- thirdparty
- sanlitun
- transfer
- orderList
- orderDetail
- result

### 三亚国际免税城二期 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 4 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | cash_activity, coupon_activity, seal |
| Extra 组件 | mc-quan |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index
- signup

### 三亚青春颂 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-image |
| 定制页面目录(views/) | sns |
| 分包定制(newPackage/) | 无 |

### 三亚太古里 ｜ 太古地产 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | home, yuanjing |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index
- transfer

### 三亚天悦城 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-calendar, mc-image, mc-loading, menuBottom |
| 定制页面目录(views/) | activity, article, gift, home, promotion, shop, user |
| 分包定制(newPackage/) | 无 |

### 厦门大悦城 ｜ 大悦城控股 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customUserCardLevel, customUserCenterMenu, customUserCenterUserInfo, mc-bottom-tab, mc-image |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | 无 |

### 厦门SM商业城 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | billOverview |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index

### 上滨生活广场 ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 8 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-head |
| 定制页面目录(views/) | home, park, sy_bill_plugin_c, user |
| 分包定制(newPackage/) | discountAD, inviteReward, readBooking |

**功能模块：**

- index
- poster
- rewardlist
- rewardscore
- inviterecord
- billList
- accountSetting

### 上港邮轮城 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-image, mc-toast |
| 定制页面目录(views/) | yl |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- 上港邮轮订单查询页
- 上港邮轮登船凭证

### 上海大悦城 ｜ 大悦城控股 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 4 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-head-vip |
| 定制页面目录(views/) | activity, gift, payvip_c, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- integralview_c
- centerright_c
- },
- detail_c

### 上海七宝万科广场 ｜ 万科集团 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | city, exclusive, home |
| Extra 组件 | 无 |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- city
- index

### 上海世纪汇 ｜ 世纪汇 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-image, userCardCustom, userCouponCustom |
| 定制页面目录(views/) | home |
| 分包定制(newPackage/) | 无 |

### 尚嘉中心 ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 3 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customHomeComponent, customUserCenterUserInfo, mc-image, mc-uploadImg |
| 定制页面目录(views/) | home, redirect, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- 支付页跳转
- 第三方中间页跳转
- 上传小票

### 沈阳大悦城 ｜ 大悦城控股 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | park |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- remainCount

### 世茂广场 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 3 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | arservice |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- imctm

### 首开LONG街 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | custom-modal, mc-image |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | record, wxsports |

**功能模块：**

- wxsports
- record

### 数村电商 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /shopping/home/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | shopping |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 苏宁广场 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 天环广场 ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 17 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | activity |
| Extra 组件 | communityPublishButton, custom-home-sns-content, custom-home-title, gift-item, mc-confirm, mc-head, mc-home-counpon, mc-home-gift, mc-home-logo, mc-home-user, mc-image, mc-mall-tab, mc-menu-grid, mc-popup2, mc-scrollbar, mc-section-header, promotion-tab, swiper, toast |
| 定制页面目录(views/) | activity, commonPackage, coupon, gift, greenEnergy, home, probation, promotion, qmVoucher, shop, sns, user, xdActivity |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index_c
- },
- detail
- confirm
- list
- add
- exchangePoint
- record
- rightsDetail

### 天汇广场 ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | photo, point |
| Extra 组件 | customUserMemberInfo, mc-calendar, mc-progress, memberActivity, pointsMall, toast, userCenterUpgrade, welfareCoupon |
| 定制页面目录(views/) | activity, gift, home, promotion, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- exchangePoint
- record

### 跳转第三方加会员认证 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | ToThirParty |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- ToThirParty

### 铁像寺水街 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | PlateKeyBoard |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | parkInvoince |

**功能模块：**

- parkInvoince

### 万达 ｜ 万达集团 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /shopping/home/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | shopping |
| Extra 组件 | 无 |
| 定制页面目录(views/) | member_login |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- selectmall
- index_c

### 万达-南京江宁 ｜ 万达集团 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 8 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | lottery-countdown, mc-siderlink |
| 定制页面目录(views/) | fans_price, gift, home, user, wwcard |
| 分包定制(newPackage/) | autorpg, brandlist, member_login, payPoster, tasklist, zfbPoster |

**功能模块：**

- index_c
- index
- zfbPoster
- payPoster
- tasklist
- brandlist
- autorpg

### 万泰汇 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customHomeCoupon, customHomeUserInfo, wtUpgradeLevel |
| 定制页面目录(views/) | gift, home, shop, user |
| 分包定制(newPackage/) | 无 |

### 微信对话平台Demo ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-float-roobt |
| 定制页面目录(views/) | conversation |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index

### 吾悦集团 ｜ 新城吾悦集团 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 27 |
| Park 定制 | ✅ 1 项 |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | index |
| Extra 组件 | incompleteInformationPopup, mc-address, mc-head, mc-home, mc-image, mc-navbar, mc-popad, mc-popcoupongift, mc-popenable, mc-postershow |
| 定制页面目录(views/) | home, newPackage, nft, park, redirect, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index
- detail
- changeshop
- searchshop
- searchproduct
- choicecoupon
- greatchoice
- order_c
- 第三方中间页跳转
- 支付页跳转
- bill
- happiness
- cardinfo_c
- myOrder
- collectionList
- my
- payStatus
- exchange
- share
- userAgreement
- collectionDetail
- complaint
- list

### 吾悦集团-单 ｜ 新城吾悦集团 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /custom/home/index/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 3 |
| Park 定制 | ✅ 1 项 |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | home |
| Extra 组件 | mc-head |
| 定制页面目录(views/) | newPackage, park |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index
- detail

### 吾悦集团-月租车 ｜ 新城吾悦集团 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/index |
| 新增页面数 | 16 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | PlateKeyBoard, PlateKeyBoard-cp, component-apply-card, component-billing-popup, component-bottom-menu, component-countdown, component-line-picker, component-payment-card, image-cropper, mc-address, mc-confirm, mc-poppay, mc-uploadImg |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | agreement, application-detail, application-monthly, application-records, billing-history-list, billing-list, bind-lp-step1, bind-lp-step2, car-manage, changeshop, monthly-rule, order-detail, order-manage, payment-records, payment-result, searchshop |

**功能模块：**

- changeshop
- searchshop
- monthly-rule
- car-manage
- order-manage
- order-detail
- bind-lp-step1
- bind-lp-step2
- payment-records
- payment-result
- application-records
- billing-list
- billing-history-list
- application-monthly
- application-detail
- agreement

### 武汉国际贸易城 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | shop |
| 分包定制(newPackage/) | 无 |

### 武汉花园道 ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | user |
| Extra 组件 | 无 |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | user |

**功能模块：**

- center
- consume

### 武汉摩尔城 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | homeHeader |
| 定制页面目录(views/) | home |
| 分包定制(newPackage/) | 无 |

### 武汉世界城广场 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | annualAccount |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index

### 武汉万科未来中心 ｜ 万科集团 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | content |
| 分包定制(newPackage/) | 无 |

### 武汉远洋亿家 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | plugin |

**功能模块：**

- plugin

### 武商集团 ｜ 武商集团 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /custom/home/index/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | choosecard, home |
| Extra 组件 | 无 |
| 定制页面目录(views/) | content, user |
| 分包定制(newPackage/) | 无 |

### 武商集团单 ｜ 武商集团 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 9 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-bindcard, mc-card-date-validity, mc-consume, mc-home-user-info, mc-membercard, mc-quan, popup |
| 定制页面目录(views/) | content, coupon, gift, home, park, user |
| 分包定制(newPackage/) | consume, myRights |

**功能模块：**

- success_c
- poster_10244
- choosecard
- index_c
- mycoupon_10714
- TicketDetail
- usedLog
- consume
- myRights

### 武商集团新 ｜ 武商集团 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 13 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | giftunion |
| Extra 组件 | mc-bindcard, mc-card-date-validity, mc-consume, mc-home-user-info, mc-membercard, mc-quan, popup |
| 定制页面目录(views/) | content, coupon, gift, home, user |
| 分包定制(newPackage/) | consume, myRights, switchMall |

**功能模块：**

- success_c
- inviterecord
- rewardlist
- poster
- poster_10244
- choosecard
- index_c
- mycoupon_10714
- TicketDetail
- consume
- myRights
- switchMall
- giftunion

### 西安大茂城 ｜ 大茂城 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- upgradeCard_c

### 西安大悦城 ｜ 大悦城控股 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 3 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | memberDiscount, parkInterface |

**功能模块：**

- center_c
- memberDiscount
- parkInterface

### 西安熙地港_bak ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 31 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | index_c |
| Extra 组件 | custom-popup, custom-share-popup, custom-slide-menu, custom-swiper-banner, image-cropper, indicator-dots-bar, mc-activity, mc-addmini, mc-card, mc-community, mc-confirm, mc-custom-quan, mc-gift, mc-go, mc-guide, mc-head, mc-image, mc-limitedtime, mc-livetv, mc-merchant, mc-newhead, mc-onlineretailers, mc-popad, mc-popup, mc-popup-select, mc-promotion, mc-roll, mc-scrollinfo, mc-siderlink, mc-swiper, mc-wx-pay-point, popup-bottom, swiper |
| 定制页面目录(views/) | coupon, gift, greenEnergy, home, identity, members, park, redirect, shopping, sns, tuan, user |
| 分包定制(newPackage/) | activity, blackcard, content, dcx, gift, greengather, park, promotion, redirect, scan, shop, shopping, styleTwo, user, weRunGame |

**功能模块：**

- rights
- 新
- selfintegral_10780
- selfintegral_10764
- selfintegral_10775
- selfintegral_12152
- myordertype
- medals
- feedbackentry
- faq
- list
- confirm
- index_c
- detail_c
- giftgrouplist_c
- index
- detail
- redirect
- home
- login
- 剩余车位查询
- dzselfintegralok
- bindBank
- 智能寻车无地图
- 过期积分
- greengather
- zhifubaoPoint
- blackcard
- weRunGame
- 第三方中间页跳转

### 西安咸阳国际机场 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | shop, shopping |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- foodorder
- wmshoplist

### 西岸中環 ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 14 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | activityTips, bottomMenu, chooseMall, commonMenu, componentTitle, contentList, customBanner, customCoupon, customFloatIcon, customHeader, customMemberLevel, customNearby, customNewActivity, customNewShop, customNobleUserRight, customPointExchange, customTabHeader, customUserHeader, customUserRight, customWaterfall, dz-calendar, float-navi, floatList, mc-loading, mc-popprotocol, search |
| 定制页面目录(views/) | activity, commonPackage, content, coupon, food, gift, home, mix, navigation, park, parkReservation, promotion, shop, sns, tuan, user |
| 分包定制(newPackage/) | QYPlugin, apis, artculture, authenticate, blueToothPrint, communalService, components, informationDetail, informationList, informationOverview |

**功能模块：**

- index
- result
- detail
- cardQrCode
- informationOverview
- informationList
- informationDetail
- QYPlugin
- orderList
- setMobileRedirect
- blueToothPrint

### 香港置地 ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 14 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | activityTips, bottomMenu, chooseMall, commonMenu, componentTitle, contentList, customBanner, customCoupon, customFloatIcon, customHeader, customMemberLevel, customNearby, customNewActivity, customNewShop, customNobleUserRight, customPointExchange, customTabHeader, customUserHeader, customUserRight, customWaterfall, dz-calendar, float-navi, floatList, mc-loading, mc-popprotocol, mc-quan, search |
| 定制页面目录(views/) | activity, content, coupon, food, gift, home, mix, navigation, park, parkReservation, promotion, shop, sns, tuan, user |
| 分包定制(newPackage/) | QYPlugin, apis, artculture, authenticate, blueToothPrint, communalService, components, informationDetail, informationList, informationOverview |

**功能模块：**

- index
- result
- detail
- cardQrCode
- informationOverview
- informationList
- informationDetail
- QYPlugin
- orderList
- setMobileRedirect
- blueToothPrint

### 香格里拉 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | custom-swiper-vip-banner, mc-confirm, mc-image |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- pointExchange

### 新合作集团(星悦荟) ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | switchMall |

**功能模块：**

- switchMall

### 新鸿基 ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 15 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-calendar, mc-confirm, mc-custom-scrollMessage, mc-discount, mc-homehead |
| 定制页面目录(views/) | content, general, gift, home, promotion, shop, user |
| 分包定制(newPackage/) | appointmentOrder, components, filter, parkingReservation, venue, venueDetail |

**功能模块：**

- 会员权益
- centerTransfer
- transferConfirm
- checktransfer
- serviceOnline
- 扫码积分提交页面
- shopPrivilege
- changeinfo_c
- expiredgift
- venue
- venueDetail
- appointmentOrder
- index_c
- indexV1
- selfintegral_ocr

### 新华联购物中心 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | home |
| 分包定制(newPackage/) | 无 |

### 新嘉中心 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 3 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | consumeAssistant, shop |
| 分包定制(newPackage/) | qrActivity |

**功能模块：**

- index_c
- detail_c
- qrActivity

### 新世界城 ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 6 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customActivity, customUserInfo |
| 定制页面目录(views/) | home, identity, shop, user |
| 分包定制(newPackage/) | gift |

**功能模块：**

- changePassword
- consumerCard
- pointGuide
- index
- agreement_c
- index_c

### 新天地V2 ｜ 瑞安新天地 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 38 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | index_c |
| Extra 组件 | custom-popup, custom-share-popup, custom-slide-menu, custom-swiper-banner, image-cropper, indicator-dots-bar, mc-activity, mc-addmini, mc-card, mc-card copy, mc-community, mc-confirm, mc-custom-quan, mc-gift, mc-go, mc-guide, mc-head, mc-image, mc-limitedtime, mc-livetv, mc-merchant, mc-newhead, mc-onlineretailers, mc-popad, mc-popup, mc-popup-select, mc-promotion, mc-roll, mc-scrollinfo, mc-siderlink, mc-swiper, mc-usertags, mc-wx-pay-point, popup-bottom, swiper |
| 定制页面目录(views/) | coupon, gift, greenEnergy, home, identity, members, park, redirect, shopping, sns, tuan, user |
| 分包定制(newPackage/) | activity, blackcard, content, dcx, gift, greengather, jointActivity, park, promotion, redirect, scan, shop, shopping, styleTwo, user, weRunGame |

**功能模块：**

- rights
- 新
- selfintegral_10780
- selfintegral_10764
- selfintegral_10775
- selfintegral_12152
- myordertype
- medals
- feedbackentry
- faq
- list
- confirm
- index_c
- detail_c
- giftgrouplist_c
- index
- detail
- redirect
- home
- login
- 剩余车位查询
- dzselfintegralok
- bindBank
- 智能寻车无地图
- 过期积分
- greengather
- zhifubaoPoint
- servicePoint
- blackcard
- weRunGame
- 第三方中间页跳转
- jointActivity
- employeeCoupon
- upLevel
- result
- chooseMall
- ------------2025-08-13 新增-----------------

### 新天地V3 ｜ 瑞安新天地 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | activity-item, empty-state, gift-quick-entry, gift-waterfall, home-banner, home-bottom-bar, home-community-popup, home-commute, home-exclusive-service, home-explore, home-float, home-guide, home-guide-image, home-header, home-member-card, home-member-zone, home-new-shops, home-news, home-office-services, home-project-overview, home-section-title, home-tab, mc-discount, mc-image, mc-popup, mc-swiper, receive-exclusive-filter, shop-card, swiper |
| 定制页面目录(views/) | activity, commonPackage, communityAuth, content, coupon, gift, greenEnergy, home, memberRights, park, pointsExchange, promotion, shop, user |
| 分包定制(newPackage/) | activity |

### 星河集团 ｜ 星河集团 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 39 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | custom-bottommenu, custom-card, custom-infor, custom-newhead, custom-pay, custom-registerd, custom-tabnav, custom-transfer, custom-vip, date-picker, mc-image, mc-invoice, mc-navbar, mc-shopping-limit, mc-shopping-limitnormal, mc-shopping-tuan |
| 定制页面目录(views/) | activity, content, coupon, gift, home, park, promotion, shop, shopping, sns, tuan, user |
| 分包定制(newPackage/) | change, giftcard, maland, ranking, selfintegral |

**功能模块：**

- list_c
- index_c
- detail_c
- seckill
- lease_c
- },
- 储值卡业务 start
- mainCard
- ecardDetail
- buyDetail
- orderConfirm
- payResult
- remit
- cardBind
- myCardbag
- acceptgift
- useprotol
- myorderlist
- orderdetail
- consumeList
- payback
- suitshop
- paySet
- setPassword
- changePassword
- retrievePassword
- 储值卡业务end
- home_c
- change
- selfintegral
- maland

### 星河龙岗CPP ｜ 星河集团 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | payvip |
| 分包定制(newPackage/) | 无 |

### 星河COCO ｜ 星河集团 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-image |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- home

### 兴业太古汇 ｜ 太古地产 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /home/index/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 9 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | activity, annualDiscount, home, index_C, upgradeGift, user |
| Extra 组件 | mc-calendar, mc-jifen-clear, mc-modal, mc-quan, ticket-detail, virtualImage |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- list
- invite
- invite-record
- reward-list
- invite-reward
- index
- memberRight

### 徐州万科 ｜ 万科集团 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | navigateToAsset |

**功能模块：**

- index

### 颐堤港 ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 38 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | PlateKeyBoard, PlateKeyBoard2, canvas2d-ring, card, cardSwipe, mc-calendar, mc-confirm, mc-count, mc-custom-slide, mc-head, mc-home-swip, mc-home-userinfo, mc-image, mc-medal-certification, mc-memberservice, mc-poppay, mc-reward, mc-slide, mc-slip, mc-swip-arrow, mc-swip-rotate, mc-tools, mc-user, mc-userinfo, mc-virtual, popup, popup-middle, toast |
| 定制页面目录(views/) | activity, home, index_c, redirect, user, yuanjing |
| 分包定制(newPackage/) | apis, applyHire, applyInvoince, applyRecord, buyCard, buyResult, clockIn, components, detail, gift, green, hireCar, invoinceRecord, joininfor, list, medalCertification, orderDetail, orderRecord, right, shoplist, user |

**功能模块：**

- medalCertification
- 定制活动列表页
- 定制活动详情页
- 定制信息确认页
- 定制报名记录页
- 定制报名详情
- 定制支付结果
- 月租车
- applyRecord
- orderRecord
- applyHire
- buyCard
- buyResult
- orderDetail
- invoinceRecord
- applyInvoince
- shoplist
- selfintegralDetail
- 打卡签到
- 精选店铺
- starProductsList
- newSeasonList
- newArrivalList
- 绿意生活
- 绿意生活扫码
- 绿意生活记录
- 绿意生活排名
- 绿意生活-礼品列表
- 绿意生活-礼品详情
- 绿意生活-礼品确认订单
- 绿意生活-礼品兑换记录详情
- 绿意生活-礼品兑换记录
- 绿意生活-礼品兑换成功页
- 绿意生活-礼品兑换申请退款
- 绿意生活-礼品兑换退款详情
- thirdparty
- index
- transfer

### 银川新华联购物中心 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customHomeBanner |
| 定制页面目录(views/) | home |
| 分包定制(newPackage/) | 无 |

### 银泰 ｜ 银泰商业 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /custom/home/index/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 2 |
| Park 定制 | ✅ 8 项 |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | home, newstrange |
| Extra 组件 | mc-calendar, mc-tabbar |
| 定制页面目录(views/) | activity, park, promotion, shop, shopping, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- selectmall
- index

### 银泰电商 ｜ 银泰商业 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /shopping/home/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | shopping, user |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- selectmall

### 悠方 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-card |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

### 悠方单 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-card |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

### 渝北吾悦 ｜ 新城吾悦集团 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 10 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | communityPublishButton, custom-home-cq-component, custom-home-goods, custom-home-goods-list, custom-home-newest-activity, custom-home-recommend-component, custom-home-title, custom-swiper-vip-banner, custom-usercenter-rights-component, custom-usercenter-top-component, image-cropper, incompleteInformationPopup, mc-confirm, mc-head, mc-image, mc-navbar, mc-popup2, mc-quan, swiper |
| 定制页面目录(views/) | clock, drawing, fashionTrade, home, sns, user |
| 分包定制(newPackage/) | activity, complaint, gift, promotion, tuan |

**功能模块：**

- detail_c
- 热门活动
- 活动详情
- 积分换礼
- 积分换礼详情
- 优惠详情
- 团购列表
- 团购详情
- complaint
- list

### 圆融集团 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-navbar |
| 定制页面目录(views/) | home |
| 分包定制(newPackage/) | 无 |

### 远洋乐堤港 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 远洋未来广场 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-roll |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | user |

**功能模块：**

- rights
- detail

### 云上豫园 ｜ 豫园股份 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | centerEquity, xiaodian |
| Extra 组件 | custom-user-card, mc-head |
| 定制页面目录(views/) | home, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- xiaodian
- centerEquity

### 长风大悦城 ｜ 大悦城控股 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

### 长宁八八 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | redirect |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- thirdPark

### 长沙大悦城 ｜ 大悦城控股 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | custom-tabbar |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

### 长沙正荣财富中心广场 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 4 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | inviteReward |
| Extra 组件 | mc-head |
| 定制页面目录(views/) | 无 |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- index
- poster
- rewardlist
- inviterecord

### 长沙IFS ｜ 九龙仓集团 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 27 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customActivity, customCertificate, customHomeArtHub, customHomeBigMenu, customHomeDiscover, customHomeEnjoyGoods, customHomeFirstSwiper, customHomeGuide, customHomeImages, customHomeJifenExchange, customHomeMenu, customHomeTasteBud, customHomeTopicActivity, customHomeXCActivity, customMyService, customUserCenterMedal, customUserCenterMenu, customUserCenterUserInfo, customUserInfo, dz-date-picker, dz-datetime-picker, indicator-dots-bar, mc-calendar, mc-confirm, mc-discount-point, mc-filter, mc-float-navi, mc-image, mc-loading, mc-look-more, mc-navigate, mc-popup, mc-popup2, mc-resulttip, mc-uploadImg |
| 定制页面目录(views/) | activity, coupon, gift, home, index_c, park, promotion, shop, user |
| 分包定制(newPackage/) | actMedals, medalHome, myMedal |

**功能模块：**

- medalHome
- myMedal
- actMedals
- setting_c
- mycoupon_c
- list
- details
- index
- list_c
- detail_c
- joininfor_c
- record_c
- index_c
- result
- selfintegralok_c
- selfintegral_c
- applyrecorddetals_c
- applyrecord_c
- userinfosubmit_c
- pointobtain_c
- pointresult_c
- favouriteList

### 长沙IFS-会员OfficeClub ｜ 九龙仓集团 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/index |
| 新增页面数 | 6 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-bottom-tab, mc-collapse, mc-head, mc-logo, mc-menuList, mc-popup, mc-swiper, mc-toast, mc-user |
| 定制页面目录(views/) | active, gift, home, service, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- 精美礼券
- 专属服务
- 消息中心
- 个人信息
- 活动详情
- 更多活动

### 招商花园城 ｜ 招商蛇口 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /home/index/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | home |
| Extra 组件 | 无 |
| 定制页面目录(views/) | park |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- selectmall
- oauthpark_c

### 招商集团 ｜ 招商蛇口 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 11 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-halfScreen-changeMall, mc-image, mc-popup |
| 定制页面目录(views/) | general, gift, home, user |
| 分包定制(newPackage/) | accessControl |

**功能模块：**

- pointsTransfer
- pointsTransferRecord
- index_c
- ticket
- list_c
- details_c
- list
- details
- index
- record
- tonew

### 招商集团PAAS ｜ 招商蛇口 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 18 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | couponSwiper, homeAnimal |
| 定制页面目录(views/) | activity, article, content, coupon, general, gift, home, invoicecenter, myOrder, newPoints, park, promotion, service, shop, tuan, user |
| 分包定制(newPackage/) | accessControl, h5redirect, posOAuth, webview |

**功能模块：**

- index_c
- ticket
- list_c
- details_c
- list
- details
- index
- record
- h5redirect
- webview
- posOAuth
- result
- selfintegral_c
- risk

### 中南集团 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /home/index/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | home |
| Extra 组件 | 无 |
| 定制页面目录(views/) | shopping |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- selectmall

### 中山天奕荟 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | 无 |
| 定制页面目录(views/) | park |
| 分包定制(newPackage/) | 无 |

### 中洲湾 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 1 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | custom-home-activity-list, custom-home-menu, custom-home-more-picture, mc-image, mc-navbar, mc-popup |
| 定制页面目录(views/) | home, sns |
| 分包定制(newPackage/) | qrcodeGrade |

**功能模块：**

- qrcodegrade

### 仲盛世界商城 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | custom-tabnav |
| 定制页面目录(views/) | home |
| 分包定制(newPackage/) | 无 |

### 珠光集团 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | activity, banner, identityIcon, mc-navbar, memberCard, searchBar, switchMall |
| 定制页面目录(views/) | home, sns, user |
| 分包定制(newPackage/) | 无 |

### 珠海大横琴 ｜ 独立/其他 ｜ 微调定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 0 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-image |
| 定制页面目录(views/) | sns |
| 分包定制(newPackage/) | 无 |

### 珠海环宇城 ｜ 中海地产 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 5 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | customHomeMenu, mc-popup, onecodepay |
| 定制页面目录(views/) | home, storedCard, user |
| 分包定制(newPackage/) | protocol |

**功能模块：**

- protocol
- index_c
- 隐私协议
- mywallet_c
- 我的储值卡

### 卓越集团 ｜ 独立/其他 ｜ 中度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | searchComponent, waitClearPoints |
| 定制页面目录(views/) | home, shopping, sns, user |
| 分包定制(newPackage/) | search, user |

**功能模块：**

- search
- ticketDetail

### BFC外滩国际金融中心 ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ✅ /views/home/index_c/index |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 14 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | centerEquity, enjoyroad, enjoyroadinfor, equiltyDetail, equity, fyh, myReward, point, pointcredit, taskreward, taskupgrade |
| Extra 组件 | customExclusive, customSplashad, date-picker, float-navi, image-cropper, index-bar, mc-fuxing, mc-head, mc-modal, mc-pop |
| 定制页面目录(views/) | coupon, gift, home, park, payvip, shop, user |
| 分包定制(newPackage/) | carportlock, pet |

**功能模块：**

- pointcredit
- enjoyroad
- taskupgrade
- taskreward
- myReward
- },
- fyh
- centerEquity
- equiltyDetail
- raiders_c
- list
- detail
- 地锁
- 地锁记录

### ITC ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ❌ |
| 自定义组件(custom/) | gift, promotion, shop, user |
| Extra 组件 | mc-calendar, mc-card |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- 扫码积分提交页面
- 更新会员信息

### park1903 ｜ 独立/其他 ｜ 重度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ✅ /center_c/center |
| 新增页面数 | 10 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | 无 |
| Extra 组件 | mc-head, mc-keybord, mc-paypop, mc-pop |
| 定制页面目录(views/) | user |
| 分包定制(newPackage/) | card, exchange, receivingcoupons, redpackets, storedvaluecard |

**功能模块：**

- },
- index
- sendpacket
- receivepacket
- paysuccess
- cardPay
- payOrder
- orderList
- changeHome
- changeSuccess

### ZX创趣场 ｜ 独立/其他 ｜ 轻度定制

| 维度 | 内容 |
|---|---|
| 首页定制 | ❌ 标准版 |
| 个人中心定制 | ❌ 标准版 |
| 新增页面数 | 2 |
| Park 定制 | ❌ |
| 自定义构建钩子 | ✅ config/bin.js |
| 自定义组件(custom/) | promotion |
| Extra 组件 | 无 |
| 定制页面目录(views/) | activity, commonPackage, coupon, home, index, promotion, shop, shopping, user |
| 分包定制(newPackage/) | 无 |

**功能模块：**

- },
- actCalendar

