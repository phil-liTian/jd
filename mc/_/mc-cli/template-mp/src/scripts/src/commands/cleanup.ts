/*
 * @Author: phil
 * @Date: 2025-12-30 20:58:44
 */
import { rimraf } from 'rimraf';

export async function cleanup(paths: string[]) {
  await rimraf(paths, { glob: true });
}
