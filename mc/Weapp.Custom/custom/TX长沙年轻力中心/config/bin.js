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

function copyAppWxss () {
  return new Promise(resolve => {
    src(`./custom/${customRoot}/app.wxss`)
      .pipe(dest('dist')).on('end', resolve)}
  )
}

function copyAppJson () {
  return new Promise(resolve => {
    src(`./custom/${customRoot}/app.json`)
      .pipe(dest('dist')).on('end', resolve)}
  )
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('static'), copy('extra'), copy('views'),copy('components'),copy('pages'),copy('views/user'),copy('views/tuan'),copy('views/gift'),copy('views/activity'),
      copy('views/shop'), copy('views/home'),copy('views/content'),copy('views/coupon'),copy('views/identity'),copy('views/commonPackage'),copyAppWxss(),copyAppJson()])
    resolve()
  })
}

module.exports.act = act
