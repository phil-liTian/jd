/**
 * 第三方地图厂商注册表
 * 每个厂商提供 resolvePath(scene, thirdId) 方法
 * 新增厂商时：1.创建厂商独立文件 2.在此注册
 */
var aibee = require('./aibee.js')

var PROVIDER_REGISTRY = {
  aibee: aibee,
}

module.exports = PROVIDER_REGISTRY
