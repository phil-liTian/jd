export function parseTime(time: any, cFormat: string): string {
  if (arguments.length === 0) {
    return ''
  }
  const format = cFormat || '{y}-{m}-{d} {h}:{i}:{s}'
  let date
  if (typeof time === 'object') {
    date = time
  } else {
    if (typeof time === 'string' && /^[0-9]+$/.test(time)) {
      time = parseInt(time)
    }
    if (typeof time === 'number' && time.toString().length === 10) {
      time = time * 1000
    }
    date = new Date(time)
  }

  interface TimeContext {
    [propName: string]: any
  }
  const formatObj: TimeContext = {
    y: date.getFullYear(),
    m: date.getMonth() + 1,
    d: date.getDate(),
    h: date.getHours(),
    i: date.getMinutes(),
    s: date.getSeconds(),
    a: date.getDay(),
  }
  const time_str = format.replace(/{([ymdhisa])+}/g, (result, key) => {
    const value = formatObj[key]
    // Note: getDay() returns 0 on Sunday
    if (key === 'a') {
      return ['日', '一', '二', '三', '四', '五', '六'][value]
    }
    return value.toString().padStart(2, '0')
  })
  return time_str
}

export function formatTime(time: any, option: any): string {
  if (('' + time).length === 10) {
    time = parseInt(time) * 1000
  } else {
    time = +time
  }
  const d: any = new Date(time)
  const now = Date.now()

  const diff = (now - d) / 1000

  if (diff < 30) {
    return '刚刚'
  } else if (diff < 3600) {
    // less 1 hour
    return Math.ceil(diff / 60) + '分钟前'
  } else if (diff < 3600 * 24) {
    return Math.ceil(diff / 3600) + '小时前'
  } else if (diff < 3600 * 24 * 2) {
    return '1天前'
  }
  if (option) {
    return parseTime(time, option)
  } else {
    return d.getMonth() + 1 + '月' + d.getDate() + '日' + d.getHours() + '时' + d.getMinutes() + '分'
  }
}

interface paramContext {
  [propName: string]: any
}
export function param2Obj(url: string): paramContext {
  const search = url.split('?')[1]
  if (!search) {
    return {}
  }
  return JSON.parse('{"' + decodeURIComponent(search).replace(/"/g, '\\"').replace(/&/g, '","').replace(/=/g, '":"').replace(/\+/g, ' ') + '"}')
}

export const mcSession = {
  //存储
  set: function (key: string, value: any) {
    sessionStorage.setItem(key, JSON.stringify(value));
  },
  //取出数据
  get: function (key: string) {
    const res: any = sessionStorage.getItem(key);
    return res != 'undefined' ? JSON.parse(res) : '';
  },
  // 删除数据
  remove: function (key: string) {
    sessionStorage.removeItem(key);
  }
};

export const editorconfig = {
  htmlSupport: {
    allow: [
      {
        name: /.*/,
        attributes: true,
        classes: true,
        styles: true,
      },
    ],
  },
  toolbar: {
    items: [
      'heading',
      '|',
      'bold',
      'italic',
      'underline',
      'strikethrough',

      'fontFamily',
      'fontsize',
      'fontColor',
      'fontBackgroundColor',
      'link',

      '|',
      //'indent',
      //'outdent',
      'bulletedList',
      'numberedList',
      'alignment',

      'uploadImage',
      'insertTable',

      'sourceEditing',
      'undo',
      'redo',

      'code',
      'subscript',
      'superscript',

      'specialCharacters',
      //"imageUpload",
      //'insertImage',
    ],
    removeItems: ['blockQuote', 'mediaEmbed'],
  },
  link: {
    addTargetToExternalLinks: true,
  },
  list: {
    properties: {
      styles: true,
      startIndex: true,
      reversed: true,
    },
  },
  shouldNotGroupWhenFull: true,

  placeholder: '请输入模板内容',
  language: 'zh-cn',
  fontSize: {
    options: ['9px', '10px', '11px', '12px', '13px', '14px', '15px'],
  },
  fontColor: {
    // Display 6 columns in the color grid.
    columns: 6,
    // And 12 document colors (2 rows of them).
    documentColors: 12,
  },
}

export { uploadSuccess, formatImgUrl, parseFilePath, uploadFile, uploadImg } from './img'
