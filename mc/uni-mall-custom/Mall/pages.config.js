let fs = require('fs')
const stripJsonComments = require('strip-json-comments')
const path = require('path')

let projectRoot = ''
let fileSeperator = ''
const FILE_SEPERATOR_WIN = '\\'
const FILE_SEPERATOR_OTHER = '/'

const PLACE_HOLDER = '/*///---- Pages-Tool --  合并自：'
const DASH_LINE = ' ----*/'

let pagesFileName = ''
let configFileName = ''

let vRuleFileName = ''
var exportVConfig = false

/**
 * 初始化，生成配置文件
 */
function init() {
  pagesFileName = path.join(__dirname, 'src', 'pages.json')
  vRuleFileName = path.join(__dirname, 'src', 'v-rule.json')
  configFileName = path.join(__dirname, 'src', 'pages-config.json')

  // pages.json不存在则自动创建pages.json文件
  // pages.json存在但内容为空时自动初始化一个空对象
  if (!fs.existsSync(pagesFileName) || (fs.existsSync(pagesFileName) && !fs.readFileSync(pagesFileName, 'utf8'))) {
    fs.writeFileSync(pagesFileName, '{}')
  }
  if (exportVConfig && (!fs.existsSync(vRuleFileName) || (fs.existsSync(vRuleFileName) && !fs.readFileSync(vRuleFileName, 'utf8')))) {
    fs.writeFileSync(vRuleFileName, '[]')
  }

  // 该逻辑已弃用，先注释掉，因为生成逻辑不再读取pages-config.json文件，而是读取目录动态生成，pages-config.json文件只做记录使用
  // // pages-config.json不存在则不再继续处理
  // if (!fs.existsSync(configFileName)) {
  //   console.log(pagesFileName + ' is not exists!')
  //   return false
  // }
  return true
}

/** 插件的主方法
 */
function run() {
  if (!init()) {
    return
  }

  // 该逻辑已弃用，先注释掉，因为生成逻辑不再读取pages-config.json文件，而是读取目录动态生成，pages-config.json文件只做记录使用
  //读取pages-config.json内容，并解析
  // let configContent = fs.readFileSync(configFileName, { encoding: 'utf8' })
  // let config = parseJSON(configContent)
  // if (config == null) {
  //   showWarning('配置文件pages-config.json格式错误')
  //   return
  // }

  //当前修改的文件是不是需要监测变化的文件
  // if (!isWatchedFile(config, doc)) {
  // 	console.log('Edit other files, pass.');
  // 	return;
  // }

  // 动态读取分包目录生成JSON配置文件
  const subpackagesFiles = autoLoadFile(path.join(__dirname, './src/pages-config/subpackages'), true, ['.json'])
  const subPackages = subpackagesFiles.map((item) => {
    return {
      root: item === 'c-route' ? 'c-v' : `v/${item}`, // item === 'c-route'判断是做定制项目支持
      pages: `src/pages-config/subpackages/${item}.json`,
    }
  })
  const config = {
    globalStyle: 'src/pages-config/globalStyle.json',
    easycom: 'src/pages-config/easycom.json',
    pages: ['src/pages-config/pages-main.json'],
    condition: '',
    subPackages,
    preloadRule: '',
    workers: '',
    leftWindow: '',
    topWindow: '',
    rightWindow: '',
  }

  //合并配置文件
  mergeConfigFiles(config, pagesFileName)

  showDelayMessage('pages-config.json中的配置已合并')
}

/**
 * @description // 递归读取文件，类似于webpack的require.context()
 * @author Rick
 * @time 2022-03-24
 * @param {String} directory 文件目录
 * @param {Boolean} useSubdirectories 是否查询子目录，默认false
 * @param {array} extList 查询文件后缀，默认 ['.js']
 * @returns directory目录下所有符合规则的文件名称，不含后缀
 */
