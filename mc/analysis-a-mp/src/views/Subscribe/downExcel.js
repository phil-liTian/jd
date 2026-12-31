export function downExcel(col, props, tableData) {
  import('@/vendors/Export2Excel').then(excel => {
    let hd = col
    import('@/vendors/Export2Excel').then(excel => {
      const multiHeader = []
      const header = hd
      const data = formatClosedJson(col, props, tableData)
      const merges = []
      excel.export_json_to_excel({
        filename: '推送汇总',
        multiHeader,
        header,
        data,
        merges,
      })
    })
  })
}

function formatClosedJson(col, props, tableData) {
  return tableData.map(t =>
    props.map(j => {
      let val = t[j]
      if (val == 'Email') {
        val = '邮件'
      }
      if (val == 'WeChat') {
        val = '微信模板消息'
      }
      if (val == 'Mobile') {
        val = '短信'
      }
      if (val !== '-' && typeof val === 'number' && !isNaN(Number(val))) {
        return Number(val)
      } else {
        return val
      }
    })
  )
}
