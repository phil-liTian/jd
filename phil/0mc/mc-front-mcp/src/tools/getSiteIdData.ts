/*
 * @Author: phil
 * @Date: 2025-11-17 10:59:37
 */
import { siteIdMap } from "../data/siteIdMap.js";
import { z } from "zod";

/**
 * @description 查询站点对应的siteId信息
 */

export const registerSiteIdTools = (server) => {
  server.registerTool(
    "getSiteIdData",
    {
      title: "getSiteIdData",
      description: `获取站点信息，通过站点名称获取站点id, 支持的名字有: ${siteIdMap
        .map((v) => v.Name)
        .join("、")} 例如：查询所有站点的id`,
      inputSchema: {
        names: z.array(z.string()).describe("站点名称").default(["MP标准版"]),
      },
    },
    async ({ names }) => {
      if (names === "全部") {
        return {
          content: [
            {
              type: "text",
              text: JSON.stringify(
                siteIdMap.map((v) => ({ name: v.Name, siteId: v._id }))
              ),
            },
          ],
        };
      }

      const siteIdList = siteIdMap.filter((v) => names.includes(v.Name)) || [];
      // console.log("siteIdList", siteIdList);

      return {
        content: [
          {
            type: "text",
            text: JSON.stringify(
              siteIdList.map((v) => ({ name: v.Name, siteId: v._id }))
            ),
          },
        ],
      };
    }
  );
};

const siteIdList = siteIdMap.filter((v) => ["MP标准版"].includes(v.Name));
console.log("siteIdList", siteIdList);
