import checkIDCard from './checkIDCard'

// 是否是正确的护照编号
// 规则：因私普通护照：14/15+7位数，G+8位数;因公普通护照：P.+7位数;公务护照：S.+7位数或者 S+8位数;外交护照：以D开头，D=diplomatic
function isPassPortCard(value) {
  const regRule = RegExp(/^([a-zA-z]|[0-9]){5,17}$/)
  return regRule.test(value)
}

// 是否是正确的港澳通行证编号
// 规则：字母 + 6到10位数字 + 任意字符（可选）
function isHKMacaoCard(value) {
  const regRule = RegExp(/^([A-Z]\d{6,10}(\w1)?)$/)
  return regRule.test(value)
}

// 是否是正确的台湾通行证编号
// 规则：字母 + 8数字
function isTaiwanCard(value) {
  const regRule = RegExp(/^\d{8}|^[a-zA-Z0-9]{10}|^\d{18}$/)
  return regRule.test(value)
}

// 是否是正确的军官证编号
// 规则：军/兵/士/文/职/广/（其他中文） + "字第" + 4到8位字母或数字 + "号"
function isOfficerCard(value) {
  const regRule = RegExp(/^[\u4E00-\u9FA5](字第)([0-9a-zA-Z]{4,8})(号?)$/)
  return regRule.test(value)
}

//是否是密码
function isPwd(value) {
  const tPwd = /^(?=.{6,20}$)(?![0-9]+$)(?![a-zA-Z]+$)[0-9a-zA-Z]+$/ //由数字、字母组成。

  if (value !== undefined && tPwd.test(value)) {
    return true
  } else {
    return false
  }
}
//guid
function Guid(g) {
  let arr = [] //存放32位数值的数组
  if (typeof g == 'string') {
    //如果构造函数的参数为字符串
    initByString(arr, g)
  } else {
    initByOther(arr)
  }
  //返回一个值，该值指示 Guid 的两个实例是否表示同一个值。
  this.equals = function (o) {
    if (o && o.isGuid) {
      return this.toString() == o.toString()
    } else {
      return false
    }
  }

  //Guid对象的标记
  this.isGuid = function () {}

  //返回 Guid 类的此实例值的 String 表示形式。
  this.toString = function (format) {
    if (typeof format == 'string') {
      if (format == 'N' || format == 'D' || format == 'B' || format == 'P') {
        return toStringWithFormat(arr, format)
      } else {
        return toStringWithFormat(arr, 'D')
      }
    } else {
      return toStringWithFormat(arr, 'D')
    }
  }

  //由字符串加载
  function initByString(arr, g) {
    g = g.replace(/\{|\(|\)|\}|-/g, '')
    g = g.toLowerCase()
    if (g.length != 32 || g.search(/[^0-9,a-f]/i) != -1) {
      initByOther(arr)
    } else {
      for (var i = 0; i < g.length; i++) {
        arr.push(g[i])
      }
    }
  }

  //由其他类型加载
  function initByOther(arr) {
    let i = 32
    while (i--) {
      arr.push('0')
    }
  }

  /*
  根据所提供的格式说明符，返回此 Guid 实例值的 String 表示形式。
  N  32 位： xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
  D  由连字符分隔的 32 位数字 xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
  B  括在大括号中、由连字符分隔的 32 位数字：{xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx}
  P  括在圆括号中、由连字符分隔的 32 位数字：(xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx)
  */
  function toStringWithFormat(arr, format) {
    let str = ''
    switch (format) {
      case 'N':
        return arr.toString().replace(/,/g, '')
      case 'D':
        str = arr.slice(0, 8) + '-' + arr.slice(8, 12) + '-' + arr.slice(12, 16) + '-' + arr.slice(16, 20) + '-' + arr.slice(20, 32)
        str = str.replace(/,/g, '')
        return str
      case 'B':
        str = toStringWithFormat(arr, 'D')
        str = '{' + str + '}'
        return str
      case 'P':
        str = toStringWithFormat(arr, 'D')
        str = '(' + str + ')'
        return str
      default:
        return new Guid()
    }
  }
}

//Guid 类的默认实例，其值保证均为零。
Guid.empty = new Guid()

//初始化 Guid 类的一个新实例。
Guid.newGuid = function () {
  var g = ''
  var i = 32
  while (i--) {
    g += Math.floor(Math.random() * 16.0).toString(16)
  }
  return new Guid(g)
}

//是否为手机号
function isMobile(value) {
  if (value.indexOf('-') > 0 && value.split('-')[0] !== '86' && value.split('-')[1] !== 'null' && value.split('-')[1] !== '') {
    return true
  }

  const tMobile = /^1[0-9]\d{9}$/

  if (value !== undefined && value !== '' && tMobile.test(value)) {
    return true
  } else return false
}

//是否是正确的邮件格式
function isEmail(value) {
  const filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/

  if (value !== undefined && value !== '' && filter.test(value)) {
    return true
  } else {
    return false
  }
}

