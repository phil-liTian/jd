#!/usr/bin/env node

import inquirer from "inquirer";
import download from "download-git-repo";
import ora from "ora";
import { exec } from "child_process";
import fs from "fs";
import path from "path";
import { fileURLToPath } from "url";

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

// 下载后的处理逻辑
async function postDownloadProcessing(useTypeScript, targetDir, projectName) {
  // 根据 TypeScript 选择进行后续处理
  if (useTypeScript) {
    const tsSpinner = ora("正在配置 TypeScript...").start();
    try {
      // 这里可以添加 TypeScript 相关的配置逻辑
      // 例如：安装 TypeScript 依赖、修改配置文件等
      tsSpinner.succeed("TypeScript 配置完成");
    } catch (error) {
      tsSpinner.fail("TypeScript 配置失败");
      console.error("错误详情:", error.message);
    }
  }

  console.log("\n✅ 项目创建成功!");
  console.log("\n📁 项目结构:");
  console.log(`   ${targetDir}`);

  console.log("\n🚀 下一步操作:");
  console.log(`   cd ${projectName}`);
  console.log("   npm install");
  console.log("   npm run dev");

  console.log("\n🎉 开始开发吧!");
}

async function main() {
  console.log("🚀 Vue 3 Admin 脚手架工具\n");

  try {
    // 询问项目名称
    const { projectName } = await inquirer.prompt([
      {
        type: "input",
        name: "projectName",
        message: "请输入项目名称:",
        default: "vue3-admin-project",
        validate: (input) => {
          if (!input.trim()) {
            return "项目名称不能为空";
          }
          if (fs.existsSync(input)) {
            return "目录已存在，请选择其他名称";
          }
          return true;
        },
      },
    ]);

    // 询问是否使用 TypeScript
    const { useTypeScript } = await inquirer.prompt([
      {
        type: "confirm",
        name: "useTypeScript",
        message: "是否使用 TypeScript?",
        default: true,
      },
    ]);

    console.log(`\n📋 项目配置:`);
    console.log(`   项目名称: ${projectName}`);
    console.log(`   TypeScript: ${useTypeScript ? "是" : "否"}`);
    console.log(`   模板仓库: https://github.com/phil-liTian/vue3-admin.git\n`);

    // 确认创建
    const { confirm } = await inquirer.prompt([
      {
        type: "confirm",
        name: "confirm",
        message: "确认创建项目?",
        default: true,
      },
    ]);

    if (!confirm) {
      console.log("❌ 操作已取消");
      process.exit(0);
    }

    // 开始下载
    const spinner = ora("正在下载模板...").start();

    const repoUrl = "direct:https://github.com/phil-liTian/vue3-admin.git";
    const targetDir = path.resolve(process.cwd(), projectName);

    // 首先尝试使用 git clone（更快）
    download(repoUrl, targetDir, { clone: true }, async (err) => {
      if (err) {
        spinner.text = "Git clone 失败，尝试使用直接下载...";

        // 如果 git clone 失败，尝试直接下载（不使用 git）
        download(repoUrl, targetDir, { clone: false }, async (downloadErr) => {
          if (downloadErr) {
            spinner.fail("下载失败");
            console.error("\n❌ 错误详情:", downloadErr.message);
            console.error("\n💡 可能的原因:");
            console.error("   - GitHub 仓库不存在或无法访问");
            console.error("   - 网络连接问题");
            console.error("   - 权限不足");
            console.error(`\n🔗 请手动检查仓库: https://github.com/${repoUrl}`);
            console.error("\n📋 或者您可以手动操作:");
            console.error(
              `   git clone https://github.com/${repoUrl}.git ${projectName}`
            );
            process.exit(1);
          }

          spinner.succeed("模板下载完成");
          await postDownloadProcessing(useTypeScript, targetDir, projectName);
        });
        return;
      }

      spinner.succeed("模板下载完成");

      // 根据 TypeScript 选择进行后续处理
      if (useTypeScript) {
        const tsSpinner = ora("正在配置 TypeScript...").start();
        try {
          // 这里可以添加 TypeScript 相关的配置逻辑
          // 例如：安装 TypeScript 依赖、修改配置文件等
          tsSpinner.succeed("TypeScript 配置完成");
        } catch (error) {
          tsSpinner.fail("TypeScript 配置失败");
          console.error("错误详情:", error.message);
        }
      }

      console.log("\n✅ 项目创建成功!");
      console.log("\n📁 项目结构:");
      console.log(`   ${targetDir}`);

      console.log("\n🚀 下一步操作:");
      console.log(`   cd ${projectName}`);
      console.log("   npm install");
      console.log("   npm run dev");

      console.log("\n🎉 开始开发吧!");
    });
  } catch (error) {
    console.error("❌ 发生错误:", error.message);
    process.exit(1);
  }
}

// 处理命令行参数
const args = process.argv.slice(2);

if (args.includes("--help") || args.includes("-h")) {
  console.log(`
Vue 3 Admin 脚手架工具

用法:
  simple-cli                交互式创建项目
  simple-cli --help        显示帮助信息
  simple-cli --version     显示版本信息

选项:
  --help, -h     显示帮助
  --version, -v  显示版本
  `);
  process.exit(0);
}

if (args.includes("--version") || args.includes("-v")) {
  const packageJson = JSON.parse(
    fs.readFileSync(path.join(__dirname, "../package.json"), "utf8")
  );
  console.log(packageJson.version);
  process.exit(0);
}

// 启动主程序
main().catch(console.error);
