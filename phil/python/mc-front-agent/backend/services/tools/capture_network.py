SCHEMA = {
    "type": "function",
    "function": {
        "name": "capture_network",
        "description": "按 URL 过滤补抓网络请求(更完整的 headers/body)。当前快照只存 200 字符,需更多时使用。",
        "parameters": {
            "type": "object",
            "properties": {
                "url_filter": {
                    "type": "string",
                    "description": "URL 子串匹配,空字符串表示不过滤",
                },
                "limit": {
                    "type": "integer",
                    "default": 10,
                    "description": "最多返回条数",
                },
            },
        },
    },
}
