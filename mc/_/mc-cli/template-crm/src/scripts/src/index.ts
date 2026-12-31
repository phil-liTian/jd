/*
 * @Author: phil
 * @Date: 2025-12-19 14:43:38
 */
import cac from 'cac';
import { blue } from 'kolorist';
import type { Lang } from './locales/index.ts';
import { loadCliOptions } from './config/index.ts';
import {
  updatePkg,
  release,
  cleanup,
  genChangelog,
  gitCommit,
  gitCommitVerify,
} from './commands/index.ts';

type Command =
  'changelog' | 'git-commit' | 'git-commit-verify' | 'cleanup' | 'update-pkg' | 'release';
type CommandAction<A extends object> = (args?: A) => Promise<void> | void;

type CommandWithAction<A extends object = object> = Record<
  Command,
  { action: CommandAction<A>; desc: string }
>;

interface CommandArg {
  lang?: Lang;

  total?: boolean;

  execute?: string;

  push?: boolean;
}

async function setupCli() {
  const cliOptions = await loadCliOptions();
  const cli = cac(blue('phil admin'));

  cli.option('-l, --lang <lang>', 'specify language');

  const commands: CommandWithAction<CommandArg> = {
    'git-commit': {
      desc: '自动生成commit信息',
      action: async (args?: CommandArg) => {
        const { lang } = args || {};
        await gitCommit(lang);
      },
    },
    'git-commit-verify': {
      desc: '校验生成的commit信息',
      action: async () => {
        await gitCommitVerify();
      },
    },
    changelog: {
      desc: '生成修改日志',
      action: async (args?) => {
        await genChangelog(
          {
            github: {
              repo: 'ssh://git@git.mallcoo.cn:33890/H5/mp.midend.coupon.git',
              token:
                'eyJfcmFpbHMiOnsibWVzc2FnZSI6Ilcxc3hPRGRkTENJa01tRWtNVEFrY1RSMFNqTkRjV0pPVVc1d09VMTRkekJCZG5reExpSXNJakUzT0RJM016TTRNVEl1TlRBeE9EVTVOeUpkIiwiZXhwIjoiMjAyNi0wNy0xM1QxMTo1MDoxMi41MDFaIiwicHVyIjpudWxsfX0%3D--984a0bc5ea9b1cc2da59f411bfc76db1034d4d0b',
            },
          },
          args?.total
        );
      },
    },
    cleanup: {
      desc: '清空内容, 包括 node_modules、dist文件',
      action: async () => {
        await cleanup(cliOptions.cleanupDirs);
      },
    },
    release: {
      desc: '发布 新增一个tag 可自定义tag',
      action: async args => {
        await release(args?.execute, args?.push);
      },
    },

    'update-pkg': {
      desc: '升级package.json中包的版本',
      action: async () => {
        return updatePkg(cliOptions.ncuCommandArgs);
      },
    },
  };

  for (const [cmd, { action, desc }] of Object.entries(commands)) {
    cli.command(cmd, desc).action(action);
  }

  cli.help();
  cli.parse();
}

setupCli();