//是否有特殊字符（除了@和.符号）
function isSpecialChars(value) {
  const containSpecial = RegExp(/[(\~)(\!)(\！)(\#)(\$)(\￥)(\%)(\^)(\&)(\*)(\+)(\=)(\[)(\])(\{)(\})(\|)(\\)(\')(\")(\/)(\<)(\>)(\?)(\……)(\——)]+/)
  return containSpecial.test(value)
}

//内陆身份证：身份证号码为15位或者18位，15位时全为数字，18位前17位为数字，最后一位是校验位，可能为数字或字符X
function isCardNo(code) {
  // if (value !== undefined && value !== '' && tCardNo.test(value)) {
  //   return true
  // } else return false
  const city = {
    11: '北京',
    12: '天津',
    13: '河北',
    14: '山西',
    15: '内蒙古',
    21: '辽宁',
    22: '吉林',
    23: '黑龙江 ',
    31: '上海',
    32: '江苏',
    33: '浙江',
    34: '安徽',
    35: '福建',
    36: '江西',
    37: '山东',
    41: '河南',
    42: '湖北 ',
    43: '湖南',
    44: '广东',
    45: '广西',
    46: '海南',
    50: '重庆',
    51: '四川',
    52: '贵州',
    53: '云南',
    54: '西藏 ',
    61: '陕西',
    62: '甘肃',
    63: '青海',
    64: '宁夏',
    65: '新疆',
    71: '台湾',
    81: '香港',
    82: '澳门',
    91: '国外 ',
  }
  //let tip = ''
  let pass = true

  if (!code || !/^\d{6}(18|19|20)?\d{2}(0[1-9]|1[012])(0[1-9]|[12]\d|3[01])\d{3}(\d|X)$/i.test(code)) {
    //tip = '身份证号格式错误'
    pass = false
  } else if (!city[code.substr(0, 2)]) {
    //tip = '地址编码错误'
    pass = false
  } else {
    //18位身份证需要验证最后一位校验位
    if (code.length === 18) {
      code = code.split('')
      //∑(ai×Wi)(mod 11)
      //加权因子
      const factor = [7, 9, 10, 5, 8, 4, 2, 1, 6, 3, 7, 9, 10, 5, 8, 4, 2]
      //校验位
      const parity = [1, 0, 'X', 9, 8, 7, 6, 5, 4, 3, 2]
      let sum = 0
      let ai = 0
      let wi = 0
      for (var i = 0; i < 17; i++) {
        ai = code[i]
        wi = factor[i]
        sum += ai * wi
      }
      if (parity[sum % 11] != code[17]) {
        //tip = '校验位错误'
        pass = false
      }
    }
  }
  // console(tip)
  return pass
}

//香港居民身份证：Ａ１２３４５６（０）
function isCardNoForHK(str) {
  const strValidChars = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'

  if (str.length < 8) {
    return false
  }

  if (str.charAt(str.length - 3) === '(' && str.charAt(str.length - 1) === ')') {
    str = str.substring(0, str.length - 3) + str.charAt(str.length - 2) // convert to upper case
  }

  str = str.toUpperCase() // regular expression to check pattern and split

  const hkidPat = /^([A-Z]{1,2})([0-9]{6})([A0-9])$/
  const matchArray = str.match(hkidPat) // not match, return false

  if (matchArray == null) return false // the character part, numeric part and check digit part

  const charPart = matchArray[1]
  const numPart = matchArray[2]
  const checkDigit = matchArray[3] // calculate the checksum for character part

  let checkSum = 0

  if (charPart.length === 2) {
    checkSum += 9 * (10 + strValidChars.indexOf(charPart.charAt(0)))
    checkSum += 8 * (10 + strValidChars.indexOf(charPart.charAt(1)))
  } else {
    checkSum += 9 * 36
    checkSum += 8 * (10 + strValidChars.indexOf(charPart))
  } // calculate the checksum for numeric part

  for (let i = 0, j = 7; i < numPart.length; i++, j--) {
    checkSum += j * numPart.charAt(i)
  } // verify the check digit

  const remaining = checkSum % 11
  const verify = remaining === 0 ? 0 : 11 - remaining
  return verify === checkDigit || (verify === 10 && checkDigit === 'A')
}

//判断是否为空字符或null
function isNullOrEmpty(value) {
  if (value == null || String.prototype.trim.call(value) === '' || (typeof value === 'string' && (value.toLowerCase() === 'undefined' || value.toLowerCase() === 'null'))) {
    return true
  } else {
    return false
  }
}

export default {
  isPassPortCard,
  isHKMacaoCard,
  isTaiwanCard,
  isOfficerCard,
  isPwd,
  isMobile,
  isEmail,
  isSpecialChars,
  isCardNo,
  isCardNoForHK,
  isNullOrEmpty,
  Guid,
  checkIDCard: checkIDCard.checkCard,
}
