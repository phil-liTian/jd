const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL
const replace = require('gulp-replace')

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
    src(['dist/**/*.js', 'dist/**/*.css', 'dist/**/*.scss', 'dist/**/*.wxml', 'dist/**/*.wxss', 'dist/**/*.json', '!./node_modules/**'])
      .pipe(replace(/i1.mallcoo.cn/g, 'i1.chudy.cn'))
      .pipe(dest('dist'))
      .on('end', resolve)
  })
}
function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('components'),copy('utils'),copy('static'),copy('newPackage'), copy('views/home'), copy('template'), copy('views/user'), copy('views/activity'), copy('utils/page/initPageData.js'), copy('pages/identity'), copy('extra/apis'),copy('views/shopping'),copy('views/promotion')])
    await replaceTask()
    resolve()
  })
}


module.exports.act = act
