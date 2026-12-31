# Chinese Name Generator MCP Server - 项目总结

## 项目概述

这是一个用于生成中文名字的MCP (Model Context Protocol) 服务器。它可以根据指定的性别、姓氏和出生时间智能生成符合传统中文命名习惯的姓名。

## 项目结构

```
name-generator-mcp/
├── src/
│   └── index.ts          # 主要源代码 (470行)
├── dist/                 # 编译后的JavaScript文件
├── package.json          # 项目配置和依赖
├── tsconfig.json         # TypeScript配置
├── README.md             # 项目说明
├── EXAMPLES.md           # 详细使用示例
├── .gitignore            # Git忽略文件
├── test.sh               # 快速测试脚本
└── PROJECT_SUMMARY.md    # 本文件
```

## 核心功能

### 1. generate_chinese_name 工具
- 根据性别(男/女/中性)生成名字
- 支持自定义姓氏或随机选择常见姓氏
- 支持单字或双字名字
- 基于出生日期计算五行(金木水火土)
- 提供拼音标注和字义解释
- 支持五行平衡建议
- 可批量生成(1-10个名字)

### 2. get_five_elements 工具
- 根据出生日期计算五行属性
- 提供年、月、日的五行分析
- 识别缺失的五行元素
- 提供五行平衡建议和推荐用字

## 数据库

### 姓氏库 (20个常见姓氏)
王、李、张、刘、陈、杨、赵、黄、周、吴、徐、孙、胡、朱、高、林、何、郭、马、罗

### 男性名字库 (20个字)
涵盖刚毅、智慧、宏大等寓意,如:伟、强、磊、明、刚、勇、超、浩等

### 女性名字库 (20个字)
涵盖柔美、智慧、高雅等寓意,如:婷、静、秀、美、雅、慧、芳、萍等

### 中性名字库 (10个字)
男女通用字,如:安、平、嘉、和、然、晨、希、乐、欣、思

### 五行字符库 (5组,每组5个字)
- 金: 金、鑫、锐、铭、锦
- 木: 林、森、柏、栋、桐
- 水: 水、沐、泽、浩、涵
- 火: 火、炎、灿、烨、暖
- 土: 土、坤、坚、圣、墨

## 技术栈

- **语言:** TypeScript
- **MCP SDK:** @modelcontextprotocol/sdk v1.0.4
- **运行时:** Node.js
- **传输协议:** stdio
- **包管理:** npm

## 快速开始

### 安装和构建

```bash
cd name-generator-mcp
npm install
npm run build
```

### 测试

```bash
# 使用MCP Inspector (推荐)
npx @modelcontextprotocol/inspector node dist/index.js

# 或使用快速测试脚本
./test.sh
```

### 在Claude Desktop中使用

在配置文件中添加:

```json
{
  "mcpServers": {
    "chinese-name-generator": {
      "command": "node",
      "args": ["/Users/litian.phil/phil/ai/p-skills/name-generator-mcp/dist/index.js"]
    }
  }
}
```

## 使用示例

### 示例1: 为男宝宝取名
```
性别: 男性
姓氏: 张
出生日期: 2026-01-06
结果: 会生成3-5个符合五行平衡的名字,如"张伟"、"张磊"等
```

### 示例2: 为小说角色取名
```
性别: 女性
姓氏: 李
结果: 会生成优雅的女性名字,如"李婷"、"李雅"等
```

### 示例3: 五行分析
```
出生日期: 2026-01-06
结果: 显示五行配置,如缺金、缺土,提供补充建议
```

## 特色亮点

1. **传统与现代结合**: 结合传统五行理论和现代AI智能推荐
2. **丰富的数据**: 包含50+精选中文字符,涵盖各种寓意和五行属性
3. **灵活配置**: 支持多种参数组合,满足不同命名需求
4. **信息完整**: 提供拼音、字义、五行等多维度信息
5. **易于集成**: 标准MCP协议,易于在各种AI客户端中使用

## 代码质量

- ✅ TypeScript类型安全
- ✅ 完整的错误处理
- ✅ 清晰的代码结构
- ✅ 详细的注释
- ✅ 符合MCP最佳实践

## 未来扩展方向

1. 增加更多姓氏和名字字符
2. 支持复姓(如欧阳、司马等)
3. 添加更多五行计算方法
4. 支持根据寓意筛选名字
5. 添加名字打分功能
6. 支持多语言输出

## 许可证

MIT License

## 作者

Created with MCP Builder Skill
