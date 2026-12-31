import { z } from "zod";
import { Axios } from "axios";
import { formatCookies, getCookie } from "../utils/cookie.js";

/**
 * @description 根据yapi创建接口
 */

const YAPI_EMAIL = process.env.YAPI_EMAIL || "litian.phil@jd.com";
const YAPI_PASSWORD = process.env.YAPI_PASSWORD || "lt9611231";

const baseUrl = "https://yapi.mallcoo.cn";
const yapiAxiosInstance = new Axios({
  baseURL: baseUrl,
});

yapiAxiosInstance.interceptors.response.use(
  (response) => {
    // console.log("response.data", JSON.parse(response.data));
    // return typeof response.data === "string"
    //   ? JSON.parse(response.data)?.data
    //   : response.data?.data;

    return JSON.parse(response.data).data;
  },
  (error) => {
    console.error("YAPI请求错误:", error);
    return Promise.reject(error);
  }
);

yapiAxiosInstance.interceptors.request.use(
  async (config) => {
    const cookie = await getCookie(`${baseUrl}/api/user/login`, {
      email: YAPI_EMAIL,
      password: YAPI_PASSWORD,
    });
    if (!cookie) {
      return Promise.reject("获取YAPI登录cookie失败");
    }
    config.headers["Content-Type"] = "application/json";
    config.headers.Cookie = formatCookies(cookie);
    return config;
  },
  (error) => {
    console.error("YAPI请求错误:", error);
    return Promise.reject(error);
  }
);

export function registerYapiTools(server) {
  server.registerTool(
    "getYapiInfo",
    {
      title: "getYapiInfo",
      description:
        "获取yapi接口的相关信息，包括：接口名称、接口url、接口备注等, 例如：获取yapi接口数据 分组名称是交投项目，项目名称是hbci-service-api，接口名称是All。使用场景说明：比如想在hbci文件夹中创建接口,规则类似user文件夹中的内容,可以这么说：@/src/api/hbci.ts 获取yapi接口数据 分组名称是交投项目，项目名称是hbci-service-api，接口名称是All 然后根据user.ts中规则 创建接口",
      inputSchema: {
        group_name: z.string().describe("yapi分组名称").default("交投项目"),
        project_name: z
          .string()
          .describe("yapi项目名称")
          .default("hbci-service-api"),
        type: z
          .string()
          .describe("yapi接口名称或者输入all查询当前项目的全部接口")
          .default("All"),
      },
    },
    async ({ group_name, project_name, type }) => {
      try {
        // 登录获取token
        // const loginRes = await axios.post(`${baseUrl}/api/user/login`, {
        //   email: "litian.phil@jd.com",
        //   password: "lt961123",
        // });

        // 获取组的信息
        const groupList = (await yapiAxiosInstance.get(
          `/api/group/list`
        )) as any;
        if (!groupList) {
          return {
            content: [
              {
                type: "text",
                text: "获取YAPI分组信息失败, 请检查账号、密码是否正确",
              },
            ],
          };
        }

        const matchedGroupItem = (groupList || [])?.find(
          (item) => item.group_name === group_name
        );
        if (!matchedGroupItem) {
          return {
            content: [
              {
                type: "text",
                text: `未找到yapi分组名称为${group_name}的分组`,
              },
            ],
          };
        }
        // 项目列表
        const { list } = (await yapiAxiosInstance.get(
          `/api/project/list?group_id=${matchedGroupItem?._id}&page=1&limit=10`
        )) as any;

        const matchedProjectItem = (list || []).find(
          (v) => v.name === project_name
        );
        const { list: interfaceList } = (await yapiAxiosInstance.get(
          `/api/interface/list?project_id=${matchedProjectItem?._id}&page=1&limit=100`
        )) as any;

        if (type === "All") {
          return {
            content: [
              {
                type: "text",
                text: JSON.stringify(interfaceList || "暂无数据"),
              },
            ],
          };
        }
        const _item = (interfaceList || []).find((v) => v.title === type);

        return {
          content: [
            {
              type: "text",
              text: JSON.stringify(_item || "暂无数据"),
            },
          ],
        };
      } catch (error) {
        console.error("获取YAPI信息失败:", error);
        if (JSON.stringify(error).indexOf("SyntaxError") !== -1) return;
        return {
          content: [
            {
              type: "text",
              text: "获取YAPI信息失败, 请检查账号、密码是否正确",
            },
          ],
        };
      }
    }
  );
}




const groupList = yapiAxiosInstance.get(
  `/api/group/list`
).then((res) => {
  console.log(res);
});