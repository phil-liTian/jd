/*
 * @Author: phil
 * @Date: 2026-09-10
 * @Description: 并发控制器 - 限制最大并发数执行任务队列
 */

export type Task<T> = () => Promise<T>;
export type ProgressCallback = (completed: number, total: number) => void;

/**
 * 并发执行任务队列
 * @param tasks 任务函数数组，每个元素是返回 Promise 的函数
 * @param limit 最大并发数
 * @param onProgress 进度回调 (completed, total)
 * @returns 所有任务结果（与 tasks 同序）；失败任务结果为 { error }
 */
export async function concurrentRun<T = any>(
  tasks: Task<T>[],
  limit = 5,
  onProgress?: ProgressCallback
): Promise<(T | { error: unknown })[]> {
  const results: (T | { error: unknown })[] = new Array(tasks.length);
  let currentIndex = 0;
  let completedCount = 0;

  async function runNext() {
    while (currentIndex < tasks.length) {
      const index = currentIndex++;
      try {
        results[index] = await tasks[index]();
      } catch (error) {
        results[index] = { error };
      }
      completedCount++;
      onProgress?.(completedCount, tasks.length);
    }
  }

  const workers = Array.from({ length: Math.min(limit, tasks.length) }, () => runNext());
  await Promise.all(workers);
  return results;
}
