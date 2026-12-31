const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
const _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

function redirectUtils() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/redirect/utils/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/redirect/utils'))
      .on('end', resolve)
      .on('error', console.log)
  })
}

function act() {
  return new Promise(async resolve => {
    await Promise.all([redirectUtils].map(n => n()))
    resolve()
  })
}

module.exports.act = act
