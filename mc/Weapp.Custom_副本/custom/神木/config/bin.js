const { src, dest } = require('gulp')
const path = require('path')
const del = require('del')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

function task1() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/pages/identity/**/*`], { allowEmpty: true })
      .pipe(dest('dist/pages/identity/'))
      .on('end', resolve)
  })
}
//全局组件
function task2() {  
  return new Promise(resolve => {
    //变更layout.wxml ,添加<mc-gotobackapp></mc-gotobackapp>
    let testwxml = fs.readFileSync('dist/template/layout/layout.wxml', 'utf8')
    testwxml=testwxml.replace("</template>", '<mc-gotobackapp></mc-gotobackapp></template>')
    fs.writeFileSync('dist/template/layout/layout.wxml', testwxml, 'utf8')
    //添加全局的组件mc-gotobackapp
    let appJson = fs.readJsonSync(`dist/app.json`);
    if(appJson){
       if(!appJson.hasOwnProperty("usingComponents")){
         appJson.usingComponents={}
       }
       if(!appJson.usingComponents.hasOwnProperty("mc-gotobackapp"))
       {
         appJson.usingComponents["mc-gotobackapp"]="extra/components/mc-gotobackapp/mc-gotobackapp"
       }
       fs.writeJsonSync(`dist/app.json`, appJson)
    }
    resolve()
  })
}
function act() {
  return new Promise(async resolve => {
    await task1()
    await task2()
    resolve()
  })
}

module.exports.act = act
