import axios from 'axios'

// create an axios instance
const service = axios.create({
  timeout: 50000, // request timeout
  headers: { 'Content-Type': 'application/json' },
  responseType: 'blob',
})


function request(opts) {
  debugger
  const opts_mixin = { method: 'GET', ...opts }
  return new Promise(function(resolve, reject) {
    return service({
      method: opts_mixin.method,
      data: opts_mixin.data,
      url: opts_mixin.url,
    })
      .then(res => {
        // resolve(res.data)
        if (res.data.size === 0) {
          console.log('下载失败')
        } else {
          let blob = new Blob([res.data], {type: 'application/zip'})
          // let blob = new Blob([res.data], {type: 'application/vnd.ms-excel'})
          let url = window.URL.createObjectURL(blob)
          const link = document.createElement('a') // 创建a标签
          link.href = url
          //link.download = `订单导出${new Date().toLocaleString()}.xlsx` // 重命名文件
          link.download = `订单导出${new Date().toLocaleString()}.zip` // 重命名文件
          link.click()
          URL.revokeObjectURL(url) // 释放内存
        }
      })
      .catch(error => {
        console.log('下载失败'+ error)
      })
  })

  // axios({
  //   method: 'GET',
  //   url: '/api/download',
  //   params: {
  //     reportRuleId: row.reportRuleId
  //   },
  //   // 如产生第五点问题，试试用下面这句解决
  //   // paramsSerializer: params => { return qs.stringify(params, { arrayFormat: 'brackets' }) }
  //   responseType: 'blob'
  // }).then(response => {
  //   if (response.data.size === 0) {
  //     console.log('下载失败')
  //   } else {
  //     let blob = new Blob([response.data], {type: 'application/zip'})
  //     let url = window.URL.createObjectURL(blob)
  //     const link = document.createElement('a') // 创建a标签
  //     link.href = url
  //     link.download = '清单文件' // 重命名文件
  //     link.click()
  //     URL.revokeObjectURL(url) // 释放内存
  //   }
  // }).catch(error => this.$message.error(error) )

}

export default request
