@/api-catalog2.md 中

修复1:
全部表格中，后端CT要求 json必须，如果前端是默认的，需要统一修复，可参考现有的方式

修复2:

一、res.Code 型接口
顶层直接包含 Code、Data、Message 字段。
⚠️ 注：mp-host 接口实际均返回 {m,d,e}，前端读 res.Code 字段存在结构不匹配风险；- 请修复
/api/ 前缀接口属于 api-host，响应确为 {Code,Data,Message}。- 不用修复，请跳过

二、res.d.Code / res.d.Data / res.d.Message 型接口 响应结构为 { d: { Code, Data, Message } }。
⚠️ 注：mp-host 接口实际均返回 {m,d,e}，前端读 res.d.Code 路径与后端 m 字段不匹配。 - 请修复需要修复的


注意：
1.代码中有一些是我自己已经修复过了，已修复的不用再修复，但是修复状态还是要记录一下
2.请批量修复上面的问题，修复完成后，在@/api-catalog2.md 每一项后面增加2列，用于：标记CT是否修复， 返回格式是否修复，默认不用修复的两项都标记为 - 
