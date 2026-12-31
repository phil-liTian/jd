/*
 * @Author: phil
 * @Date: 2025-11-06 20:58:08
 */
import { z } from "zod";
import { h5DataList } from "../data/h5.data.js";

/**
 * @description 查询h5相关链接信息
 */
export function registerH5Tools(server) {
  server.registerTool(
    "getH5Info",
    {
      title: "getH5Info",
      description: `获取多端项目的链接相关信息, 包括：${h5DataList
        .map((v) => v.name)
        .join("、")}；例如：查询多端项目的优惠列表的url`,
      inputSchema: {
        name: z.string(),
      },
    },
    async ({ name }) => {
      const h5Info = h5DataList.find((item) => item.name === name);

      return {
        content: [
          {
            type: "text",
            text: JSON.stringify(h5Info?.url || "未找到该h5链接"),
          },
        ],
      };
    }
  );
}
