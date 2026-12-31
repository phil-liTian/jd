const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const envLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = envLocal.MALL


// 任务 - 搬动park到主包
function taskParkComponents () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/park/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/park/components'))
      .on('end', resolve)

  })
}
function taskParkApis () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/park/apis/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/park/apis'))
      .on('end', resolve)

  })
}
function taskCustomMsg () {
  const filePath = 'dist/utils/config/**/*'
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest('dist/utils/config'))
      .on('end', resolve)
  })
}
function userComponents () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/user/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/user'))
      .on('end', resolve)

  })
}

function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src([filePath, `!${filePath}.ts`])
      .pipe(dest(`dist/${name}`))
      .on('end', resolve)
  })
}
function act () {
  return new Promise(async resolve => {
    await Promise.all([taskParkComponents(),taskParkApis(),taskCustomMsg(),userComponents(), copy('views/index'),copy('views/gift')])
    resolve()
  })
}

module.exports.act = act
