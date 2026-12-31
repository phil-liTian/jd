using Aop.Api.Request;
using Mallcoo.LiteApp.AlipayEntity.Member;
using Mallcoo.LiteApp.Business;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Alipay
{
    public class AliMemberUtil
    {
        private ILitelog liteLog;

        public AliMemberUtil(ILitelog liteLog)
        {
            this.liteLog = liteLog;
        }

        /// <summary>
        /// 应用添加成员
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<AppMembersCreateResponse> AppMembersCreate(AppMembersCreateEntity entity)
        {
            AppMembersCreateResponse result = new AppMembersCreateResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenAppMembersCreateRequest request = new AlipayOpenAppMembersCreateRequest();
            request.BizContent = JsonConvert.SerializeObject(entity);
            var response = client.Execute(request, null, entity.authToken);
            result.code = response.Code;
            result.msg = response.Msg + ":" + response.SubMsg;
            return result;
        }

        /// <summary>
        /// 应用查询成员列表
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public AppMembersQueryResponse AppMembersQuery(AppMembersQueryEntity entity)
        {
            AppMembersQueryResponse result = new AppMembersQueryResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenAppMembersQueryRequest request = new AlipayOpenAppMembersQueryRequest();
            request.BizContent = JsonConvert.SerializeObject(entity);
            request.PutOtherTextParam("app_auth_token", entity.authToken);
            var response = client.Execute(request);
            result.code = response.Code;
            result.msg = response.Msg;
            result.appMemberInfos = new List<AppMemberInfo>();
            response.AppMemberInfoList.ForEach(l =>
            {
                AppMemberInfo appMemberInfo = new AppMemberInfo()
                {
                    gmt_invite = l.GmtInvite,
                    gmt_join = l.GmtJoin,
                    logon_id = l.LogonId,
                    nick_name = l.NickName,
                    portrait = l.Portrait,
                    role = l.Role,
                    status = l.Status,
                    user_id = l.UserId
                };
                result.appMemberInfos.Add(appMemberInfo);
            });
            return result;
        }

        /// <summary>
        /// 应用删除成员
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public AppMembersDeleteResponse AppMembersDelete(AppMembersDeleteEntity entity)
        {
            AppMembersDeleteResponse result = new AppMembersDeleteResponse();
            var client = NetUtil.GetAliOpenClient(entity.appId);
            AlipayOpenAppMembersDeleteRequest request = new AlipayOpenAppMembersDeleteRequest();
            request.BizContent = JsonConvert.SerializeObject(entity);
            request.PutOtherTextParam("app_auth_token", entity.authToken);
            var response = client.Execute(request);
            result.code = response.Code;
            result.msg = response.Msg;
            return result;
        }
    }
}
