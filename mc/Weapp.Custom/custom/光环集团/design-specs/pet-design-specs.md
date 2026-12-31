# 宠物模块设计稿规范 (390px 基准 → rpx 换算)

换算公式：`rpx = round(750 / 390 * px)` ≈ 1.923 倍

---

## 常用 px → rpx 对照表

| px | rpx | 用途 |
|----|-----|------|
| 1 | 2 | 细边框 |
| 2 | 4 | 虚线边框 / 粗边框 |
| 4 | 8 | 圆角小 / padding 小 / border-left |
| 8 | 15 | gap / padding / tag间距 |
| 9 | 17 | tag关闭图标 |
| 10 | 19 | 状态标签字号 |
| 12 | 23 | 小字号 / 标签文字 / 圆角 / 编辑图标 |
| 13 | 25 | 添加标签图标 |
| 14 | 27 | 表单字号 / 标签字号 |
| 15 | 29 | 表单label字号 |
| 16 | 31 | 正文字号 / padding / gap / checkbox / 图标 |
| 17 | 33 | 导航标题字号 |
| 18 | 35 | 弹窗标题字号 / 箭头图标高 |
| 20 | 38 | 详情页标题字号 / 选择箭头图标 / 编辑图标 |
| 21 | 40 | 下拉箭头图标 |
| 24 | 46 | 空状态标题字号 / gap / 返回图标 / padding |
| 32 | 62 | 返回按钮区域 / 空状态图片底部间距 |
| 33 | 63 | 上传图标高 |
| 34 | 65 | tag高度 |
| 37 | 71 | 上传图标宽 |
| 38 | 73 | 性别按钮高 / tag容器高 |
| 40 | 77 | 添加按钮高 / 上传图标区域 / 性别按钮高(edit) / 表单输入高 |
| 42 | 81 | 品种项高 / 编辑按钮高 |
| 44 | 85 | 编辑按钮宽 / 空状态标题容器 |
| 48 | 92 | 信息值容器高 / 提交按钮高(edit) / 空状态按钮上间距 |
| 51 | 98 | 详情输入框高 |
| 52 | 100 | 分类项高 |
| 56 | 108 | 导航栏高(edit) / 表单行高 / 保存按钮高 / 提交按钮高 |
| 58 | 112 | 空状态添加按钮高 |
| 64 | 123 | 导航栏高(detail) |
| 65 | 125 | 品种弹窗header高 |
| 80 | 154 | 宠物头像 |
| 90 | 173 | tag项宽 |
| 97.5 | 188 | 分类栏宽 |
| 112 | 215 | 卡片高 |
| 120 | 231 | 性别按钮宽 |
| 160 | 308 | 上传头像框 |
| 163 | 313 | 空状态按钮宽 |
| 192 | 369 | 头像上传区域(edit) |
| 288 | 554 | 空状态插图 |
| 350 | 673 | 详情页头像图片 |
| 356 | 685 | 品种弹窗高 / 列表宽 |
| 358 | 688 | 内容区宽 / 详情头像容器 |

---

## 1. 宠物列表页 (有宠物)

**Deco generateId**: `2062093552057344002`

### 页面容器
- 背景: #FAF9F6
- 内容区: padding-top 154rpx(80px), padding-left 31rpx(16px)
- 内容区与列表间距: gap 46rpx(24px)

### 头部区域
- 高度: 92rpx(48px)
- 标题: font-size 31rpx(16px), color #1A1C1A, font-weight 500
- 计数: font-size 31rpx(16px), color #424843

### 添加按钮
- gap 15rpx(8px), padding-left 31rpx(16px)
- 高度: 77rpx(40px)
- 背景: #2C4F3A, 圆角 15rpx(8px)
- 阴影: 0 2rpx 4rpx rgba(44,79,58,0.1)
- 图标: 23rpx(12px) × 23rpx(12px)
- 文字: font-size 31rpx(16px), color #FFF

