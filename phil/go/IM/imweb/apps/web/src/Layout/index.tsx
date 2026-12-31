/*
 * @Author: phil
 * @Date: 2026-06-02 20:57:08
 */
import React, { useEffect } from "react";
import { IMApp } from "imcore";
import { Provider } from "imcore";
import { MainPage } from "../Pages/Main";
import { getSid } from "imcore";


export default function AppLayout() {
    useEffect(() => {
        const onLogin = () => {
            const sid = getSid()
            window.location.href = `/?sid=${sid}`
            Notification.requestPermission()
        }
    }, [])

    return <Provider create={() => IMApp.shared} render={(_vm: IMApp): any => {
        if (!IMApp.shared.isLogined() || window.location.pathname === '/login') {
            const loginComponent = IMApp.route.get("/login")
            if (!loginComponent) {
                return <div>没有登录模块！</div>
            }
            return loginComponent
        }
        return <MainPage />
    }} />
}
