const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL

function copyUserInfo () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/user/obc/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/user/obc'))
      .on('end', resolve)
  })
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([ copyUserInfo()])
    resolve()
  })
}

module.exports.act = act
