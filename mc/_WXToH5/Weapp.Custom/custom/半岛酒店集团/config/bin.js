const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
const del = require('del')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL

function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest(`dist/${name}`))
      .on('end', resolve)
  })
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('views/home'), copy('views/user'), copy('views/index'), copy('utils'), copy('views/coupon')])
    resolve()
  })
}

module.exports.act = act
