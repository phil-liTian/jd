# Chinese Name Generator MCP Server

一个用于生成中文名字的MCP服务器,可以根据性别、姓氏和出生时间生成符合传统的中文姓名。

## 功能特性

- 智能中文姓名生成
- 支持指定性别(男/女/中性)
- 支持自定义姓氏或随机选择常见姓氏
- 支持单字或双字名字
- 基于生辰八字的五行计算
- 提供拼音和字义解释
- 支持五行平衡建议

## 安装

```bash
cd name-generator-mcp
npm install
```

## 构建

```bash
npm run build
```

## 使用

### 启动服务器

```bash
npm start
```

### MCP工具

#### 1. `generate_chinese_name`

生成中文姓名。

**参数:**
- `gender` (required): "male" | "female" | "any" - 性别偏好
- `surname` (optional): string - 姓氏,不指定则随机选择常见姓氏
- `birth_date` (optional): string (YYYY-MM-DD) - 出生日期,用于五行计算
- `name_length` (optional): 1 | 2 - 名字长度,默认2
- `count` (optional): 1-10 - 生成数量,默认3
- `include_pinyin` (optional): boolean - 是否包含拼音,默认true
- `include_meaning` (optional): boolean - 是否包含字义,默认true

**示例:**

生成男性名字:
```json
{
  "gender": "male",
  "count": 5
}
```

指定姓氏和出生日期:
```json
{
  "gender": "female",
  "surname": "张",
  "birth_date": "2026-01-06",
  "count": 3
}
```

单字名字:
```json
{
  "gender": "any",
  "name_length": 1,
  "count": 3
}
```

#### 2. `get_five_elements`

计算出生日期的五行属性。

**参数:**
- `birth_date` (required): string (YYYY-MM-DD) - 出生日期

**示例:**

```json
{
  "birth_date": "2026-01-06"
}
```

## MCP配置

在你的MCP客户端配置文件中添加:

**macOS/Linux:** `~/.config/claude/claude_desktop_config.json`
**Windows:** `%APPDATA%\Claude\claude_desktop_config.json`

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

**注意:** 请将路径修改为你实际的安装路径。配置完成后重启Claude Desktop即可使用。

## 测试

### 使用MCP Inspector测试(推荐)

```bash
npx @modelcontextprotocol/inspector node dist/index.js
```

这将打开一个Web界面,你可以交互式地测试所有工具。

### 直接启动服务器

```bash
npm start
```

## 数据说明

### 姓氏库
包含20个常见中文姓氏: 王、李、张、刘、陈、杨、赵、黄、周、吴、徐、孙、胡、朱、高、林、何、郭、马、罗

### 男性名字库
包含20个常见男性用字,涵盖刚毅、智慧、宏大等寓意

### 女性名字库
包含20个常见女性用字,涵盖柔美、智慧、高雅等寓意

### 中性名字库
包含10个男女通用字

### 五行系统
基于中国传统五行理论(金木水火土),根据出生日期计算年、月、日的五行属性,并提供五行平衡建议。

## 详细使用示例

查看 `EXAMPLES.md` 获取更多使用示例和实际应用场景,包括:
- 基础名字生成
- 结合五行的推荐
- 单字/双字名字
- 五行计算
- Claude Desktop配置方法

## 许可证

MIT
