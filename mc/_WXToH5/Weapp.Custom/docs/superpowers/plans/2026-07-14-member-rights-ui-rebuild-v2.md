# 会员权益页面 UI 逐像素重建计划 v2

**目标**: UI 与设计稿 `完全一致`,逐像素还原,使用设计稿导出的真实图片素材

**关键转变**: 上一版 v1 是凭理解近似手写样式,未用设计稿真实素材,**被用户驳回**。v2 必须用设计稿导出的 PNG 素材 + 精确坐标/字号/颜色。

---

## 素材分类(已盘清)

### 静态装饰素材(UI 骨架,需上传固化)
| hash | 文件 | 用途 | 尺寸 | 位置 |
|------|------|------|------|------|
| `706f59c0e11e` | 金卡背景 | 005 金卡底图 | 340×126 | x18,y143 |
| `d113945466d2` | 白金卡背景 | 005 白金卡底图 | 340×126 | x370,y143 |
| `f638d1a2ae3f` | 银卡背景 | 005 银卡底图 | 340×126 | x-334,y143 |
| `e1482224c61a` | 黑金卡背景 | 005/022 黑金卡底图 | 2269×841 | x-7,y2564 / x19,y144 |
| `ed7794894e06` | 生日蛋糕 | 生日礼遇装饰 | 810×781 | x27,y418 |
| `36729866fbbf` | 礼盒小图 | 生日礼遇装饰 | 202×209 | x2,y454 |
| `08ff19f15ce5` | 礼盒大图 | 生日礼遇装饰 | 283×296 | x304,y424 |
| `ff6d112249d5` | 券图标 | 权益卡券图标 | 420×303 | x348,y660 |
| `a2d027d49cbe` | 头像默认图 | 会员头像占位 | 4096×2304 | x125,y47 |
| `623f4ef7d9c1` | 权益海报底图(示例) | "一卡在手"横幅 | 2560×1440 | x9,y948 |
| `90636007dd8a` | 权益海报(示例1) | 生日礼遇海报 | - | x5,y726 |
| `d3742f7691ec` | 权益海报(示例2) | 积分礼遇海报 | - | x5,y1367 |
| `f10d25164811` | 权益海报(示例3) | 出行无界海报 | - | x5,y1549 |

### 动态内容图(生产环境来自接口)
- 权益海报(`imageUrl`): 后端返回各权益的专属海报
- 优惠券图(`couponImage`): 后端返回券面值/使用条件图
- 会员头像: 后端返回用户真实头像

**决策**: 静态装饰素材上传 CDN 固化,动态内容图从接口取。

---

## 实施步骤

### 阶段1: 素材准备(上传 CDN)
1. 上传所有静态装饰素材到 `i1.mallcoo.cn` CDN
2. 建立映射表: `{卡级: 卡背景图URL}`, `{用途: 装饰图URL}`
3. 在代码中引用 CDN 地址

### 阶段2: 022 权益中心页面重建
**设计稿**: `会员中心-金卡会员` (375×1168)

#### 2.1 会员卡组件 `member-card-header`
- **容器**: 358×120,圆角 r10,背景=`linear-gradient(135deg, #d4af37 0%, #f4e4c1 50%, #d4af37 100%)`
- **背景图**: 根据卡级加载对应素材(金卡`706f59c0e11e` / 白金`d113945466d2` / 银`f638d1a2ae3f` / 黑金`e1482224c61a`)
- **头像**: 40×40,x15,y13,圆形,边框2px `#ffffff`,默认用 `a2d027d49cbe`
- **昵称**: "Tina",14px/500,`#633b1b`,x59,y13
- **卡级**: "金卡会员",12px/500,`#633b1b`,x59,y33
- **相伴天数**: "我们已相伴 365 天",10px/400,`#8b634a`,x59,y55
- **积分/绿心/优惠券**:
  - 积分: "1,226",12px/700,`#633b1b` + "积分",10px/400,`#8b634a`
  - 绿心: "69",同上 + "绿心"
  - 优惠券: "3",同上 + "优惠券"
  - 位置: x18,y72(积分) / x138,y72(绿心) / x258,y72(优惠券)
