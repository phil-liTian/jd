/*
 * @Author: phil
 * @Date: 2025-07-07 10:52:26
 */
import { Command } from "commander";
import { prompt } from "enquirer";

const program = new Command();

program
  .name("create-vite")
  .description("Create Vite projects")
  .argument("[projectName]")
  .action(async (projectName) => {
    // 如果没有提供项目名称，则询问用户
    if (!projectName) {
      const answers = await prompt({
        type: "input",
        name: "projectName",
        message: "Project name:",
        initial: "my-vite-project",
      });
      projectName = answers.projectName;
    }

    // 询问用户想要使用的模板
    const { template } = await prompt({
      type: "select",
      name: "template",
      message: "Select a framework:",
      choices: ["vanilla", "vue", "react", "preact", "lit", "svelte"],
    });

    // 继续处理项目创建逻辑
    // createProject(projectName, template);
  });

program.parse();
