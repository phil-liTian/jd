SCHEMA = {
    "type": "function",
    "function": {
        "name": "read_dom",
        "description": "读取页面 DOM 片段。当涉及样式错乱、结构问题时使用。",
        "parameters": {
            "type": "object",
            "properties": {
                "selector": {
                    "type": "string",
                    "default": "body",
                    "description": "CSS 选择器",
                },
                "limit": {
                    "type": "integer",
                    "default": 5000,
                    "description": "返回 HTML 最大字符数",
                },
            },
        },
    },
}
