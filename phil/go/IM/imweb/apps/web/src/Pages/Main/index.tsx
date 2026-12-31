import { IMApp, Menus, Provider, IMLayout } from "imcore";
import React from "react";
import "./index.css"
import MainVM from "./vm";


interface MainContentLeftProps {
    vm: MainVM
}

function MainContentLeft({ vm }: MainContentLeftProps) {
    return <>
        {vm.historyRoutePaths.map((routePath, i) => {
            const Cpt = IMApp.route.get(routePath)
            return (
                <div key={i} style={{ display: routePath === vm.currentMenus?.routePath ? "block" : "none", width: "100%", height: "100%" }}>
                    {React.isValidElement(Cpt) ? Cpt : undefined}
                </div>
            )
        })}
    </>
}

interface SidebarProps {
    vm: MainVM
}

function MainSidebar({ vm }: SidebarProps) {
    const menus = vm.menusList
    return (
        <div className="im-main-sidebar">
            {menus.map((m: Menus) => (
                <div
                    key={m.id}
                    className={`im-main-sidebar-item ${vm.currentMenus?.id === m.id ? 'active' : ''}`}
                    onClick={() => {
                        vm.currentMenus = m;
                        if (m.onPress) {
                            m.onPress();
                        } else {
                            IMApp.routeLeft.popToRoot();
                        }
                    }}
                >
                    {vm.currentMenus?.id === m.id ? m.selectedIcon : m.icon}
                    {m.badge && m.badge > 0 ? <span className="im-main-sidebar-badge">{m.badge}</span> : null}
                </div>
            ))}
        </div>
    )
}

export function MainPage() {
    return <Provider create={() => new MainVM()} render={(vm: MainVM) => {
        return (
            <div className="im-main">
                <MainSidebar vm={vm} />
                <IMLayout
                    contentLeft={<MainContentLeft vm={vm} />}
                    contentRight={<div className="im-main-chat-empty">选择一个会话开始聊天</div>}
                    onLeftContext={(ctx) => {
                        IMApp.routeLeft.setPush = (view) => ctx.push(view)
                        IMApp.routeLeft.setReplaceToRoot = (view) => ctx.replaceToRoot(view)
                        IMApp.routeLeft.setPop = () => ctx.pop()
                        IMApp.routeLeft.setPopToRoot = () => ctx.popToRoot()
                    }}
                    onRightContext={(ctx) => {
                        IMApp.routeRight.setPush = (view) => ctx.push(view)
                        IMApp.routeRight.setReplaceToRoot = (view) => ctx.replaceToRoot(view)
                        IMApp.routeRight.setPop = () => ctx.pop()
                        IMApp.routeRight.setPopToRoot = () => ctx.popToRoot()
                    }}
                />
            </div>
        )
    }}>
    </Provider>
}
