const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const envLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = envLocal.MALL

function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/park/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/park'))
      .on('end', resolve)
  })
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([task1()])
    resolve()
  })
}

module.exports.act = act
