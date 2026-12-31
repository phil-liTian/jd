/**
 * 并发控制器
 * @param {Array} tasks - 任务函数数组，每个元素是返回 Promise 的函数
 * @param {number} limit - 最大并发数
 * @param {Function} onProgress - 进度回调 (completed, total)
 * @returns {Promise<Array>} 所有任务结果
 */
export async function concurrentRun(tasks, limit = 5, onProgress) {
  const results = new Array(tasks.length)
  let currentIndex = 0
  let completedCount = 0

  async function runNext() {
    while (currentIndex < tasks.length) {
      const index = currentIndex++
      try {
        results[index] = await tasks[index]()
      } catch (error) {
        results[index] = { error }
      }
      completedCount++
      onProgress?.(completedCount, tasks.length)
    }
  }

  const workers = Array.from({ length: Math.min(limit, tasks.length) }, () => runNext())
  await Promise.all(workers)
  return results
}
