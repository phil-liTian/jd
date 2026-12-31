import React from 'react'
import { IMApp, Menus, Provider, ChatList } from 'imcore'
import { ContactsList } from 'imcontacts'
import AppLayout from './Layout'
import { WKSDK } from 'wukongimjssdk'

function App() {
  registerMenus()
  return <AppLayout />
}

function registerMenus() {
  WKSDK.shared().conversationManager.addConversationListener(() => {
    IMApp.menus.refresh()
  })

  IMApp.menus.register("chat", (_context) => {
    const m = new Menus(
      "chat", "/", "会话",
      <span style={{ color: '#fff', fontSize: 20 }}>💬</span>,
      <span style={{ color: '#E46342', fontSize: 20 }}>💬</span>
    )
    let badge = 0
    for (const c of WKSDK.shared().conversationManager.conversations) {
      badge += c.unread
    }
    m.badge = badge
    return m
  }, 1000)

  IMApp.menus.register("contacts", (_param) => {
    const m = new Menus(
      "contacts", "/contacts", "通讯录",
      <span style={{ color: '#fff', fontSize: 20 }}>👥</span>,
      <span style={{ color: '#E46342', fontSize: 20 }}>👥</span>
    )
    m.badge = IMApp.shared.getFriendApplysUnreadCount()
    return m
  }, 4000)

  IMApp.route.register("/contacts", () => <ContactsList />)
  IMApp.route.register("/", () => <ChatList />)
}

export default App
