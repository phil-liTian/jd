/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该商场未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

 import Layout from "@/layout";
 const userinfo = [
   {
     path: "/userinfo",
     component: Layout,
     redirect: "/userinfo/fieldsetting",
     children: [
         {
             path: "fieldsetting",
             name: "fieldSettingList",
             component: () => import("@/views/userinfo/fieldsetting"),
             meta: {
               title: "会员资料字段配置",
               icon: "list",
               appid: 8,
               PermissionName: 'UserInfoFieldSettingList'
             },
        }
     ],
     // hidden: true,
   },
 ];
 export default userinfo;
 