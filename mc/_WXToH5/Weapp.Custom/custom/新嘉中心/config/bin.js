const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL



// 覆盖标准的pages/identity/identity页面
function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/consumeAssistant/shop/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/consumeAssistant2.0/components/shop/'))
      .on('end', resolve)
  })
}

function act () {
  return new Promise(async resolve => {
    Promise.all([task1()]).then(() => {
      resolve()
    })
  })
}

module.exports.act = act
