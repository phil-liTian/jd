const fs = require('fs').promises
const path = require('path')
const OpenCC = require('opencc-js')

const TEMP_DIR = path.join(__dirname, './temp') // 需要翻译的目录
const DIST_TEMP_DIR = path.join(__dirname, './temp') // 翻译后的目录

const converter = OpenCC.Converter({ from: 'cn', to: 'hk' }) // 初始化繁体转换器

const dynamicDictionaryPath = path.join(__dirname, 'translate-extract.json') // 添加动态词典文件路径

let globalProcessedTexts = 0 // 添加全局变量
let totalFailCount = 0 // 添加全局失败计数

// 修改词典操作函数
async function loadDictionary() {
  try {
    const data = await fs.readFile(dynamicDictionaryPath, 'utf8')
    return JSON.parse(data)
  } catch (error) {
    return {}
  }
}

async function saveDictionary(dictionary) {
  await fs.writeFile(dynamicDictionaryPath, JSON.stringify(dictionary, null, 2), 'utf8')
}

// 修改批量翻译函数
async function batchTranslate(texts, totalTexts) {
  const results = []

  // 加载动态词典
  let dictionary = await loadDictionary()

  // 清空当前行
  process.stdout.write('\x1B[2K\r')

  for (const text of texts) {
    // 检查词典
    if (dictionary[text]) {
      results.push(dictionary[text])
      globalProcessedTexts++
    }

    // 更新进度显示
    const percentage = (globalProcessedTexts / totalTexts) * 100
    const progressBarWidth = 30
    const filledWidth = Math.floor(progressBarWidth * (globalProcessedTexts / totalTexts))
    const progressBar = '█'.repeat(filledWidth) + '░'.repeat(progressBarWidth - filledWidth)
    // 使用 \r 回到行首并更新进度
    process.stdout.write(`\r翻译进度: ${progressBar} ${Number.isInteger(percentage) ? percentage : percentage.toFixed(2)}% | 已完成: ${globalProcessedTexts}/${totalTexts} | 失败数: ${totalFailCount}  `)
  }
  return results
}

// 主处理函数
async function processTranslations() {
  try {
    const tempDir = TEMP_DIR
    const distTempDir = DIST_TEMP_DIR

    const jsonFiles = await getAllJsonFiles(tempDir)
    let totalTexts = 0

    // 先统计所有需要翻译的文本数量
    for (const sourcePath of jsonFiles) {
      const content = JSON.parse(await fs.readFile(sourcePath, 'utf8'))
      const currentFileTexts = Object.keys(content.zh).length
      totalTexts += currentFileTexts
    }

    if (jsonFiles.length === 0) {
      console.log('没有找到JSON文件')
      return
    }

    console.log(`共找到 ${jsonFiles.length} 个JSON文件需要处理`)

    for (const sourcePath of jsonFiles) {
      const relativePath = path.relative(tempDir, sourcePath)

      const targetPath = path.join(distTempDir, relativePath)

      await fs.mkdir(path.dirname(targetPath), { recursive: true })

      const content = JSON.parse(await fs.readFile(sourcePath, 'utf8'))
      const zhTexts = Object.values(content.zh)

      const batchResult = await batchTranslate(zhTexts, totalTexts)

      if (!batchResult) {
        console.error(`\n翻译失败: ${sourcePath}`)
        continue
      }

      // 添加数组长度检查
      if (batchResult.length !== Object.keys(content.zh).length) {
        console.error(`\n翻译结果数量不匹配: ${sourcePath}`)
        continue
      }

      Object.keys(content.zh).forEach((key, index) => {
        content.en[key] = batchResult.map((item) => item.en)[index]
        content.zh_hk[key] = batchResult.map((item) => item.zh_hk)[index]
      })

      await fs.writeFile(targetPath, JSON.stringify(content, null, 2), 'utf8')
    }
    console.log('\n所有文件处理完成！')
  } catch (error) {
    console.error('\n处理过程中出错:', error)
  }
}

async function getAllJsonFiles(dir) {
  const files = await fs.readdir(dir, { withFileTypes: true })
  const jsonFiles = []

  for (const file of files) {
    const fullPath = path.join(dir, file.name)
    if (file.isDirectory()) {
      const subDirFiles = await getAllJsonFiles(fullPath)
      jsonFiles.push(...subDirFiles)
    } else if (file.name.endsWith('.json')) {
      jsonFiles.push(fullPath)
    }
  }
  return jsonFiles
}

// 提取所有翻译项，并添加到动态词典中 中->英
async function processFieldsTranslations() {
  try {
    const dictionary = {}
    const jsonFiles = await getAllJsonFiles(TEMP_DIR)
    console.log(`共找到 ${jsonFiles.length} 个JSON文件需要处理`)
    let totalCount = 0

    for (const sourcePath of jsonFiles) {
      const content = JSON.parse(await fs.readFile(sourcePath, 'utf8'))
      for (let [key, value] of Object.entries(content.zh)) {
        if (!Object(dictionary).hasOwnProperty(value)) {
          dictionary[value] = {
            en: content.en[key] ? content.en[key] : '',
            zh_hk: content.zh_hk[key] ? content.zh_hk[key] : converter(value),
          }
          totalCount++
        }
      }
    }
    await saveDictionary(dictionary)
    console.log(`已添加 ${totalCount} 个空翻译到词典中`)
  } catch (error) {
    console.error('处理过程中出错:', error)
  }
}

const args = process.argv.slice(2)
const type = args[0]

// 提取
if (['extract'].includes(type)) {
  processFieldsTranslations()
}

// 翻译
if (['translate'].includes(type)) {
  processTranslations()
}
