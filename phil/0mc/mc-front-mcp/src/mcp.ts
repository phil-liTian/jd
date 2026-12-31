/*
 * @Author: phil
 * @Date: 2025-11-05 20:29:31
 */
import { McpServer } from "@modelcontextprotocol/sdk/server/mcp.js";
import { registerWxAppTool } from "./tools/getWxAppInfo.js";
import { registerH5Tools } from "./tools/getH5Info.js";
import { registerYapiTools } from "./tools/getYapiInfo.js";
import { registerLocalTools } from "./tools/localTools.js";
import { registerRulesTools } from "./tools/getRulesConfig.js";
import { registerSiteIdTools } from "./tools/getSiteIdData.js";
import { registerMFTools } from "./tools/getMFConfig.js";
import { registerCrmTools } from "./tools/getSwaggerInfo.js";

const server = new McpServer({
  name: "mc-front-mcp",
  version: "0.0.2",
});

// 处理AI规范
registerRulesTools(server);
// 微信小程序app信息
registerWxAppTool(server);
// H5应用页面信息
registerH5Tools(server);
// 处理yapi接口信息
registerYapiTools(server);
// 处理本地化相关功能
registerLocalTools(server);
// 获取站点和siteId的对应关系
registerSiteIdTools(server);
// 处理MF组件配置信息
registerMFTools(server);
// 处理元数据接口 默认放到swagger上面的
registerCrmTools(server);

export { server };
