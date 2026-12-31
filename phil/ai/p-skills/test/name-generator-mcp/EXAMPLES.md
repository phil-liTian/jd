# Chinese Name Generator MCP Server - 使用示例

## 安装和启动

1. 安装依赖:
```bash
cd name-generator-mcp
npm install
```

2. 构建项目:
```bash
npm run build
```

3. 使用MCP Inspector测试:
```bash
npx @modelcontextprotocol/inspector node dist/index.js
```

## 工具使用示例

### 1. 生成男性名字(基础)

**请求:**
```json
{
  "name": "generate_chinese_name",
  "arguments": {
    "gender": "male",
    "count": 5
  }
}
```

**响应示例:**
```json
{
  "success": true,
  "names": [
    {
      "name": "王伟",
      "surname": "王",
      "given_name": "伟",
      "pinyin": "wáng wěi",
      "meaning": "王(王权,统治者) 伟(伟大,壮丽)"
    },
    {
      "name": "王强",
      "surname": "王",
      "given_name": "强",
      "pinyin": "wáng qiáng",
      "meaning": "王(王权,统治者) 强(坚强,强大)"
    }
  ],
  "metadata": {
    "gender": "male",
    "surname": "王",
    "name_length": 2
  }
}
```

### 2. 生成女性名字(指定姓氏和出生日期)

**请求:**
```json
{
  "name": "generate_chinese_name",
  "arguments": {
    "gender": "female",
    "surname": "张",
    "birth_date": "2026-01-06",
    "count": 3
  }
}
```

**响应示例:**
```json
{
  "success": true,
  "names": [
    {
      "name": "张婷",
      "surname": "张",
      "given_name": "婷",
      "pinyin": "zhāng tíng",
      "meaning": "张(张开,舒展) 婷(亭亭玉立,美好)",
      "recommended_elements": ["金", "土"],
      "elements_balance": {
        "金": 0,
        "木": 1,
        "水": 2,
        "火": 1,
        "土": 0
      }
    }
  ],
  "metadata": {
    "gender": "female",
    "surname": "张",
    "birth_date": "2026-01-06",
    "name_length": 2,
    "five_elements": {
      "year": "乙巳(火)",
      "month": "巳(火)",
      "day": "6(土)",
      "balance": { "金": 0, "木": 1, "水": 2, "火": 2, "土": 0 },
      "missing_elements": ["金", "土"],
      "dominant_element": "火"
    }
  }
}
```

### 3. 生成单字名字

**请求:**
```json
{
  "name": "generate_chinese_name",
  "arguments": {
    "gender": "any",
    "name_length": 1,
    "count": 5
  }
}
```

**响应示例:**
```json
{
  "success": true,
  "names": [
    {
      "name": "王伟",
      "surname": "王",
      "given_name": "伟",
      "pinyin": "wáng wěi",
      "meaning": "王(王权,统治者) 伟(伟大,壮丽)"
    },
    {
      "name": "王婷",
      "surname": "王",
      "given_name": "婷",
      "pinyin": "wáng tíng",
      "meaning": "王(王权,统治者) 婷(亭亭玉立,美好)"
    }
  ],
  "metadata": {
    "gender": "any",
    "surname": "王",
    "name_length": 1
  }
}
```

### 4. 不包含拼音和字义

**请求:**
```json
{
  "name": "generate_chinese_name",
  "arguments": {
    "gender": "male",
    "surname": "李",
    "include_pinyin": false,
    "include_meaning": false,
    "count": 3
  }
}
```

**响应示例:**
```json
{
  "success": true,
  "names": [
    {
      "name": "李伟",
      "surname": "李",
      "given_name": "伟"
    },
    {
      "name": "李强",
      "surname": "李",
      "given_name": "强"
    }
  ],
  "metadata": {
    "gender": "male",
    "surname": "李",
    "name_length": 2
  }
}
```

### 5. 获取五行信息

**请求:**
```json
{
  "name": "get_five_elements",
  "arguments": {
    "birth_date": "2026-01-06"
  }
}
```

**响应示例:**
```json
{
  "success": true,
  "birth_date": "2026-01-06",
  "elements": {
    "year": "乙巳(火)",
    "month": "巳(火)",
    "day": "6(土)",
    "balance": {
      "金": 0,
      "木": 1,
      "水": 2,
      "火": 2,
      "土": 0
    },
    "missing_elements": ["金", "土"],
    "dominant_element": "火"
  },
  "recommendations": [
    "缺失的五行元素: 金, 土, 建议在名字中补充这些元素以保持五行平衡",
    "金元素推荐字: 金, 鑫, 锐 等",
    "土元素推荐字: 土, 坤, 坚 等"
  ]
}
```

## 在Claude Desktop中配置

在 `~/.config/claude/claude_desktop_config.json` (macOS/Linux) 或
`%APPDATA%\Claude\claude_desktop_config.json` (Windows) 中添加:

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

重启Claude Desktop后,你就可以在对话中使用中文名字生成功能了。

## 使用场景示例

### 场景1: 为新生儿取名

**用户:** 我生了个男宝宝,姓陈,2026年1月6日出生,帮我取几个好名字

**AI响应:** (调用generate_chinese_name工具)让我为您推荐几个名字...

### 场景2: 小说人物命名

**用户:** 我需要为一个小说角色取名,女性,中性名字就可以,姓林

**AI响应:** (调用generate_chinese_name工具, gender: "any")...

### 场景3: 了解五行配置

**用户:** 我想知道2026年1月6日出生的人五行缺什么

**AI响应:** (调用get_five_elements工具)根据五行推算...