function autoLoadFile(directory, useSubdirectories = false, extList = ['.js']) {
  const filesNameList = []
  // 递归读取文件
  function readFileList(directory, useSubdirectories, extList) {
    const files = fs.readdirSync(directory)
    files.forEach((item) => {
      const fullPath = path.join(directory, item)
      const stat = fs.statSync(fullPath)
      if (stat.isDirectory() && useSubdirectories) {
        readFileList(path.join(directory, item), useSubdirectories, extList)
      } else {
        const info = path.parse(fullPath)
        extList.includes(info.ext) && filesNameList.push(info.name)
      }
    })
  }
  readFileList(directory, useSubdirectories, extList)
  return filesNameList
}

/**
 * 生成配置文件
 */
function initConfig() {
  let initFileContent = fs.readFileSync(__dirname + fileSeperator + 'config-init.json', { encoding: 'utf8' })
  let pageFileContent = fs.readFileSync(pagesFileName, { encoding: 'utf8' })

  let template = projectRoot + fileSeperator + 'pages-config-template.json'
  if (!fs.existsSync(template)) {
    fs.copyFileSync(__dirname + fileSeperator + 'config-template.json', template)
  }

  let dir = projectRoot + fileSeperator + 'pages-config'
  if (!fs.existsSync(dir)) {
    fs.mkdirSync(dir)
  }

  initFileContent = splitFile(initFileContent, pageFileContent, 'globalStyle', '{', '}')
  initFileContent = splitFile(initFileContent, pageFileContent, 'tabBar', '{', '}')
  initFileContent = splitFile(initFileContent, pageFileContent, 'easycom', '{', '}')
  initFileContent = splitFile(initFileContent, pageFileContent, 'pages', '[', ']')

  fs.writeFileSync(configFileName, initFileContent, { encoding: 'utf8' })

  showInformation('配置文件初始化成功！<br>如需停用插件，删除pages-config.json及相关配置文件即可')
}

function splitFile(initConfig, pagesContent, nodeName, leftBracket, rightBracket) {
  let content = parseConfigContent('pages.json', pagesContent, nodeName, leftBracket, rightBracket, false)
  if (content != null && content != '') {
    let srcFile = 'config-' + (nodeName == 'pages' ? 'pages-all' : nodeName) + '.json'
    let dstFile = 'pages-config' + fileSeperator + (nodeName == 'pages' ? 'pages-all' : nodeName) + '.json'
    let templateContent = fs.readFileSync(__dirname + fileSeperator + srcFile, { encoding: 'utf8' })
    let result = doMergeAction(templateContent, nodeName, content, leftBracket, rightBracket, false, '')
    fs.writeFileSync(projectRoot + fileSeperator + dstFile, result, { encoding: 'utf8' })

    if (nodeName == 'pages') {
      initConfig = initConfig.replace('"' + nodeName + '" : []', '"' + nodeName + '" : ["' + dstFile.replace(fileSeperator, '/') + '"]')
    } else {
      initConfig = initConfig.replace('"' + nodeName + '" : ""', '"' + nodeName + '" : "' + dstFile.replace(fileSeperator, '/') + '"')
    }
  }
  return initConfig
}

/**
 * 指定的文档是不是需要监测的文件
 * @param {Object} doc
 */
function isWatchedFile(config, doc) {
  let path = doc.uri.path
  //console.log('path:' + path);
  let watchesList = buildWatchFileList(config)
  for (let i = 0; i < watchesList.length; i++) {
    let item = watchesList[i]
    //是否path.endsWith(item);
    if (path.length > item.length && path.substring(path.length - item.length) == item) {
      return true
    }
  }
  return false
}

/**
 * 生成需要监测变化的文件清单
 * @param {Object} config
 */
