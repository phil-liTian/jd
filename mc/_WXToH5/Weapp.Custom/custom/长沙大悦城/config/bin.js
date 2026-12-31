const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

// 变更layout.wxml ,添加custom-tabbar组件
function task1() {  
  return new Promise(resolve => {
    let testwxml = fs.readFileSync('dist/template/layout/layout.wxml', 'utf8')
    testwxml=testwxml.replace("</template>", '<custom-tabbar></custom-tabbar></template>')
    fs.writeFileSync('dist/template/layout/layout.wxml', testwxml, 'utf8')
    resolve()
  })
}

// app.json添加全局的custom-tabbar组件
function task2() {
  return new Promise(resolve => {
     let appJson = fs.readJsonSync(`dist/app.json`);
     if(appJson){
        if(!appJson.hasOwnProperty("usingComponents")){
          appJson.usingComponents={}
        }
        if(!appJson.usingComponents.hasOwnProperty("custom-tabbar"))
        {
          appJson.usingComponents["custom-tabbar"]="extra/components/custom-tabbar/custom-tabbar"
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