### 宠物卡片
- 列表宽: 685rpx(356px)
- 卡片间距: margin-bottom 35rpx(18px)
- 卡片高: 215rpx(112px)
- 内边距: padding-top 31rpx(16px), padding-left 31rpx(16px)
- gap: 31rpx(16px)
- 背景: #FFF, 边框 2rpx(1px) solid #E2E3DF, 圆角 23rpx(12px)

### 宠物头像
- 尺寸: 154rpx(80px) × 154rpx(80px)

### 宠物名称
- font-size 31rpx(16px), color #1A1C1A, font-weight 500

### 认证标签
- padding: 4rpx(2px) 15rpx(8px)
- 背景: rgba(44,79,58,0.1), 圆角 9999rpx
- 文字: font-size 19rpx(10px), color #2C4F3A

### 品种信息
- font-size 31rpx(16px), color #424843

### 标签区域
- 间距: padding-top 15rpx(8px)
- tag: padding 4rpx(2px) 15rpx(8px), 背景 #EEEAEA, 圆角 12rpx(6px)
- tag文字: font-size 23rpx(12px), letter-spacing 2rpx(1px)
- tag间距: gap 15rpx(8px)

### 箭头图标
- 容器: 62rpx(32px) × 65rpx(34px)
- 图标: 31rpx(16px) × 35rpx(18px)

---

## 2. 空状态页 (无宠物)

**Deco generateId**: `2062093128533282817`

### 页面容器
- 背景: #FAF9F6
- 内容垂直居中 (justify-content: center)

### 插图
- 尺寸: 554rpx(288px) × 554rpx(288px)
- 容器高: 615rpx(320px) → 底部间距 62rpx(32px)

### 标题 (empty-title)
- font-size 46rpx(24px), line-height 1.33, color #1A1C1A, font-weight 500
- 容器高: 85rpx(44px) → 底部间距 23rpx(12px)

### 描述 (empty-desc)
- font-size 31rpx(16px), line-height 1.63, color #424843
- 容器高: 100rpx(52px)

### 添加按钮
- 上间距: padding-top 92rpx(48px)
- 尺寸: 313rpx(163px) × 112rpx(58px)
- 背景: #2C4F3A, 圆角 9999rpx
- 阴影: 0 8rpx(4px) 12rpx(6px) -8rpx(4px) rgba(44,79,58,0.2), 0 19rpx(10px) 29rpx(15px) -6rpx(3px) rgba(44,79,58,0.2)
- "+" 文字: font-size 38rpx(20px)
- "立即添加": font-size 31rpx(16px), color #FFF

---

## 3. 添加宠物页

**Deco generateId**: `2062093642708811778`

### 导航栏
- 高度: 108rpx(56px), padding-left 31rpx(16px)
- 边框: bottom 2rpx(1px) #E2E3DF
- 返回图标: 31rpx(16px) × 31rpx(16px)
- 标题: font-size 33rpx(17px), color #1A1C1A

### 头像上传区
- 区域高: 415rpx(216px), padding-top 31rpx(16px)
- 上传框: 308rpx(160px) × 308rpx(160px)
- 背景: #F4F4F0, 边框 4rpx(2px) dashed #C1C8C1, 圆角 23rpx(12px)
- 上传图标: 71rpx(37px) × 63rpx(33px)
- 上传文字: font-size 23rpx(12px), letter-spacing 2rpx(1px)
- 提示文字: padding-top 15rpx(8px), font-size 23rpx(12px), color #727972

### 表单区域
- padding-top 15rpx(8px)

### 表单行 (通用)
- 高度: 108rpx(56px), padding-left 31rpx(16px)
- 底部边框: 2rpx(1px) solid #E2E3DF
- label: font-size 27rpx(14px), color #424843
- 输入区宽: 504rpx(262px)

### 输入框
- padding-top 31rpx(16px), padding-left 23rpx(12px)
- 文字: font-size 27rpx(14px), color #C1C8C1(placeholder)

### 品种/年龄选择行
- 高度: 133rpx(69px)
- 下拉箭头: 40rpx(21px) × 40rpx(21px)

