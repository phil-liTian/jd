import { ElMessageBox, ElMessage } from 'element-plus'
import JSZip from 'jszip'
const SSOCookie = 'ec051478-0f40-41fb-8377-6c013baba427'
const ossUrl = 'https://oss.chudy.cn'
// 重新生成
export const resetGenerate = (text: string, cb: () => void) => {
  ElMessageBox.confirm(text, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(cb)
}
export const unload = (data: itemFileType[], order: string,mergeFileName:string) => {
  if (data.length > 1) {
    mergeUnloadFile(data, order,mergeFileName)
  } else {
    unloadFile(data[0], order)
  }
}

type itemFileType = { url: string; fileName: string }
// 下载 单个
export const unloadFile = async (data: itemFileType, order?: string) => {
  try {
    isValidURL(data)
    // url = url || 'https://oss-t.mallcoo.cn/crm3_export/8b59ee74-e253-4fab-b7d6-78196490cb2d.zip?authType=3'
    if (!data.url) return ElMessage.error('下载失败')
    const res = await fetch(data.url, {
      headers: {
        SSOCookie,
      },
    })
    const blob = await res.blob()
    const name = `${order ? order : ''}${data.fileName}`
    createUrlDown(blob, name)
  } catch (e) {
    ElMessage.error('下载失败')
  }
}
// 合并下载
const mergeUnloadFile = async (data: itemFileType[], order: string,mergeFileName) => {
  try {
    if (!data.every((item) => !!item.url)) return ElMessage.error('下载失败')
    const zip = new JSZip()
    const promises = data.map((item: itemFileType) => {
      isValidURL(item)
      return fetch(item.url, {
        headers: {
          SSOCookie,
        },
      })
        .then((r) => r.blob())
        .then((r) => ({
          blob: r,
          fileName: item.fileName + '.zip',
        }))
    })
    const fileBlobs = await Promise.all(promises)
    fileBlobs.forEach(({ fileName, blob }) => {
      zip.file(fileName, blob)
    })
    const finalZip = await zip.generateAsync({ type: 'blob' })
    createUrlDown(finalZip, `${order}${mergeFileName}清算情况`)
  } catch (e) {
    ElMessage.error('下载失败')
  }
}
// 创建下载路径
const createUrlDown = (blob: Blob, name: string) => {
  const blobUrl = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = blobUrl
  a.download = name
  a.click()
  URL.revokeObjectURL(blobUrl)
}

const isValidURL = (data: itemFileType) => {
  try {
    const { hostname, origin, search } = new URL(data.url)
    if (hostname === 'oss') {
      data.url = data.url.replace(origin, ossUrl)
    }
    if (!search) {
      data.url = data.url + '?authType=3'
    }
  } catch (e) {
    console.log(e)
  }
}
