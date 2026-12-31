const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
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

function abiee () {
  return new Promise(async resolve => {
    aibeeBin = require(path.join(_root, `/custom/${customRoot}/aibee_sdk/bin`))
    await aibeeBin.act('DYC_HD_V3','DYC_HD_V3','763')
    resolve()
  })
}

function copyCommon () {
  const filePath = './custom/大悦城通用/**/*'
  return new Promise(resolve => {
    src([filePath, `!${filePath}.ts`])
      .pipe(dest('dist'))
      .on('end', resolve)
  })
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([abiee(), copyCommon()])
    resolve()
  })
}
module.exports.act = act
