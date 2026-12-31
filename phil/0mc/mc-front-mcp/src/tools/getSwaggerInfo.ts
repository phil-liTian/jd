/*
 * @Author: phil
 * @Date: 2025-12-23 10:15:03
 */
import { Axios } from "axios";
import { z } from "zod";
import { formatCookies, getCookie } from "../utils/cookie.js";
const YAPI_EMAIL = process.env.YAPI_EMAIL || "mc_xjy610266";
const YAPI_PASSWORD = process.env.YAPI_PASSWORD || "cooCOO20230807!";

const baseUrl = "https://paascrm.mallcoo.cn";
const crmAxiosInstance = new Axios({
  baseURL: baseUrl,
});

crmAxiosInstance.interceptors.response.use(
  (response) => {
    // console.log("response.data", JSON.parse(response.data));
    // return typeof response.data === "string"
    //   ? JSON.parse(response.data)?.data
    //   : response.data?.data;

    return JSON.parse(response.data);
  },
  (error) => {
    console.error("YAPI请求错误:", error);
    return Promise.reject(error);
  }
);

crmAxiosInstance.interceptors.request.use(
  async (config) => {
    const cookie = await getCookie(`${baseUrl}/api/passport/home/login`, {
      email: YAPI_EMAIL,
      password: YAPI_PASSWORD,
    });
    if (!cookie) {
      return Promise.reject("获取YAPI登录cookie失败");
    }
    config.headers["Content-Type"] = "application/json";
    //  || formatCookies(cookie)
    config.headers.Cookie = "mp_session=7CE685CE42EBBF8297262B42E5DBCA1640FB6D4E4594449026294F2481CEEE194DE64681C6E94278653D30772B2880DFA8B466FB74F79383";
    
    return config;
  },
  (error) => {
    console.error("crm请求错误:", error);
    return Promise.reject(error);
  }
);

export function registerCrmTools(server) {
  server.registerTool(
    "getpasscrmInfo",
    {
      title: "getpasscrmInfo",
      description:
        "获取crm元数据接口信息, 比如 创建元数据接口 接口标签是角色管理V2, 并且根据返回的properties给当前入参增加ts类型",
      inputSchema: {
        tagstr: z.string().describe("接口标签").default("角色管理V2"),
        method: z.string().describe("请求方式").default("post"),
        type: z
          .string()
          .describe("yapi接口名称或者输入all查询当前项目的全部接口")
          .default("All"),
      },
    },
    async ({ tagstr, method }) => {
      try {
        const res: any = await crmAxiosInstance.get("/api/pmsn/v3/api-docs");

        if (res?.paths) {
          let result: any = [];
          // const paths = Object.keys(res.paths);
          for (const path in res.paths) {
            const interfaceInfo = res.paths[path][method];
            if (interfaceInfo?.tags.some((v) => tagstr.includes(v))) {
              const $ref =
                interfaceInfo.requestBody?.content["application/json"]?.schema
                  ?.$ref;

              let properties: any = {};
              if ($ref) {
                let componentName = $ref.replace("#/components/schemas/", "");

                const component = res.components.schemas[componentName];
                properties = component.properties || {};
              }

              result.push({
                // ...interfaceInfo,
                // ...(properties || {}),
                properties,
                path,
              });
            }
          }

          return {
            content: [
              {
                type: "text",
                text: JSON.stringify(result),
              },
            ],
          };
        } else {
          return {
            content: [
              {
                type: "text",
                text: "未找到接口信息",
              },
            ],
          };
        }
      } catch (error) {
        return {
          content: [
            {
              type: "text",
              text: `请求出错了 ${JSON.stringify(error)}`,
            },
          ],
        };
      }
    }
  );
}

async function get() {
  const res: any = await crmAxiosInstance.get("/api/pmsn/v3/api-docs");
  console.log('res', res);
  
  if (res?.paths) {
    let result: any = [];
    // const paths = Object.keys(res.paths);
    for (const path in res.paths) {
      const interfaceInfo = res.paths[path]["post"];
      if (interfaceInfo?.tags.some((v) => "角色管理V2".includes(v))) {
        console.log(
          "interfaceInfo.requestBody",
          path,
          interfaceInfo.requestBody
        );

        const $ref =
          interfaceInfo.requestBody?.content["application/json"]?.schema?.$ref;

        let properties: any = {};
        if ($ref) {
          let componentName = $ref.replace("#/components/schemas/", "");
          const component = res.components.schemas[componentName];
          properties = component.properties;
        }

        console.log("interfaceInfo", interfaceInfo, properties, path);

        result.push({
          ...interfaceInfo,
          ...(properties || {}),
          path,
        });
      }
    }
  }
}

// get();