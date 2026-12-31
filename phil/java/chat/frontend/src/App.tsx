import { useState } from 'react'
import { useIsMobile } from '@/hooks/useIsMobile'
import { isLoggedIn } from '@/api/auth'
import AuthOverlay from '@/pages/AuthOverlay'
import DesktopLayout from '@/pages/DesktopLayout'
import MobileLayout from '@/pages/MobileLayout'

// 响应式一套代码：按屏宽切换桌面 / H5 两套布局
// 未登录时布局照常渲染作背景，上层叠加半透明登录蒙层
export default function App() {
  const isMobile = useIsMobile()
  const [authed, setAuthed] = useState(isLoggedIn())

  return (
    <>
      {isMobile ? <MobileLayout /> : <DesktopLayout />}
      {!authed && <AuthOverlay onSuccess={() => setAuthed(true)} />}
    </>
  )
}