### 性别行
- 高度: 140rpx(73px)
- 按钮区: gap 31rpx(16px)
- 按钮: 237rpx(123px) × 77rpx(40px), 圆角 15rpx(8px)
- 选中: 背景 #2C4F3A, 边框 2rpx(1px) #2C4F3A, 文字 #FFF
- 未选中: 边框 2rpx(1px) #C1C8C1, 文字 #1A1C1A
- 文字: font-size 27rpx(14px)

### 标签区
- padding-top 31rpx(16px), padding-left 31rpx(16px), 高 269rpx(140px)
- label: font-size 27rpx(14px)
- tag: 173rpx(90px) × 65rpx(34px), padding 12rpx(6px) 31rpx(16px)
- tag圆角: 15rpx(8px)
- tag间距: margin-left 15rpx(8px), 行间距 margin-top 15rpx(8px)
- tag选中: 背景 #2C4F3A, 边框 2rpx(1px) #2C4F3A, 文字 #FFF
- tag未选中: 背景 #F4F4F0, 边框 2rpx(1px) #C1C8C1, 文字 #424843
- tag文字: font-size 27rpx(14px)

### 协议区
- padding-top 62rpx(32px)
- 内部: gap 15rpx(8px), padding-top 31rpx(16px), padding-left 31rpx(16px)
- checkbox: 31rpx(16px) × 31rpx(16px), 边框 2rpx(1px) #C1C8C1, 圆角 8rpx(4px)
- 文字: font-size 23rpx(12px), letter-spacing 2rpx(1px), color #424843

### 提交按钮
- 区域: 高 138rpx(72px), padding-left 31rpx(16px)
- 按钮: 688rpx(358px) × 92rpx(48px)
- 背景: #2C4F3A, 圆角 9999rpx
- 文字: font-size 27rpx(14px), color #FFF

---

## 4. 品种选择弹窗

**Deco generateId**: `2062093340001722369`

### 弹窗面板
- 高度: 685rpx(356px), 背景 #FFF
- 顶部圆角: 23rpx(12px)

### 头部
- 高度: 125rpx(65px), padding 0 31rpx(16px)
- 底部边框: 2rpx(1px) #F3F4F6
- 返回图标区: 62rpx(32px), padding 8rpx(4px)
- 返回图标: 46rpx(24px) × 46rpx(24px)
- 标题: font-size 35rpx(18px), font-weight 500, color #1F2937
- 关闭图标: 31rpx(16px) × 23rpx(12px)

### 分类栏 (左侧)
- 宽: 188rpx(97.5px), 背景 #F9FAFB
- 右边框: 2rpx(1px) #F3F4F6
- 分类项高: 100rpx(52px)
- 选中: 背景 #FFF, border-left 8rpx(4px) solid #2C4F3A
- 文字: font-size 27rpx(14px), color #4B5563
- 选中文字: font-weight 500, color #2C4F3A

### 品种列表 (右侧)
- padding: 31rpx(16px)
- 品种项高: 81rpx(42px), padding 23rpx(12px) left
- 边框: 2rpx(1px) solid #E5E7EB, 圆角 15rpx(8px)
- 列表间距: gap (从设计稿品种项间推算)
- 自定义品种: 边框 2rpx(1px) dashed #2C4F3A
- 品种文字: font-size 23rpx(12px), color #000
- 自定义文字: color #2C4F3A

---

## 5. 宠物详情页

**Deco generateId**: `2062094037229256705`

### 导航栏
- 高度: 123rpx(64px), padding-left 31rpx(16px)
- 边框: bottom 2rpx(1px) #E8E8E5
- 返回区: 62rpx(32px) × 62rpx(32px), 圆角 9999rpx
- 返回图标: 31rpx(16px) × 31rpx(16px)
- 标题: font-size 38rpx(20px), color #1A1C1A

### 内容区
- gap 46rpx(24px), padding-top 46rpx(24px), padding-left 31rpx(16px)

