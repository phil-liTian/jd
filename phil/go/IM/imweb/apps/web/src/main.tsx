/*
 * @Author: phil
 * @Date: 2026-06-02 20:56:54
 */
import React from 'react'
import ReactDOM from 'react-dom/client'
import './app.css'
import App from './App'
import { IMApp, BaseModule } from 'imcore'
import { LoginModule } from 'imlogin'
import { ContactsModule } from 'imcontacts'
import { DataSourceModule } from 'imdatasource'

const apiURL = "http://localhost:3002/api/v1/"

IMApp.apiClient.config.apiURL = apiURL
IMApp.apiClient.config.tokenCallback = () => IMApp.loginInfo.token

IMApp.loginInfo.load()

IMApp.shared.registerModule(new LoginModule())
IMApp.shared.registerModule(new DataSourceModule())
IMApp.shared.registerModule(new ContactsModule())
IMApp.shared.registerModule(new BaseModule())

IMApp.shared.startup()

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <App />
  </React.StrictMode>
)
