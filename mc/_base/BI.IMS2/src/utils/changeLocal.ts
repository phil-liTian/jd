import dayjs from 'dayjs'
type LocalTypes = 'cn' | 'en'
function changeLoacal(type: LocalTypes) {
  if (type === 'cn') {
    //中文
    dayjs.locale('zh-cn')
  } else if (type === 'en') {
    //英文
    dayjs.locale('en')
  }
}
export default {
  changeLoacal,
}
