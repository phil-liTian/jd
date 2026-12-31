/*
 * @Author: phil
 * @Date: 2026-09-23 10:49:51
 */
import { createModuleFederationConfig } from '@module-federation/vite'

export type ClyconfigMfOptions = {
  baseRemote?: string
  legacyRemoteUrl?: string
}

export function createClyconfigFederationConfig(options: ClyconfigMfOptions = {}) {
  const baseRemote =
    options.baseRemote || 'https://paascrm.mallcoo.cn/a/mf/mf-manifest.json'
  const legacyRemoteUrl =
    options.legacyRemoteUrl || 'https://paascrm.mallcoo.cn/a/base/js/remoteEntry.js'

  return createModuleFederationConfig({
    name: 'clyconfig',
    remotes: {
      base: `base@${baseRemote}`,
      // remoteApp: `remoteApp@${legacyRemoteUrl}`
      remoteApp: {
        type: 'module', // 告诉插件：这个remoteEntry是原生ESM，要以<script type="module">加载
        name: 'remoteApp',
        entry: legacyRemoteUrl
      }
    },
    shared: {
      vue: { singleton: true, eager: true, requiredVersion: '^3.5.17' },
      'vue-router': { singleton: true, eager: true, requiredVersion: '^4.4.5' },
      pinia: { singleton: true, eager: false, requiredVersion: '^2.2.4' }
    },
    shareStrategy: 'loaded-first',
    runtimePlugins: ['./src/mf-fix-public-path.ts'],
    dts: {
      consumeTypes: true
    }
  })
}

export default createClyconfigFederationConfig()
