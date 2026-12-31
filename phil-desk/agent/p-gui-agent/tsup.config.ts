import { defineConfig } from 'tsup'
import fs from 'node:fs'
import path from 'node:path'
import type { Plugin } from 'esbuild'

const rawImportPlugin: Plugin = {
  name: 'raw-import',
  setup(build) {
    build.onResolve({ filter: /\?raw$/ }, (args) => {
      const filePath = path.resolve(args.resolveDir, args.path.replace(/\?raw$/, ''))
      return { path: filePath, namespace: 'raw-import' }
    })

    build.onLoad({ filter: /.*/, namespace: 'raw-import' }, (args) => {
      const content = fs.readFileSync(args.path, 'utf-8')
      return { contents: `export default ${JSON.stringify(content)}`, loader: 'js' }
    })
  },
}

export default defineConfig({
  entry: ['src/index.ts'],
  format: ['esm', 'cjs'],
  dts: true,
  splitting: false,
  sourcemap: true,
  clean: true,
  treeshake: true,
  outDir: 'dist',
  external: ['zod'],
  esbuildPlugins: [rawImportPlugin],
})