- **去升级**: 119×36,x30,y88
  - 进度线: 灰线 x30,y105 119px,金点 x84,y102 5×5
  - 文字: "去升级",12px/500,`#633b1b` + "2,500/5,000",10px/250,`#633b1b`
- **完善信息**: 63×16,圆角 r8,背景 `#edd8bd`,文字 10px/400 `#633b1b`,x275,y94
- **积分到期**: "316积分将于2028年1月1日到期",10px/400,`#8b634a`,x18,y118

#### 2.2 我的权益组件 `rights-category-group`
- **容器**: 375×158
- **标题**: "可享8项权益",16px/700,`#633b1b`,x18,y0
- **全部按钮**: "全部",12px/400,`#a1744f`,右侧箭头图标
- **分类图标行** (6个):
  1. 生日礼遇: 图标 + "生日礼遇"(10px)
  2. 购物赚积分: 图标 + "购物赚积分"(10px)
  3. 积分兑换礼遇: 图标 + "积分兑换礼遇"(10px)
  4. 社群活动: 图标 + "社群活动"(10px)
  5. FOODIE积分抵现: 图标 + "FOODIE积分抵现"(10px)
  6. 购物优惠: 图标 + "购物优惠"(10px)
- **图标尺寸**: 32×32,间距 12px,行间距 8px

#### 2.3 内容区 `Frame 2403`
**生日礼遇卡片**:
- 蛋糕图: `ed7794894e06`,160×155,x27,y10
- 礼盒小图: `36729866fbbf`,37×39,x2,y46
- 礼盒大图: `08ff19f15ce5`,44×45,x304,y16 / 30×29,x330,y88
- 文字: "新天地会员⏎专享生日礼遇",22px/700,`#ffffff`
- 小字: "生日当周全集团消费 5 倍积分 生日当月享惊喜礼盒",9px/400,`#ffffff`

**会员专区领券**:
- 容器: 359×170,背景 `rgba(247,239,229,0.50)`
- 标题: "月月领券",18px/700,`#a1744f`
- 券列表: 横向滚动,每张券 80×60,用 `ff6d112249d5` 作底图

**权益卡片**(type=1 poster):
- 容器: 359×172,圆角 r8
- 底图: 海报图(动态`imageUrl`),用示例 `623f4ef7d9c1` 占位
- 标题: "社群活动",18px/700,`#ffffff`,x10,y124
- 副标题: "这里没有陌生人,只有尚未结识的「自己人」",10px/400,`#ffffff`,x10,y151
- 按钮: "去查看",90×30,右侧

### 阶段3: 005 我的权益页面重建
**设计稿**: `会员中心-金全部权益` (375×1869)

#### 3.1 卡级切换组件 `card-level-switcher`
- **容器**: 375×132
- **卡级标签**: 银/白金/金/黑金,横向排列
- **选中态**: 文字加粗(700),颜色 `#633b1b`
- **未选中态**: 文字常规(400),颜色 `#af9482`
- **指示器**: 当前卡级下方三角形指示

#### 3.2 会员卡展示
- **卡背景**: 根据选中卡级切换素材(金卡`706f59c0e11e` / 白金`d113945466d2` / 银`f638d1a2ae3f` / 黑金`e1482224c61a`)
- **卡名**: "金卡",12px/500,`#633b1b`
- **有效期**: "有效期至2026年07月09日",6px/500,`#633b1b`
- **升级进度**: 同 022 会员卡

#### 3.3 分类标签页
- **分类**: 乐享无界 / 出行无界 / 私享 / 臻赏 / 商务(黑金专属)
- **选中态**: 文字 18px/700,`#a1744f`
- **内容区**: 各分类权益卡片列表

#### 3.4 权益卡片
- **BD 大卡片**(生日礼遇): 347×168,用 `ed7794894e06` 蛋糕图 + 礼盒图
- **普通权益卡片**: 359×172,海报底图 + 标题 + 副标题 + 按钮

### 阶段4: 样式精确还原
1. **字体**: 所有字号/字重/行高严格按设计稿
2. **颜色**: 所有颜色用设计稿 hex/rgba,不猜测
3. **间距**: 所有 x/y/宽高严格按设计稿坐标
4. **圆角**: 所有圆角半径按设计稿 `r[N]`
5. **阴影**: 按设计稿 `shadow(x,y,radius)`

