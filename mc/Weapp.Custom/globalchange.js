/**
 * @describe: 增加全局引入
 * @user: holmes
 * @date: 2022/12/27
 * @params:
 * @return:
 */
var fs = require('fs')
var path = require('path')
function fileDisplay(filePath) {
  fs.readdir(filePath, function(err, files) {
    if (err) {
      console.warn(err, '读取文件夹错误！')
    } else {
      files.forEach(function(filename) {
        var filedir = path.join(filePath, filename)
        fs.stat(filedir, function(eror, stats) {
          if (eror) {
            console.warn('获取文件stats失败')
          } else {
            var isFile = stats.isFile() //是文件
            var isDir = stats.isDirectory() //是文件夹
            if (isFile) {
              const isWxml = /^custom(\/|\\)[^\\/]+(\/|\\)(views|custom|newPackage)(\/|\\).*(\.wxml)$/.test(filedir)
              if (isWxml && !filedir.includes('component')) {
                fs.readFile(filedir, 'utf8', (err, data) => {
                  if (
                    !err &&
                    !/template name="/.test(data) &&
                    !/template|CCode|mc-/.test(filedir) &&
                    !data.includes('<template is="globalTpl" data="{{globalTplData: globalTplData}}" />') &&
                    /<mc-statistics|<mc-header/.test(data)
                  ) {
                    fs.writeFileSync(
                      filedir,
                      // eslint-disable-next-line no-useless-escape,max-len
                      `<block wx:if="{{globalTplData}}">\r    <import src="/template/global/global.wxml"/>\r    <template is="globalTpl" data="{{globalTplData: globalTplData}}" />
</block>\r${data}`,
                    )
                  }
                })
              }
            }
            if (isDir) {
              //递归
              fileDisplay(filedir)
            }
          }
        })
      })
    }
  })
}
fileDisplay('./custom/港汇恒隆集团')
