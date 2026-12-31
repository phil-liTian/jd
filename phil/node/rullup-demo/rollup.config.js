

import resolve from '@rollup/plugin-node-resolve';
import commonjs from '@rollup/plugin-commonjs';

export default {
  plugins: [
    resolve(),
    commonjs()
  ],
  input: 'src/index.js',
  output: [
    {
      format: 'cjs',
      file: 'lib/vue-core.cjs.js'
    },
    {
      format: 'es',
      file: 'lib/vue-core.esm.js'
    }
  ],
}
