```json
{
  "mcpServers": {
    "mc-front-mcp": {
      "autoApprove": [],
      "disabled": false,
      "timeout": 180,
      "command": "npx",
      "args": ["mc-front-mcp"],
      "env": {
        "YAPI_EMAIL": "litian.phil@jd.com",
        "YAPI_PASSWORD": "lt961123",
        "LOCAL_BASE_COOKIE": "本地化项目 cookie",
        "LOCAL_BASE_URL": "https://mem-mp-t.shenyejituan.com",
        "LOCAL_BASE_PIC_URL": "https://mem-i1-t.shenyekeji.com",
        "LOCAL_BASE_PMSN_URL": "https://pmsn.mem-mp-t.shenyejituan.com",
        "LOCAL_BASE_UPLOAD_URL": "https://mem-upload3-t.shenyekeji.com",
        "LOCL_BASE_MPRES_URL": "https://mem-mpres-t.shenyejituan.com"
      },
      "type": "stdio",
      "transportType": "stdio"
    }
  }
}
```

1. 使用 npx @modelcontextprotocol/inspector 打开可视化窗口
