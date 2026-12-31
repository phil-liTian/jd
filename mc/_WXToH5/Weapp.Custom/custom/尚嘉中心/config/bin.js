const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

function userComponents() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/user/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/user/components'))
      .on('end', resolve)
      .on('error', console.log)
  })
}

function act() {
  return new Promise(async resolve => {
    await userComponents()
    resolve()
  })
}

module.exports.act = act
