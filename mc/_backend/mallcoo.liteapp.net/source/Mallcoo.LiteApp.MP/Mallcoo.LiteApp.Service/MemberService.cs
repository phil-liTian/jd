using Mallcoo.LiteApp.Alipay;
using Mallcoo.LiteApp.AlipayEntity.Member;
using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service
{
    public class MemberService
    {
        private MemberUtil memberUtil = new MemberUtil(new LiteLogService());
        private AliMemberUtil aliMemberUtil = new AliMemberUtil(new LiteLogService());

        /// <summary>
        /// 微信体验者管理
        /// </summary>
        /// <param name="bindWechatId"></param>
        /// <param name="unBindWechatId"></param>
        /// <param name=""></param>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task ExpManage(string bindWechatId, string unBindWechatId, string miniToken)
        {
            if (!string.IsNullOrEmpty(bindWechatId))
            {
                BindTesterRequest requestBind = new BindTesterRequest()
                {
                    access_token = miniToken,
                    wechatid = bindWechatId
                };
                var resultBind = await memberUtil.BindTester(requestBind);
                if (resultBind.errcode == 85003)
                {
                    //绑定用户失败
                    throw new McException(Code.ApiReponseCode.BindTesterFail, WxErrorCode.BindTesterExceedLimit.GetDesc());
                }
                else if (resultBind.errcode == 85004)
                {
                    //绑定用户失败
                    throw new McException(Code.ApiReponseCode.BindTesterFail, WxErrorCode.TesterBinded.GetDesc());
                }
                else if (resultBind.errcode != 0)
                {
                    throw new McException(Code.ApiReponseCode.BindTesterFail, resultBind.errmsg);
                }
            }

            if (!string.IsNullOrEmpty(unBindWechatId))
            {
                UnBindTesterRequest requestUnbind = new UnBindTesterRequest()
                {
                    access_token = miniToken,
                    wechatid = unBindWechatId
                };
                var resultUnbind = await memberUtil.UnBindTester(requestUnbind);
                if (resultUnbind.errcode != 0)
                {
                    //解绑用户失败
                    throw new McException(Code.ApiReponseCode.UnBindTesterFail, resultUnbind.errmsg);
                }
            }
        }


        /// <summary>
        /// 支付宝体验者管理，当前暂时实现解绑功能
        /// </summary>
        /// <param name="bindAliId"></param>
        /// <param name="role"></param>
        /// <param name="miniToken"></param>
        /// <returns></returns>
        public async Task AliExpManage(string bindAliId, string role, string miniToken)
        {
            if (!string.IsNullOrEmpty(bindAliId))
            {
                AppMembersCreateEntity appMembersCreateEntity = new AppMembersCreateEntity()
                {
                    authToken = miniToken,
                    logon_id = bindAliId,
                    role = role
                };
                var resultBind = await aliMemberUtil.AppMembersCreate(appMembersCreateEntity);
                if (!resultBind.IsSuccess())
                {
                    throw new McException(ApiReponseCode.BindTesterFail, resultBind.msg);
                }
            }
        }



        /// <summary>
        /// 体验者列表查询
        /// </summary>
        /// <returns></returns>
        public async Task<List<string>> ExpList(string miniToken)
        {
            MemberAuthRequest request = new MemberAuthRequest()
            {
                access_token = miniToken,
                action = "get_experiencer"
            };
            var result = await memberUtil.MemberAuth(request);
            if (result.errcode != 0)
            {
                //获取体验者列表失败
                throw new McException(Code.ApiReponseCode.GetExpListFail, result.errmsg);
            }
            return result.members.Select(l => l.userstr).ToList();
        }
    }
}
