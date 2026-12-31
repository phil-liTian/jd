/*
 * @Author: phil
 * @Date: 2025-11-05 20:33:20
 */
import { z } from "zod";
import { app } from "../data/wxAppConfig.data.js";

/**
 * @description 获取小程序的app相关信息, 比如extjson 和 模板id
 */

export function registerWxAppTool(server) {
  server.registerTool(
    "getWxAppInfo",
    {
      title: "getWxAppInfo",
      description:
        "用来获取各个定制小程序的相关信息, 比如extjson、templateAppId, 目前支持交投、联投、招商、测试10008、生产10008; 可以查询各个环境中的模板appId的信息。例如：查询生产10008的extjson数据",
      inputSchema: {
        name: z
          .string()
          .describe(
            "本地化小程序的名称, 比如交投、联投、招商、测试10008、生产10008"
          ),
        type: z
          .string()
          .describe("想要获取的小程序信息, 比如extjson、templateAppId"),
      },
    },
    ({ name, type }) => {
      return {
        content: [
          {
            type: "text",
            text: JSON.stringify(app[name]?.[type] || "暂无数据"),
          },
        ],
      };
    }
  );
}
