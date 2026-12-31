/// <reference types="vite/client" />

declare module 'js-cookie'

interface ImportMetaEnv {
  readonly VITE_BasicCode: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
