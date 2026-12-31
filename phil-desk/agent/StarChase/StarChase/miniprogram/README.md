# StarChase 小星星打卡小程序

## 📱 项目简介

**StarChase（小星星打卡）**是一款专为 6-12 岁儿童设计的习惯养成微信小程序，通过游戏化激励系统 + AI 智能陪伴，帮助孩子养成早睡、阅读、运动、做家务的好习惯。

### ✨ 核心特色

- 🎮 **游戏化设计**：通过"赚星星"的方式，让好习惯变得有趣
- 🤖 **AI 智能助手**：StarBot 24小时温暖陪伴，提供个性化建议
- 🎤 **语音互动**：支持语音打卡和语音对话
- 📊 **数据可视化**：直观的成长轨迹，看见每一天的进步
- 🏆 **成就系统**：徽章解锁激励持续坚持
- 🎁 **奖励兑换**：家长可自定义奖励规则

---

## 🚀 快速开始

### 环境要求

- 微信开发者工具 1.06.0 或更高版本
- Node.js 14.0 或更高版本（可选，用于云函数开发）

### 安装步骤

1. **下载代码**
   ```bash
   git clone [your-repo-url]
   cd miniprogram
   ```

2. **打开微信开发者工具**
   - 点击「导入项目」
   - 选择项目目录：`miniprogram`
   - AppID：填写你的小程序 AppID（或使用测试号）

3. **配置 AppID**
   - 编辑 `project.config.json`
   - 将 `appid` 字段改为你的小程序 AppID

4. **准备图片资源**
   - 查看 `assets/images/README.md` 了解所需图片
   - 准备 10 张 TabBar 图标（81×81 px）
   - 放置到 `assets/images/` 目录

5. **编译运行**
   - 点击微信开发者工具的「编译」按钮
   - 在模拟器中查看效果

---

## 📁 项目结构

```
miniprogram/
├── app.js                   # 小程序入口文件
├── app.json                 # 全局配置
├── app.wxss                 # 全局样式
├── project.config.json      # 项目配置
├── sitemap.json            # 搜索配置
├── pages/                   # 页面目录
│   ├── home/               # 首页（打卡中心）
│   ├── starbot/            # StarBot 智能助手
│   ├── bank/               # 星星仓库
│   ├── dashboard/          # 成长数据看板
│   └── parent/             # 家长中心
├── components/              # 组件目录
│   ├── checkin-card/       # 打卡卡片组件
│   ├── starbot-widget/     # StarBot Widget组件
│   └── achievement-badge/  # 成就徽章组件
├── utils/                   # 工具函数
│   ├── util.js             # 通用工具函数
│   └── mock-data.js        # 模拟数据
└── assets/                  # 资源目录
    └── images/             # 图片资源
```

---

## 🎮 功能模块

### 1. 首页 - 打卡中心

- **问候卡片**：根据时间显示早安/午安/晚安
- **打卡卡片**：四种习惯（早睡/阅读/运动/家务）
- **语音打卡**：点击🎤按钮进行语音打卡，额外获得奖励
- **StarBot Widget**：实时显示AI助手问候
- **统计数据**：本周星星总数和连续打卡天数

### 2. StarBot 智能助手

- **聊天对话**：与 StarBot 进行文字/语音交流
- **快捷回复**：常用回复快速选择
- **智能鼓励**：打卡后自动给予鼓励
- **语音输入**：支持语音转文字（模拟）

### 3. 星星仓库

- **星星总数**：展示累计获得的星星数量
- **成就徽章**：
  - AI 专属成就（StarBot好朋友、沟通小达人）
  - 基础成就（早睡小达人、阅读之星等）
- **奖励兑换**：用星星兑换家长设定的奖励

### 4. 成长数据看板

- **本周完成情况**：每天打卡进度可视化
- **习惯坚持率**：各习惯完成百分比
- **本周表现**：总结本周打卡次数和星星数
- **AI 建议**：基于数据分析的个性化建议

### 5. 家长中心

- **密码保护**：家长专属区域（默认密码：1234）
- **习惯设置**：开启/关闭各项习惯
- **数据统计**：查看孩子的打卡数据
- **AI 报告**：查看 AI 生成的成长分析报告
- **AI 优化建议**：获取习惯优化建议

---

## 🔧 配置说明

### 修改用户信息

编辑 `app.js` 中的 `globalData`：

```javascript
globalData: {
  userInfo: {
    name: '小明',        // 修改为孩子的名字
    todayStars: 12,     // 今日星星数
    totalStars: 256,    // 总星星数
    streak: 5,          // 连续打卡天数
    weekStars: 68       // 本周星星数
  }
}
```

### 自定义习惯

编辑 `app.js` 中的 `habits` 数组：

