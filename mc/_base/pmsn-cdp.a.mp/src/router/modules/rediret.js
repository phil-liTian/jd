/**兼容老站点路由 */
const rediret = [
    {
        path: "/account/password",
        redirect: "/account/editpwd",
    },
    {
        path: "/account/password/",
        redirect: "/account/editpwd",
    },
    {
        path: "/Account/Password/",
        redirect: "/account/editpwd",
    },
    {
        path: "/Home/PermissionError",
        redirect: "/noauth",
    },
    {
        path: "/Home/MallError",
        redirect: "/mallerror",
    },
    {
        path: "/Home/ShopError",
        redirect: "/shoperror",
    }
];
export default rediret;
