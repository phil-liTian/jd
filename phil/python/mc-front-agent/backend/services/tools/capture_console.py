SCHEMA = {
    "type": "function",
    "function": {
        "name": "capture_console",
        "description": "抓取页面 console 日志。当诊断涉及 JS 报错、白屏、渲染异常时使用。",
        "parameters": {
            "type": "object",
            "properties": {
                "level": {
                    "type": "string",
                    "enum": ["error", "warn", "all"],
                    "default": "error",
                    "description": "日志级别过滤",
                },
                "limit": {
                    "type": "integer",
                    "default": 50,
                    "description": "最多返回条数",
                },
            },
        },
    },
}
