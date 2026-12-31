/**
 * 格式化生产环境错误消息。
 *
 * 改编自 React: https://github.com/facebook/react/blob/master/packages/shared/formatProdErrorMessage.js
 *
 * 在生产环境中，Redux 不会包含完整的错误消息文本（节省包体积），
 * 而是通过错误码引导开发者到 Redux 官网查看完整的错误说明。
 *
 * 注意：不要在代码中直接引用此模块！
 * 应使用正常的 throw error 调用，构建工具会在打包时将错误消息替换为错误码。
 *
 * @param code 错误码编号
 * @returns 包含错误码和查询链接的错误消息字符串
 */
export function formatProdErrorMessage(code: number) {
  return (
    `Minified Redux error #${code}; visit https://redux.js.org/Errors?code=${code} for the full message or ` +
    'use the non-minified dev environment for full errors. '
  )
}