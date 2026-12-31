// let common = {
//     //判断是否为空字符或null
//     isNullOrEmpty: (value) => {
//         if (value == null || String.prototype.trim.call(value) === "") {
//             return true;
//         } else {
//             return false;
//         }
//     }
// }

// export default common

import baseUtils from './baseUtils.js'
import imgUtils from './img.js'
import route from './route.js'
import appNative from './appNative.js'

export default {
  ...baseUtils,
  ...imgUtils,
  ...route,
  ...appNative,
}
