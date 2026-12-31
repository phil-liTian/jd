/// <reference types="vite/client" />

interface ImportMetaEnv {
  /** MP SSO 登录地址（按环境区分 passport.mp.mallcoo.cn / passport.mp-t.mallcoo.cn） */
  readonly VITE_LOGIN: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