### 阶段5: 构建验证
1. Node14 构建: `PATH="$HOME/.nvm/versions/node/v14.21.3/bin:$PATH" printf 'y\n' | gulp build`
2. 微信开发者工具预览 `dist/`
3. 截图对比设计稿,逐像素校验

---

## 技术实现要点

### 1. 图片引用方式
```javascript
// 静态素材(已上传CDN)
const CARD_BG = {
  gold: 'https://i1.mallcoo.cn/xxx/gold-card-bg.png',
  platinum: 'https://i1.mallcoo.cn/xxx/platinum-card-bg.png',
  silver: 'https://i1.mallcoo.cn/xxx/silver-card-bg.png',
  black: 'https://i1.mallcoo.cn/xxx/black-card-bg.png'
}

// 动态内容(从接口取)
const posterUrl = item.imageUrl || 'https://i1.mallcoo.cn/xxx/default-poster.png'
```

### 2. 布局方式
- **会员卡**: `position: relative`,内部元素绝对定位(按设计稿 x/y)
- **权益卡片**: `position: relative`,底图 `width: 100%; height: 100%; object-fit: cover`,文字层 `position: absolute`
- **分类图标**: `display: flex; flex-wrap: wrap; gap: 12px;`

### 3. 组件拆分(保持原有结构)
- `member-card-header` - 会员卡头部
- `card-level-switcher` - 卡级切换(005专属)
- `rights-category-group` - 分类图标组(022专属)
- `rights-category-nav` - 分类标签页(005专属)
- `rights-card-poster` - 权益卡片(海报型)
- `rights-card-coupon` - 权益卡片(优惠券型)
- `birthday-gift` - 生日礼遇卡片
- `member-coupon-zone` - 会员领券区
- `points-expire-tip` - 积分到期提示

---

## 文件清单

### 需上传的静态素材(共 14 张)
- 会员卡背景: `706f59c0e11e`(金) / `d113945466d2`(白金) / `f638d1a2ae3f`(银) / `e1482224c61a`(黑金)
- 生日蛋糕: `ed7794894e06`
- 礼盒: `36729866fbbf` / `08ff19f15ce5`
- 券图标: `ff6d112249d5`
- 头像默认图: `a2d027d49cbe`
- 权益海报示例: `623f4ef7d9c1` / `90636007dd8a` / `d3742f7691ec` / `f10d25164811`

### 需重写的组件(共 11 个)
- `custom/新天地V3/views/memberRights/components/member-card-header/index.{wxml,scss,js}`
- `custom/新天地V3/views/memberRights/components/card-level-switcher/index.{wxml,scss,js}`
- `custom/新天地V3/views/memberRights/components/rights-category-group/index.{wxml,scss,js}`
- `custom/新天地V3/views/memberRights/components/rights-category-nav/index.{wxml,scss,js}`
- `custom/新天地V3/views/memberRights/components/rights-card-poster/index.{wxml,scss,js}`
- `custom/新天地V3/views/memberRights/components/rights-card-coupon/index.{wxml,scss,js}`
- `custom/新天地V3/views/memberRights/components/birthday-gift/index.{wxml,scss,js}`
- `custom/新天地V3/views/memberRights/components/member-coupon-zone/index.{wxml,scss,js}`
- `custom/新天地V3/views/memberRights/components/points-expire-tip/index.{wxml,scss,js}`
- `custom/新天地V3/views/memberRights/center/index.{wxml,scss,js}` (022页面)
- `custom/新天地V3/views/memberRights/index/index.{wxml,scss,js}` (005页面)

---

## 风险与依赖
1. **CDN 上传**: 依赖 mp-mcp uploadImage,需逐张上传
2. **动态海报**: 后端 `imageUrl` 字段需已实现
3. **卡级判断**: 后端需返回用户当前卡级
4. **Node14 构建**: node-sass 仅兼容 Node14,需用绝对路径

---

**预计工作量**: 素材上传 14 张(10分钟) + 组件重写 11 个(60分钟) + 构建验证(10分钟) = **约 80 分钟**
