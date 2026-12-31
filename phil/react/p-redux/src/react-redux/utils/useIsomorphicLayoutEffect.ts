import { useEffect, useLayoutEffect } from 'react'

/**
 * 兼容 SSR 的 useLayoutEffect
 *
 * 在浏览器环境使用 useLayoutEffect（同步执行，确保 store 订阅在渲染之后立即建立）
 * 在服务端使用 useEffect（避免 React 在 SSR 中使用 useLayoutEffect 的警告）
 */

const canUseDOM = !!(
  typeof window !== 'undefined' &&
  typeof window.document !== 'undefined' &&
  typeof window.document.createElement !== 'undefined'
)

export const useIsomorphicLayoutEffect = canUseDOM
  ? useLayoutEffect
  : useEffect