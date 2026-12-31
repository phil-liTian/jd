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
    const aibeeBin = require(path.join(_root, `/custom/${customRoot}/aibee_sdk/bin`))
    await aibeeBin.act('JBJAV3_SH','JBJAV3_SH','727')
    resolve()
  })
}

function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('views/user/right'),copy('views/user/info'),copy('views/user/selfintegral'),copy('components'),abiee()])
    resolve()
  })
}
module.exports.act = act
