import Layout from "@/layout";
const dfxtd = [
    {
        path: "/a/custom/dfxtd",
        component: Layout,
        redirect: "/a/custom/dfxtd/company",
        children: [
            {
                path: "company",
                component: () => import("@/views/custom/dfxtd/company.vue"),
                name: "dfxtdCompany",
                meta: { title: "公司管理", icon: "company", affix: true, mall: true }
            },
            {
                path: "employee",
                component: () => import("@/views/custom/dfxtd/employee.vue"),
                name: "dfxtdEmployee",
                meta: { title: "员工管理", icon: "employee", affix: true, mall: true }
            },
            {
                path: "audit",
                component: () => import("@/views/custom/dfxtd/audit.vue"),
                name: "dfxtdAudit",
                meta: { title: "审核管理", icon: "audit", affix: true, mall: true }
            },
            {
                path: "activityList",
                component: () => import("@/views/custom/dfxtd/activityList.vue"),
                name: "DFXTDInviteActivityList",
                meta: { title: "邀新活动列表", icon: "custom", affix: true, mall: true }
              },
              {
                path: "activityDetail",
                component: () => import("@/views/custom/dfxtd/activityDetail.vue"),
                name: "DFXTDInviteActivityaDetail",
                meta: { title: "邀新活动详情", icon: "custom", affix: true, mall: true }
              },
              {
                path: "inviteRecordList",
                component: () => import("@/views/custom/dfxtd/inviteRecordList.vue"),
                name: "DFXTDInviteRecordList",
                meta: { title: "邀新记录列表", icon: "custom", affix: true, mall: true }
              }
        ]
    }
];
export default dfxtd;