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

function abiee () {
  return new Promise(async resolve => {
    console.log("==================================")
    const aibeeBin = require(path.join(_root, `/custom/${customRoot}/aibee_sdk/bin`))
    await aibeeBin.act()
    resolve()
  })
}
function act () {
  return new Promise(async resolve => {
    await Promise.all([abiee()])
    resolve()
  })
}


module.exports.act = act
