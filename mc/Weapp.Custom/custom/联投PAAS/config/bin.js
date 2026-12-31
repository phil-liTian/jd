const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL
const replace = require('gulp-replace')

function task1 () {
  const filePath = 'dist/extra/config/custom_msg.js'
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest('dist/utils/config'))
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
function replaceTask () {
  return new Promise(resolve => {
    src(['dist/**/*.js', 'dist/**/*.css', 'dist/**/*.scss', 'dist/**/*.wxml', '!./node_modules/**'])
      .pipe(replace(/i1.mallcoo.cn/g, 'i1.ltdhy.com'))
      .pipe(dest('dist'))
      .on('end', resolve)
  })
}
function act () {
  return new Promise(async resolve => {
    await Promise.all([task1(),copy('utils'),  copy('views/home'), copy('views/user'),copy('template'), copy('views/index'),copy('views'),copy('components')])
    await replaceTask()
    resolve()
  })
}


module.exports.act = act
