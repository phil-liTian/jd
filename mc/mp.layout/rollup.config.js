import vuePlugin from 'rollup-plugin-vue'
import scss from 'rollup-plugin-scss'
import resolve from '@rollup/plugin-node-resolve';
import commonjs from '@rollup/plugin-commonjs';
import json from '@rollup/plugin-json';
import replace from 'rollup-plugin-replace';

export default {
  plugins: [
    resolve(),
    commonjs(),
    vuePlugin(),
    scss(),
    json(),
    replace({
      'process.env.NODE_ENV': JSON.stringify('production'),
      // 'process.env.VUE_APP_BASE_SERVICE': JSON.stringify('https://mp.mallcoo.cn/a/publicpage/service'),
    })
  ],
  input: 'index.js',
  output: [
    {
      format: 'cjs',
      file: 'dist/vue-core.cjs.js'
    },
    {
      format: 'es',
      file: 'dist/vue-core.esm.js'
    }
  ],
}