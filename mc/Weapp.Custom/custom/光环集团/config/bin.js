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

function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('static'),copy('utils') ,copy('views/mallcoopay'), copy('views/sns'),copy('views/park'), copy('views/mgTicket'), copy('views/user')])
    resolve()
  })
}


module.exports.act = act
