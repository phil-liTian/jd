const editdata = [
  {
    code: 'id',
    label: 'ID',
    tpye: 'input',
    ismust: true,
    default: '',
  },
  {
    code: 'nameZh',
    label: '中文描述',
    tpye: 'input',
    ismust: true,
    default: '',
  },
  {
    code: 'nameEn',
    label: '英文描述',
    tpye: 'input',
    ismust: false,
    default: '',
  },
  {
    code: 'position',
    label: '显示顺序',
    tpye: 'input',
    ismust: true,
    default: 0,
  },
]
const adddata = [
  {
    code: 'nameZh',
    label: '中文描述',
    tpye: 'input',
    ismust: true,
    default: '',
  },
  {
    code: 'nameEn',
    label: '英文描述',
    tpye: 'input',
    ismust: false,
    default: '',
  },
  {
    code: 'position',
    label: '显示顺序',
    tpye: 'input',
    ismust: true,
    default: 0,
  },
]
export default {
  adddata,

  editdata,
}