//20210420调整逻辑,修改pages.json文件的内容时不触发合并操作。避免因为合并出现错误后无法通过手动修改进行临时补救。
function buildWatchFileList(config) {
  let watchesList = ['pages-config.json'] //'pages.json',
  if (config.globalStyle && config.globalStyle != '') {
    watchesList.push(config.globalStyle)
  }
  if (config.easycom && config.easycom != '') {
    watchesList.push(config.easycom)
  }
  if (config.tabBar && config.tabBar != '') {
    watchesList.push(config.tabBar)
  }
  if (config.pages && config.pages.length > 0) {
    for (let i = 0; i < config.pages.length; i++) {
      watchesList.push(config.pages[i])
    }
  }
  if (config.condition && config.condition != '') {
    watchesList.push(config.condition)
  }
  if (config.subPackages && config.subPackages.length > 0) {
    for (let i = 0; i < config.subPackages.length; i++) {
      watchesList.push(config.subPackages[i].pages)
    }
  }
  if (config.preloadRule && config.preloadRule != '') {
    watchesList.push(config.preloadRule)
  }
  if (config.workers && config.workers != '') {
    watchesList.push(config.workers)
  }
  if (config.leftWindow && config.leftWindow != '') {
    watchesList.push(config.leftWindow)
  }
  if (config.topWindow && config.topWindow != '') {
    watchesList.push(config.topWindow)
  }
  if (config.rightWindow && config.rightWindow != '') {
    watchesList.push(config.rightWindow)
  }
  /*
	if (config.subPackages) {
		for (let key in config.subPackagesConfig) {
			watchesList.push(config.subPackagesConfig[key]);
		}
	}*/
  //console.log('watchesList:' + watchesList);
  return watchesList
}

/**
 * 合并全部配置文件
 * @param {Object} config
 * @param {Object} pagesFileName
 */
function mergeConfigFiles(config, pagesFileName) {
  let pageFileContent = fs.readFileSync(pagesFileName, { encoding: 'utf8' })

  //注意:这里的合并顺序是精心设计的，不宜随意调整
  if (config.tabBar && config.tabBar != '') {
    pageFileContent = mergeFile(pageFileContent, 'tabBar', config.tabBar, true)
  }
  if (config.easycom && config.easycom != '') {
    pageFileContent = mergeFile(pageFileContent, 'easycom', config.easycom, true)
  }
  if (config.globalStyle && config.globalStyle != '') {
    pageFileContent = mergeFile(pageFileContent, 'globalStyle', config.globalStyle, true)
  }
  if (config.pages && config.pages.length > 0) {
    pageFileContent = mergePagesFile(pageFileContent, config.pages)
  }
  if (config.condition && config.condition != '') {
    pageFileContent = mergeFile(pageFileContent, 'condition', config.condition, false)
  }
  if (config.subPackages && config.subPackages.length > 0) {
    pageFileContent = mergeSubPackagesFile(pageFileContent, config.subPackages)
  }
  if (config.preloadRule && config.preloadRule != '') {
    pageFileContent = mergeFile(pageFileContent, 'preloadRule', config.preloadRule, false)
  }
  if (config.workers && config.workers != '') {
    pageFileContent = mergeFile(pageFileContent, 'workers', config.workers, false)
  }
  if (config.leftWindow && config.leftWindow != '') {
    pageFileContent = mergeFile(pageFileContent, 'leftWindow', config.leftWindow, false)
  }
  if (config.topWindow && config.topWindow != '') {
    pageFileContent = mergeFile(pageFileContent, 'topWindow', config.topWindow, false)
  }
  if (config.rightWindow && config.rightWindow != '') {
    pageFileContent = mergeFile(pageFileContent, 'rightWindow', config.rightWindow, false)
  }
  // console.log(pageFileContent);
  fs.writeFileSync(pagesFileName, pageFileContent, { encoding: 'utf8' })

  // 输出/v页面配置到根目录
  if (exportVConfig) {
    try {
      var pagesJson = JSON.parse(stripJsonComments(fs.readFileSync(pagesFileName, 'utf8')))
      var vRuleConfig = pagesJson
      var mainPackages = []
      var subPackages = []
      if (vRuleConfig.pages) {
        mainPackages = filterVPage(vRuleConfig.pages)
      }
      if (vRuleConfig.subPackages) {
        for (var item of vRuleConfig.subPackages) {
          subPackages.push(filterVPage(item.pages, item.root))
        }
      }
      const vRuleArr = [...mainPackages, ...flatten(subPackages)]
      fs.writeFileSync(vRuleFileName, JSON.stringify(vRuleArr, null, 2), { encoding: 'utf8' })
    } catch (e) {
      console.error(e)
    }
  }
}

