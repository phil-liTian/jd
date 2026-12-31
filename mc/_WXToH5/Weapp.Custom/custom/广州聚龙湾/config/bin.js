const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL
function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src([filePath, `!${filePath}.ts`])
      .pipe(dest(`dist/${name}`))
      .on('end', resolve)
  })
}
function yuanjing () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/yuanjing/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/yuanjing'))
      .on('end', resolve)
      .on('error', console.log)
  })
}
function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('static'), copy('views/user'),yuanjing(),copy('views/home/index')])
    resolve()
  })
}


module.exports.act = act
