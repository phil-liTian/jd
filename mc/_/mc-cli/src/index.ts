/*
 * @Author: phil
 * @Date: 2025-12-01 21:04:38
 */
import mri from "mri";
import colors from "picocolors";
import path from "node:path";
import fs from "node:fs";
import * as prompts from "@clack/prompts";
import {
  copy,
  formatTargetDir,
  install,
  pkgFromUserAgent,
  renameFiles,
  start,
} from "./utils.ts";
import { fileURLToPath } from "node:url";

const { yellow, green } = colors;

const argv = mri(process.argv.slice(2), {
  boolean: ["help"],
  alias: { h: "help", t: "template", i: "immediate" },
});

type ColorFunc = (str: string | number) => string;
type Framework = {
  name: string;
  color: ColorFunc;
  code: string;
};

const FRAMEWORKS: Framework[] = [
  {
    name: "crm元数据模板",
    code: "crm",
    color: yellow,
  },
  {
    name: "mp后台vue3通用模板",
    color: green,
    code: "mp",
  },
];

const helpMessage = `
  用来创建一个vue3的模板项目

  可用选项:
  -t, -template 可快速指定模板 crm | mp
  -i, -immediate 是否立即运行
  -h, -help 帮助信息
  
  目前可用模板:
  ${yellow("crm元数据模板")}
  ${green("mp后台vue3通用模板")}
`;

const TEMPLATES = FRAMEWORKS.map((v) => v.code);

const cwd = process.cwd();

const defaultTargetDir = "mc-demo";

const cancel = () => prompts.cancel("操作已取消～");
const pkgInfo = pkgFromUserAgent(process.env.npm_config_user_agent);

async function init() {
  const argTemplate = argv.template;
  const argImmediate = argv.immediate;
  const help = argv.help;
  const argTargetDir = argv._[0]
    ? formatTargetDir(String(argv._[0]))
    : undefined;

  if (help) {
    console.log(helpMessage);
    return Promise.reject();
  }

  let targetDir = argTargetDir;

  if (!targetDir) {
    // 创建项目名称
    const projectName = await prompts.text({
      message: "项目名称",
      defaultValue: defaultTargetDir,
      placeholder: defaultTargetDir,
      validate: (value) => {
        return value.length === 0 || formatTargetDir(value).length > 0
          ? undefined
          : "Invalid project name";
      },
    });

    if (prompts.isCancel(projectName)) return cancel();
    targetDir = formatTargetDir(projectName);
  }

  let packageName = path.basename(path.resolve(targetDir));

  let template = argTemplate;
  let hasInvalidArgTemplate = false;
  if (template && !TEMPLATES.includes(template)) {
    template = undefined;
    hasInvalidArgTemplate = true;
  }

  if (!template) {
    const frameWork = await prompts.select({
      message: hasInvalidArgTemplate
        ? "你选择的模板无效, 请重新选择:"
        : "选择一个模板:",
      options: FRAMEWORKS.map((framework) => {
        const frameworkColor = framework.color;
        return {
          label: frameworkColor(framework.name),
          value: framework.code,
        };
      }),
    });

    if (prompts.isCancel(frameWork)) cancel();

    template = frameWork;
  }

  let appDirector: string | undefined;
  let siteIds: number[] | undefined;
  if (template === "mp") {
    const directorResult = await prompts.text({
      message: "目录代理路径",
      defaultValue: "/a/demo",
      placeholder: "/a/demo",
    });
    if (prompts.isCancel(directorResult)) return cancel();
    appDirector = directorResult || "/a/demo";

    const siteIdsResult = await prompts.text({
      message: "站点 ID 列表（多个用英文逗号分隔）",
      defaultValue: "1,2",
      placeholder: "1,2",
      validate: (value) => {
        const ids = value.split(",").map((v) => v.trim());
        return ids.every((id) => /^\d+$/.test(id))
          ? undefined
          : "请输入有效的数字 ID，多个用英文逗号分隔";
      },
    });
    if (prompts.isCancel(siteIdsResult)) return cancel();
    siteIds = (siteIdsResult || "1,2")
      .split(",")
      .map((v) => Number(v.trim()));
  }

  let immediate = argImmediate;
  const pkgManager = pkgInfo ? pkgInfo.name : "npm";
  if (immediate === undefined) {
    const immediateResult = await prompts.confirm({
      message: `现在使用${pkgManager}运行?`,
    });
    if (prompts.isCancel(immediateResult)) return cancel();
    immediate = immediateResult;
  }

  const root = path.join(cwd, targetDir);

  fs.mkdirSync(root, { recursive: true });
  prompts.log.step(`模板下载中 ${root}...`);
  const templateDir = path.resolve(
    fileURLToPath(import.meta.url),
    "../..",
    `template-${template}`
  );

  const write = (file: string, content?: string) => {
    const targetPath = path.join(root, renameFiles[file] ?? file);
    if (content) {
      fs.writeFileSync(targetPath, content);
    } else if (file === "index.html") {
      const templatePath = path.join(templateDir, file);
      const templateContent = fs.readFileSync(templatePath, "utf-8");
      const updatedContent = templateContent.replace(
        /<title>.*?<\/title>/,
        `<title>${packageName}</title>`
      );
      fs.writeFileSync(targetPath, updatedContent);
    } else {
      copy(path.join(templateDir, file), targetPath);
    }
  };

  const files = fs.readdirSync(templateDir);
  for (const file of files.filter((f) => f !== "package.json")) {
    write(file);
  }

  // mp 模板：替换 constant/index.ts 中的 appDirector 和 siteIds
  if (template === "mp" && (appDirector || siteIds)) {
    const constantPath = path.join(root, "src/utils/constant/index.ts");
    if (fs.existsSync(constantPath)) {
      let content = fs.readFileSync(constantPath, "utf-8");
      if (appDirector) {
        content = content.replace(
          /export const appDirector = '.*?';/,
          `export const appDirector = '${appDirector}';`
        );
      }
      if (siteIds) {
        content = content.replace(
          /export const siteIds: number\[\] = \[.*?\];/,
          `export const siteIds: number[] = [${siteIds.join(", ")}];`
        );
      }
      fs.writeFileSync(constantPath, content);
    }
  }

  const pkg = JSON.parse(
    fs.readFileSync(path.join(templateDir, `package.json`), "utf-8")
  );

  pkg.name = packageName;

  write("package.json", JSON.stringify(pkg, null, 2) + "\n");

  if (immediate) {
    install(root, pkgManager);
    start(root, pkgManager);
  }
}

init().catch((err) => err && console.log(err));
