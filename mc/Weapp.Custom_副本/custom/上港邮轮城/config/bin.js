const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL

function copyYlOrderDetail () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/yl/orderDetail/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/yl/orderDetail'))
      .on('end', resolve)
  })
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([copyYlOrderDetail()])
    resolve()
  })
}

module.exports.act = act
