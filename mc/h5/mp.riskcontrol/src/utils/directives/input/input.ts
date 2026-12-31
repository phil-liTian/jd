import type { DirectiveBinding, VNode } from 'vue'

interface CustomVNode extends VNode {
  locking?: boolean;
}

interface CustomHTMLElement extends HTMLElement {
  onkeyup: (this: HTMLElement, ev: KeyboardEvent) => any;
}

export default {
  created(el: HTMLElement, binding: DirectiveBinding, vnode: CustomVNode) {
    const input = (el.querySelector('.el-input__inner') || el.querySelector('.el-textarea__inner') || el.querySelector('.el-input-tag__input') || el) as CustomHTMLElement

    input.addEventListener('compositionstart', () => {
      vnode.locking = true //解决中文输入双向绑定失效
    })

    input.addEventListener('compositionend', () => {
      vnode.locking = false //解决中文输入双向绑定失效
      input.dispatchEvent(new Event('input'))
    })

    //输入监听处理
    input.onkeyup = () => {
      if (vnode.locking) {
        return
      }
      // v-input.num
      if (binding.modifiers.num) {
        //只能输入数字（开头可以多个0）
        onlyNum(input)
      }
      //v-input.num_point
      else if (binding.modifiers.num_point) {
        //只能输入数字+小数点（可以多个小数点）
        onlyNumPoint(input)
      }
      //v-input.float
      else if (binding.modifiers.float) {
        //只能输入浮点型（只能一个小数点）
        onlyFloat(input, binding.value)
      }
      //v-input.int
      else if (binding.modifiers.int) {
        //只能输入整数（0+正整数）（开头不能多个0）
        onlyInt(input)
      }
      //v-input.intp
      else if (binding.modifiers.intp) {
        //只能输入正整数
        onlyIntp(input)
      }
      //v-input.int_float
      else if (binding.modifiers.int_float) {
        //只能输入负整数、0和正整数, 正负浮点型
        onlyIntFloat(input, binding.value)
      }
      //v-input.alp
      else if (binding.modifiers.alp) {
        //只能输入字母
        onlyAlp(input)
      }
      //v-input.num_alp
      else if (binding.modifiers.num_alp) {
        //只能输入数字+字母
        onlyNumAlp(input)
      }
      //v-input.arith
      else if (binding.modifiers.arith) {
        //四则运算符+数字
        onlyArith(input)
      }
      input.dispatchEvent(new Event('input'))
    }

    //数字
    function onlyNum(input) {
      input.value = input.value.replace(/\D+/g, '')
    }
    //整数(0+正整数)
    function onlyInt(input) {
      let value = input.value
      value = value.replace(/\D+/g, '')
      input.value = value ? Number(value).toString() : value //去掉开头多个0
      // input.value = value && value !== '0'  ? value.replace(/^0+/, '') : value //去掉开头多个0
    }
    //正整数
    function onlyIntp(input) {
      if (!/^[1-9][0-9]*$/.test(input.value)) {
        let value = input.value.replace(/\D+/g, '')
        if (value && value.substring(0, 1) === '0') {
          //0开头去除0
          value = value.substring(1)
        }

        input.value = value
      }
    }

    //数字+小数点
    function onlyNumPoint(input) {
      input.value = input.value.replace(/[^\d.]/g, '')
    }

    //浮点型
    // eslint-disable-next-line no-unused-vars
    function onlyFloat(input, n) {
      let value = input.value
      value = value.replace(/[^\d.]/g, '')
      value = value.replace(/^\./g, '')
      value = value.replace('.', '$#$').replace(/\./g, '').replace('$#$', '.')
      if (n && Number(n) > 0) {
        //限制n位
        var d = new Array(Number(n)).fill(`\\d`).join('')
        // eslint-disable-next-line no-useless-escape
        var reg = new RegExp(`^(\\-)*(\\d+)\\.(${d}).*$`, 'ig')
        value = value.replace(reg, '$1$2.$3')
      }
      if (value && !value.includes('.')) {
        value = Number(value).toString() //去掉开头多个0
        // value = value.replace(/^0+/, '') //去掉开头多个0
      }
      input.value = value
    }
    //字母
    function onlyAlp(input) {
      input.value = input.value.replace(/[^A-Za-z]/g, '')
    }
    //数字+字母
    function onlyNumAlp(input) {
      input.value = input.value.replace(/[^A-Za-z0-9]/g, '')
    }

    //四则运算+-*/()数字
    function onlyArith(input) {
      let value = input.value
      if (value) {
        input.value = value.split('').reduce((prev, cur) => {
          // eslint-disable-next-line no-useless-escape
          if (/^[\d|\-|\+|\*|\/|\.|\(|\)]+$/.test(cur)) {
            return prev + cur
          }
          return prev
        }, '')
      }
    }

    //负整数、0和正整数，支持小数，允许空字符和首位负号
    function onlyIntFloat(input, decimalPlaces) {
      let value = input.value;
      
      // 去除中文字符
      value = value.replace(/[\u4e00-\u9fa5]/g, '');
      
      // 如果输入为空、只有一个负号或为'0'，直接返回
      if (value === '' || value === '-' || value === '0') {
        input.value = value;
        return;
      }
      
      // 只保留数字、负号和小数点
      value = value.replace(/[^\d.-]/g, '');
      
      // 处理负号
      if (value.startsWith('-')) {
        // 如果以负号开头，只保留第一个负号
        value = '-' + value.substring(1).replace(/-/g, '');
      } else {
        // 如果不以负号开头，去掉所有负号
        value = value.replace(/-/g, '');
      }
      
      // 处理小数点
      const parts = value.split('.');
      if (parts.length > 2) {
        // 如果有多个小数点，只保留第一个
        value = parts[0] + '.' + parts.slice(1).join('');
      }
      
      // 去掉开头的多个0，但保留单个0
      if (value.startsWith('-')) {
        // 对于负数，保留负号，去掉紧跟负号后的多个0
        value = '-' + value.substring(1).replace(/^0+/, '0').replace(/^0+([1-9])/, '$1');
      } else {
        // 对于正数，去掉开头的多个0，但保留单个0
        value = value.replace(/^0+/, '0').replace(/^0+([1-9])/, '$1');
      }
      
      // 处理小数位数
      if (decimalPlaces && Number(decimalPlaces) >= 0) {
        const parts = value.split('.');
        if (parts.length === 2) {
          parts[1] = parts[1].slice(0, Number(decimalPlaces));
          value = parts.join('.');
        }
      }
      
      // 如果只有一个小数点，则在前面加0
      if (value === '.') {
        value = '0.';
      }
      
      // 如果是小数，确保小数点前有数字
      if (value.startsWith('.')) {
        value = '0' + value;
      }
      
      // 更新输入框的值
      input.value = value;
    }
  },
}


