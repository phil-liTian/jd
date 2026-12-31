
const common = require('../../../../utils/common.js')
Component({

  /**
   * 组件的属性列表
   */
  properties: {
    text: {
      type: String,
      value: '',
      observer (newVal, oldVal) {
        if(newVal){
          this.handleUIObj(newVal)
        }
      }
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    richTextNodes:[],
  },
  ready () {
   
  },

  /**
   * 组件的方法列表
   */
  methods: {
    handleUIObj(text) {
      if(!text) return;
      this.processText(text)
    },
    callPhone(e) {
      const phone = e.target.dataset.content
      wx.makePhoneCall({
        phoneNumber: phone,
      });
    },
    gotoPage(e) {
      const url = e.target.dataset.content
      common.goRoutePage(url)
    },
    processText: function(text) {
      const Regex = /((1[3-9]\d{9})|((\d{3,4}-)?\d{7,8})|<a href="(.*?)">(.*?)<\/a>)/ig // 匹配大陆手机号和座机号（含区号）
      const phoneRegex = /((1[3-9]\d{9})|((\d{3,4}-)?\d{7,8}))/g
      const urlRegex = /<a href="(.*?)">(.*?)<\/a>/g;
      let match;
      let offset = 0;
      const richTextNodes = [];

      while ((match = Regex.exec(text)) !== null) {
        console.log(match)
        if (offset !== match.index) {
          richTextNodes.push({ type: 'text', text: text.slice(offset, match.index) });
        }
        let obj = {}
        if (phoneRegex.test(match[0])) {
          obj = {
            type: match[0].match(phoneRegex) ? 'phone' : 'text',
            phone: match[0],
          }
        } else {
          let matches;
          while ((matches = urlRegex.exec(match[0])) !== null) {
            obj = {
              type: 'link',
              url: matches[1],
              text: matches[2]
            };
          }
        }
        richTextNodes.push(obj);
        offset = match.index + match[0].length;
      }

      if (offset < text.length) {
        richTextNodes.push({ type: 'text', text: text.slice(offset) });
      }
      this.setData({ richTextNodes });
    },
  },
  pageLifetimes: {

  },
  lifetimes: {
    attached () {

    },
    detached () {
      
    },
  },
})