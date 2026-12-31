const fs = require('fs-extra')
const { src, dest } = require('gulp')
const path = require('path')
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
    await Promise.all([
      copy('views/user'), 
      copy('views/gift'), 
      copy('views/index'), 
      copy('views/home'), 
      copy('views/greenEnergy'), 
      copy('views/content'), 
      copy('views/park'), 
      copy('views/coupon'), 
      copy('views/shop'), 
      copy('views/promotion'),
      copy('views/activity'), 
      copy('views/communityAuth'), 
      copy('components'),
      copy('pages'),
      copy('views/commonPackage') ])
    resolve()
  })
}

module.exports.act = act