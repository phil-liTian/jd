/**
 * 在控制台输出警告信息。
 *
 * 此函数用于在开发环境中向开发者显示警告，帮助发现潜在问题。
 * 使用 console.error 而非 console.warn，使其在控制台中更醒目。
 *
 * 同时会抛出并捕获一个 Error，这样做的目的是：
 * 如果开发者在浏览器 DevTools 中开启了"Pause on all exceptions"，
 * 代码执行会在此处暂停，方便定位问题来源。
 *
 * @param message 警告消息内容
 */
export default function warning(message: string): void {
  /* eslint-disable no-console */
  if (typeof console !== 'undefined' && typeof console.error === 'function') {
    console.error(message)
  }
  /* eslint-enable no-console */
  try {
    // 抛出错误以便开启"break on all exceptions"时可以暂停到调用栈
    // 方便开发者追踪警告的来源
    throw new Error(message)
  } catch (e) {
    // 故意捕获不处理，仅用于开发调试
  }
}