// Fallback remote module declarations.
// Prefer auto-generated types under ./@mf-types when dts.consumeTypes succeeds.
declare module 'base/Layout' {
  import type { DefineComponent } from 'vue'
  const component: DefineComponent<{ title?: string }, {}, any>
  export default component
}

declare module 'base/pinia' {
  import type { Pinia } from 'pinia'
  const pinia: Pinia
  export default pinia
}

declare module 'remoteApp/JDProjectSelector' {
  import type { DefineComponent } from 'vue'
  const component: DefineComponent<Record<string, unknown>, {}, any>
  export default component
}
