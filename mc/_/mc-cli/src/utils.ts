import fs from "node:fs";
import path from "node:path";
import * as prompts from "@clack/prompts";
import type { SpawnOptions } from "node:child_process";
import spawn from "cross-spawn";

export function formatTargetDir(targetDir: string) {
  return targetDir.trim().replace(/\/+$/g, "");
}

export const renameFiles: Record<string, string | undefined> = {
  _gitignore: ".gitignore",
};

export function copy(src: string, dest: string) {
  const stat = fs.statSync(src);
  if (stat.isDirectory()) {
    copyDir(src, dest);
  } else {
    fs.copyFileSync(src, dest);
  }
}

function copyDir(srcDir: string, destDir: string) {
  fs.mkdirSync(destDir, { recursive: true });
  for (const file of fs.readdirSync(srcDir)) {
    const srcFile = path.resolve(srcDir, file);
    const destFile = path.resolve(destDir, file);
    copy(srcFile, destFile);
  }
}

interface PkgInfo {
  name: string;
  version: string;
}

export function pkgFromUserAgent(
  userAgent: string | undefined
): PkgInfo | undefined {
  if (!userAgent) return undefined;
  const pkgSpec = userAgent.split(" ")[0];
  const pkgSpecArr = pkgSpec.split("/");
  return {
    name: pkgSpecArr[0],
    version: pkgSpecArr[1],
  };
}

export function install(root: string, agent: string) {
  if (process.env._VITE_TEST_CLI) {
    prompts.log.step(
      `Installing dependencies with ${agent}... (skipped in test)`
    );
    return;
  }
  prompts.log.step(`依赖下载中 ${agent}...`);
  run(getInstallCommand(agent), {
    stdio: "inherit",
    cwd: root,
  });
}

function getInstallCommand(agent: string) {
  if (agent === "yarn") {
    return [agent];
  }
  return [agent, "install"];
}

function run([command, ...args]: string[], options?: SpawnOptions) {
  const { status, error } = spawn.sync(command, args, options);
  if (status != null && status > 0) {
    process.exit(status);
  }

  if (error) {
    console.error(`\n${command} ${args.join(" ")} error!`);
    console.error(error);
    process.exit(1);
  }
}

export function start(root: string, agent: string) {
  if (process.env._VITE_TEST_CLI) {
    prompts.log.step("Starting dev server... (skipped in test)");
    return;
  }
  prompts.log.step("Starting dev server...");
  run(getRunCommand(agent, "dev"), {
    stdio: "inherit",
    cwd: root,
  });
}

function getRunCommand(agent: string, script: string) {
  switch (agent) {
    case "yarn":
    case "pnpm":
    case "bun":
      return [agent, script];
    case "deno":
      return [agent, "task", script];
    default:
      return [agent, "run", script];
  }
}