// 数组扁平化
function flatten(arr) {
  while (arr.some((item) => Array.isArray(item))) {
    arr = [].concat(...arr)
  }
  return arr
}

// 过滤数据
function filterVPage(arr, subPackage = '') {
  var result = arr
    .filter(function (item) {
      return item.rule && item.rule.length
    })
    .map(function (item) {
      return {
        path: (subPackage ? '/' : '') + subPackage + '/' + item.path,
        rule: item.rule.filter(function (item) {
          return !item.startsWith('/v')
        }),
      }
    })
  return result
}

/**
 * 合并指定节点的配置文件
 * @param {Object} content
 * @param {Object} nodeName
 * @param {Object} filePath
 * @param {Object} prepend 如果找不到节点时，true:插入到文件的开始处，false:追加到文件的尾部
 */
function mergeFile(content, nodeName, filePath, prepend) {
  console.log('mergeFile - ' + nodeName + ': ' + filePath)

  //读取要合并的文件的内容
  let nodeConfig = readConfigContent(filePath, nodeName, '{', '}')
  if (nodeConfig == null || nodeConfig == '') {
    return content //skip
  }
  return doMergeAction(content, nodeName, nodeConfig, '{', '}', prepend, filePath)
}

/**
 * 合并pages配置
 * @param {Object} content
 * @param {Object} fileList
 */
function mergePagesFile(content, fileList) {
  console.log('mergePagesFile:' + fileList)

  let pages = ''
  for (let i = 0; i < fileList.length; i++) {
    let nodeConfig = readConfigContent(fileList[i], 'pages', '[', ']')
    //20210420修正错误:合并的内容实际是空的（例如一个空白的条件编译语句或空白行，没有实际配置内容）
    if (nodeConfig != null && nodeConfig != '' && !isEmptyConfig(nodeConfig)) {
      //20210420修正错误: 多个带条件编译的文档合并会出现。如果在去除条件编译内容后将出现多余的“,”
      pages += appendPagesConfig(nodeConfig, pages.length > 0)
    }
  }

  let x = content.indexOf('"pages"')
  let y = content.indexOf('"subPackages"')
  if (y != -1 && y < x) {
    showWarning('配置错误：pages.json中有subPackages节点，且该节点之前没有pages节点，无法确定需要将pages合并到哪个位置。请在pages.json中的subPackages节点之前添加pages节点。')
    return ''
  }
  // console.log('---------------')
  // console.log(pages);
  // console.log('---------------')
  // console.log(content)
  return doMergeAction(content, 'pages', pages, '[', ']', false, fileList)
}

//20210420修正错误:合并的内容实际是空的（例如一个空白的条件编译语句或空白行，没有实际配置内容）
function isEmptyConfig(config) {
  let empty = config.indexOf('"') == -1 && config.indexOf(':') == -1
  if (empty) {
    console.log('isEmptyConfig')
  }
  return empty
}

//20210420修正错误: 多个带条件编译的文档合并会出现。如果在去除条件编译内容后将出现多余的“,”
//确保添加的逗号问题在“{”之前（如果存在条件编译,则肯定在条件编译之后 ）
function appendPagesConfig(pages, shouldSeperate) {
  if (shouldSeperate) {
    //需要添加逗号
    let index = pages.indexOf('{')
    if (index < 0) {
      //不是有效的pages配置
      return '' //忽略
    } else if (index == 0) {
      //以"{"开头，加在它前面
      return ',' + pages
    } else {
      //不是以"{"开头，加在"{"前面
      console.log('appendPagesConfig')
      return pages.substring(0, index) + ',' + pages.substring(index)
    }
  } else {
    //不需要添加逗号
    return pages
  }
}

/**
 * 合并subPackages每个分包的pages配置
 * @param {Object} content
 * @param {Object} fileList
 */