```javascript
habits: [
  {
    id: 1,
    icon: '🌙',
    title: '早睡打卡',
    description: '21:00 前完成',
    stars: 3,              // 完成后获得的星星数
    color: 'sleep',        // 主题色
    checked: false,
    progress: 85
  }
  // 添加更多习惯...
]
```

### 自定义奖励

编辑 `utils/mock-data.js` 中的 `rewards` 数组：

```javascript
const rewards = [
  { stars: 50, title: '多看15分钟动画片', icon: '📺' },
  { stars: 100, title: '吃一次冰淇淋', icon: '🍦' },
  // 添加更多奖励...
]
```

---

## 🎨 样式定制

### 修改主题色

编辑 `app.wxss`，修改渐变卡片颜色：

```css
.gradient-card-yellow {
  background: linear-gradient(135deg, #FFD700, #FFA500);
}

.gradient-card-blue {
  background: linear-gradient(135deg, #87CEEB, #4A90E2);
}
```

### 修改字体大小

在 `app.wxss` 中调整全局字体变量：

```css
.text-xs { font-size: 24rpx; }
.text-sm { font-size: 28rpx; }
.text-base { font-size: 32rpx; }
.text-lg { font-size: 36rpx; }
.text-xl { font-size: 40rpx; }
.text-2xl { font-size: 48rpx; }
```

---

## 📊 数据存储

### 本地存储

小程序使用 `wx.setStorageSync` 和 `wx.getStorageSync` 进行数据持久化：

- `userInfo`：用户基本信息
- `habits`：习惯打卡记录

### 扩展云数据库（可选）

如需多设备同步，可接入微信云开发：

1. 在微信开发者工具中开通云开发
2. 创建云数据库集合
3. 修改 `app.js` 中的存储逻辑

---

## 🤖 AI 功能说明

### StarBot 对话

当前版本使用**模拟数据**，真实对话需要接入AI接口：

1. 选择 AI 服务商（如讯飞星火、文心一言、ChatGPT等）
2. 获取 API Key
3. 在云函数中调用 AI 接口
4. 修改 `pages/starbot/starbot.js` 中的 `sendMessage` 方法

### AI 建议生成

需要接入数据分析服务：

1. 收集用户打卡历史数据
2. 使用算法分析行为模式
3. 调用 AI 接口生成个性化建议

---

## ⚙️ 常见问题

### 1. TabBar 图标不显示？

**原因**：缺少图片资源

**解决方案**：
- 准备 10 张 TabBar 图标（详见 `assets/images/README.md`）
- 或临时注释掉 `app.json` 中的 TabBar 配置

### 2. 打卡后数据没有保存？

**检查**：
- 是否正确调用了 `app.saveUserData()`
- 查看微信开发者工具的 Storage 面板

### 3. 页面跳转失败？

**检查**：
- 页面路径是否在 `app.json` 的 `pages` 中注册
- 使用 `wx.switchTab` 跳转 TabBar 页面

### 4. 样式显示异常？

**检查**：
- 确保使用 rpx 单位（响应式单位）
- 检查微信开发者工具的编译模式

---

## 📱 发布上线

### 1. 完善信息

- 补充小程序基本信息
- 上传小程序图标和介绍图
- 配置服务器域名（如有）

### 2. 代码审核

- 提交代码审核
- 等待微信官方审核（通常 1-3 天）

### 3. 发布版本

- 审核通过后点击「发布」
- 设置体验版供家长和孩子测试

---

## 📝 开发路线图

### V1.0（当前版本）✅
- 基础打卡功能
- 星星计数和兑换
- 简单数据统计
- 家长中心

### V1.1（已完成）✅
- StarBot 智能助手
- 语音打卡功能
- AI 个性化建议
- 成就徽章系统

### V2.0（规划中）
- 真实AI对话接口
- 云数据库同步
- 社交功能（好友 PK）
- 更多习惯类型

### V2.5（未来）
- 家庭多孩子支持
- 学校版（班级打卡）
- 小程序订阅消息提醒

---

## 🤝 贡献指南

欢迎提交 Issue 和 Pull Request！

### 提交规范

- 功能改进：`feat: 添加XX功能`
- Bug 修复：`fix: 修复XX问题`
- 文档更新：`docs: 更新XX文档`

---

## 📄 开源协议

MIT License

---

## 💬 联系方式

- **问题反馈**：提交 GitHub Issue
- **功能建议**：欢迎在 Issue 中讨论

---

## ⭐ 致谢

感谢所有为儿童教育和习惯养成做出贡献的开发者和教育工作者！

让好习惯像玩游戏一样让人上瘾，让孩子在快乐中成长为更好的自己！🌟

---

**项目版本**：V1.1  
**最后更新**：2026-04-24  
**作者**：StarChase Team
