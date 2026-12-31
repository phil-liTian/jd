// const projectList = {
//     m: "1",
//     e: "success",
//     d: {
//       bizCode: 1,
//       data: {
//         list: [
//           {
//             id: "1",
//             name: "天津吾悦",
//           },
//           {
//             id: "2",
//             name: "上海吾悦",
//           },
//           {
//             id: "2",
//             name: "厦门吾悦",
//           },
//         ]
//       },
//       msg: "success",
//     },
//   };

// const bonusPoolPage = {
//     m: 1,
//     e: "success",
//     d: {
//         bizCode: 1,
//         msg: "success",
//         data: {
//             pageIndex: 1,
//             pageSize: 20,
//             totalCount: 1,
//             list: [
//                 {
//                     id: 1,
//                     name: "积分池111",
//                     bizStatus: 1,
//                     bizStatusDesc: "正常",
//                     projects: [
//                         {
//                             id: 1,
//                             name: "写字楼1111"
//                         },
//                         {
//                             id: 2,
//                             name: "写字楼222"
//                         }
//                     ]
//                 }
//             ]
//         }
//     }
//   };

// const bonusPoolGetDetailById = {
//     m: 1,
//     e: "success",
//     d: {
//         bizCode: 1,
//         msg: "success",
//         data: {
//             id:1,
//             name: "积分池111",
//             bizStatus: 1
//         }
//     }
// };

// const bonusPoolUpdate = {
//     m: 1,
//     e: "success",
//     d: {
//         bizCode: 1,
//         msg: "success",
//         data: null
//     }
// };

// const bonusClearRuleList = {
//     m: 1,
//     e: "success",
//     d: {
//         bizCode: 1,
//         msg: "success",
//         data: [
//             {
//                 clearTime: "2020-09-03 11:22:46",
//                 clearYear: 0,
//                 clearEndTime: "2020-09-03 11:22:46",
//                 upVersion: 1
//             }
//         ]
//     }
// };

// const bonusClearRuleUpdate = {
//     m: 1,
//     e: "success",
//     d: {
//         bizCode: 1,
//         msg: "success",
//         data: null
//     }
// };

// const getBonusConfigDetail = {
//     m: 1,
//     e: "success",
//     d: {
//         bizCode: 1,
//         msg: "success",
//         data: {
//             id:1,
//             bonusExDeadline: 7,
//             bonusLimitSetting: 1
//         }
//     }
// }
// const updateBonusConfig ={
//     m: 1,
//     e: "success",
//     d: {
//         bizCode: 1,
//         msg: "success",
//         data: null
//     }
// }


// const getBonusClearRemindDetail ={
//     m: 0,
//     e: "success",
//     d: {
//         bizCode: 1,
//         msg: "success",
//         data: {
//             bonusClearRemind: {
//                 id: 1,
//                 bcrtype: 1,
//                 isOpenRemind: 1,
//                 bonusClearDay: 3,
//                 sendMsgTime: "2020-09-04T18:08:41.738"
//             },
//             bonusClearInform: {
//                 id: 2,
//                 bcrtype: 2,
//                 isOpenRemind: 0,
//                 bonusClearDay: 0,
//                 sendMsgTime: "2020-09-04T18:09:16.536"
//             }
//         }
//     }
// }


//   module.exports = [
//     {
//       url: "/project/baselist/bygroup",
//       type: "get",
//       response: (config) => {
//         return projectList;
//       },
//     },
//     {
//       url: "/bonuspool/page",
//       type: "post",
//       response: (config) => {
//         return bonusPoolPage;
//       },
//     },
//     {
//       url: "/bonuspool/getDetail/ById",
//       type: "get",
//       response: (config) => {
//         return bonusPoolGetDetailById;
//       },
//     },
//     {
//       url: "/bonuspool/update",
//       type: "post",
//       response: (config) => {
//         return bonusPoolUpdate;
//       },
//     },



//     {
//       url: "/bonusclearrule/list",
//       type: "post",
//       response: (config) => {
//         return bonusClearRuleList;
//       },
//     },
//     {
//       url: "/bonusclearrule/update",
//       type: "post",
//       response: (config) => {
//         return bonusClearRuleUpdate;
//       },
//     },



//     {
//         url: "/bonusconfig/getdetail",
//         type: "post",
//         response: (config) => {
//           return getBonusConfigDetail;
//         },
//       },
//       {
//         url: "/bonusconfig/update",
//         type: "post",
//         response: (config) => {
//           return updateBonusConfig;
//         },
//       },



//       {
//         url: "/bonusclearremind/getdetail",
//         type: "post",
//         response: (config) => {
//           return getBonusClearRemindDetail;
//         },
//       },
//       {
//         url: "/bonusclearremind/update",
//         type: "post",
//         response: (config) => {
//           return updateBonusClearRemind;
//         },
//       },
//   ];
  