function mergeSubPackagesFile(content, subPackages) {
  let result = ''
  let fileList = ''
  for (let i = 0; i < subPackages.length; i++) {
    fileList += subPackages[i]['pages'] + ' '
    let nodeConfig = readConfigContent(subPackages[i]['pages'], 'pages', '[', ']')
    if (nodeConfig != null && nodeConfig != '') {
      result += (result.length > 0 ? ', ' : '') + '{\n\t  "root": "' + subPackages[i]['root'] + '",\n\t  "pages": [' + nodeConfig + ']}'
    }
  }
  console.log('mergeSubPackagesFile:')
  return doMergeAction(content, 'subPackages', result, '[', ']', false, fileList)
}

function doMergeAction(content, nodeName, nodeConfig, leftBracket, rightBracket, prepend, message) {
  //计算插入点：将原配置拆分为header和footer两个部分，替换（或插入）中间的内容
  //新插入的内容包括prefix、nodeConfig和suffix三个部分
  let header, footer, prefix, suffix

  let index = content.indexOf('"' + nodeName + '"')
  if (index == -1) {
    //没有同名的节点，需要插入或追加
    console.log('Node not found:' + nodeName)
    if (prepend) {
      //插入到文件开始处
      console.log('Prepend node:' + nodeName)
      index = content.indexOf('{') //找到全文的第一个“{”
      if (index == -1) {
        return content //skip
      }
      header = content.substring(0, index + 1)
      footer = content.substring(index + 1)
      prefix = '\n	"' + nodeName + '": ' + leftBracket + (message == '' ? '' : PLACE_HOLDER + ' ' + message + DASH_LINE)
      suffix = rightBracket + ', '
    } else {
      //追加到尾部
      console.log('Append node:' + nodeName)
      index = content.lastIndexOf('}') //找到全文的最后一个“}”
      if (index == -1) {
        return content //skip
      }
      while (index > 0 && isEmptyCharts(content.charAt(index - 1))) {
        //回退取消空格、空行
        index--
      }
      header = content.substring(0, index)
      footer = content.substring(index)
      // 解决双逗号的问题，如果上面的数据最后一个字符是‘,’的话，则插入内容的第一个字符不能带‘,’
      if (header.charAt(header.length - 1) === ',') {
        prefix = '\n "' + nodeName + '": ' + leftBracket + (message == '' ? '' : PLACE_HOLDER + ' ' + message + DASH_LINE)
      } else {
        prefix = ',\n	"' + nodeName + '": ' + leftBracket + (message == '' ? '' : PLACE_HOLDER + ' ' + message + DASH_LINE)
      }
      suffix = '' + rightBracket
    }
  } else {
    //替换原节点
    console.log('Found:' + nodeName)
    index = content.indexOf(leftBracket, index) //找到节点后的第一个leftBracket
    if (index == -1) {
      return content //skip
    }
    header = content.substring(0, index + 1)
    footer = erase2BracketClosePosition(content.substring(index + 1), leftBracket, rightBracket)
    prefix = message == '' ? '' : PLACE_HOLDER + ' ' + message + DASH_LINE
    suffix = ''
  }
  //console.log("--////////////////---------------------------");
  //console.log(header+prefix+nodeConfig+suffix+footer);
  //console.log("----------------------------------------------");
  return header + prefix + nodeConfig + suffix + footer
}

/**
 * 读取配置文件的内容，并只读取指定配置节点，丢弃其它部分
 * @param {Object} file
 * @param nodeName
 */
