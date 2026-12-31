import { IMApp, Menus, ProviderListener } from "imcore";

export default class MainVM extends ProviderListener {
    private _currentMenus?: Menus;
    private _historyRoutePaths: string[] = [];

    didMount(): void {
        if (IMApp.route.currentPath) {
            for (const menus of this.menusList) {
                if (menus.routePath === IMApp.route.currentPath) {
                    this.currentMenus = menus;
                    break;
                }
            }
        }
    }

    get menusList() {
        return IMApp.menus.menusList();
    }

    get currentMenus(): Menus | undefined {
        return this._currentMenus;
    }

    get historyRoutePaths() {
        return this._historyRoutePaths;
    }

    set currentMenus(menus: Menus | undefined) {
        this._currentMenus = menus;
        if (menus) {
            if (this._historyRoutePaths.indexOf(menus.routePath) === -1) {
                this._historyRoutePaths.push(menus.routePath);
            }
        }
        this.notifyListener();
    }
}
