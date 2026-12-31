<!--
 * @Author: phil
 * @Date: 2025-07-18 16:04:08
-->

1. 左侧切换 线上咨询、客服助手 时 传 type: online | selfService
2. 切换会话时 传 type: changeUser
3. 点击ai生成工单 需要获取chat的内容


切换线上咨询和客服助手时 通过ref调用change方法
```
this.$refs.chatRightSiderRef.change('changeTab', { tabType: 'online' | 'selfService' })
```

切换用户 
```
this.$refs.chatRightSiderRef.change('changeUser', { userId: '' })
```

需要chat content
```
 <chat-right-sider ref="chatRightSiderRef" @send="handleSend" @update:aiContent="handleAiContent" />

this.$refs.chatRightSiderRef.change('aiChatContent', {
  content: ['asdas'],
  attachment: []
})
```