function readConfigContent(file, nodeName, leftBracket, rightBracket) {
  if (file == null || file == '') {
    return ''
  }
  let filePath = file
  if (filePath.indexOf(fileSeperator) == -1) {
    let anotherSeperator = fileSeperator == FILE_SEPERATOR_WIN ? FILE_SEPERATOR_OTHER : FILE_SEPERATOR_WIN
    filePath = filePath.replace(anotherSeperator, fileSeperator)
  }
  if (filePath.substring(0, 1) != fileSeperator) {
    filePath = fileSeperator + filePath
  }
  let fullPath = projectRoot + filePath

  if (!fs.existsSync(fullPath)) {
    showWarning('未找到配置文件<br> ' + file + '<br>请检查pages-config.json的配置')
    console.log(fullPath + ' is not exists!')
    return ''
  }
  let fileContent = fs.readFileSync(fullPath, { encoding: 'utf8' })

  return parseConfigContent(file, fileContent, nodeName, leftBracket, rightBracket, true)
}

function parseConfigContent(fileName, fileContent, nodeName, leftBracket, rightBracket, showMessage) {
  let index = fileContent.indexOf(nodeName)
  if (showMessage && index == -1) {
    showWarning('未找到' + nodeName + '配置<br>in: ' + fileName)
    return ''
  }
  let start = fileContent.indexOf(leftBracket, index) + 1 //查找节点名称后的第一“{”字
  if (start < index) {
    showWarning('配置格式错误:“' + leftBracket + '”不匹配<br>in: ' + fileName)
    return ''
  }

  let filteredContent = '' //leftBracket

  let prev = ''
  let inBlockComment = false
  let inLineComment = false
  let inDoubleString = false
  let inSingleString = false
  let finished = false
  let nestCount = 0

  for (let i = start; i < fileContent.length; i++) {
    let c = fileContent.charAt(i)
    let str = prev + c //计算当前字符和上一个字符的组合

    if (inBlockComment) {
      //如果在块注释中
      if (str == '*/') {
        inBlockComment = false
        prev = '' //取消上一字符的记忆
      }
    } else if (inLineComment) {
      //如果在行注释中
      if (c == '\r' || c == '\n') {
        inLineComment = false
        prev = '' //取消上一字符的记忆
      }
    } else {
      if (inDoubleString || inSingleString) {
        //如果在符串中
        if (inDoubleString && c == '"' && str != '\\"') {
          inDoubleString = false
        }
        if (inSingleString && c == "'" && str != "\\'") {
          inSingleString = false
        }
      } else if (str == '/*') {
        //如果将开始块注释
        inBlockComment = true
      } else if (str == '//') {
        //如果将开始行注释
        inLineComment = true
      } else if (c == '"') {
        //如果将开始新的字符串
        inDoubleString = true
      } else if (c == "'") {
        //如果将开始新的字符串
        inSingleString = true
      } else if (c == leftBracket) {
        //如果有嵌套的“{”
        nestCount++
      } else if (c == rightBracket) {
        //如果有结束符
        if (nestCount == 0) {
          finished = true
          break
        }
        nestCount--
      }
      prev = c
    }
    filteredContent += c //原样累加
  }

  if (!finished) {
    showWarning('配置格式错误:“' + rightBracket + '”不匹配<br>in: ' + fileName)
    return ''
  }
  //filteredContent+= rightBracket;

  //console.log('filteredContent:'+filteredContent);

  return filteredContent
}

/**
 * 删除content中直到下一个括号之前的内容，并处理嵌套的情况
 * @param {Object} content
 * @param leftBracket
 * @param rightBracket
 */
function erase2BracketClosePosition(content, leftBracket, rightBracket) {
  let prev = ''
  let inBlockComment = false
  let inLineComment = false
  let inDoubleString = false
  let inSingleString = false
  let finished = false
  let nestCount = 0
  let i = 0

  for (; i < content.length; i++) {
    let c = content.charAt(i)
    let str = prev + c //计算当前字符和上一个字符的组合

    if (inBlockComment) {
      //如果在块注释中
      if (str == '*/') {
        inBlockComment = false
        prev = '' //取消上一字符的记忆
      }
    } else if (inLineComment) {
      //如果在行注释中
      if (c == '\r' || c == '\n') {
        inLineComment = false
        prev = '' //取消上一字符的记忆
      }
    } else {
      if (inDoubleString || inSingleString) {
        //如果在符串中
        if (inDoubleString && c == '"' && str != '\\"') {
          inDoubleString = false
        }
        if (inSingleString && c == "'" && str != "\\'") {
          inSingleString = false
        }
      } else if (str == '/*') {
        //如果将开始块注释
        inBlockComment = true
      } else if (str == '//') {
        //如果将开始行注释
        inLineComment = true
      } else if (c == '"') {
        //如果将开始新的字符串
        inDoubleString = true
      } else if (c == "'") {
        //如果将开始新的字符串
        inSingleString = true
      } else if (c == leftBracket) {
        //如果有嵌套
        nestCount++
      } else if (c == rightBracket) {
        //如果有结束符
        if (nestCount == 0) {
          finished = true
          break
        }
        nestCount--
      }
      prev = c
    }
  }
  if (finished) {
    return content.substring(i)
  } else {
    console.log("Couldn't found bracket.")
    return ''
  }
}

