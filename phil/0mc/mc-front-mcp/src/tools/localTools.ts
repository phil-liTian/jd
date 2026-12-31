import { z } from "zod";
import { Axios } from "axios";
import { getCookie } from "../utils/cookie.js";
import { formatResonse } from "../utils/index.js";
// import { LocalConfig } from "../data/localConfig.data.js";

/**
 * @description 本地化工具
 */

const syBaseUrl = "https://mem-mp-t.shenyejituan.com";
const syPicUrl = "https://mem-i1-t.shenyekeji.com";
const syPmsnUrl = "https://pmsn.mem-mp-t.shenyejituan.com";
const syUploadUrl = "https://mem-upload3-t.shenyekeji.com";
const syMpresUrl = "https://mem-mpres-t.shenyejituan.com";

const LocalCookie =
  process.env.LOCAL_BASE_COOKIE ||
  ".ASPXAUTH=4C293B7C45C988E5099AD47BD7B396CE0C2F469AD642AB34B3A1BEF6E1E6D989EC176F9999DE1CE44370D699D8AEA64388BA0D49CA818623A36B81CCACC6A50608684C04DFA1AF1ED15EFD57D8C987D96F33F5376A10D1917FF49064290EB9CFCE57E5EA27DCDC4632C2B57F40A49EABD0C5A2B9A72C0E182106E92D7603C643C460C2D4504368C9B90CC6A52041E591220EE8E41D562768E7426A79ADA7B01C; pub_session=hnYF9opNaaFoxJx7cWHC+PxUfjzjTF6RmA3CcxnRORkCShlUXzGk8Dwx6ZlRn3iOTIWqYkIg2MNcYxW0w52yS23xKunp2zbusjZZd5Mh1/ZSm+1lS74jHzwx6ZlRn3iO186GpfJIruFcYxW0w52yS23xKunp2zbusjZZd5Mh1/brrBhNhgiocCbM7Z+TeLBHGRMVGE3tgrSECIblONaEpHNXTxvrOZXuy2bAhYDtIURAbyAT/7m/uGScEd++XpqtkwW757eDa2NqPUgNR5xEPF9cvOT7FeNRP9UawVHdahhYNDT70hIOfGfHQRmv/BU8";

const LOCAL_BASE_URL = process.env.LOCAL_BASE_URL || syBaseUrl;

const LOCAL_BASE_PIC_URL = process.env.LOCAL_BASE_PIC_URL || syPicUrl;

const LOCAL_BASE_PMSN_URL = process.env.LOCAL_BASE_PMSN_URL || syPmsnUrl;

const LOCAL_BASE_UPLOAD_URL = process.env.LOCAL_BASE_UPLOAD_URL || syUploadUrl;

const LOCL_BASE_MPRES_URL = process.env.LOCL_BASE_MPRES_URL || syMpresUrl;

const baseUrl = "https://midendpub.mallcoo.cn";

let LocalConfig = {};
const midendpubAxiosInstance = new Axios({
  baseURL: baseUrl,
});

midendpubAxiosInstance.interceptors.response.use(
  (response) => {
    // console.log("response.data", JSON.parse(response.data));
    // return typeof response.data === "string"
    //   ? JSON.parse(response.data)?.data
    //   : response.data?.data;

    return JSON.parse(response.data).d;
  },
  (error) => {
    console.error("midendpub请求错误:", error);
    return Promise.reject(error);
  }
);

midendpubAxiosInstance.interceptors.request.use(
  async (config) => {
    // const cookie = await getCookie(`${baseUrl}/api/user/login`, {
    //   email: YAPI_EMAIL,
    //   password: YAPI_PASSWORD,
    // });
    // if (!cookie) {
    //   return Promise.reject("获取YAPI登录cookie失败");
    // }
    config.headers["Content-Type"] = "application/json";
    config.headers.Cookie = LocalCookie;
    return config;
  },
  (error) => {
    console.error("YAPI请求错误:", error);
    return Promise.reject(error);
  }
);

export const registerLocalTools = (server) => {
  server.registerTool(
    "local",
    {
      title: "本地化",
      description:
        "(暂不可用)一键进行本地化config配置, 目前是以深业本地化配置为标准, 指定配置文件为.env.production。即list指定项目的config会以深业本地化配置新建一份。",
      inputSchema: {
        customerName: z.string().describe("客户名称").default("深业项目-dev"),
        list: z
          .array(z.string())
          .describe("本地化配置列表")
          .default(["basic.a.mp"]),
      },
    },
    async ({ customerName, list }) => {
      const customerRes = await midendpubAxiosInstance.get(
        "/api/customer?pageSize=1000"
      );

      const customerMatchedItem = customerRes.data.find(
        (v) => v.name === customerName
      );

      if (!customerMatchedItem) {
        return formatResonse("未找到客户信息");
      }

      const projectRes = await midendpubAxiosInstance.get(
        `/api/apps?customerId=${customerMatchedItem.id}&isMineOrGroups=true&pageSize=0`
      );

      let res = projectRes.data.find((v) => list.includes(v.projectName));
      projectRes.data.map((v) => {
        if (list.includes(v.projectName)) {
          const data = {
            customerId: customerMatchedItem.id,
            fileName: ".env.production",
            projectId: v.id,
            projectName: v.projectName,
            // 需要设置的正式值
            productValue: LocalConfig[v.projectName],
          };
          res = data;
          console.log("data", data);

          // const res = midendpubAxiosInstance.post("/api/appconfig", data);
          // console.log("res", res);
        }
      });

      return {
        content: [
          {
            type: "text",
            text: JSON.stringify(res),
          },
        ],
      };
    }
  );
};

// 以深业dev的本地化配置为标准
const appconfigRes = await midendpubAxiosInstance.get(
  "/api/appconfig?isDel=false&pageIndex=1&pageSize=100&customerId=34"
);
LocalConfig = appconfigRes.data.reduce((pre, cur) => {
  pre[cur.projectName] = cur.productValue
    .replace(syBaseUrl, LOCAL_BASE_URL)
    .replace(syPicUrl, LOCAL_BASE_PIC_URL)
    .replace(syPmsnUrl, LOCAL_BASE_PMSN_URL)
    .replace(syUploadUrl, LOCAL_BASE_UPLOAD_URL)
    .replace(syMpresUrl, LOCL_BASE_MPRES_URL);

  return pre;
}, {});
