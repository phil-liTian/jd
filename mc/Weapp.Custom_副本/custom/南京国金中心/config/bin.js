const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

// 任务1 车场优惠组件
function task1() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-discount/*`], { allowEmpty: true })
      .pipe(dest('dist/components/mc-discount'))
      .on('end', resolve)
     fs.unlinkSync('dist/extra/components/mc-discount/mc-discount.js') 
     fs.rmdirSync('dist/extra/components/mc-discount');
  })
}

function act() {
  return new Promise(async resolve => {
    await task1()
    resolve()
  })
}

module.exports.act = act
