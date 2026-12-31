/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_API_BASE_URL: string
  readonly VITE_APP_REMOTE_URL: string
  readonly VITE_LOGIN_URL: string
  readonly VITE_PMSN_URL: string
  readonly VITE_META_URL: string
  readonly VITE_MF_BASE_REMOTE: string
  /** mp-layout 注入用的 mpres 清单地址；dev 走相对路径（Vite 代理），prod/test 走完整 URL */
  readonly VITE_MPRES_MANIFEST?: string
  /** mp-layout WC 直连脚本（如本地 5173）；与 VITE_MPRES_MANIFEST 互斥且优先 */
  readonly VITE_MP_LAYOUT_SCRIPT?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