### 宠物头像
- 容器: 688rpx(358px) × 688rpx(358px)
- 边框: 8rpx(4px) solid #FFF, 圆角 23rpx(12px)
- 阴影: 0 2rpx(1px) 4rpx(2px) rgba(0,0,0,0.05)
- 图片: 673rpx(350px) × 673rpx(350px)

### 编辑按钮 (头像右下角)
- 尺寸: 85rpx(44px) × 81rpx(42px)
- 背景: #153825, 圆角 9999rpx
- 编辑图标: 38rpx(20px) × 35rpx(18px)

### 基本信息卡片
- 高: 519rpx(270px), margin-bottom 31rpx(16px)
- gap 31rpx(16px), padding-top 31rpx(16px), padding-left 31rpx(16px)
- 背景: #F4F4F0, 边框 2rpx(1px) rgba(193,200,193,0.3), 圆角 23rpx(12px)

### 信息行
- 高: 131rpx(68px), margin-bottom 31rpx(16px)
- gap 8rpx(4px)
- label: font-size 23rpx(12px), letter-spacing 2rpx(1px), padding-left 8rpx(4px)
- 值容器: 623rpx(324px) × 92rpx(48px)
- 值背景: rgba(232,232,229,0.5), 圆角 15rpx(8px), padding 31rpx(16px) 水平
- 值文字: font-size 31rpx(16px)
- 编辑图标: 23rpx(12px) × 31rpx(16px)

### 详情编辑区
- padding-top 15rpx(8px)

### 详情行
- gap 8rpx(4px), margin-bottom 46rpx(24px)
- label: font-size 23rpx(12px), letter-spacing 2rpx(1px), color #153825, padding-left 8rpx(4px)
- 输入框: 688rpx(358px) × 98rpx(51px)
- 输入框背景: #FFF, 边框 2rpx 2rpx 4rpx 2rpx(1px 1px 2px 1px) #C1C8C1
- 输入框圆角: top 15rpx(8px)
- 输入文字: font-size 31rpx(16px), color #1A1C1A

### 标签区
- 标签头: gap 447rpx(232px 约), padding 8rpx(4px)
- label: font-size 23rpx(12px), color #153825
- "添加标签": font-size 23rpx(12px), color #153825, gap 8rpx(4px)
- 添加图标: 25rpx(13px) × 25rpx(13px)
- tag容器: gap 15rpx(8px)
- tag: 高 73rpx(38px), padding-left 31rpx(16px)
- tag背景: #C0EEC1, 边框 2rpx(1px) rgba(63,103,68,0.1), 圆角 9999rpx
- tag文字: font-size 27rpx(14px), color #456E4A
- tag关闭图标: 17rpx(9px) × 17rpx(9px)

### 保存按钮
- 区域: padding-top 62rpx(32px), padding-left 31rpx(16px)
- 渐变背景: linear-gradient(360deg, #FAF9F6 0%, #FAF9F6 50%, transparent 100%)
- 按钮: 688rpx(358px) × 108rpx(56px)
- 背景: #2C4F3A, 圆角 23rpx(12px), gap 15rpx(8px)
- 保存图标: 35rpx(18px) × 35rpx(18px)
- 文字: font-size 38rpx(20px), color #99C0A5

---

## 导航栏 (通用)

### 列表页/空状态导航
- 高度: 108rpx(56px), padding-left 31rpx(16px)
- 背景: #FAF9F6, 边框 bottom 2rpx(1px) #E2E3DF
- 返回区: 62rpx(32px) × 62rpx(32px), 圆角 9999rpx
- 返回图标: 31rpx(16px) × 31rpx(16px)
- 标题: font-size 33rpx(17px), color #1A1C1A

### 编辑页导航
- 高度: 108rpx(56px)
- 标题: font-size 33rpx(17px)

### 详情页导航
- 高度: 123rpx(64px)
- 标题: font-size 38rpx(20px)

### 品种弹窗导航
- 高度: 125rpx(65px)
- 标题: font-size 35rpx(18px), color #1F2937
