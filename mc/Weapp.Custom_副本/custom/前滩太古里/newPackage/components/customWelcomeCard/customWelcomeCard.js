// var plugin = requirePlugin('chatbot')
var plugin = null
try {
  plugin = requirePlugin('chatbot')
} catch (e) {
  console.log(e)
}
import common from '../../../utils/common.js'
Component({
  properties: {
    msg: Object,
    robotHeader: String,
  },

  data: {
    content: [],
  },
  lifetimes: {
    ready: function () {
      var content = this.data.msg.content
      if ((typeof content) === 'string') {
        content = [{
          'content': [{
            'type': 'txt',
            'text': content,
          }],
        }]
        this.setData({
          content: content,
        })
      } else if ((typeof content) === 'object') {
        this.setData({
          content: content,
        })
      }
    },
  },
  methods: {
    quickQuery: function (e) {
      const chat = plugin.getChatComponent()
      chat.send(e.currentTarget.dataset.query)
    },
    iconClick: function (e) {
      if(e.currentTarget.dataset.query.type=='gopage'){
        common.goRoutePage(e.currentTarget.dataset.query.url)
      }
      if(e.currentTarget.dataset.query.type=='link'){
        const chat = plugin.getChatComponent()
        chat.send(e.currentTarget.dataset.query.text)
      }
    },
    scroll (e) {
      console.log(e)
    },
  },
})