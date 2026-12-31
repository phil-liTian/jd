/*
 * @Descripttion:
 * @Author: yangbinbin
 * @Date: 2024-03-04 19:37:20
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-03-14 19:12:14
 */
module.exports = {
  // 消费助手
  assistant: [
    {
      rule: '/a\\/view\\/assistant2\\/\\d*\\/index',
      path: '/views/consumeAssistant2.0/pages/chat/chat',
      auth: false,
      meta: {
        mrk: '1e2032',
        businessSrc: 42,
      },
    },
    {
      rule: '/a\\/view\\/assistant2\\/\\d*\\/messageBox',
      path: '/views/consumeAssistant2.0/pages/chat-box/index',
      auth: true,
      meta: {
        mrk: '5c01ef',
        businessSrc: 42,
      },
    },
    {
      rule: '/a\\/view\\/assistant\\/\\d*\\/index',
      path: '/views/consumeAssistant/pages/chat/chat',
      auth: false,
      meta: {
        mrk: '1e2032',
        businessSrc: 42,
      },
    },
    {
      rule: '/a\\/view\\/assistant\\/\\d*\\/messageBox',
      path: '/views/consumeAssistant/pages/chat-box/index',
      auth: true,
      meta: {
        mrk: '5c01ef',
        businessSrc: 42,
      },
    },
  ],
}
