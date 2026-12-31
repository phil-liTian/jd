//时间格式转换
export function formatTime(time, format = "yyyy-MM-dd HH:mm:ss") {
  if (!time) {
    return "";
  }
  let data = new Date(time)
  if (data == null) {
    return null
  }
  let dt = new Date(data)
  let yyyy = dt.getFullYear()
  let MM = (dt.getMonth() + 1).toString().padStart(2, '0')
  let dd = dt.getDate().toString().padStart(2, '0')
  let HH = dt.getHours().toString().padStart(2, '0')
  let mm = dt.getMinutes().toString().padStart(2, '0')
  let ss = dt.getSeconds().toString().padStart(2, '0')
  let timeStr = format.replace("yyyy", yyyy).replace("MM", MM).replace("dd", dd)
    .replace("HH", HH).replace("mm", mm).replace("ss", ss)
  return timeStr
}



//小程序-业务
export const liteappBusinessType = [
  { id: 2, name: "券码导出" }
]

//小程序-打开环境
export const liteappEnvironmentType = [
  {id:1, name:"使用H5环境"},
  {id:2, name:"使用小程序环境"}
]