/**
 * 读取配置文件，清除注释，转换为JSON对象
 * 不能使用require，因为它不能正确处理注释，并且会被缓存，导致配置文件不更新
 */
function parseJSON(content) {
  let filteredContent = ''
  let prev = ''
  let inBlockComment = false
  let inLineComment = false
  let inDoubleString = false
  let inSingleString = false

  for (let i = 0; i < content.length; i++) {
    let c = content.charAt(i)
    let str = prev + c //计算当前字符和上一个字符的组合

    if (inBlockComment) {
      //如果在块注释中
      if (str == '*/') {
        inBlockComment = false
        prev = '' //取消上一字符的记忆
      }
      //注释块内的字符不加到filteredContent中
    } else if (inLineComment) {
      if (c == '\r' || c == '\n') {
        inLineComment = false
        prev = '' //取消上一字符的记忆
      }
      //注释块内的字符不加到filteredContent中
    } else {
      if (inDoubleString || inSingleString) {
        //如果在符串中
        if (inDoubleString && c == '"' && str != '\\"') {
          inDoubleString = false
        }
        if (inSingleString && c == "'" && str != "\\'") {
          inSingleString = false
        }
        filteredContent += c //字符串内的字符原样添加
      } else if (str == '/*') {
        //如果将开始块注释(且不在字符串内),忽略该字符
        inBlockComment = true
      } else if (str == '//') {
        //如果将开始行注释(且不在字符串内),忽略该字符
        inLineComment = true
      } else if (c != '/') {
        //当前字符是"/"时，暂不处理（仅记录prev）
        if (c == '"') {
          //如果将开始新的字符串
          inDoubleString = true
        } else if (c == "'") {
          //如果将开始新的字符串
          inSingleString = true
        }
        filteredContent += (prev == '/' ? prev : '') + c //字符串外的字符原样添加的基础上，还要看是否需要补充上一个字符
      }
      prev = c
    }
  }
  //如果文件以“/”结尾,将会丢失最后的“/”字符，但这种情况不该出现。所以不作处理。
  //console.log('config:');
  //console.log(filteredContent);
  try {
    return JSON.parse(filteredContent)
  } catch (e) {
    console.log('pages-config.json error:')
    console.log(e)
    return null
  }
}

/**
 * 判断c是不是一个空白字符换行符
 * @param c
 */
function isEmptyCharts(c) {
  let emptyChars = ['\n', '\r', '\t', ' ', '	']
  for (let i = 0; i < emptyChars.length; i++) {
    if (c == emptyChars[i]) {
      return true
    }
  }
  return false
}

/**
 * 显示普通消息
 * @param {Object} message
 */
function showInformation(message) {
  console.log('==Pages-Tool==<br>' + message)
}

/**
 * 显示警告消息
 * @param {Object} message
 */
function showWarning(message) {
  console.log('==Pages-Tool==<br>' + message)
}

/** 延迟显示状态栏信息
 * @param {Object} message
 */
function showDelayMessage(message) {
  setTimeout(() => {
    console.log('Pages-Tool: ' + message + ' ' + new Date(), 0, 'info')
  }, 1800)
}

// 执行初始化方法
init()

// 执行主方法
run()
