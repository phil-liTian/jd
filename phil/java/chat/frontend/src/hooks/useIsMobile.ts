import { useEffect, useState } from 'react'

// 屏宽 < 768 判为 H5（移动端），否则桌面。响应式一套代码的切换依据。
export function useIsMobile(): boolean {
  const query = '(max-width: 767px)'
  const [match, setMatch] = useState(
    () => typeof window !== 'undefined' && window.matchMedia(query).matches,
  )
  useEffect(() => {
    const mql = window.matchMedia(query)
    const on = () => setMatch(mql.matches)
    mql.addEventListener('change', on)
    return () => mql.removeEventListener('change', on)
  }, [])
  return match
}
