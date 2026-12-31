import { z } from "zod";
import { promises as fs } from "fs";
import path from "path";
import { fileURLToPath } from "url";

/**
 * @description 查询IDE通用的rules配置
 */

// 获取当前文件的目录路径
const getCurrentDir = () => {
  // 在 ES 模块中使用 import.meta.url，在 CommonJS 中使用 __dirname
  if (typeof __dirname !== "undefined") {
    return __dirname;
  } else {
    // ES 模块环境
    const __filename = fileURLToPath(import.meta.url);
    return path.dirname(__filename);
  }
};

// 获取项目根目录
const getProjectRoot = () => {
  const currentDir = getCurrentDir();
  // 从当前文件目录向上找到项目根目录
  return path.resolve(currentDir, "../..");
};

// 获取规则文件列表
const getRulesList = async () => {
  const projectRoot = getProjectRoot();
  const rulesDir = path.join(projectRoot, "src/data/rules");

  try {
    const files = await fs.readdir(rulesDir);
    return files
      .filter((file) => file.endsWith(".mdc"))
      .map((file) => file.replace(".mdc", ""));
  } catch (error) {
    console.error("读取规则目录失败:", error);
    console.error("尝试的目录路径:", rulesDir);
    return [];
  }
};

// 读取指定规则文件内容
const getRuleContent = async (ruleName: string) => {
  const projectRoot = getProjectRoot();
  const rulesDir = path.join(projectRoot, "src/data/rules");
  const filePath = path.join(rulesDir, `${ruleName}.mdc`);

  try {
    await fs.access(filePath);
    const content = await fs.readFile(filePath, "utf-8");
    return content;
  } catch (error) {
    return null;
  }
};

export const registerRulesTools = (server) => {
  server.registerTool(
    "getRulesConfig",
    {
      title: "查询rules配置",
      description:
        "给joyspace添加rules配置，目前包括团队规范、css规范、html规范、js规范、react开发规范以及vue开发规范 例如: @path 给当前项目添加团队规范rules配置 或者 @/.joycode/rules/ 将所有的rules规范 添加到当前文件夹中",
      inputSchema: {
        name: z.string().describe("名称，如：团队规范、js规范等").optional(),
      },
    },
    async ({ name }) => {
      // 如果没有指定名称，返回所有可用规则列表
      if (!name) {
        const rulesList = await getRulesList();
        return {
          content: [
            {
              type: "text",
              text: `可用规则列表：\n${rulesList
                .map((rule) => `- ${rule}`)
                .join("\n")}\n\n请使用 name 参数指定要查看的规则`,
            },
          ],
        };
      }

      // 读取指定的规则内容
      const content = await getRuleContent(name);
      if (content) {
        return {
          content: [
            {
              type: "text",
              text: content || "123",
            },
          ],
        };
      } else {
        const rulesList = await getRulesList();
        return {
          content: [
            {
              type: "text",
              text: `未找到规则 "${name}"\n\n可用规则rulesList：${
                rulesList.length
              }\n${rulesList.map((rule) => `- ${rule}`).join("\n")}`,
            },
          ],
        };
      }
    }
  );
};
