付款中心

---

``` 任务1
1.读取源文件：
- .net/mallcoo.transfer.net/Mallcoo.Transfer.MP/Mallcoo.Transfer.MP.WebSite/
    - Views/Account/List.cshtml 
    - Views/Account/ListView.cshtml

2.读取参考文件：
- layout部分以及基础url参数部分获取参考：@/prompts/base.md
- njk语法转换规则参考：@/prompts/syntax-examples.md
- List和ListView关系：@/prompts/page2.md
- 转换后输出风格（请严格参照）：@/src/Account/AccountList.njk

3.识别并读取页面用到的枚举定义：
- Enum枚举目录：@/.net/mallcoo.transfer.net/Mallcoo.Transfer.Shared/Mallcoo.Transfer.Enum
- 没有查询到的枚举使用mock, 备注 [TODO: $ajax MOCK]

4.转换为 nunjucks 模板

5.验证转换结果 **功能1:1还原*

```

---

```任务2
1.读取源文件：
- .net/mallcoo.transfer.net/Mallcoo.Transfer.MP/Mallcoo.Transfer.MP.WebSite/
    - Views/Account/Edit.cshtml

2.读取参考文件：
- layout部分以及基础url参数部分获取参考：@/prompts/base.md
- njk语法转换规则参考：@/prompts/syntax-examples.md
- 转换后输出风格（请严格参照）：@/src/Account/AccountList.njk

3.识别并读取页面用到的枚举定义：
- Enum枚举目录：@/.net/mallcoo.transfer.net/Mallcoo.Transfer.Shared/Mallcoo.Transfer.Enum
- 没有查询到的枚举使用mock, 备注 [TODO: $ajax MOCK]

4.转换为 nunjucks 模板

5.验证转换结果 **功能1:1还原**
```

---
```任务3
1.读取源文件：
- .net/mallcoo.transfer.net/Mallcoo.Transfer.MP/Mallcoo.Transfer.MP.WebSite/
    - /Views/Export/TransferExportList.cshtml

2.读取参考文件：
- layout部分以及基础url参数部分获取参考：@/prompts/base.md
- njk语法转换规则参考：@/prompts/syntax-examples.md
- 转换后输出风格（请严格参照）：@/src/Account/AccountList.njk

3.识别并读取页面用到的枚举定义：
- Enum枚举目录：@/.net/mallcoo.transfer.net/Mallcoo.Transfer.Shared/Mallcoo.Transfer.Enum
- 没有查询到的枚举使用mock, 备注 [TODO: $ajax MOCK]

4.转换为 nunjucks 模板

5.验证转换结果 **功能1:1还原**
```

---
```任务4
1.读取源文件：
- .net/mallcoo.transfer.net/Mallcoo.Transfer.MP/Mallcoo.Transfer.MP.WebSite/
    - /Views/Order/TransferOrderList.cshtml

2。读取参考文件：
- layout部分以及基础url参数部分获取参考：@/prompts/base.md
- njk语法转换规则参考：@/prompts/syntax-examples.md
- 转换后输出风格（请严格参照）：@/src/Account/AccountList.njk

3.分析源文件中使用的枚举类型，读取相关枚举定义：
- Enum枚举目录：@/.net/mallcoo.transfer.net/Mallcoo.Transfer.Shared/Mallcoo.Transfer.Enum
- 没有查询到的枚举使用mock, 备注 [TODO: $ajax MOCK]

4.转换为 nunjucks 模板

5.验证转换结果 **功能1:1还原**
```

---
```任务5
1.读取源文件：
- .net/mallcoo.transfer.net/Mallcoo.Transfer.MP/Mallcoo.Transfer.MP.WebSite/
    - /Views/Order/WithdrawOrderList.cshtml

2.读取参考文件：
- layout部分以及基础url参数部分获取参考：@/prompts/base.md
- njk语法转换规则参考：@/prompts/syntax-examples.md
- 转换后输出风格参考：@/src/Account/AccountList.njk

3.识别并读取页面用到的枚举定义：
- Enum枚举目录：@/.net/mallcoo.transfer.net/Mallcoo.Transfer.Shared/Mallcoo.Transfer.Enum
- 没有查询到的枚举使用mock, 备注 [TODO: $ajax MOCK]

4.转换为 nunjucks 模板

5.验证转换结果 **功能1:1还原**
```
